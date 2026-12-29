'use client';

import { useCallback, useEffect, useState, type FormEvent } from 'react';
import { AccessApiError, acceptAccessInvitation, defaultTenantId, getAccountSession, submitAccountRequest, type AccountSession, type AccessApiConfig } from '@/lib/access-api';
import { accountIdPattern, accountInvitationPath, forgetAccountInvitation, parseAccountInvitation, pendingAccountInvitation, rememberAccountInvitation, type AccountInvitation } from '@/lib/account-invitation';
import { AccountCompany } from './hub-account-company';
import { AccountDirectory } from './hub-account-directory';
import { AccountManagement } from './hub-account-management';
import { GoldenLogo } from './hub-golden-logo';
import './hub-account.css';
import './hub-product-ui.css';

type AccountForm = 'login' | 'register' | 'forgot-password' | 'confirm-email' | 'reset-password';
type AccountLink =
  | { kind: 'home'; tenantId: string | null }
  | AccountInvitation
  | { kind: 'confirm-email' | 'reset-password'; userId: string; token: string }
  | { kind: 'invalid' };

const formTitles: Record<AccountForm, string> = {
  login: 'Entrar', register: 'Criar conta', 'forgot-password': 'Recuperar senha',
  'confirm-email': 'Confirmar e-mail', 'reset-password': 'Definir nova senha',
};

function readAccountLink(hash: string): AccountLink {
  const [route, query] = hash.slice(1).split('?', 2);
  const params = new URLSearchParams(query);
  const tenantId = params.get('tenantId');
  if (route === 'convite') return parseAccountInvitation(params) ?? { kind: 'invalid' };
  if (route === 'confirmar-email' || route === 'redefinir-senha') {
    const userId = params.get('userId');
    const token = params.get('token');
    if (!userId || !accountIdPattern.test(userId) || !token || token.length > 4096) return { kind: 'invalid' };
    return { kind: route === 'confirmar-email' ? 'confirm-email' : 'reset-password', userId, token };
  }
  if (route === 'empresa') return tenantId && accountIdPattern.test(tenantId) ? { kind: 'home', tenantId } : { kind: 'invalid' };
  if (route === 'empresas') return { kind: 'home', tenantId: null };
  return { kind: 'home', tenantId: defaultTenantId && accountIdPattern.test(defaultTenantId) ? defaultTenantId : null };
}

function accountError(error: unknown, action: AccountForm | 'invite' | 'logout'): string {
  if (!(error instanceof AccessApiError)) return 'Não foi possível conectar à API. Tente novamente.';
  if (error.status === 429) return 'Muitas tentativas. Aguarde alguns minutos e tente novamente.';
  if (action === 'invite') {
    if (error.status === 403) return 'Este convite não está disponível para a conta atual. Confira o e-mail do convite.';
    if (error.status === 404 || error.status === 410) return 'O convite está indisponível. Peça um novo link à pessoa responsável.';
    if (error.status === 409) return 'O convite ou a associação precisa ser revisado pela administração da empresa.';
  }
  if (action === 'login' && error.status === 401) return 'Não foi possível entrar. Confira o e-mail, a senha e a confirmação da conta.';
  if (error.status === 400) {
    if (action === 'register') return 'Confira o e-mail e os requisitos da senha antes de enviar.';
    if (action === 'forgot-password') return 'Confira o e-mail informado antes de enviar.';
    if (action === 'confirm-email') return 'Não foi possível confirmar o e-mail. Confira o link ou tente entrar se já confirmou.';
    if (action === 'reset-password') return 'Confira o link e os requisitos da nova senha.';
  }
  return 'Não foi possível concluir a operação. Tente novamente.';
}

