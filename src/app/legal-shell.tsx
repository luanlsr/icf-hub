import Link from 'next/link';
import { controller, dpo, formatDate, hasPendingFields, legalDocuments, PENDING, rightsPage, type LegalDocument } from '@/lib/legal';
import { CookiePreferencesLink } from './cookie-consent';
import './legal.css';

const nav = [legalDocuments.privacy, legalDocuments.terms, legalDocuments.cookies, { title: rightsPage.title, path: rightsPage.path }];

// Moldura comum das páginas públicas de políticas.
export function LegalShell({ document, title, intro, children }: { document?: LegalDocument; title: string; intro: string; children: React.ReactNode }) {
  const meta = document ? legalDocuments[document] : null;
  return <div className="legal-page">
    <header className="legal-header">
      <Link href="/" className="legal-brand"><img src="/icons/ilimit.svg" width={28} height={30} alt="" /><span>ICF Hub</span></Link>
      <nav aria-label="Documentos legais">{nav.map(item => <Link key={item.path} href={item.path}>{item.title}</Link>)}</nav>
    </header>
    <main className="legal-main">
      <p className="legal-eyebrow">Privacidade e proteção de dados</p>
      <h1>{title}</h1>
      <p className="legal-intro">{intro}</p>
      {meta && <p className="legal-meta">Versão {meta.version} · Atualizada em {formatDate(meta.updatedAt)}</p>}
      {hasPendingFields && <p className="legal-pending" role="note">Documento em revisão: os campos marcados como {PENDING} serão preenchidos com os dados oficiais da iLimit antes da publicação definitiva.</p>}
      <article className="legal-article">{children}</article>
    </main>
    <footer className="legal-footer">
      <p>{controller.product} · {controller.brand} · <Pending value={controller.legalName} /> · CNPJ <Pending value={controller.cnpj} /></p>
      <p>Encarregado de dados: <Pending value={dpo.name} /> · <Email value={dpo.email} /></p>
      <p className="legal-footer-links">{nav.map(item => <Link key={item.path} href={item.path}>{item.title}</Link>)}<CookiePreferencesLink /></p>
    </footer>
  </div>;
}

export function Pending({ value }: { value: string }) {
  return value === PENDING ? <mark className="legal-mark">{value}</mark> : <>{value}</>;
}

export function Email({ value }: { value: string }) {
  return value === PENDING ? <Pending value={value} /> : <a href={`mailto:${value}`}>{value}</a>;
}
