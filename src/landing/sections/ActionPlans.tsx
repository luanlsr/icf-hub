'use client';
import { useRef } from 'react';
import { gsap, useGSAP } from '../motion-engine/gsap';
import { scrub } from '../motion-engine/tokens';
import { actionPlans } from '../content';

// DOBRA 11 — Process Timeline + Card Movement.
// Fixada: a linha Diagnóstico → Meta → Ações → Execução avança com o scroll e
// as tarefas atravessam o quadro de Pendente até Concluída.
export function ActionPlans() {
  const root = useRef<HTMLElement>(null);

  useGSAP(() => {
    const el = root.current!;
    const mm = gsap.matchMedia();
    mm.add('(min-width: 761px) and (prefers-reduced-motion: no-preference)', () => {
      const cols = gsap.utils.toArray<HTMLElement>('[data-col]', el);
      const tasks = gsap.utils.toArray<HTMLElement>('[data-task]', el);
      const steps = gsap.utils.toArray<HTMLElement>('[data-step]', el);
      const shift = (n: number) => () => cols[n].offsetLeft - cols[0].offsetLeft;
      // Classes de estado (etapa acesa, tarefa concluída) seguem o progresso do scroll.
      const sync = (p: number) => {
        steps.forEach((s, i) => s.classList.toggle('is-on', p >= (i / steps.length) * 0.9));
        tasks.forEach((t, i) => t.classList.toggle('is-done', p >= 0.73 + i * 0.1));
      };
      const tl = gsap.timeline({ scrollTrigger: { trigger: el, start: 'top top', end: '+=200%', pin: true, scrub: scrub.base, anticipatePin: 1, invalidateOnRefresh: true, onUpdate: self => sync(self.progress) } });
      tl.fromTo('[data-progress]', { scaleX: 0 }, { scaleX: 1, ease: 'none', duration: 1 }, 0);
      tasks.forEach((task, i) => {
        tl.to(task, { x: shift(1), duration: 0.18, ease: 'power2.inOut' }, 0.25 + i * 0.08)
          .to(task, { x: shift(2), duration: 0.18, ease: 'power2.inOut' }, 0.55 + i * 0.1);
      });
    });
    mm.add('(max-width: 760px), (prefers-reduced-motion: reduce)', () => {
      el.querySelectorAll('[data-step]').forEach(s => s.classList.add('is-on'));
      gsap.set('[data-progress]', { scaleX: 1 });
    });
    return () => mm.revert();
  }, { scope: root });

  return (
    <section ref={root} className="lp-ap" aria-labelledby="lp-ap-title">
      <div className="lp-ap-copy">
        <p className="lp-overline">{actionPlans.overline}</p>
        <h2 id="lp-ap-title" className="lp-title">{actionPlans.title}</h2>
      </div>
      <ol className="lp-ap-steps">
        <span className="lp-ap-progress" data-progress aria-hidden="true" />
        {actionPlans.steps.map((s, i) => <li key={s} className="lp-ap-step" data-step><b>{i + 1}</b>{s}</li>)}
      </ol>
      <div className="lp-ap-board" role="img" aria-label="Quadro de plano de ação com tarefas fictícias saindo de Pendente até Concluída">
        {actionPlans.columns.map((c, i) => (
          <div key={c} className="lp-ap-col" data-col>
            <h3>{c}</h3>
            {i === 0 && actionPlans.tasks.map((t, ti) => (
              <div key={t} className="lp-ap-task" data-task>
                <i aria-hidden="true" /><span>{t}</span><small>Responsável · {['Ana', 'Bruno', 'Carla'][ti]}</small>
              </div>
            ))}
          </div>
        ))}
      </div>
    </section>
  );
}
