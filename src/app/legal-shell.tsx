import Link from 'next/link';
import { controller, dpo, fictitiousData, fictitiousNotice, formatDate, legalDocuments, rightsPage, type LegalDocument } from '@/lib/legal';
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
      <article className="legal-article">{children}</article>
    </main>
    <footer className="legal-footer">
      <p>{controller.product} · {controller.brand} · <Pending value={controller.legalName} /> · CNPJ <Pending value={controller.cnpj} /></p>
      <p>Encarregado de dados: <Pending value={dpo.name} /> · <Email value={dpo.email} /></p>
      <FictitiousNote />
      <p className="legal-footer-links">{nav.map(item => <Link key={item.path} href={item.path}>{item.title}</Link>)}<CookiePreferencesLink /></p>
    </footer>
  </div>;
}

// Dado da empresa. Enquanto os dados forem fictícios, ganha destaque visual.
export function Pending({ value }: { value: string }) {
  return fictitiousData ? <mark className="legal-mark" title="Dado fictício">{value}</mark> : <>{value}</>;
}

export function Email({ value }: { value: string }) {
  return fictitiousData ? <Pending value={value} /> : <a href={`mailto:${value}`}>{value}</a>;
}

// Aviso exibido logo abaixo de cada trecho com dados de identificação fictícios.
export function FictitiousNote() {
  return fictitiousData ? <p className="legal-fictitious" role="note">{fictitiousNotice}</p> : null;
}
