import { useEffect, useLayoutEffect, useRef, useState, type ReactNode } from 'react';
import { GoldenLogo } from './hub-golden-logo';

type Phase = 'intro' | 'handoff' | 'ready';

// Marcado pelo login quando o botão "Entrar" já virou a logo: a animação continua daqui.
export const loginHandoffKey = 'icf-hub:login-handoff';

function consumeLoginHandoff() {
  try {
    const value = window.sessionStorage.getItem(loginHandoffKey);
    window.sessionStorage.removeItem(loginHandoffKey);
    return value === '1';
  } catch {
    return false;
  }
}

export function HubEntrance({ children }: { children: ReactNode }) {
  const [phase, setPhase] = useState<Phase>('intro');
  const [fromLogin] = useState(consumeLoginHandoff);
  const frame = useRef<HTMLDivElement>(null);
  const mark = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const preference = window.matchMedia('(prefers-reduced-motion: reduce)');
    const finishForReducedMotion = () => {
      if (preference.matches) setPhase('ready');
    };
    const reveal = window.setTimeout(() => {
      setPhase(current => current === 'intro' ? 'handoff' : current);
    }, fromLogin ? 700 : 1780);
    finishForReducedMotion();
    preference.addEventListener('change', finishForReducedMotion);
    return () => {
      window.clearTimeout(reveal);
      preference.removeEventListener('change', finishForReducedMotion);
    };
  }, [fromLogin]);

  useLayoutEffect(() => {
    if (phase !== 'handoff') return;
    const logo = mark.current;
    const target = Array.from(frame.current?.querySelectorAll<HTMLImageElement>('[data-brand-destination]') ?? [])
      .find(image => image.getBoundingClientRect().width > 0);
    if (!logo?.animate || !target) {
      setPhase('ready');
      return;
    }

    // Measure both placements once so the same mark lands in the desktop or mobile header.
    const start = logo.getBoundingClientRect();
    const end = target.getBoundingClientRect();
    const x = end.left + (end.width - start.width) / 2 - start.left;
    const y = end.top + (end.height - start.height) / 2 - start.top;
    const scale = end.width / start.width;
    const flight = logo.animate([
      { transform: 'translate3d(0,0,0) scale(1)' },
      { transform: `translate3d(${x * .62}px,${y * .72}px,0) scale(${.44 + scale * .56})`, offset: .62 },
      { transform: `translate3d(${x}px,${y}px,0) scale(${scale})` },
    ], { duration: 620, easing: 'cubic-bezier(.45,.04,.2,1)', fill: 'both' });

    const finishOnResize = () => setPhase('ready');
    window.addEventListener('resize', finishOnResize, { once: true });
    void flight.finished.then(() => setPhase('ready'), () => undefined);
    return () => {
      window.removeEventListener('resize', finishOnResize);
      flight.cancel();
    };
  }, [phase]);

  return (
    <>
      <div ref={frame} className="hub-frame" data-entrance={phase} inert={phase !== 'ready'}>
        {children}
      </div>
      {phase !== 'ready' && <div className="hub-brand-stage" data-stage={phase} data-from-login={fromLogin || undefined} role="status" aria-label="Carregando o ICF Hub">
        <div className="brand-stage-background" aria-hidden="true" />
        <div className="brand-stage-mark" ref={mark}>
          <GoldenLogo />
        </div>
        <span className="brand-stage-title">ICF Hub</span>
      </div>}
    </>
  );
}