export function HubAccount({ config, workspace = 'client' }: {
  config: Pick<AccessApiConfig, 'baseUrl'>;
  workspace?: 'client' | 'management';
}) {
  const [link, setLink] = useState<AccountLink | null>(null);
  const [session, setSession] = useState<AccountSession | null | undefined>(undefined);
  const [form, setForm] = useState<AccountForm>('login');
  const [busy, setBusy] = useState(false);
  const [sessionError, setSessionError] = useState(false);
  const [retry, setRetry] = useState(0);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');
  const [resumeInvitation, setResumeInvitation] = useState<AccountInvitation | null>(null);

  const expireSession = useCallback(() => {
    setSession(null);
    setForm('login');
    setError('A sessão encerrou. Entre novamente para continuar.');
    setMessage('');
  }, []);

  useEffect(() => {
    function readLink() {
      setLink(readAccountLink(window.location.hash));
      setForm('login');
      setError('');
      setMessage('');
      setResumeInvitation(null);
    }
    readLink();
    window.addEventListener('hashchange', readLink);
    return () => window.removeEventListener('hashchange', readLink);
  }, []);

  useEffect(() => {
    let cancelled = false;
    getAccountSession(config).then(
      account => { if (!cancelled) setSession(account); },
      () => { if (!cancelled) setSessionError(true); },
    );
    return () => { cancelled = true; };
  }, [config, retry]);

  const linkedForm = link?.kind === 'confirm-email' || link?.kind === 'reset-password' ? link : null;
  const currentForm = linkedForm?.kind ?? form;
  const tenantId = link?.kind === 'home' || link?.kind === 'invite' ? link.tenantId : null;
  const invitation = link?.kind === 'invite' ? link : null;

  function changeForm(next: AccountForm) {
    setForm(next);
    setError('');
    setMessage('');
    setResumeInvitation(null);
  }

  function openCompany(id?: string) {
    const hash = id ? `#empresa?${new URLSearchParams({ tenantId: id })}` : '';
    if (id && window.location.pathname === '/login') {
      window.location.replace(`/cliente${hash}`);
      return;
    }
    window.history.replaceState(window.history.state, '', window.location.pathname + window.location.search + hash);
    setLink(readAccountLink(hash));
    changeForm('login');
  }

  function showDirectory() {
    window.history.replaceState(window.history.state, '', '#empresas');
    setLink({ kind: 'home', tenantId: null });
    changeForm('login');
  }

  function finishAccountLink(message: string) {
    openCompany();
    setMessage(message);
    setResumeInvitation(workspace === 'client' ? pendingAccountInvitation() : null);
  }

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const element = event.currentTarget;
    const data = new FormData(element);
    const email = String(data.get('email') ?? '').trim();
    const password = String(data.get('password') ?? '');
    setBusy(true);
    setError('');
    setMessage('');
    try {
      if (currentForm === 'login') {
        await submitAccountRequest(config, 'login', { email, password });
        const account = await getAccountSession(config);
        if (!account) {
          setError('O navegador não manteve a sessão. Confira a configuração de acesso e tente novamente.');
          return;
        }
        setSession(account);
      } else if (currentForm === 'register') {
        await submitAccountRequest(config, 'register', { email, password });
        if (invitation) rememberAccountInvitation(invitation);
        changeForm('login');
        setMessage('Solicitação recebida. Se a conta estiver elegível, será gerado um link de confirmação.');
      } else if (currentForm === 'forgot-password') {
        await submitAccountRequest(config, 'forgot-password', { email });
        if (invitation) rememberAccountInvitation(invitation);
        changeForm('login');
        setMessage('Solicitação recebida. Se houver uma conta elegível, será gerado um link de recuperação.');
      } else if (linkedForm) {
        const { userId, token } = linkedForm;
        if (currentForm === 'confirm-email') {
          await submitAccountRequest(config, 'confirm-email', { userId, token });
          finishAccountLink('E-mail confirmado.');
        } else {
          await submitAccountRequest(config, 'reset-password', { userId, token, password });
          if (session?.id === userId) setSession(null);
          finishAccountLink('Senha redefinida.');
        }
      }
      element.reset();
    } catch (failure) {
      setError(accountError(failure, currentForm));
    } finally {
      setBusy(false);
    }
  }

  async function runSessionAction(action: 'invite' | 'logout') {
    setBusy(true);
    setError('');
    setMessage('');
    try {
      if (action === 'invite' && invitation) {
        await acceptAccessInvitation({ ...config, tenantId: invitation.tenantId }, invitation.invitationId);
        forgetAccountInvitation(invitation);
        openCompany(invitation.tenantId);
        setMessage('Convite aceito. Confira as filiais disponíveis para sua conta.');
      } else if (action === 'logout') {
        await submitAccountRequest(config, 'logout', {});
        setSession(null);
        changeForm('login');
      }
    } catch (failure) {
      if (failure instanceof AccessApiError && failure.status === 401) {
        expireSession();
      } else {
        setError(accountError(failure, action));
      }
    } finally {
      setBusy(false);
    }
  }

  const needsAccountForm = !session || linkedForm;
  const passwordHint = currentForm === 'register' || currentForm === 'reset-password';

  return <main className="account-page">
    <header className="account-header">
      <div><GoldenLogo /><strong>{workspace === 'management' ? 'iLimit Management' : 'Portal do Cliente'}</strong></div>
      {session && <button type="button" className="secondary-button" disabled={busy} onClick={() => void runSessionAction('logout')}>Sair</button>}
    </header>
    <div className={session && !linkedForm && !invitation ? 'account-content account-content-wide' : 'account-content'}>
      {sessionError ? <section className="insight-panel account-card">
        <h1>Conexão indisponível</h1><p role="alert">Não foi possível consultar sua sessão.</p>
        <button type="button" className="primary-button" onClick={() => { setSessionError(false); setRetry(value => value + 1); }}>Tentar novamente</button>
      </section> : link === null || session === undefined ? <p role="status">Consultando sessão…</p> : link.kind === 'invalid' ? <section className="insight-panel account-card">
        <h1>Link inválido</h1><p>Confira o endereço recebido ou peça um novo link.</p>
        <button className="secondary-button" type="button" onClick={() => openCompany()}>Voltar ao início</button>
      </section> : needsAccountForm ? <section className="insight-panel account-card">
        <h1>{formTitles[currentForm]}</h1>
        {invitation && <p>Use o e-mail que recebeu o convite para entrar ou criar sua conta.</p>}
        {currentForm === 'register' && <p>Se o link de confirmação expirou, use o mesmo e-mail e a mesma senha para pedir outro.</p>}
        <form key={currentForm} className="data-form" onSubmit={submit}>
          {!linkedForm && <label>E-mail<input name="email" type="email" autoComplete="email" maxLength={currentForm === 'login' ? 320 : 256} required /></label>}
          {(currentForm === 'login' || passwordHint) && <label>Senha<input name="password" type="password" autoComplete={passwordHint ? 'new-password' : 'current-password'} aria-describedby={passwordHint ? 'account-password-hint' : undefined} minLength={passwordHint ? 12 : undefined} maxLength={passwordHint ? 256 : undefined} required /></label>}
          {passwordHint && <p id="account-password-hint">Use ao menos 12 caracteres, com maiúscula, minúscula, número e símbolo.</p>}
          <button className="primary-button" disabled={busy} type="submit">{busy ? 'Aguarde…' : formTitles[currentForm]}</button>
        </form>
        <div className="account-actions">
          {currentForm === 'login' ? <>
            <button className="secondary-button" type="button" disabled={busy} onClick={() => changeForm('register')}>Criar conta</button>
            <button className="secondary-button" type="button" disabled={busy} onClick={() => changeForm('forgot-password')}>Esqueci minha senha</button>
          </> : <button className="secondary-button" type="button" disabled={busy} onClick={() => linkedForm ? openCompany() : changeForm('login')}>Voltar ao início</button>}
        </div>
      </section> : invitation ? <section className="insight-panel account-card">
        <h1>Convite de acesso</h1>
        <p>Você está conectado com <strong>{session.email}</strong>.</p>
        <div className="account-actions">
          <button className="primary-button" type="button" disabled={busy} onClick={() => void runSessionAction('invite')}>{busy ? 'Aceitando…' : 'Aceitar convite'}</button>
          <button className="secondary-button" type="button" disabled={busy} onClick={() => openCompany(invitation.tenantId)}>Já tenho acesso</button>
          <button className="secondary-button" type="button" disabled={busy} onClick={() => openCompany()}>Voltar ao início</button>
        </div>
      </section> : <>
        <p className="account-identity">{session.email}</p>
        <AccountManagement key={session.id} config={config} showWorkspace={workspace === 'management'} onSessionExpired={expireSession} />
        {workspace === 'client' && (tenantId ? <>
          <button className="secondary-button account-environment-link" type="button" onClick={showDirectory}>Minhas empresas</button>
          <AccountCompany key={`${session.id}:${tenantId}`} config={{ ...config, tenantId }} accountId={session.id} onSessionExpired={expireSession} />
        </> : <AccountDirectory key={session.id} config={config} onOpen={openCompany} onSessionExpired={expireSession} />)}
      </>}
      {error && <p className="account-error" role="alert">{error}</p>}
      {message && <p className="account-message" role="status">{message}</p>}
      {resumeInvitation && <div className="account-actions">
        <a className="primary-button" href={accountInvitationPath(resumeInvitation)}>Voltar ao convite</a>
        <button className="secondary-button" type="button" onClick={() => {
          forgetAccountInvitation(resumeInvitation);
          setResumeInvitation(null);
        }}>Dispensar</button>
      </div>}
    </div>
  </main>;
}
