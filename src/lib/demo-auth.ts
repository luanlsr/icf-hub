import fixture from './demo-data.json';

// Login apenas demonstrativo: as contas fictícias vêm de demo-data.json e a
// verificação acontece no navegador. Não protege dados; troque pela sessão da
// API (modo conectado) quando os dados deixarem de ser mockados.

export type DemoRole = 'admin' | 'user';
export type DemoArea = 'management' | 'client';
export type DemoSession = { id: string; name: string; email: string; role: DemoRole; area: DemoArea };

type DemoAccount = DemoSession & { password: string };

const accounts = fixture.accounts as DemoAccount[];
const sessionKey = 'icf-hub:demo-session';

function toSession({ password: _password, ...session }: DemoAccount): DemoSession {
  return session;
}

export function demoSignIn(email: string, password: string): DemoSession | null {
  const account = accounts.find(item => item.email.toLowerCase() === email.trim().toLowerCase() && item.password === password);
  if (!account) return null;
  try { window.localStorage.setItem(sessionKey, account.id); } catch { /* sessão só nesta aba */ }
  return toSession(account);
}

export function readDemoSession(): DemoSession | null {
  try {
    const id = window.localStorage.getItem(sessionKey);
    const account = accounts.find(item => item.id === id);
    return account ? toSession(account) : null;
  } catch {
    return null;
  }
}

export function demoSignOut() {
  try { window.localStorage.removeItem(sessionKey); } catch { /* nada a limpar */ }
}
