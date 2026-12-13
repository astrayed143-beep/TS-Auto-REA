import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Info, Play, Shield, Square, Swords, Wrench, HeartPulse } from "lucide-react";
import Sidebar from "./components/Sidebar";
import Monitor from "./components/Monitor";
import CombatTab from "./components/tabs/CombatTab";
import RecoveryTab from "./components/tabs/RecoveryTab";
import MiscTab from "./components/tabs/MiscTab";
import InfoTab from "./components/tabs/InfoTab";
import { resetRuntime, tickProfile } from "./engine";
import { cn } from "./utils/cn";
import {
  defaultConfig,
  demoConfig,
  freshStats,
  newProfile,
  type BotConfig,
  type LogEntry,
  type Profile,
} from "./types";

const STORE = "bot-master-profiles-v1";

const TABS = [
  { id: "combat", label: "Combat", icon: Swords },
  { id: "recovery", label: "HP / MP / Buff", icon: HeartPulse },
  { id: "misc", label: "Misc", icon: Wrench },
  { id: "info", label: "Info", icon: Info },
] as const;
type TabId = (typeof TABS)[number]["id"];

const NAMES = ["Vanguard", "Ironclad", "Nightfall", "Stormcaller", "Ravager", "Sentinel", "Valkyrie"];
const CLASSES = ["Gunner", "Assault", "Medic", "Engineer", "Sniper"];
const SERVERS = ["Alpha-1", "Alpha-2", "Bravo-1", "Delta-3"];

function load(): Profile[] {
  try {
    const raw = localStorage.getItem(STORE);
    if (raw) {
      const arr = JSON.parse(raw) as Profile[];
      if (Array.isArray(arr) && arr.length) {
        return arr.map((p) => ({ ...p, running: false, stats: freshStats() }));
      }
    }
  } catch {
    /* ignore */
  }
  return [
    newProfile("Valkyrie", "Alpha-1", "Gunner", 62, demoConfig()),
    newProfile("Ironclad", "Alpha-1", "Assault", 58, defaultConfig()),
    newProfile("Sentinel", "Bravo-1", "Medic", 47, defaultConfig()),
  ];
}

let logId = 0;

