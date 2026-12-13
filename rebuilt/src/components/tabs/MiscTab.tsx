import { LogOut, Monitor, PawPrint } from "lucide-react";
import { Card, KeySelect, NumInput, Row, Slider, Toggle } from "../ui";
import { cn } from "../../utils/cn";
import type { BotConfig } from "../../types";

interface Props {
  config: BotConfig;
  update: (fn: (c: BotConfig) => void) => void;
}

export default function MiscTab({ config, update }: Props) {
  const { pet, misc } = config;
  return (
    <div className="grid gap-5 xl:grid-cols-2">
      <Card title="Resolution" icon={<Monitor className="h-4 w-4" />} hint="Bot and game must use the same resolution">
        <div className="grid grid-cols-2 gap-3">
          {(["1024x768", "800x600"] as const).map((res) => (
            <button
              key={res}
              onClick={() => update((c) => void (c.misc.resolution = res))}
              className={cn(
                "rounded-xl border px-4 py-4 text-center transition",
                misc.resolution === res
                  ? "border-amber-400/50 bg-amber-400/10 text-amber-100"
                  : "border-white/10 bg-zinc-900/50 text-zinc-400 hover:border-white/20",
              )}
            >
              <div
                className={cn(
                  "mx-auto mb-2 rounded border-2",
                  res === "1024x768" ? "h-8 w-11" : "h-7 w-9",
                  misc.resolution === res ? "border-amber-300" : "border-zinc-600",
                )}
              />
              <div className="font-mono text-sm">{res}</div>
            </button>
          ))}
        </div>
        <p className="text-xs text-zinc-500">In game: ESC → Options → adjust the game resolution.</p>
      </Card>

      <Card title="Exit game when" icon={<LogOut className="h-4 w-4" />} hint="Safety conditions that stop the session">
        <div className="space-y-3">
          <div className="rounded-xl border border-white/[0.07] bg-zinc-900/40 p-4">
            <Toggle
              label="HP drops to or below"
              checked={misc.exitLowHp.enabled}
              onChange={(v) => update((c) => void (c.misc.exitLowHp.enabled = v))}
            />
            <div className={cn("mt-3 transition", !misc.exitLowHp.enabled && "pointer-events-none opacity-40")}>
              <Slider value={misc.exitLowHp.value} onChange={(n) => update((c) => void (c.misc.exitLowHp.value = n))} />
            </div>
          </div>
          <div className="rounded-xl border border-white/[0.07] bg-zinc-900/40 p-4">
            <Toggle
              label="PK score reaches"
              checked={misc.exitPk.enabled}
              onChange={(v) => update((c) => void (c.misc.exitPk.enabled = v))}
            />
            <div className={cn("mt-3 transition", !misc.exitPk.enabled && "pointer-events-none opacity-40")}>
              <NumInput
                value={misc.exitPk.value}
                width="w-28"
                onChange={(n) => update((c) => void (c.misc.exitPk.value = n))}
              />
            </div>
          </div>
          <div className="rounded-xl border border-white/[0.07] bg-zinc-900/40 p-4">
            <Toggle
              label="Use Substitute when dying"
              hint="Consumes a substitute item at critical HP"
              checked={misc.useSubstitute}
              onChange={(v) => update((c) => void (c.misc.useSubstitute = v))}
            />
          </div>
        </div>
      </Card>

      <Card
        title="Tamer pet"
        icon={<PawPrint className="h-4 w-4" />}
        hint="Companion commands during combat"
        className="xl:col-span-2"
      >
        <div className="grid gap-x-10 gap-y-4 md:grid-cols-2">
          <Row label="Attack key">
            <KeySelect value={pet.attackKey} onChange={(k) => update((c) => void (c.pet.attackKey = k))} />
          </Row>
          <Row label="Recall pet when fun ends">
            <KeySelect value={pet.recallKey} onChange={(k) => update((c) => void (c.pet.recallKey = k))} />
          </Row>
          <Row label="Heal key">
            <KeySelect value={pet.healKey} onChange={(k) => update((c) => void (c.pet.healKey = k))} />
          </Row>
          <Row label="Heal if pet HP under">
            <Slider value={pet.healBelow} onChange={(n) => update((c) => void (c.pet.healBelow = n))} />
          </Row>
          <Row label="Support key">
            <KeySelect value={pet.supportKey} onChange={(k) => update((c) => void (c.pet.supportKey = k))} />
          </Row>
          <Row label="Support interval">
            <NumInput
              value={pet.supportInterval}
              suffix="s"
              min={1}
              width="w-28"
              onChange={(v) => update((c) => void (c.pet.supportInterval = v))}
            />
          </Row>
        </div>
      </Card>
    </div>
  );
}

