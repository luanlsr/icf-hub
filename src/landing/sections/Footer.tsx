import { footer, legalLinks } from '../content';

// DOBRA 22 — Rodapé com navegação, links legais (LGPD) e créditos.
export function Footer() {
  return (
    <footer className="lp-footer">
      <div className="lp-footer-brand">
        <a className="lp-brand" href="#inicio"><img src="/icons/ilimit.svg" width="24" height="26" alt="" />ICF Hub</a>
        <p>{footer.tagline}</p>
        <small>{footer.company}</small>
      </div>
      <nav aria-label="Rodapé">
        <h2>Navegação</h2>
        <ul>{footer.nav.map(l => <li key={l.href}><a href={l.href}>{l.label}</a></li>)}</ul>
      </nav>
      <nav aria-label="Privacidade e termos">
        <h2>Privacidade</h2>
        <ul>{legalLinks.map(l => <li key={l.href}><a href={l.href}>{l.label}</a></li>)}</ul>
      </nav>
      <p className="lp-footer-base">© {new Date().getFullYear()} iLimit · ICF Hub. Dados exibidos nesta página são fictícios.</p>
    </footer>
  );
}
