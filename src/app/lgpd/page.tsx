import type { Metadata } from 'next';
import Link from 'next/link';
import { controller, dpo, responseDeadlineDays, subjectRights } from '@/lib/legal';
import { Email, FictitiousNote, LegalShell, Pending } from '../legal-shell';
import { SubjectRequestForm } from './subject-request-form';

export const metadata: Metadata = { title: 'Central do Titular (LGPD) | ICF Hub', description: 'Exerça seus direitos de titular de dados pessoais no ICF Hub.' };

export default function RightsPage() {
  return <LegalShell title="Central do Titular (LGPD)" intro="Aqui você exerce, gratuitamente, os direitos que a Lei Geral de Proteção de Dados garante sobre os seus dados pessoais tratados pelo ICF Hub.">
    <h2>Seus direitos</h2>
    <ul>{subjectRights.map(item => <li key={item.id}>{item.label} <small>({item.article})</small></li>)}</ul>

    <h2>Como funciona</h2>
    <ol>
      <li>Envie o pedido pelo formulário abaixo. Você recebe um número de protocolo.</li>
      <li>Podemos pedir uma confirmação de identidade, para que ninguém acesse seus dados no seu lugar.</li>
      <li>Respondemos em até {responseDeadlineDays} dias. Confirmações simples são respondidas de imediato sempre que possível.</li>
      <li>Se o pedido for sobre dados que uma empresa cliente inseriu na plataforma, ela é a controladora: encaminhamos o pedido a ela e avisamos você.</li>
    </ol>
    <p>Se você tem conta no ICF Hub, também pode ver seus consentimentos e baixar seus dados na área <em>Privacidade e governança</em>, depois de <Link href="/login">entrar</Link>.</p>

    <h2>Fazer um pedido</h2>
    <SubjectRequestForm />

    <h2>Outros canais</h2>
    <p>Encarregado de dados: <strong><Pending value={dpo.name} /></strong> · <Email value={dpo.email} />. Canal de privacidade: <Email value={controller.privacyEmail} />. Se não estiver satisfeito com a resposta, você pode peticionar à <a href="https://www.gov.br/anpd" target="_blank" rel="noreferrer">Autoridade Nacional de Proteção de Dados (ANPD)</a>.</p>
    <FictitiousNote />
  </LegalShell>;
}
