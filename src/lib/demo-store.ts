import fixture from './demo-data.json';

export const demoData = fixture.data;
type DemoKey = keyof typeof demoData;
type Overrides = Partial<Record<DemoKey, unknown>>;

const storageKey = 'icf-hub:demo';
const listeners = new Set<() => void>();
let overrides: Overrides = {};
let lastSaved: string | null | undefined;
let storageFailed = false;

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !Array.isArray(value);
}

function matchesSeed(value: unknown, seed: unknown) {
  if (Array.isArray(seed)) return Array.isArray(value);
  if (isRecord(seed)) return isRecord(value) && Object.keys(seed).every(key => Object.hasOwn(value, key));
  return typeof value === typeof seed;
}

function parseOverrides(raw: string | null): Overrides {
  if (!raw) return {};
  try {
    const stored: unknown = JSON.parse(raw);
    if (!isRecord(stored) || stored.version !== fixture.version || !isRecord(stored.data)) return {};
    const result: Overrides = {};
    for (const key of Object.keys(demoData) as DemoKey[]) {
      const value = stored.data[key];
      if (key === 'companies' && (!Array.isArray(value) || !value.length)) continue;
      if (matchesSeed(value, demoData[key])) {
        result[key] = value;
      }
    }
    return result;
  } catch {
    return {};
  }
}

function refreshStorage() {
  if (typeof window === 'undefined') return false;
  try {
    const raw = window.localStorage.getItem(storageKey);
    if (raw === lastSaved) return false;
    lastSaved = raw;
    overrides = parseOverrides(raw);
    return true;
  } catch {
    storageFailed = true;
    return false;
  }
}

function publish() {
  listeners.forEach(listener => listener());
}

function onStorage(event: StorageEvent) {
  if ((event.key === storageKey || event.key === null) && refreshStorage()) publish();
}

export function subscribeToDemo(listener: () => void) {
  if (!listeners.size) {
    window.addEventListener('storage', onStorage);
    if (refreshStorage()) publish();
  }
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
    if (!listeners.size) window.removeEventListener('storage', onStorage);
  };
}

export function readDemoState<T>(key: DemoKey): T {
  if (lastSaved === undefined && !storageFailed) refreshStorage();
  return (overrides[key] ?? demoData[key]) as T;
}

export function writeDemoState<T>(key: DemoKey, update: T | ((previous: T) => T)) {
  const refreshed = refreshStorage();
  const previous = readDemoState<T>(key);
  const value = typeof update === 'function' ? (update as (previous: T) => T)(previous) : update;
  if (Object.is(previous, value)) {
    if (refreshed) publish();
    return;
  }
  saveOverrides({ ...overrides, [key]: value });
}

export function writeDemoChanges(update: (read: typeof readDemoState) => Overrides | null) {
  const refreshed = refreshStorage();
  const changes = update(readDemoState);
  if (!changes) {
    if (refreshed) publish();
    return false;
  }
  saveOverrides({ ...overrides, ...changes });
  return true;
}

function saveOverrides(next: Overrides) {
  overrides = next;
  try {
    const raw = JSON.stringify({ version: fixture.version, data: overrides });
    window.localStorage.setItem(storageKey, raw);
    lastSaved = raw;
    storageFailed = false;
  } catch {
    storageFailed = true;
  }
  publish();
}

export function demoStorageFailed() {
  return storageFailed;
}
