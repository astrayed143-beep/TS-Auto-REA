import { MOBS, type LogEntry, type Profile } from "./types";

// Demo/simulation engine. A browser cannot attach to a game process, so this
// models how the configured rules (skills, recovery thresholds, buffs, exit
// conditions) would behave, which lets you tune a profile and watch the result.

const rnd = (a: number, b: number) => a + Math.random() * (b - a);
const ri = (a: number, b: number) => Math.floor(rnd(a, b + 1));
const clamp = (v: number, lo = 0, hi = 100) => Math.min(hi, Math.max(lo, v));

const runtime = new Map<string, { fightTicks: number; need: number; skillIdx: number; cx: number; cy: number }>();

export function resetRuntime(id: string) {
  runtime.delete(id);
}

type Emit = (level: LogEntry["level"], msg: string) => void;

export function tickProfile(p: Profile, emit: Emit): Profile {
  if (!p.running) return p;
  const { config: c } = p;
  const s = { ...p.stats };
  let running = true;

  let rt = runtime.get(p.id);
  if (!rt) {
    rt = { fightTicks: 0, need: 4, skillIdx: 0, cx: s.x, cy: s.y };
    runtime.set(p.id, rt);
  }

  s.uptime += 1;

  const mobs = c.combat.mobs.length ? c.combat.mobs : MOBS[c.combat.map] ?? [];
  const skills = c.combat.skills.filter((k) => k.key !== "----");

  // --- State machine ---------------------------------------------------
  if (s.state === "idle") {
    s.state = "searching";
    emit("info", `Attached to client · ${c.misc.resolution} · map ${c.combat.map}`);
  } else if (s.state === "searching") {
    if (!c.combat.mobs.length) {
      emit("warn", "No mob selected in filter — scanning all mobs on map");
    }
    if (Math.random() < 0.65 && mobs.length) {
      s.target = mobs[ri(0, mobs.length - 1)];
      s.state = "fighting";
      rt.fightTicks = 0;
      rt.need = ri(3, 7);
      if (c.combat.useTab) emit("info", "TAB → target acquired");
      emit("info", `Engaging ${s.target}`);
    } else {
      emit("info", "Searching for targets…");
    }
    // wander
    const r = c.combat.aroundArea ? c.combat.radius : 20;
    s.x = clamp(s.x + rnd(-r, r) * 0.2, rt.cx - r * 2, rt.cx + r * 2);
    s.y = clamp(s.y + rnd(-r, r) * 0.2, rt.cy - r * 2, rt.cy + r * 2);
  } else if (s.state === "fighting") {
    rt.fightTicks += 1;
    if (skills.length) {
      const sk = skills[rt.skillIdx % skills.length];
      rt.skillIdx += 1;
      emit("skill", `[${sk.key}] skill cast on ${s.target} (${sk.delay}ms)`);
    } else {
      emit("warn", "No attack skill bound — auto-attacking");
    }
    s.hp = clamp(s.hp - rnd(2, 9));
    s.mp = clamp(s.mp - rnd(1, 6));
    s.petHp = clamp(s.petHp - rnd(0, 4));
    s.pk = s.pk;

    const timeout = c.combat.maxKillTime / 1000;
    if (rt.fightTicks >= rt.need || rt.fightTicks >= timeout) {
      s.kills += 1;
      emit("kill", `${s.target} defeated (#${s.kills})`);
      s.target = null;
      s.state = c.combat.backToPoint ? "returning" : "searching";
      if (Math.random() < 0.03) s.pk += ri(1, 5);
    }
  } else if (s.state === "returning") {
    s.x += (rt.cx - s.x) * 0.6;
    s.y += (rt.cy - s.y) * 0.6;
    emit("info", "Returning to anchor point");
    if (c.combat.healAtPoint) {
      s.hp = clamp(s.hp + 15);
      s.mp = clamp(s.mp + 15);
    }
    if (Math.abs(s.x - rt.cx) < 8) s.state = "searching";
  } else if (s.state === "recovering") {
    s.state = "searching";
  }

  const fighting = s.state === "fighting";

  // --- Recovery ----------------------------------------------------------
  const r = c.recovery;
  if (fighting) {
    if (r.quickHp.key !== "----" && s.hp < r.quickHp.below) {
      s.hp = clamp(s.hp + 35);
      s.potions += 1;
      emit("heal", `Quick HP [${r.quickHp.key}] — HP < ${r.quickHp.below}%`);
    }
    if (r.quickMp.key !== "----" && s.mp < r.quickMp.below) {
      s.mp = clamp(s.mp + 35);
      s.potions += 1;
      emit("heal", `Quick MP [${r.quickMp.key}] — MP < ${r.quickMp.below}%`);
    }
  } else {
    if (r.slowHp.key !== "----" && s.hp < r.slowHp.below) {
      s.hp = clamp(s.hp + 12);
      s.potions += 1;
      emit("heal", `Slow HP [${r.slowHp.key}] — HP < ${r.slowHp.below}%`);
    }
    if (r.slowMp.key !== "----" && s.mp < r.slowMp.below) {
      s.mp = clamp(s.mp + 12);
      s.potions += 1;
      emit("heal", `Slow MP [${r.slowMp.key}] — MP < ${r.slowMp.below}%`);
    }
    s.hp = clamp(s.hp + 1.2);
    s.mp = clamp(s.mp + 1.5);
    s.petHp = clamp(s.petHp + 1);
  }
  if (r.fairy.healKey !== "----" && s.hp < r.fairy.hpBelow && s.uptime % 9 === 0) {
    s.hp = clamp(s.hp + 20 * r.fairy.buffCount);
    emit("heal", `Fairy self-heal [${r.fairy.healKey}] ×${r.fairy.buffCount}`);
  }

  // --- Buffs -------------------------------------------------------------
  r.buffs.forEach((b, i) => {
    if (b.key !== "----" && b.interval > 0 && s.uptime % b.interval === 0) {
      s.buffs += 1;
      emit("skill", `Support #${i + 1} [${b.key}] refreshed`);
    }
  });

  // --- Pet ---------------------------------------------------------------
  const pet = c.pet;
  if (pet.healKey !== "----" && s.petHp < pet.healBelow) {
    s.petHp = clamp(s.petHp + 30);
    emit("heal", `Pet heal [${pet.healKey}] — pet HP < ${pet.healBelow}%`);
  }
  if (pet.attackKey !== "----" && fighting && rt.fightTicks === 1) {
    emit("skill", `Pet attack [${pet.attackKey}]`);
  }
  if (pet.supportKey !== "----" && pet.supportInterval > 0 && s.uptime % pet.supportInterval === 0) {
    emit("skill", `Pet support [${pet.supportKey}]`);
  }

  // --- Safety ------------------------------------------------------------
  if (s.hp < 8 && c.misc.useSubstitute) {
    s.hp = 60;
    emit("warn", "Substitute used to survive lethal damage");
  } else if (s.hp < 3) {
    s.hp = 3;
  }
  const m = c.misc;
  if (m.exitLowHp.enabled && s.hp <= m.exitLowHp.value) {
    emit("warn", `Exit condition: HP ≤ ${m.exitLowHp.value}% — session stopped`);
    running = false;
  }
  if (m.exitPk.enabled && s.pk >= m.exitPk.value) {
    emit("warn", `Exit condition: PK ≥ ${m.exitPk.value} — session stopped`);
    running = false;
  }

  if (!running) {
    s.state = "idle";
    s.target = null;
    resetRuntime(p.id);
  }
  return { ...p, running, stats: s };
}
