export const KEYS = [
  "----", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
  "F2", "F3", "F4", "F5", "F6", "F7", "F8",
] as const;
export type KeyBind = (typeof KEYS)[number];

export interface Skill {
  key: KeyBind;
  delay: number; // ms
}

export interface Threshold {
  key: KeyBind;
  below: number; // percent
}

export interface Buff {
  key: KeyBind;
  interval: number; // seconds
}

export interface BotConfig {
  combat: {
    map: string;
    mobs: string[];
    aroundArea: boolean;
    radius: number;
    backToPoint: boolean;
    healAtPoint: boolean;
    mountKey: KeyBind;
    useTab: boolean;
    maxKillTime: number;
    skills: Skill[];
  };
  recovery: {
    quickHp: Threshold;
    quickMp: Threshold;
    slowHp: Threshold;
    slowMp: Threshold;
    buffs: Buff[];
    fairy: { hpBelow: number; healKey: KeyBind; buffKey: KeyBind; buffCount: number };
  };
  pet: {
    attackKey: KeyBind;
    healKey: KeyBind;
    healBelow: number;
    supportKey: KeyBind;
    supportInterval: number;
    recallKey: KeyBind;
  };
  misc: {
    resolution: "1024x768" | "800x600";
    exitLowHp: { enabled: boolean; value: number };
    exitPk: { enabled: boolean; value: number };
    useSubstitute: boolean;
  };
}

export interface Stats {
  hp: number;
  mp: number;
  petHp: number;
  pk: number;
  x: number;
  y: number;
  kills: number;
  potions: number;
  buffs: number;
  uptime: number;
  state: "idle" | "searching" | "fighting" | "recovering" | "returning";
  target: string | null;
}

export interface Profile {
  id: string;
  name: string;
  server: string;
  klass: string;
  level: number;
  running: boolean;
  stats: Stats;
  config: BotConfig;
}

export interface LogEntry {
  id: number;
  t: number;
  profile: string;
  level: "info" | "skill" | "heal" | "warn" | "kill";
  msg: string;
}

export const MAPS = [
  "Ashen Frontier",
  "Iron Canyon",
  "Dustwind Outpost",
  "Crimson Ridge",
  "Frostline Bunker",
  "Verdant Marsh",
];

export const MOBS: Record<string, string[]> = {
  "Ashen Frontier": ["Scrap Raider", "Rust Hound", "Ash Marauder", "Wasteland Sniper"],
  "Iron Canyon": ["Canyon Drone", "Iron Sentinel", "Bolt Crawler", "Heavy Gunner"],
  "Dustwind Outpost": ["Dune Scout", "Sand Mech", "Outpost Guard", "Dust Phantom"],
  "Crimson Ridge": ["Ridge Warden", "Blood Hawk", "Crimson Brute", "Siege Walker"],
  "Frostline Bunker": ["Frost Trooper", "Ice Turret", "Cryo Hound", "Bunker Captain"],
  "Verdant Marsh": ["Marsh Lurker", "Toxic Sprayer", "Bog Stalker", "Vine Colossus"],
};

const nokey: KeyBind = "----";

export function defaultConfig(): BotConfig {
  const map = MAPS[0];
  return {
    combat: {
      map,
      mobs: [MOBS[map][0], MOBS[map][1]],
      aroundArea: false,
      radius: 50,
      backToPoint: false,
      healAtPoint: false,
      mountKey: nokey,
      useTab: true,
      maxKillTime: 15000,
      skills: [
        { key: "1", delay: 500 },
        { key: nokey, delay: 500 },
        { key: nokey, delay: 500 },
      ],
    },
    recovery: {
      quickHp: { key: nokey, below: 20 },
      quickMp: { key: nokey, below: 20 },
      slowHp: { key: nokey, below: 50 },
      slowMp: { key: nokey, below: 50 },
      buffs: [
        { key: nokey, interval: 60 },
        { key: nokey, interval: 1200 },
      ],
      fairy: { hpBelow: 50, healKey: nokey, buffKey: nokey, buffCount: 1 },
    },
    pet: {
      attackKey: nokey,
      healKey: nokey,
      healBelow: 50,
      supportKey: nokey,
      supportInterval: 600,
      recallKey: nokey,
    },
    misc: {
      resolution: "1024x768",
      exitLowHp: { enabled: false, value: 0 },
      exitPk: { enabled: false, value: 400 },
      useSubstitute: false,
    },
  };
}

export function demoConfig(): BotConfig {
  const c = defaultConfig();
  c.combat.skills = [
    { key: "1", delay: 500 },
    { key: "2", delay: 800 },
    { key: "3", delay: 1500 },
  ];
  c.recovery.quickHp.key = "F2";
  c.recovery.quickMp.key = "F3";
  c.recovery.slowHp.key = "F4";
  c.recovery.slowMp.key = "F5";
  c.recovery.buffs[0].key = "4";
  c.pet.healKey = "F6";
  return c;
}

export function freshStats(): Stats {
  return {
    hp: 100, mp: 100, petHp: 100, pk: 0, x: 512, y: 384,
    kills: 0, potions: 0, buffs: 0, uptime: 0, state: "idle", target: null,
  };
}

export function newProfile(name: string, server: string, klass: string, level: number, config?: BotConfig): Profile {
  return {
    id: Math.random().toString(36).slice(2, 9),
    name, server, klass, level,
    running: false,
    stats: freshStats(),
    config: config ?? defaultConfig(),
  };
}
