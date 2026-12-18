'use client';
import { useRef } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { countTo } from '../motion-engine/presets';
import { gamification } from '../content';

// DOBRA 12 — Progress Animation + Badge Unlock.
// Barra de pontos enche, o nível sobe e as conquistas desbloqueiam em sequência.
// Pontos de atividade ficam separados da maturidade (regra do produto).
export function Gamification() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: el.querySelector('.lp-game-card'), start: 'top 75%', once: true } });
      tl.from('[data-game-copy] > *', { y: 30, opacity: 0, stagger: 0.08, duration: 0.7, ease: 'expo.out' })
        .from('[data-xp-bar]', { scaleX: 0, transformOrigin: 'left center', duration: 1.4, ease: 'power3.out' }, 0.3)
        .add(countTo(el.querySelector('[data-xp]')!, 1240), 0.3)
        .from(el.querySelectorAll('[data-badge]'), { scale: 0.3, opacity: 0, rotate: -20, stagger: 0.14, duration: 0.6, ease: 'back.out(2.2)' }, 0.9)
        .from(el.querySelectorAll('[data-badge] i'), { scale: 2.4, opacity: 0, stagger: 0.14, duration: 0.6 }, 0.95);
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-game" aria-labelledby="lp-game-title">
      <div className="lp-game-copy" data-game-copy>
        <p className="lp-overline">{gamification.overline}</p>
        <h2 id="lp-game-title" className="lp-title">{gamification.title}</h2>
        <p className="lp-lead">{gamification.lead}</p>
      </div>
      <div className="lp-game-card">
        <div className="lp-game-head">
          <span>Nível 4 · Executora</span>
          <strong><span data-xp>1240</span> pts de atividade</strong>
        </div>
        <div className="lp-game-track"><b data-xp-bar /></div>
        <p className="lp-game-next">Faltam 260 pts para o nível 5</p>
        <ul className="lp-game-badges">
          {gamification.badges.map((b, i) => (
            <li key={b} data-badge className={i < 3 ? 'is-unlocked' : ''}><i aria-hidden="true" /><span>{b}</span>{i >= 3 && <small>Bloqueada</small>}</li>
          ))}
        </ul>
        <p className="lp-note">Exemplo fictício. A pontuação de maturidade (0–100) não muda com pontos de atividade.</p>
      </div>
    </section>
  );
}
