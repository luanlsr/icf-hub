'use client';
import { useRef } from 'react';
import { gsap, useGSAP, isCoarsePointer, prefersReducedMotion } from '../motion-engine/gsap';
import { cta, offer } from '../content';
import { MagneticButton } from '../components/MagneticButton';

// DOBRA 19 — Premium Card + Light Sweep.
// O cartão entra, uma faixa de luz atravessa a borda e ele inclina levemente
// seguindo o cursor (desligado em toque e com movimento reduzido).
export function Offer() {
  const root = useRef<HTMLElement>(null);

  const { contextSafe } = useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(prefers-reduced-motion: no-preference)', () => {
      const tl = gsap.timeline({ scrollTrigger: { trigger: el.querySelector('.lp-offer-card'), start: 'top 75%', once: true } });
      tl.from('.lp-offer-card', { y: 60, opacity: 0, scale: 0.96, duration: 1, ease: 'expo.out' })
        .fromTo('[data-sweep]', { xPercent: -120 }, { xPercent: 220, duration: 1.4, ease: 'power2.inOut' }, 0.3)
        .from(el.querySelectorAll('[data-offer-item]'), { x: -16, opacity: 0, stagger: 0.08, duration: 0.5 }, 0.5);
    });
    return () => mm.revert();
  }, { scope: root });

  const tilt = contextSafe((e: React.PointerEvent<HTMLDivElement>) => {
    if (isCoarsePointer() || prefersReducedMotion()) return;
    const r = e.currentTarget.getBoundingClientRect();
    const x = (e.clientX - r.left) / r.width - 0.5;
    const y = (e.clientY - r.top) / r.height - 0.5;
    gsap.to(e.currentTarget, { rotateY: x * 6, rotateX: -y * 6, duration: 0.5, ease: 'power3.out' });
  });
  const reset = contextSafe((e: React.PointerEvent<HTMLDivElement>) => { gsap.to(e.currentTarget, { rotateX: 0, rotateY: 0, duration: 0.6 }); });

  return (
    <section ref={root} className="lp-offer" aria-labelledby="lp-offer-title">
      <div className="lp-offer-card" onPointerMove={tilt} onPointerLeave={reset}>
        <span className="lp-offer-sweep" data-sweep aria-hidden="true" />
        <p className="lp-overline">{offer.overline}</p>
        <h2 id="lp-offer-title" className="lp-title">{offer.title}</h2>
        <p className="lp-lead">{offer.lead}</p>
        <ul>{offer.items.map(i => <li key={i} data-offer-item>{i}</li>)}</ul>
        <MagneticButton href={cta.primary.href}>{cta.primary.label}</MagneticButton>
      </div>
    </section>
  );
}
