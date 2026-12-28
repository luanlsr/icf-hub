import { useEffect, useState, type FormEvent } from 'react';
import {
  AccessApiError, advanceTenantOnboarding, getTenantSetup, saveAccessUnit, updateTenantSetup,
  type AccessApiConfig, type AccessUnitDto, type TenantSetup,
} from '@/lib/access-api';

const steps = ['Dados da empresa', 'Estrutura do negócio', 'Preparação para o diagnóstico'];

export function AccountSetup({ config, units, onSetupSaved, onUnitSaved, onSessionExpired }: {
  config: AccessApiConfig;
  units: AccessUnitDto[];
  onSetupSaved: (setup: TenantSetup) => void;
  onUnitSaved: (unit: AccessUnitDto) => void;
  onSessionExpired: () => void;
}) {
  const { baseUrl, tenantId } = config;
  const [setup, setSetup] = useState<TenantSetup | null>(null);
  const [loadFailed, setLoadFailed] = useState(false);
  const [revision, setRevision] = useState(0);
  const [editingUnit, setEditingUnit] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const unit = units.find(item => item.id === editingUnit);

  useEffect(() => {
    let cancelled = false;
    getTenantSetup({ baseUrl, tenantId }).then(
      data => { if (!cancelled) setSetup(data); },
      failure => {
        if (cancelled) return;
        if (failure instanceof AccessApiError && failure.status === 401) onSessionExpired();
        else setLoadFailed(true);
      },
    );
    return () => { cancelled = true; };
  }, [baseUrl, tenantId, revision, onSessionExpired]);

  function reload() {
    setError('');
    setLoadFailed(false);
    setRevision(current => current + 1);
  }

  async function perform(operation: () => Promise<void>, conflict: string) {
    setError('');
    setNotice('');
    setBusy(true);
    try {
      await operation();
    } catch (failure) {
      if (failure instanceof AccessApiError && failure.status === 401) onSessionExpired();
      else if (failure instanceof AccessApiError && failure.status === 403) setError('Esta conta não tem permissão para alterar a configuração.');
      else if (failure instanceof AccessApiError && failure.status === 409) setError(conflict);
      else setError('Não foi possível salvar. Confira os campos e tente novamente.');
    } finally {
      setBusy(false);
    }
  }

  function receiveSetup(next: TenantSetup) {
    setSetup(next);
    onSetupSaved(next);
  }

  function saveProfile(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!setup) return;
    const fields = new FormData(event.currentTarget);
    const value = (key: string) => String(fields.get(key) ?? '').trim();
    const count = (key: string) => value(key) ? Number(value(key)) : null;
    void perform(async () => {
      receiveSetup(await updateTenantSetup(config, {
        name: value('name'), sector: value('sector'), objective: value('objective') || null,
        employeeCount: count('employeeCount'), productCount: count('productCount'), revision: setup.revision,
      }));
      setNotice('Dados da empresa salvos.');
    }, 'A configuração foi alterada em outra sessão. Atualize os dados antes de salvar.');
  }

  function submitUnit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const value = (key: string) => String(fields.get(key) ?? '').trim();
    void perform(async () => {
      onUnitSaved(await saveAccessUnit(config, { name: value('name'), location: value('location'), owner: value('owner') }, unit?.id));
      setEditingUnit(null);
      form.reset();
      setNotice('Filial salva.');
    }, 'Já existe uma filial com esse nome.');
  }

  function advance() {
    if (!setup) return;
    void perform(async () => {
      const next = await advanceTenantOnboarding(config, setup.revision);
      receiveSetup(next);
      setNotice(next.step === steps.length ? 'Configuração inicial concluída.' : 'Etapa registrada.');
    }, 'A etapa mudou em outra sessão. Atualize os dados para continuar.');
  }

  return <section className="insight-panel account-card account-setup">
    <h2>Configuração da empresa</h2>
    {loadFailed ? <>
      <p role="alert">Não foi possível carregar a configuração.</p>
      <button className="secondary-button" type="button" onClick={reload}>Tentar novamente</button>
    </> : !setup ? <p role="status">Carregando configuração…</p> : <>
      <ol className="account-setup-steps">
        {steps.map((label, index) => <li aria-current={index === setup.step ? 'step' : undefined} key={label}>
          {label} <small>{index < setup.step ? 'Concluída' : index === setup.step ? 'Etapa atual' : 'Pendente'}</small>
        </li>)}
      </ol>
      <details open={setup.step === 0}>
        <summary>Dados básicos e segmento</summary>
        <form key={setup.revision} className="data-form" onSubmit={saveProfile}>
          <label>Nome da empresa<input name="name" required maxLength={160} defaultValue={setup.name} /></label>
          <label>Segmento<input name="sector" required maxLength={120} defaultValue={setup.sector} /></label>
          <label>Objetivo da empresa (opcional)<textarea name="objective" maxLength={500} defaultValue={setup.objective ?? ''} /></label>
          <div className="form-row">
            <label>Colaboradores (opcional)<input name="employeeCount" type="number" min={0} max={2147483647} defaultValue={setup.employeeCount ?? ''} /></label>
            <label>Produtos (opcional)<input name="productCount" type="number" min={0} max={2147483647} defaultValue={setup.productCount ?? ''} /></label>
          </div>
          <button className="primary-button" type="submit" disabled={busy}>Salvar dados</button>
        </form>
      </details>
      <details open={setup.step === 1}>
        <summary>Organizar filiais</summary>
        <ul className="account-units">
          {units.map(item => <li key={item.id}>
            <strong>{item.name}</strong>
            <button className="secondary-button account-environment-link" type="button" disabled={busy} onClick={() => setEditingUnit(item.id)}>Editar {item.name}</button>
          </li>)}
        </ul>
        <form key={editingUnit ?? 'new'} className="data-form" onSubmit={submitUnit} aria-label={unit ? 'Editar filial' : 'Nova filial'}>
          <label>Nome da filial<input name="name" required maxLength={120} defaultValue={unit?.name} /></label>
          <label>Localização (opcional)<input name="location" maxLength={160} defaultValue={unit?.location} /></label>
          <label>Responsável (opcional)<input name="owner" maxLength={160} defaultValue={unit?.owner} /></label>
          <div className="account-actions">
            <button className="primary-button" type="submit" disabled={busy}>{unit ? 'Salvar filial' : 'Adicionar filial'}</button>
            {unit && <button className="secondary-button" type="button" disabled={busy} onClick={() => setEditingUnit(null)}>Cancelar</button>}
          </div>
        </form>
      </details>
      {setup.step >= 2 && <div>
        <h3>Dados para complementar</h3>
        {setup.objective && setup.employeeCount !== null && setup.productCount !== null
          ? <p>As informações operacionais iniciais foram preenchidas.</p>
          : <ul>
            {!setup.objective && <li>Objetivo da empresa para orientar a conversa inicial.</li>}
            {setup.employeeCount === null && <li>Quantidade de colaboradores para contextualizar a estrutura.</li>}
            {setup.productCount === null && <li>Quantidade de produtos para contextualizar a operação.</li>}
          </ul>}
      </div>}
      {setup.step === 1 || setup.step === 2
        ? <button className="primary-button" type="button" disabled={busy} onClick={advance}>{setup.step === 1 ? 'Confirmar estrutura' : 'Concluir configuração'}</button>
        : setup.step === 3 && <p>Configuração inicial concluída.</p>}
    </>}
    {error && <p role="alert" className="account-error">{error} <button type="button" className="secondary-button" onClick={reload}>Atualizar dados</button></p>}
    {notice && <p role="status" className="account-message">{notice}</p>}
  </section>;
}
