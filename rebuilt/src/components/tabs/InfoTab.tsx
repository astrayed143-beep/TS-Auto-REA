import { useRef, useState } from "react";
import { Copy, Download, FileJson, Info, RotateCcw, Upload } from "lucide-react";
import { Card } from "../ui";
import type { BotConfig, Profile } from "../../types";

interface Props {
  profile: Profile;
  profileCount: number;
  onImport: (c: BotConfig) => void;
  onReset: () => void;
  onApplyAll: () => void;
}

const fmt = (s: number) => {
  const h = Math.floor(s / 3600);
  const m = Math.floor((s % 3600) / 60);
  return `${h}h ${m.toString().padStart(2, "0")}m ${(s % 60).toString().padStart(2, "0")}s`;
};

export default function InfoTab({ profile, profileCount, onImport, onReset, onApplyAll }: Props) {
  const fileRef = useRef<HTMLInputElement>(null);
  const [msg, setMsg] = useState("");
  const flash = (m: string) => {
    setMsg(m);
    setTimeout(() => setMsg(""), 2500);
  };
  const json = JSON.stringify(profile.config, null, 2);

  const exportFile = () => {
    const blob = new Blob([json], { type: "application/json" });
    const a = document.createElement("a");
    a.href = URL.createObjectURL(blob);
    a.download = `${profile.name.toLowerCase().replace(/\W+/g, "-")}-profile.json`;
    a.click();
    URL.revokeObjectURL(a.href);
    flash("Profile exported");
  };

  const onFile = async (f?: File) => {
    if (!f) return;
    try {
      const parsed = JSON.parse(await f.text());
      if (!parsed.combat || !parsed.recovery || !parsed.pet || !parsed.misc) throw new Error();
      onImport(parsed as BotConfig);
      flash("Profile imported");
    } catch {
      flash("Invalid profile file");
    }
  };

  return (
    <div className="grid gap-5 xl:grid-cols-2">
      <Card title="Session" icon={<Info className="h-4 w-4" />} hint={`${profile.name} · ${profile.server}`}>
        <dl className="grid grid-cols-2 gap-3">
          {[
            ["Uptime", fmt(profile.stats.uptime)],
            ["Kills", profile.stats.kills.toLocaleString()],
            ["Potions used", profile.stats.potions.toLocaleString()],
            ["Buffs cast", profile.stats.buffs.toLocaleString()],
            ["Kills / hour", profile.stats.uptime > 30 ? Math.round((profile.stats.kills / profile.stats.uptime) * 3600).toLocaleString() : "—"],
            ["PK score", profile.stats.pk.toString()],
          ].map(([k, v]) => (
            <div key={k} className="rounded-xl border border-white/[0.07] bg-zinc-900/40 p-3">
              <dt className="text-[11px] uppercase tracking-wider text-zinc-500">{k}</dt>
              <dd className="mt-1 font-mono text-sm text-zinc-100">{v}</dd>
            </div>
          ))}
        </dl>
        <p className="rounded-lg border border-amber-400/20 bg-amber-400/5 p-3 text-xs leading-relaxed text-amber-200/80">
          Demo mode: this web build simulates the bot loop so you can design and test profiles. It does not attach to a
          game client. Export a profile to carry your settings elsewhere.
        </p>
      </Card>

      <Card title="Profile data" icon={<FileJson className="h-4 w-4" />} hint="Settings are saved automatically in this browser">
        <div className="grid grid-cols-2 gap-3">
          <button onClick={exportFile} className="btn">
            <Download className="h-4 w-4" /> Export
          </button>
          <button onClick={() => fileRef.current?.click()} className="btn">
            <Upload className="h-4 w-4" /> Import
          </button>
          <button
            onClick={() => {
              navigator.clipboard?.writeText(json);
              flash("Copied to clipboard");
            }}
            className="btn"
          >
            <Copy className="h-4 w-4" /> Copy JSON
          </button>
          <button
            onClick={() => {
              onReset();
              flash("Reset to defaults");
            }}
            className="btn"
          >
            <RotateCcw className="h-4 w-4" /> Reset
          </button>
        </div>
        <button
          disabled={profileCount < 2}
          onClick={() => {
            onApplyAll();
            flash(`Applied to ${profileCount - 1} other profile(s)`);
          }}
          className="btn w-full disabled:cursor-not-allowed disabled:opacity-40"
        >
          Apply these settings to all profiles
        </button>
        <input ref={fileRef} type="file" accept="application/json" hidden onChange={(e) => onFile(e.target.files?.[0])} />
        <div className="h-4 text-xs text-amber-300">{msg}</div>
        <pre className="max-h-48 overflow-auto rounded-xl border border-white/[0.07] bg-black/40 p-3 font-mono text-[11px] leading-relaxed text-zinc-400">
          {json}
        </pre>
      </Card>
    </div>
  );
}
