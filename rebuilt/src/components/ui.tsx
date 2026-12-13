import type { ReactNode } from "react";
import { ChevronDown } from "lucide-react";
import { cn } from "../utils/cn";
import { KEYS, type KeyBind } from "../types";

export function Card({
  title,
  icon,
  hint,
  children,
  className,
  right,
}: {
  title: string;
  icon?: ReactNode;
  hint?: string;
  children: ReactNode;
  className?: string;
  right?: ReactNode;
}) {
  return (
    <section className={cn("rounded-2xl border border-white/[0.07] bg-white/[0.03] p-5 backdrop-blur", className)}>
      <header className="mb-4 flex items-start justify-between gap-3">
        <div className="flex items-center gap-2.5">
          {icon && (
            <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-amber-400/10 text-amber-300 ring-1 ring-amber-400/20">
              {icon}
            </span>
          )}
          <div>
            <h3 className="text-sm font-semibold tracking-tight text-zinc-100">{title}</h3>
            {hint && <p className="mt-0.5 text-xs text-zinc-500">{hint}</p>}
          </div>
        </div>
        {right}
      </header>
      <div className="space-y-4">{children}</div>
    </section>
  );
}

export function Row({ label, children, hint }: { label: string; children: ReactNode; hint?: string }) {
  return (
    <div className="flex items-center justify-between gap-4">
      <div className="min-w-0">
        <div className="text-[13px] text-zinc-300">{label}</div>
        {hint && <div className="text-[11px] text-zinc-600">{hint}</div>}
      </div>
      <div className="shrink-0">{children}</div>
    </div>
  );
}

export function KeySelect({
  value,
  onChange,
  className,
}: {
  value: KeyBind;
  onChange: (v: KeyBind) => void;
  className?: string;
}) {
  const active = value !== "----";
  return (
    <div className={cn("relative", className)}>
      <select
        value={value}
        onChange={(e) => onChange(e.target.value as KeyBind)}
        className={cn(
          "h-9 w-[76px] cursor-pointer appearance-none rounded-lg border bg-zinc-900/80 pl-3 pr-7 font-mono text-sm outline-none transition focus:border-amber-400/60 focus:ring-2 focus:ring-amber-400/20",
          active ? "border-amber-400/30 text-amber-200" : "border-white/10 text-zinc-500",
        )}
      >
        {KEYS.map((k) => (
          <option key={k} value={k}>
            {k}
          </option>
        ))}
      </select>
      <ChevronDown className="pointer-events-none absolute right-2 top-1/2 h-3.5 w-3.5 -translate-y-1/2 text-zinc-500" />
    </div>
  );
}

export function NumInput({
  value,
  onChange,
  suffix,
  min = 0,
  max,
  width = "w-24",
}: {
  value: number;
  onChange: (v: number) => void;
  suffix?: string;
  min?: number;
  max?: number;
  width?: string;
}) {
  return (
    <div
      className={cn(
        "flex h-9 items-center rounded-lg border border-white/10 bg-zinc-900/80 px-3 transition focus-within:border-amber-400/60 focus-within:ring-2 focus-within:ring-amber-400/20",
        width,
      )}
    >
      <input
        type="number"
        value={Number.isFinite(value) ? value : 0}
        min={min}
        max={max}
        onChange={(e) => {
          let v = parseInt(e.target.value, 10);
          if (Number.isNaN(v)) v = 0;
          if (max !== undefined) v = Math.min(max, v);
          onChange(Math.max(min, v));
        }}
        className="w-full min-w-0 bg-transparent font-mono text-sm text-zinc-100 outline-none [appearance:textfield] [&::-webkit-inner-spin-button]:appearance-none"
      />
      {suffix && <span className="ml-1 text-xs text-zinc-500">{suffix}</span>}
    </div>
  );
}

export function Toggle({
  checked,
  onChange,
  label,
  hint,
}: {
  checked: boolean;
  onChange: (v: boolean) => void;
  label?: string;
  hint?: string;
}) {
  return (
    <button
      type="button"
      role="switch"
      aria-checked={checked}
      onClick={() => onChange(!checked)}
      className="group flex w-full items-center justify-between gap-4 text-left"
    >
      {label && (
        <span className="min-w-0">
          <span className="block text-[13px] text-zinc-300">{label}</span>
          {hint && <span className="block text-[11px] text-zinc-600">{hint}</span>}
        </span>
      )}
      <span
        className={cn(
          "relative h-5 w-9 shrink-0 rounded-full transition",
          checked ? "bg-amber-400" : "bg-zinc-700 group-hover:bg-zinc-600",
        )}
      >
        <span
          className={cn(
            "absolute top-0.5 h-4 w-4 rounded-full bg-white shadow transition-all",
            checked ? "left-[18px]" : "left-0.5",
          )}
        />
      </span>
    </button>
  );
}

export function Slider({
  value,
  onChange,
  min = 0,
  max = 100,
  suffix = "%",
}: {
  value: number;
  onChange: (v: number) => void;
  min?: number;
  max?: number;
  suffix?: string;
}) {
  const pct = ((value - min) / (max - min)) * 100;
  return (
    <div className="flex items-center gap-3">
      <input
        type="range"
        min={min}
        max={max}
        value={value}
        onChange={(e) => onChange(parseInt(e.target.value, 10))}
        style={{ background: `linear-gradient(to right, #fbbf24 ${pct}%, #3f3f46 ${pct}%)` }}
        className="h-1.5 w-36 cursor-pointer appearance-none rounded-full [&::-moz-range-thumb]:h-4 [&::-moz-range-thumb]:w-4 [&::-moz-range-thumb]:rounded-full [&::-moz-range-thumb]:border-0 [&::-moz-range-thumb]:bg-white [&::-webkit-slider-thumb]:h-4 [&::-webkit-slider-thumb]:w-4 [&::-webkit-slider-thumb]:appearance-none [&::-webkit-slider-thumb]:rounded-full [&::-webkit-slider-thumb]:bg-white [&::-webkit-slider-thumb]:shadow-md"
      />
      <span className="w-11 text-right font-mono text-xs text-amber-200">
        {value}
        {suffix}
      </span>
    </div>
  );
}

export function Bar({
  value,
  color,
  label,
  mark,
}: {
  value: number;
  color: string;
  label: string;
  mark?: number;
}) {
  return (
    <div>
      <div className="mb-1 flex justify-between text-[11px]">
        <span className="uppercase tracking-wider text-zinc-500">{label}</span>
        <span className="font-mono text-zinc-300">{Math.round(value)}%</span>
      </div>
      <div className="relative h-2 overflow-hidden rounded-full bg-zinc-800">
        <div className={cn("h-full rounded-full transition-all duration-700", color)} style={{ width: `${value}%` }} />
        {mark ? <div className="absolute top-0 h-full w-px bg-white/60" style={{ left: `${mark}%` }} /> : null}
      </div>
    </div>
  );
}
