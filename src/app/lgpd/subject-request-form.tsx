'use client';

import { useState, type FormEvent } from 'react';
import Link from 'next/link';
import { writeDemoState } from '@/lib/demo-store';
import { subjectRights, type SubjectRight } from '@/lib/legal';
import { createSubjectRequest, subjectRequestError, type SubjectRequest } from '@/lib/subject-requests';

// Formulário público de pedidos do titular. Coleta o mínimo para identificar o titular
// e responder (princípio da necessidade). No modo demonstrativo, o pedido fica salvo
// neste navegador e aparece na fila de governança do iLimit Management.
export function SubjectRequestForm() {
  const [error, setError] = useState('');
  const [done, setDone] = useState<SubjectRequest | null>(null);

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const draft = {
      right: String(form.get('right') ?? '') as SubjectRight,
      name: String(form.get('name') ?? ''), email: String(form.get('email') ?? ''),
      relation: String(form.get('relation') ?? ''), company: String(form.get('company') ?? ''),
      details: String(form.get('details') ?? ''), channel: 'Canal público' as const,
    };
    if (form.get('truth') !== 'on') { setError('Confirme que as informações são verdadeiras e se referem a você.'); return; }
    const problem = subjectRequestError(draft);
    if (problem) { setError(problem); return; }
    const request = createSubjectRequest(draft);
    writeDemoState<SubjectRequest[]>('subjectRequests', previous => [request, ...previous]);
    setError('');
    setDone(request);
  }

  if (done) return <div className="legal-success" role="status">
    <strong>Pedido recebido. Protocolo {done.protocol}</strong>
    <p>Guarde este número. A resposta será enviada para {done.email} até {new Intl.DateTimeFormat('pt-BR', { dateStyle: 'long' }).format(new Date(done.dueAt))}.</p>
    <p className="legal-small">Ambiente de demonstração: o pedido ficou salvo apenas neste navegador e nenhum e-mail foi enviado. No ambiente oficial ele vai direto para o encarregado de dados.</p>
    <button type="button" className="legal-cta" onClick={() => setDone(null)}>Fazer outro pedido</button>
  </div>;

  return <form className="legal-form" onSubmit={submit} noValidate>
    <label>Direito que deseja exercer<select name="right" required defaultValue="">
      <option value="" disabled>Selecione</option>
      {subjectRights.map(item => <option key={item.id} value={item.id}>{item.label}</option>)}
    </select></label>
    <div className="legal-form-row">
      <label>Nome completo<input name="name" autoComplete="name" maxLength={160} required /></label>
      <label>E-mail para resposta<input name="email" type="email" autoComplete="email" maxLength={200} required /></label>
    </div>
    <div className="legal-form-row">
      <label>Sua relação com o ICF Hub<select name="relation" defaultValue="Usuário da plataforma">
        <option>Usuário da plataforma</option><option>Colaborador de empresa cliente</option><option>Visitante do site ou lead</option><option>Representante de cliente</option><option>Outro</option>
      </select></label>
      <label>Empresa (opcional)<input name="company" autoComplete="organization" maxLength={160} /></label>
    </div>
    <label>Descreva o pedido (opcional)<textarea name="details" rows={4} maxLength={2000} placeholder="Ex.: quais dados, período ou correção desejada. Não envie documentos, senhas ou dados sensíveis aqui." /></label>
    <label className="legal-check"><input type="checkbox" name="truth" />Declaro que as informações são verdadeiras e que o pedido se refere aos meus próprios dados ou a quem represento legalmente.</label>
    <p className="legal-small">Usamos esses dados apenas para verificar sua identidade e responder ao pedido, com base no cumprimento de obrigação legal (art. 7º, II). Veja a <Link href="/privacidade">Política de Privacidade</Link>.</p>
    {error && <p className="legal-error" role="alert">{error}</p>}
    <button type="submit" className="legal-cta">Enviar pedido</button>
  </form>;
}
