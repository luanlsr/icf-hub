'use client';
import { testimonials } from '../content';

// DOBRA 18 — Depoimentos e cases.
// Só aparece quando houver depoimentos reais autorizados em content.ts.
// Enquanto a lista estiver vazia, a dobra não é renderizada (nada inventado).
export function Testimonials() {
  if (testimonials.length === 0) return null;
  return (
    <section className="lp-test" aria-labelledby="lp-test-title">
      <p className="lp-overline">Resultados</p>
      <h2 id="lp-test-title" className="lp-title">Quem já usa o ICF Hub.</h2>
      <ul className="lp-test-list">
        {testimonials.map(t => (
          <li key={t.name}><blockquote>“{t.quote}”</blockquote><p><strong>{t.name}</strong> · {t.role}, {t.company}</p></li>
        ))}
      </ul>
    </section>
  );
}
