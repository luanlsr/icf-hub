'use client';
import { useRef } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { coach } from '../content';

// DOBRA 13 — Conversational UI + Typing Animation.
// A pergunta é digitada, o assistente "pensa" e a resposta chega com um plano
// curto. Marcado como roadmap: o ICF Coach ainda está em desenvolvimento.
export function Coach() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const q = el.querySelector<HTMLElement>('[data-typed]')!;
      const full = q.textContent ?? '';
      const typing = { n: 0 };
      q.textContent = '';
      const tl = gsap.timeline({ scrollTrigger: { trigger: el.querySelector('.lp-chat'), start: 'top 70%', once: true } });
      tl.from('[data-coach-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out' })
        .from('[data-msg-user]', { y: 16, opacity: 0, duration: 0.4 }, 0.3)
        .to(typing, { n: full.length, duration: full.length * 0.028, ease: 'none', onUpdate: () => { q.textContent = full.slice(0, Math.round(typing.n)); } }, 0.4)
        .fromTo('[data-thinking]', { opacity: 0 }, { opacity: 1, duration: 0.2 })
        .to('[data-thinking]', { opacity: 0, duration: 0.2 }, '+=0.9')
        .from('[data-msg-bot]', { y: 16, opacity: 0, duration: 0.5, ease: 'expo.out' })
        .from(el.querySelectorAll('[data-plan-item]'), { x: -14, opacity: 0, stagger: 0.12, duration: 0.4 }, '-=0.1');
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-coach" aria-labelledby="lp-coach-title">
      <div className="lp-coach-copy" data-coach-copy>
        <p className="lp-overline">{coach.overline}</p>
        <h2 id="lp-coach-title" className="lp-title">{coach.title}</h2>
        <p className="lp-roadmap"><span>Roadmap</span>{coach.note}</p>
      </div>
      <div className="lp-chat" role="log" aria-label="Simulação de conversa com o ICF Coach">
        <div className="lp-msg lp-msg-user" data-msg-user><p data-typed>{coach.question}</p></div>
        <div className="lp-thinking" data-thinking aria-hidden="true"><i /><i /><i /></div>
        <div className="lp-msg lp-msg-bot" data-msg-bot>
          <span className="lp-msg-who">ICF Coach</span>
          <p>{coach.answer}</p>
          <ol>{coach.plan.map(p => <li key={p} data-plan-item>{p}</li>)}</ol>
        </div>
      </div>
    </section>
  );
}
