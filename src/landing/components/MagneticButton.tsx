'use client';
import { useRef, type ReactNode } from 'react';
import { gsap, useGSAP, isCoarsePointer, prefersReducedMotion } from '../motion-engine/gsap';
import { duration } from '../motion-engine/tokens';

// Botão magnético: segue levemente o cursor por perto. É um <a> comum:
// o clique navega na hora, sem esperar animação (regra de conversão).
export function MagneticButton({ href, children, variant = 'primary', strength = 0.32 }: { href: string; children: ReactNode; variant?: 'primary' | 'ghost'; strength?: number }) {
  const ref = useRef<HTMLAnchorElement>(null);

  useGSAP(() => {
    const el = ref.current;
    if (!el || isCoarsePointer() || prefersReducedMotion()) return;
    const label = el.querySelector('.lp-btn-label');
    const xTo = gsap.quickTo(el, 'x', { duration: duration.hover * 2, ease: 'power3.out' });
    const yTo = gsap.quickTo(el, 'y', { duration: duration.hover * 2, ease: 'power3.out' });
    const lx = label ? gsap.quickTo(label, 'x', { duration: duration.hover * 2, ease: 'power3.out' }) : null;
    const move = (event: PointerEvent) => {
      const rect = el.getBoundingClientRect();
      const dx = event.clientX - (rect.left + rect.width / 2);
      const dy = event.clientY - (rect.top + rect.height / 2);
      xTo(dx * strength); yTo(dy * strength); lx?.(dx * strength * 0.35);
    };
    const leave = () => { xTo(0); yTo(0); lx?.(0); };
    el.addEventListener('pointermove', move);
    el.addEventListener('pointerleave', leave);
    return () => { el.removeEventListener('pointermove', move); el.removeEventListener('pointerleave', leave); };
  }, { scope: ref });

  return (
    <a ref={ref} href={href} className={`lp-btn lp-btn-${variant}`}>
      <span className="lp-btn-label">{children}</span>
    </a>
  );
}
