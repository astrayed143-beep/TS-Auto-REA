import { Crosshair, Play, Plus, Square, Trash2 } from "lucide-react";
import { cn } from "../utils/cn";
import type { Profile } from "../types";

interface Props {
  profiles: Profile[];
  activeId: string;
  onSelect: (id: string) => void;
  onToggle: (id: string) => void;
  onAdd: () => void;
  onRemove: (id: string) => void;
  onStartAll: () => void;
  onStopAll: () => void;
}

export default function Sidebar({ profiles, activeId, onSelect, onToggle, onAdd, onRemove, onStartAll, onStopAll }: Props) {
  const running = profiles.filter((p) => p.running).length;
  return (
    <aside className="flex shrink-0 flex-col border-b border-white/[0.07] bg-zinc-950/60 p-4 backdrop-blur lg:sticky lg:top-0 lg:h-screen lg:w-72 lg:border-b-0 lg:border-r">
      <div className="mb-6 flex items-center gap-3 px-1">
        <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-gradient-to-br from-amber-300 to-orange-500 text-zinc-950 shadow-lg shadow-amber-500/20">
          <Crosshair className="h-5 w-5" strokeWidth={2.5} />
        </div>
        <div>
          <div className="text-[15px] font-semibold leading-tight tracking-tight text-white">Bot Master</div>
          <div className="text-[11px] text-zinc-500">Weapons of War · Awakening</div>
        </div>
      </div>

      <div className="mb-2 flex items-center justify-between px-1">
        <span className="text-[11px] font-medium uppercase tracking-wider text-zinc-500">Characters</span>
        <span className="rounded-full bg-white/5 px-2 py-0.5 font-mono text-[10px] text-zinc-400">
          {running}/{profiles.length} live
        </span>
      </div>

      <div className="-mx-1 flex-1 space-y-1.5 overflow-y-auto px-1 pb-2">
        {profiles.map((p) => {
          const active = p.id === activeId;
          return (
            <div
              key={p.id}
              onClick={() => onSelect(p.id)}
              className={cn(
                "group relative cursor-pointer rounded-xl border p-3 transition",
                active
                  ? "border-amber-400/40 bg-amber-400/[0.07]"
                  : "border-transparent hover:border-white/10 hover:bg-white/[0.03]",
              )}
            >
              <div className="flex items-center gap-3">
                <div className="relative">
                  <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-zinc-800 font-mono text-xs font-semibold text-zinc-300">
                    {p.name.slice(0, 2).toUpperCase()}
                  </div>
                  <span
                    className={cn(
                      "absolute -bottom-0.5 -right-0.5 h-3 w-3 rounded-full border-2 border-zinc-950",
                      p.running ? "bg-emerald-400" : "bg-zinc-600",
                    )}
                  >
                    {p.running && <span className="absolute inset-0 animate-ping rounded-full bg-emerald-400/70" />}
                  </span>
                </div>
                <div className="min-w-0 flex-1">
                  <div className="truncate text-sm font-medium text-zinc-100">{p.name}</div>
                  <div className="truncate text-[11px] text-zinc-500">
                    Lv {p.level} {p.klass} · {p.server}
                  </div>
                </div>
                <div className="flex items-center gap-1 opacity-100 lg:opacity-0 lg:transition lg:group-hover:opacity-100">
                  <button
                    title={p.running ? "Stop" : "Start"}
                    onClick={(e) => {
                      e.stopPropagation();
                      onToggle(p.id);
                    }}
                    className="flex h-7 w-7 items-center justify-center rounded-md text-zinc-400 hover:bg-white/10 hover:text-white"
                  >
                    {p.running ? <Square className="h-3.5 w-3.5" /> : <Play className="h-3.5 w-3.5" />}
                  </button>
                  {profiles.length > 1 && (
                    <button
                      title="Remove"
                      onClick={(e) => {
                        e.stopPropagation();
                        onRemove(p.id);
                      }}
                      className="flex h-7 w-7 items-center justify-center rounded-md text-zinc-500 hover:bg-rose-500/15 hover:text-rose-300"
                    >
                      <Trash2 className="h-3.5 w-3.5" />
                    </button>
                  )}
                </div>
              </div>
              {p.running && (
                <div className="mt-2.5 flex gap-1.5">
                  <div className="h-1 flex-1 overflow-hidden rounded-full bg-zinc-800">
                    <div className="h-full rounded-full bg-rose-500 transition-all duration-700" style={{ width: `${p.stats.hp}%` }} />
                  </div>
                  <div className="h-1 flex-1 overflow-hidden rounded-full bg-zinc-800">
                    <div className="h-full rounded-full bg-sky-500 transition-all duration-700" style={{ width: `${p.stats.mp}%` }} />
                  </div>
                </div>
              )}
            </div>
          );
        })}

        <button
          onClick={onAdd}
          className="flex w-full items-center justify-center gap-2 rounded-xl border border-dashed border-white/10 py-3 text-xs text-zinc-500 transition hover:border-amber-400/40 hover:text-amber-300"
        >
          <Plus className="h-4 w-4" /> Add character
        </button>
      </div>

      <div className="mt-3 grid grid-cols-2 gap-2 border-t border-white/[0.07] pt-4">
        <button onClick={onStartAll} className="btn">
          <Play className="h-3.5 w-3.5" /> Start all
        </button>
        <button onClick={onStopAll} className="btn">
          <Square className="h-3.5 w-3.5" /> Stop all
        </button>
      </div>
    </aside>
  );
}