export default function App() {
  const [profiles, setProfiles] = useState<Profile[]>(load);
  const [activeId, setActiveId] = useState(() => profiles[0].id);
  const [tab, setTab] = useState<TabId>("combat");
  const [logs, setLogs] = useState<LogEntry[]>([]);

  const ref = useRef(profiles);
  ref.current = profiles;

  const active = profiles.find((p) => p.id === activeId) ?? profiles[0];

  // persist
  useEffect(() => {
    localStorage.setItem(
      STORE,
      JSON.stringify(profiles.map((p) => ({ ...p, running: false, stats: freshStats() }))),
    );
  }, [profiles]);

  // simulation loop
  const anyRunning = profiles.some((p) => p.running);
  useEffect(() => {
    if (!anyRunning) return;
    const id = setInterval(() => {
      const newLogs: LogEntry[] = [];
      const next = ref.current.map((p) =>
        tickProfile(p, (level, msg) => newLogs.push({ id: ++logId, t: Date.now(), profile: p.id, level, msg })),
      );
      setProfiles(next);
      if (newLogs.length) setLogs((l) => [...l, ...newLogs].slice(-400));
    }, 1000);
    return () => clearInterval(id);
  }, [anyRunning]);

  const patch = useCallback((id: string, fn: (p: Profile) => Profile) => {
    setProfiles((ps) => ps.map((p) => (p.id === id ? fn(p) : p)));
  }, []);

  const log = (profile: string, level: LogEntry["level"], msg: string) =>
    setLogs((l) => [...l, { id: ++logId, t: Date.now(), profile, level, msg }].slice(-400));

  const toggle = (id: string) => {
    const p = ref.current.find((x) => x.id === id);
    if (!p) return;
    if (p.running) {
      resetRuntime(id);
      log(id, "info", "Bot stopped");
      patch(id, (x) => ({ ...x, running: false, stats: { ...x.stats, state: "idle", target: null } }));
    } else {
      log(id, "info", "Bot started");
      patch(id, (x) => ({ ...x, running: true, stats: { ...freshStats(), kills: x.stats.kills, potions: x.stats.potions } }));
    }
  };

  const update = (fn: (c: BotConfig) => void) =>
    patch(active.id, (p) => {
      const config = structuredClone(p.config);
      fn(config);
      return { ...p, config };
    });

  const setAll = (running: boolean) => {
    ref.current.forEach((p) => {
      if (p.running !== running) toggle(p.id);
    });
  };

  const addProfile = () => {
    const p = newProfile(
      NAMES[Math.floor(Math.random() * NAMES.length)] + Math.floor(Math.random() * 90 + 10),
      SERVERS[Math.floor(Math.random() * SERVERS.length)],
      CLASSES[Math.floor(Math.random() * CLASSES.length)],
      30 + Math.floor(Math.random() * 40),
    );
    setProfiles((ps) => [...ps, p]);
    setActiveId(p.id);
  };

  const removeProfile = (id: string) => {
    resetRuntime(id);
    const rest = ref.current.filter((p) => p.id !== id);
    setProfiles(rest);
    if (activeId === id) setActiveId(rest[0].id);
  };

  const activeLogs = useMemo(() => logs.filter((l) => l.profile === active.id), [logs, active.id]);
  const configured = [
    ...active.config.combat.skills.map((s) => s.key),
    active.config.recovery.quickHp.key,
    active.config.recovery.quickMp.key,
  ].filter((k) => k !== "----").length;

  return (
    <div className="min-h-screen bg-zinc-950 text-zinc-200 lg:flex">
      <div className="pointer-events-none fixed inset-0 -z-0 overflow-hidden">
        <div className="absolute -top-40 left-1/3 h-[420px] w-[620px] rounded-full bg-amber-500/[0.07] blur-3xl" />
        <div className="absolute bottom-0 right-0 h-[360px] w-[500px] rounded-full bg-sky-500/[0.05] blur-3xl" />
      </div>

      <Sidebar
        profiles={profiles}
        activeId={active.id}
        onSelect={setActiveId}
        onToggle={toggle}
        onAdd={addProfile}
        onRemove={removeProfile}
        onStartAll={() => setAll(true)}
        onStopAll={() => setAll(false)}
      />

      <main className="relative z-10 min-w-0 flex-1 p-4 sm:p-6 lg:p-8">
        <header className="mb-6 flex flex-wrap items-center justify-between gap-4">
          <div>
            <div className="flex items-center gap-2 text-[11px] uppercase tracking-wider text-zinc-500">
              <Shield className="h-3.5 w-3.5" /> Profile · {active.server}
            </div>
            <h1 className="mt-1 text-2xl font-semibold tracking-tight text-white sm:text-3xl">{active.name}</h1>
            <p className="mt-1 text-sm text-zinc-500">
              Lv {active.level} {active.klass} · {configured} keys bound · {active.config.misc.resolution}
            </p>
          </div>
          <button
            onClick={() => toggle(active.id)}
            className={cn(
              "flex h-12 items-center gap-2.5 rounded-xl px-6 text-sm font-semibold shadow-lg transition active:scale-[0.98]",
              active.running
                ? "bg-rose-500/15 text-rose-200 ring-1 ring-rose-400/40 hover:bg-rose-500/25"
                : "bg-gradient-to-b from-amber-300 to-amber-500 text-zinc-950 shadow-amber-500/25 hover:from-amber-200 hover:to-amber-400",
            )}
          >
            {active.running ? (
              <>
                <Square className="h-4 w-4" fill="currentColor" /> Stop bot
              </>
            ) : (
              <>
                <Play className="h-4 w-4" fill="currentColor" /> Start bot
              </>
            )}
          </button>
        </header>

        <div className="grid items-start gap-6 2xl:grid-cols-[minmax(0,1fr)_360px]">
          <div className="min-w-0">
            <nav className="mb-5 inline-flex max-w-full gap-1 overflow-x-auto rounded-xl border border-white/[0.07] bg-white/[0.03] p-1">
              {TABS.map((t) => (
                <button
                  key={t.id}
                  onClick={() => setTab(t.id)}
                  className={cn(
                    "flex items-center gap-2 whitespace-nowrap rounded-lg px-4 py-2 text-sm transition",
                    tab === t.id ? "bg-amber-400 font-medium text-zinc-950" : "text-zinc-400 hover:text-zinc-100",
                  )}
                >
                  <t.icon className="h-4 w-4" />
                  {t.label}
                </button>
              ))}
            </nav>

            {tab === "combat" && <CombatTab config={active.config} update={update} />}
            {tab === "recovery" && <RecoveryTab config={active.config} update={update} />}
            {tab === "misc" && <MiscTab config={active.config} update={update} />}
            {tab === "info" && (
              <InfoTab
                profile={active}
                profileCount={profiles.length}
                onImport={(c) => patch(active.id, (p) => ({ ...p, config: c }))}
                onReset={() => patch(active.id, (p) => ({ ...p, config: defaultConfig() }))}
                onApplyAll={() =>
                  setProfiles((ps) => ps.map((p) => (p.id === active.id ? p : { ...p, config: structuredClone(active.config) })))
                }
              />
            )}
          </div>

          <div className="2xl:sticky 2xl:top-8">
            <Monitor
              profile={active}
              logs={activeLogs}
              onClear={() => setLogs((l) => l.filter((x) => x.profile !== active.id))}
            />
          </div>
        </div>
      </main>
    </div>
  );
}
