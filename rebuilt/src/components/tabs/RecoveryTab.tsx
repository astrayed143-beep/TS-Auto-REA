import { Droplets, Flame, Heart, Sparkles, Zap } from "lucide-react";
import { Card, KeySelect, NumInput, Row, Slider } from "../ui";
import type { BotConfig, KeyBind } from "../../types";

interface Props {
  config: BotConfig;
  update: (fn: (c: BotConfig) => void) => void;
}

function Threshold({
  label,
  icon,
  keyVal,
  below,
  onKey,
  onBelow,
}: {
  label: string;
  icon: React.ReactNode;
  keyVal: KeyBind;
  below: number;
  onKey: (k: KeyBind) => void;
  onBelow: (n: number) => void;
}) {
  return (
    <div className="rounded-xl border border-white/[0.07] bg-zinc-900/40 p-4">
      <div className="mb-3 flex items-center justify-between">
        <span className="flex items-center gap-2 text-[13px] text-zinc-200">
          {icon}
          {label}
        </span>
        <KeySelect value={keyVal} onChange={onKey} />
      </div>
      <Row label="Trigger below">
        <Slider value={below} onChange={onBelow} />
      </Row>
    </div>
  );
}

export default function RecoveryTab({ config, update }: Props) {
  const r = config.recovery;
  return (
    <div className="grid gap-5 xl:grid-cols-2">
      <Card title="Quick regen" icon={<Zap className="h-4 w-4" />} hint="Used while fighting">
        <Threshold
          label="Health potion"
          icon={<Heart className="h-4 w-4 text-rose-400" />}
          keyVal={r.quickHp.key}
          below={r.quickHp.below}
          onKey={(k) => update((c) => void (c.recovery.quickHp.key = k))}
          onBelow={(n) => update((c) => void (c.recovery.quickHp.below = n))}
        />
        <Threshold
          label="Mana potion"
          icon={<Droplets className="h-4 w-4 text-sky-400" />}
          keyVal={r.quickMp.key}
          below={r.quickMp.below}
          onKey={(k) => update((c) => void (c.recovery.quickMp.key = k))}
          onBelow={(n) => update((c) => void (c.recovery.quickMp.below = n))}
        />
      </Card>

      <Card title="Slow cooldown" icon={<Droplets className="h-4 w-4" />} hint="Used while not fighting">
        <Threshold
          label="Health recovery"
          icon={<Heart className="h-4 w-4 text-rose-400" />}
          keyVal={r.slowHp.key}
          below={r.slowHp.below}
          onKey={(k) => update((c) => void (c.recovery.slowHp.key = k))}
          onBelow={(n) => update((c) => void (c.recovery.slowHp.below = n))}
        />
        <Threshold
          label="Mana recovery"
          icon={<Droplets className="h-4 w-4 text-sky-400" />}
          keyVal={r.slowMp.key}
          below={r.slowMp.below}
          onKey={(k) => update((c) => void (c.recovery.slowMp.key = k))}
          onBelow={(n) => update((c) => void (c.recovery.slowMp.below = n))}
        />
      </Card>

      <Card title="Support buffs" icon={<Sparkles className="h-4 w-4" />} hint="Self-buffs refreshed on a timer">
        {r.buffs.map((b, i) => (
          <div
            key={i}
            className="flex items-center justify-between gap-3 rounded-xl border border-white/[0.07] bg-zinc-900/40 p-4"
          >
            <span className="text-[13px] text-zinc-200">Buff {i + 1}</span>
            <div className="flex items-center gap-3">
              <KeySelect value={b.key} onChange={(k) => update((c) => void (c.recovery.buffs[i].key = k))} />
              <NumInput
                value={b.interval}
                suffix="s"
                min={1}
                width="w-28"
                onChange={(v) => update((c) => void (c.recovery.buffs[i].interval = v))}
              />
            </div>
          </div>
        ))}
      </Card>

      <Card title="Fairy self-heal" icon={<Flame className="h-4 w-4" />} hint="Emergency heal when HP is critical">
        <Row label="If HP under">
          <Slider value={r.fairy.hpBelow} onChange={(n) => update((c) => void (c.recovery.fairy.hpBelow = n))} />
        </Row>
        <Row label="Heal key">
          <KeySelect value={r.fairy.healKey} onChange={(k) => update((c) => void (c.recovery.fairy.healKey = k))} />
        </Row>
        <Row label="Buff key">
          <KeySelect value={r.fairy.buffKey} onChange={(k) => update((c) => void (c.recovery.fairy.buffKey = k))} />
        </Row>
        <Row label="Number of buffs">
          <NumInput
            value={r.fairy.buffCount}
            min={1}
            max={9}
            width="w-20"
            onChange={(v) => update((c) => void (c.recovery.fairy.buffCount = v))}
          />
        </Row>
      </Card>
    </div>
  );
}
