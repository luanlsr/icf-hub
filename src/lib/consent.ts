// Registro de consentimento no navegador (LGPD, art. 8º: o controlador deve provar o
// consentimento; §5º: revogação a qualquer momento, por procedimento gratuito e fácil).
// No modo conectado, cada evento deve ser enviado também à API (tabela consent_events,
// ver docs/lgpd/BACKEND.md), porque o localStorage não serve de prova sozinho.
import { legalDocuments, type CookieCategory, type LegalDocument } from './legal';

const storageKey = 'icf-hub:consent';
export const consentChangeEvent = 'icf-consent-change';
export const openCookiePreferencesEvent = 'icf-open-cookie-preferences';
const maxAgeMs = 365 * 24 * 60 * 60 * 1000; // pedimos de novo após 12 meses
const cookiesVersion = legalDocuments.cookies.version;

export type CookieChoices = Record<CookieCategory, boolean>;
export type ConsentEvent = {
  id: string; at: string; kind: 'cookies' | 'document' | 'revoke';
  detail: string; choices?: CookieChoices; document?: LegalDocument; version?: string; subject?: string;
};
export type ConsentRecord = { cookies?: { choices: CookieChoices; version: string; at: string }; documents: Partial<Record<LegalDocument, { version: string; at: string; subject?: string }>>; history: ConsentEvent[] };

const empty = (): ConsentRecord => ({ documents: {}, history: [] });

export function readConsent(): ConsentRecord {
  if (typeof window === 'undefined') return empty();
  try {
    const parsed = JSON.parse(window.localStorage.getItem(storageKey) ?? 'null') as ConsentRecord | null;
    return parsed && typeof parsed === 'object' && Array.isArray(parsed.history) ? { ...empty(), ...parsed } : empty();
  } catch { return empty(); }
}

function save(record: ConsentRecord) {
  try { window.localStorage.setItem(storageKey, JSON.stringify({ ...record, history: record.history.slice(0, 100) })); } catch { /* navegador sem armazenamento: escolha vale só nesta página */ }
  window.dispatchEvent(new CustomEvent(consentChangeEvent, { detail: record }));
}

function event(input: Omit<ConsentEvent, 'id' | 'at'>): ConsentEvent {
  return { id: crypto.randomUUID(), at: new Date().toISOString(), ...input };
}

// Escolhas válidas: mesma versão da política de cookies e com menos de 12 meses.
export function currentCookieChoices(record = readConsent()): CookieChoices | null {
  const cookies = record.cookies;
  if (!cookies || cookies.version !== cookiesVersion) return null;
  if (Date.now() - new Date(cookies.at).getTime() > maxAgeMs) return null;
  return { ...cookies.choices, necessary: true };
}

export function hasConsent(category: CookieCategory) {
  if (category === 'necessary') return true;
  return currentCookieChoices()?.[category] === true;
}

export const allChoices = (value: boolean): CookieChoices => ({ necessary: true, preferences: value, analytics: value, marketing: value });

export function saveCookieChoices(choices: CookieChoices, origin: string) {
  const record = readConsent();
  const normalized = { ...choices, necessary: true };
  const previous = currentCookieChoices(record);
  const revoked = previous ? (Object.keys(previous) as CookieCategory[]).filter(key => previous[key] && !normalized[key]) : [];
  const accepted = (Object.keys(normalized) as CookieCategory[]).filter(key => normalized[key] && key !== 'necessary');
  const detail = `${origin}: ${accepted.length ? `aceitou ${accepted.join(', ')}` : 'somente necessários'}${revoked.length ? `; revogou ${revoked.join(', ')}` : ''}`;
  save({ ...record, cookies: { choices: normalized, version: cookiesVersion, at: new Date().toISOString() }, history: [event({ kind: revoked.length ? 'revoke' : 'cookies', detail, choices: normalized, version: cookiesVersion }), ...record.history] });
  if (revoked.length) clearOptionalStorage(normalized);
}

// Ao revogar, apagamos o que a categoria guardou (art. 16: eliminação após o fim do tratamento).
function clearOptionalStorage(choices: CookieChoices) {
  try { if (!choices.preferences) window.sessionStorage.removeItem('icf-hub:login-handoff'); } catch { /* sem armazenamento */ }
}

export function acceptDocuments(documents: LegalDocument[], subject?: string) {
  const record = readConsent();
  const at = new Date().toISOString();
  const next = { ...record.documents };
  const history = [...record.history];
  documents.forEach(document => {
    const version = legalDocuments[document].version;
    next[document] = { version, at, subject };
    history.unshift(event({ kind: 'document', detail: `Ciência de ${legalDocuments[document].title} v${version}`, document, version, subject }));
  });
  save({ ...record, documents: next, history });
}

export function documentsNeedingAcceptance(record = readConsent(), documents: LegalDocument[] = ['terms', 'privacy']) {
  return documents.filter(document => record.documents[document]?.version !== legalDocuments[document].version);
}

export function openCookiePreferences() {
  window.dispatchEvent(new Event(openCookiePreferencesEvent));
}
