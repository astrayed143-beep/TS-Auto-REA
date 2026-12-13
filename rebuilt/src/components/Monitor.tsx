import { useEffect, useRef } from "react";
import { Activity, MapPin, ScrollText, Target } from "lucide-react";
import { Bar } from "./ui";
import { cn } from "../utils/cn";
import type { LogEntry, Profile } from "../types";

const stateStyle: Record<Profile["stats"]["state"], string> = {
  idle: "bg-zinc-700/50 text-zinc-300",
  searching: "bg-sky-500/15 text-sky-300",
  fighting: "bg-rose-500/15 text-rose-300",
  recovering: "bg-emerald-500/15 text-emerald-300",
  returning: "bg-violet-500/15 text-violet-300",
};

const logColor: Record<LogEntry["level"], string> = {
  info: "text-zinc-400",
  skill: "text-amber-300",
  heal: "text-emerald-300",
  warn: "text-orange-300",
  kill: "text-rose-300",
};

const time = (t: number) => new Date(t).toLocaleTimeString([], { hour12: false });

export default function Monitor({ profile, logs, onClear }: { profile: Profile; logs: LogEntry[]; onClear: () => void }) {
  const s = profile.stats;
  const c = profile.config;
  const box = useRef<HTMLDivElement>(null);
  useEffect(() => {
    const el = box.current;
    if (el) el.scrollTop = el.scrollHeight;
  }, [logs.length]);

  return (
    <div className="space-y-5">
      <section className="rounded-2xl border border-white/[0.07] bg-gradient-to-b from-white/[0.05] to-white/[0.02] p-5">
        <div className="mb-4 flex items-center justify-between">
          <span className="flex items-center gap-2 text-sm font-semibold text-zinc-100">
            <Activity className="h-4 w-4 text-amber-300" /> Live status
          </span>
          <span className={cn("rounded-full px-2.5 py-1 text-[11px] font-medium capitalize", stateStyle[s.state])}>
            {s.state}
          </span>
        </div>
        <div className="space-y-3.5">
          <Bar label="Health" value={s.hp} color="bg-gradient-to-r from-rose-600 to-rose-400" mark={c.recovery.quickHp.key !== "----" ? c.recovery.quickHp.below : undefined} />
          <Bar label="Mana" value={s.mp} color="bg-gradient-to-r from-sky-600 to-sky-400" mark={c.recovery.quickMp.key !== "----" ? c.recovery.quickMp.below : undefined} />
          <Bar label="Pet" value={s.petHp} color="bg-gradient-to-r from-emerald-600 to-emerald-400" mark={c.pet.healKey !== "----" ? c.pet.healBelow : undefined} />
        </div>
        <p className="mt-2 text-[10px] text-zinc-600">White ticks mark your recovery thresholds.</p>

        <div className="mt-4 grid grid-cols-2 gap-2.5">
          <div className="rounded-xl bg-black/25 p-3">
            <div className="flex items-center gap-1.5 text-[10px] uppercase tracking-wider text-zinc-500">
              <Target className="h-3 w-3" /> Target
            </div>
            <div className="mt-1 truncate text-[13px] text-zinc-100">{s.target ?? "—"}</div>
          </div>
          <div className="rounded-xl bg-black/25 p-3">
            <div className="flex items-center gap-1.5 text-[10px] uppercase tracking-wider text-zinc-500">
              <MapPin className="h-3 w-3" /> Position
            </div>
            <div className="mt-1 font-mono text-[13px] text-zinc-100">
              {Math.round(s.x)}, {Math.round(s.y)}
            </div>
          </div>
          <div className="rounded-xl bg-black/25 p-3">
            <div className="text-[10px] uppercase tracking-wider text-zinc-500">Kills</div>
            <div className="mt-1 font-mono text-lg font-semibold text-amber-200">{s.kills}</div>
          </div>
          <div className="rounded-xl bg-black/25 p-3">
            <div className="text-[10px] uppercase tracking-wider text-zinc-500">Potions</div>
            <div className="mt-1 font-mono text-lg font-semibold text-emerald-200">{s.potions}</div>
          </div>
        </div>
      </section>

      <section className="rounded-2xl border border-white/[0.07] bg-zinc-950/60">
        <header className="flex items-center justify-between border-b border-white/[0.07] px-5 py-3">
          <span className="flex items-center gap-2 text-sm font-semibold text-zinc-100">
            <ScrollText className="h-4 w-4 text-amber-300" /> Activity log
          </span>
          <button onClick={onClear} className="text-[11px] text-zinc-500 hover:text-zinc-300">
            Clear
          </button>
        </header>
        <div ref={box} className="h-72 overflow-y-auto px-5 py-3 font-mono text-[11.5px] leading-6">
          {logs.length === 0 ? (
            <div className="flex h-full items-center justify-center text-zinc-600">Start the bot to see activity…</div>
          ) : (
            logs.map((l) => (
              <div key={l.id} className="flex gap-3">
                <span className="shrink-0 text-zinc-700">{time(l.t)}</span>
                <span className={logColor[l.level]}>{l.msg}</span>
              </div>
            ))
          )}
        </div>
      </section>
    </div>
  );
}
