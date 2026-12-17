// Sessão do login demonstrativo. Roda só no servidor (route handler, middleware
// e páginas): as contas de demo-accounts.json nunca vão para o navegador.
// O cookie é assinado com HMAC (DEMO_AUTH_SECRET), então o perfil não pode ser
// trocado no navegador. Substituir pela sessão da API ao sair do modo mock.
import accounts from './demo-accounts.json';

export type DemoRole = 'admin' | 'user';
export type DemoSession = { id: string; name: string; role: DemoRole };

export const demoSessionCookie = 'icf_demo_session';
export const demoSessionMaxAge = 60 * 60 * 8;
export const demoHome: Record<DemoRole, string> = { admin: '/management', user: '/cliente' };

type Account = DemoSession & { email: string; password: string };
const demoAccounts = accounts as Account[];
const encoder = new TextEncoder();

// Defina DEMO_AUTH_SECRET na Vercel. Sem ela, vale a chave padrão abaixo, que
// só impede a troca do cookie por quem não tem acesso ao repositório.
function secret() {
  return process.env.DEMO_AUTH_SECRET || 'icf-hub-demo-default-secret';
}

function toBase64Url(bytes: Uint8Array) {
  let text = '';
  bytes.forEach(byte => { text += String.fromCharCode(byte); });
  return btoa(text).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function fromBase64Url(value: string) {
  const text = atob(value.replace(/-/g, '+').replace(/_/g, '/'));
  return Uint8Array.from(text, char => char.charCodeAt(0));
}

async function key(value: string) {
  return crypto.subtle.importKey('raw', encoder.encode(value), { name: 'HMAC', hash: 'SHA-256' }, false, ['sign', 'verify']);
}

export function findDemoAccount(email: string, password: string): DemoSession | null {
  const account = demoAccounts.find(item => item.email.toLowerCase() === email.trim().toLowerCase() && item.password === password);
  return account ? { id: account.id, name: account.name, role: account.role } : null;
}

export async function signDemoSession(session: DemoSession) {
  const value = secret();
  const payload = toBase64Url(encoder.encode(JSON.stringify({ id: session.id, exp: Date.now() + demoSessionMaxAge * 1000 })));
  const signature = new Uint8Array(await crypto.subtle.sign('HMAC', await key(value), encoder.encode(payload)));
  return `${payload}.${toBase64Url(signature)}`;
}

export async function verifyDemoSession(token: string | undefined): Promise<DemoSession | null> {
  const value = secret();
  if (!token) return null;
  const [payload, signature] = token.split('.');
  if (!payload || !signature) return null;
  try {
    const valid = await crypto.subtle.verify('HMAC', await key(value), fromBase64Url(signature), encoder.encode(payload));
    if (!valid) return null;
    const data = JSON.parse(new TextDecoder().decode(fromBase64Url(payload))) as { id?: string; exp?: number };
    if (!data.exp || data.exp < Date.now()) return null;
    const account = demoAccounts.find(item => item.id === data.id);
    return account ? { id: account.id, name: account.name, role: account.role } : null;
  } catch {
    return null;
  }
}
