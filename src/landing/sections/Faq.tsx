'use client';
import { useState } from 'react';
import { faq } from '../content';

// DOBRA 20 — Accordion.
// Abertura por CSS (grid-template-rows), acessível por teclado, com aria-expanded.
export function Faq() {
  const [open, setOpen] = useState<number | null>(0);
  return (
    <section className="lp-faq" id="faq" aria-labelledby="lp-faq-title">
      <div className="lp-faq-copy">
        <p className="lp-overline">Perguntas frequentes</p>
        <h2 id="lp-faq-title" className="lp-title">Ainda com dúvidas?</h2>
      </div>
      <ul className="lp-faq-list">
        {faq.map((item, i) => (
          <li key={item.q} className={open === i ? 'is-open' : ''}>
            <h3>
              <button type="button" id={`lp-faq-q-${i}`} aria-expanded={open === i} aria-controls={`lp-faq-a-${i}`} onClick={() => setOpen(o => (o === i ? null : i))}>
                {item.q}<i aria-hidden="true" />
              </button>
            </h3>
            <div className="lp-faq-a" id={`lp-faq-a-${i}`} role="region" aria-labelledby={`lp-faq-q-${i}`}>
              <div><p>{item.a}</p></div>
            </div>
          </li>
        ))}
      </ul>
    </section>
  );
}
