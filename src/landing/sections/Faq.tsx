import { faq } from '../content';

// DOBRA 20 — Accordion.
export function Faq() {
  return (
    <section className="lp-faq" id="faq" aria-labelledby="lp-faq-title">
      <div className="lp-faq-copy">
        <p className="lp-overline">Perguntas frequentes</p>
        <h2 id="lp-faq-title" className="lp-title">Ainda com dúvidas?</h2>
      </div>
      <ul className="lp-faq-list">
        {faq.map((item, i) => (
          <li key={item.q}>
            <details name="lp-faq" open={i === 0}>
              <summary>{item.q}<i aria-hidden="true" /></summary>
              <p>{item.a}</p>
            </details>
          </li>
        ))}
      </ul>
    </section>
  );
}
