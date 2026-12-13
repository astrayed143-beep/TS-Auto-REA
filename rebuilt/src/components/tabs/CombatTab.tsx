import { Crosshair, Map as MapIcon, Swords, Timer } from "lucide-react";
import { Card, KeySelect, NumInput, Row, Toggle } from "../ui";
import { cn } from "../../utils/cn";
import { MAPS, MOBS, type BotConfig } from "../../types";

interface Props {
  config: BotConfig;
  update: (fn: (c: BotConfig) => void) => void;
}

export default function CombatTab({ config, update }: Props) {
  const c = config.combat;
  const mobList = MOBS[c.map] ?? [];

  return (
    <div className="grid gap-5 xl:grid-cols-2">
      <Card title="Hunting ground" icon={<MapIcon className="h-4 w-4" />} hint="Pick the map and which mobs to engage">
        <div className="grid grid-cols-2 gap-2 sm:grid-cols-3">
          {MAPS.map((m) => (
            <button
              key={m}
              onClick={() =>
                update((cfg) => {
                  cfg.combat.map = m;
                  cfg.combat.mobs = [];
                })
              }
              className={cn(
                "rounded-lg border px-3 py-2 text-left text-xs transition",
                c.map === m
                  ? "border-amber-400/50 bg-amber-400/10 text-amber-100"
                  : "border-white/10 bg-zinc-900/50 text-zinc-400 hover:border-white/20 hover:text-zinc-200",
              )}
            >
              {m}
            </button>
          ))}
        </div>

        <div>
          <div className="mb-2 flex items-center justify-between">
            <span className="text-[11px] font-medium uppercase tracking-wider text-zinc-500">
              Fight mobs ({c.mobs.length}/{mobList.length})
            </span>
            <button
              className="text-[11px] text-amber-300 hover:underline"
              onClick={() =>
                update((cfg) => {
                  cfg.combat.mobs = c.mobs.length === mobList.length ? [] : [...mobList];
                })
              }
            >
              {c.mobs.length === mobList.length ? "Clear" : "Select all"}
            </button>
          </div>
          <div className="flex flex-wrap gap-2">
            {mobList.map((mob) => {
              const on = c.mobs.includes(mob);
              return (
                <button
                  key={mob}
                  onClick={() =>
                    update((cfg) => {
                      cfg.combat.mobs = on ? cfg.combat.mobs.filter((x) => x !== mob) : [...cfg.combat.mobs, mob];
                    })
                  }
                  className={cn(
                    "rounded-full border px-3 py-1 text-xs transition",
                    on
                      ? "border-amber-400/40 bg-amber-400/15 text-amber-100"
                      : "border-white/10 text-zinc-500 hover:text-zinc-300",
                  )}
                >
                  {mob}
                </button>
              );
            })}
          </div>
        </div>
      </Card>

      <Card title="Movement & targeting" icon={<Crosshair className="h-4 w-4" />} hint="How the bot roams between fights">
        <Toggle
          label="Hunt around area"
          hint="Stay within a radius of the starting point"
          checked={c.aroundArea}
          onChange={(v) => update((cfg) => void (cfg.combat.aroundArea = v))}
        />
        <Row label="Radius" hint="Distance from anchor point">
          <NumInput value={c.radius} min={1} max={2000} onChange={(v) => update((cfg) => void (cfg.combat.radius = v))} />
        </Row>
        <Toggle
          label="Return to point"
          hint="Walk back to the anchor after each kill"
          checked={c.backToPoint}
          onChange={(v) => update((cfg) => void (cfg.combat.backToPoint = v))}
        />
        <Toggle
          label="Heal at point"
          checked={c.healAtPoint}
          onChange={(v) => update((cfg) => void (cfg.combat.healAtPoint = v))}
        />
        <Toggle
          label="Use TAB to target"
          checked={c.useTab}
          onChange={(v) => update((cfg) => void (cfg.combat.useTab = v))}
        />
        <Row label="Mount key">
          <KeySelect value={c.mountKey} onChange={(v) => update((cfg) => void (cfg.combat.mountKey = v))} />
        </Row>
      </Card>

      <Card
        title="Skill rotation"
        icon={<Swords className="h-4 w-4" />}
        hint="Cast in order, each with its own delay"
        className="xl:col-span-2"
      >
        <div className="grid gap-3 md:grid-cols-3">
          {c.skills.map((s, i) => (
            <div
              key={i}
              className={cn(
                "rounded-xl border p-4 transition",
                s.key !== "----" ? "border-amber-400/25 bg-amber-400/[0.04]" : "border-white/[0.07] bg-zinc-900/40",
              )}
            >
              <div className="mb-3 flex items-center justify-between">
                <span className="text-[11px] font-medium uppercase tracking-wider text-zinc-500">Skill {i + 1}</span>
                <span
                  className={cn(
                    "flex h-6 w-6 items-center justify-center rounded-md font-mono text-xs",
                    s.key !== "----" ? "bg-amber-400 text-zinc-950" : "bg-zinc-800 text-zinc-600",
                  )}
                >
                  {s.key === "----" ? "–" : s.key}
                </span>
              </div>
              <div className="space-y-3">
                <Row label="Key">
                  <KeySelect value={s.key} onChange={(v) => update((cfg) => void (cfg.combat.skills[i].key = v))} />
                </Row>
                <Row label="Delay">
                  <NumInput
                    value={s.delay}
                    suffix="ms"
                    width="w-28"
                    onChange={(v) => update((cfg) => void (cfg.combat.skills[i].delay = v))}
                  />
                </Row>
              </div>
            </div>
          ))}
        </div>
        <div className="flex items-center justify-between rounded-xl border border-white/[0.07] bg-zinc-900/40 px-4 py-3">
          <div className="flex items-center gap-2 text-[13px] text-zinc-300">
            <Timer className="h-4 w-4 text-zinc-500" />
            Max time to kill a mob
          </div>
          <NumInput
            value={c.maxKillTime}
            min={1000}
            suffix="ms"
            width="w-32"
            onChange={(v) => update((cfg) => void (cfg.combat.maxKillTime = v))}
          />
        </div>
      </Card>
    </div>
  );
}
