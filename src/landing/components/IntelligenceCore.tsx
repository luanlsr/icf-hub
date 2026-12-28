'use client';
import { useEffect, useRef } from 'react';
import { coreState, subscribeCore, type CoreShape } from '../motion-engine/core-store';
import { prefersReducedMotion } from '../motion-engine/gsap';

// Intelligence Core: uma única camada de partículas fixa atrás da página.
// Cada partícula tem um "papel" em todas as formas (disperso, esfera, órbita
// das sete dimensões e radar). A forma visível é a mistura de `from` e `to`
// pelo progresso `t`, e cada forma se ancora num elemento do DOM. Assim o
// núcleo acompanha as seções sem que nenhuma delas precise desenhá-lo.

const TAU = Math.PI * 2;
const DIMENSIONS = 7;
const GOLD = '242, 200, 93';
const GOLD_DEEP = '217, 173, 63';

interface Particle {
  x: number; y: number;
  su: number; sv: number; seed: number;
  fx: number; fy: number; fz: number;
  light: number;
}

function mulberry32(seed: number) {
  return () => {
    seed |= 0; seed = (seed + 0x6d2b79f5) | 0;
    let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

function createParticles(count: number, width: number, height: number): Particle[] {
  const random = mulberry32(2027);
  const golden = Math.PI * (3 - Math.sqrt(5));
  return Array.from({ length: count }, (_, i) => {
    const y = 1 - (i / (count - 1)) * 2;
    const radius = Math.sqrt(1 - y * y);
    const theta = golden * i;
    const su = random(), sv = random();
    return { x: su * width, y: sv * height, su, sv, seed: random(), fx: Math.cos(theta) * radius, fy: y, fz: Math.sin(theta) * radius, light: 0.4 };
  });
}

interface Frame { cx: number; cy: number; r: number }
interface Point { x: number; y: number; light: number; size: number }

function anchorFrame(anchor: HTMLElement | null, width: number, height: number): Frame {
  if (!anchor) return { cx: width / 2, cy: height / 2, r: Math.min(width, height) * 0.18 };
  const rect = anchor.getBoundingClientRect();
  return { cx: rect.left + rect.width / 2, cy: rect.top + rect.height / 2, r: Math.min(rect.width, rect.height) / 2 };
}

function sphere(p: Particle, f: Frame, radius: number, time: number, out: Point) {
  const a = time * 0.22 + p.seed * 0.0001;
  const b = 0.38;
  const x = p.fx * Math.cos(a) + p.fz * Math.sin(a);
  const z = -p.fx * Math.sin(a) + p.fz * Math.cos(a);
  const y = p.fy * Math.cos(b) - z * Math.sin(b);
  const depth = p.fy * Math.sin(b) + z * Math.cos(b);
  const breathe = 1 + Math.sin(time * 0.9 + p.seed * TAU) * 0.025;
  out.x = f.cx + x * radius * breathe;
  out.y = f.cy + y * radius * breathe;
  out.light = 0.28 + 0.72 * ((depth + 1) / 2);
  out.size = 0.7 + 0.6 * ((depth + 1) / 2);
}

function nodeAngle(k: number) { return -Math.PI / 2 + (k * TAU) / DIMENSIONS; }

function shapePoint(shape: CoreShape, i: number, p: Particle, f: Frame, width: number, height: number, time: number, out: Point) {
  if (shape === 'scatter') {
    out.x = p.su * width + Math.sin(time * 0.21 + p.seed * 40) * 18;
    out.y = p.sv * height + Math.cos(time * 0.17 + p.seed * 30) * 18;
    out.light = 0.16 + p.seed * 0.34;
    out.size = 0.6 + p.seed * 0.5;
    return;
  }
  if (shape === 'sphere') { sphere(p, f, f.r * 0.62, time, out); return; }

  if (shape === 'ring') {
    // Portal: anel fino girando devagar, com brilho que percorre a borda.
    const a = p.seed * TAU + time * 0.12;
    const R = f.r * (0.94 + p.fy * 0.05);
    out.x = f.cx + Math.cos(a) * R;
    out.y = f.cy + Math.sin(a) * R;
    out.light = 0.35 + 0.65 * ((Math.sin(a * 3 - time * 1.4) + 1) / 2);
    out.size = 1;
    return;
  }

  if (shape === 'orbit') {
    const group = i % 8;
    if (group === 7) { sphere(p, f, f.r * 0.2, time, out); out.light *= 0.9; return; }
    const angle = nodeAngle(group);
    const R = f.r * 0.8;
    const nx = f.cx + Math.cos(angle) * R, ny = f.cy + Math.sin(angle) * R;
    const isActive = group === coreState.active; // active = -1: nenhum nó em destaque
    if (((i >> 3) & 3) === 0) {
      // Pulsos de dados percorrendo a ligação núcleo → dimensão.
      const travel = (time * (isActive ? 0.32 : 0.14) + p.seed) % 1;
      const s = 0.24 + travel * 0.66;
      out.x = f.cx + (nx - f.cx) * s;
      out.y = f.cy + (ny - f.cy) * s;
      out.light = isActive ? 0.9 : 0.22;
      out.size = isActive ? 1.1 : 0.7;
      return;
    }
    sphere(p, { cx: nx, cy: ny, r: f.r }, f.r * (isActive ? 0.13 : 0.075), time * 1.4, out);
    out.light = isActive ? Math.min(1, out.light + 0.35) : out.light * 0.55;
    out.size *= isActive ? 1.15 : 0.85;
    return;
  }

  // Radar: polígono da maturidade (claro), anéis da grade (apagados) e eixos.
  const role = i % 10;
  const u = (p.seed * 7) % 7;
  const edge = Math.floor(u), s = u - edge;
  const wobble = Math.sin(time * 1.2 + p.seed * TAU) * 1.2;
  const R = f.r * 0.75; // igual ao raio do SVG do radar (120 de 160 unidades)
  if (role < 4) {
    const r1 = R * (coreState.values[edge] ?? 0.5), r2 = R * (coreState.values[(edge + 1) % DIMENSIONS] ?? 0.5);
    const a1 = nodeAngle(edge), a2 = nodeAngle(edge + 1);
    out.x = f.cx + (Math.cos(a1) * r1) * (1 - s) + (Math.cos(a2) * r2) * s + wobble;
    out.y = f.cy + (Math.sin(a1) * r1) * (1 - s) + (Math.sin(a2) * r2) * s;
    out.light = 0.95; out.size = 1.15;
  } else if (role < 8) {
    const level = ((i >> 4) % 3 + 1) / 3;
    const a1 = nodeAngle(edge), a2 = nodeAngle(edge + 1);
    out.x = f.cx + (Math.cos(a1) * (1 - s) + Math.cos(a2) * s) * R * level;
    out.y = f.cy + (Math.sin(a1) * (1 - s) + Math.sin(a2) * s) * R * level;
    out.light = 0.2; out.size = 0.6;
  } else {
    const a = nodeAngle(edge);
    out.x = f.cx + Math.cos(a) * R * s;
    out.y = f.cy + Math.sin(a) * R * s;
    out.light = 0.16; out.size = 0.55;
  }
}

const easeInOut = (t: number) => (t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2);

export function IntelligenceCore() {
  const canvasRef = useRef<HTMLCanvasElement>(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    const reduced = prefersReducedMotion();
    const small = window.matchMedia('(max-width: 760px)').matches;
    let width = window.innerWidth, height = window.innerHeight;
    let dpr = Math.min(window.devicePixelRatio || 1, small ? 1.25 : 1.75);
    const particles = createParticles(small ? 180 : 560, width, height);
    const a: Point = { x: 0, y: 0, light: 0, size: 1 };
    const b: Point = { x: 0, y: 0, light: 0, size: 1 };
    let frame = 0, running = true;
    let lastDraw = -Infinity;
    const start = performance.now();

    const resize = () => {
      width = window.innerWidth; height = window.innerHeight;
      dpr = Math.min(window.devicePixelRatio || 1, small ? 1.25 : 1.75);
      canvas.width = Math.round(width * dpr); canvas.height = Math.round(height * dpr);
      canvas.style.width = `${width}px`; canvas.style.height = `${height}px`;
      if (reduced) draw(0);
    };

    function draw(time: number) {
      const s = coreState;
      ctx!.setTransform(dpr, 0, 0, dpr, 0, 0);
      ctx!.clearRect(0, 0, width, height);
      if (s.opacity <= 0.001) return;
      const fa = anchorFrame(s.fromAnchor, width, height);
      const fb = anchorFrame(s.toAnchor, width, height);
      const t = easeInOut(Math.min(1, Math.max(0, s.t)));
      const follow = reduced ? 1 : 0.11;
      const cx = fa.cx + (fb.cx - fa.cx) * t, cy = fa.cy + (fb.cy - fa.cy) * t, cr = fa.r + (fb.r - fa.r) * t;

      // Brilho central: só faz sentido quando há um núcleo formado.
      const formed = (s.from === 'scatter' ? 0 : 1) * (1 - t) + (s.to === 'scatter' ? 0 : 1) * t;
      if (formed > 0.01) {
        const glow = ctx!.createRadialGradient(cx, cy, 0, cx, cy, cr * 1.6);
        glow.addColorStop(0, `rgba(${GOLD_DEEP}, ${0.22 * s.glow * formed * s.opacity})`);
        glow.addColorStop(1, `rgba(${GOLD_DEEP}, 0)`);
        ctx!.fillStyle = glow;
        ctx!.fillRect(cx - cr * 1.6, cy - cr * 1.6, cr * 3.2, cr * 3.2);
      }

      // Ligações das sete dimensões, visíveis apenas na forma órbita.
      const orbitWeight = (s.from === 'orbit' ? 1 - t : 0) + (s.to === 'orbit' ? t : 0);
      if (orbitWeight > 0.01) {
        const f = s.to === 'orbit' ? fb : fa;
        for (let k = 0; k < DIMENSIONS; k++) {
          const angle = nodeAngle(k), R = f.r * 0.8;
          ctx!.strokeStyle = `rgba(${GOLD}, ${(k === s.active ? 0.42 : 0.1) * orbitWeight * s.opacity})`;
          ctx!.lineWidth = k === s.active ? 1.2 : 0.8;
          ctx!.beginPath();
          ctx!.moveTo(f.cx + Math.cos(angle) * f.r * 0.24, f.cy + Math.sin(angle) * f.r * 0.24);
          ctx!.lineTo(f.cx + Math.cos(angle) * R, f.cy + Math.sin(angle) * R);
          ctx!.stroke();
        }
      }

      ctx!.globalCompositeOperation = 'lighter';
      for (let i = 0; i < particles.length; i++) {
        const p = particles[i];
        shapePoint(s.from, i, p, fa, width, height, time, a);
        shapePoint(s.to, i, p, fb, width, height, time, b);
        // Cada partícula tem um pequeno atraso próprio: a forma "escorre", não salta.
        const lag = follow * (0.65 + p.seed * 0.7);
        p.x += (a.x + (b.x - a.x) * t - p.x) * Math.min(1, lag);
        p.y += (a.y + (b.y - a.y) * t - p.y) * Math.min(1, lag);
        p.light += (a.light + (b.light - a.light) * t - p.light) * Math.min(1, follow * 1.4);
        const size = (a.size + (b.size - a.size) * t) * (small ? 1.5 : 1.7);
        if (p.x < -10 || p.y < -10 || p.x > width + 10 || p.y > height + 10) continue;
        ctx!.fillStyle = `rgba(${GOLD}, ${p.light * s.opacity})`;
        ctx!.fillRect(p.x - size / 2, p.y - size / 2, size, size);
      }
      ctx!.globalCompositeOperation = 'source-over';
    }

    const loop = (now: number) => {
      if (!running) return;
      if (!small || now - lastDraw >= 32) {
        draw((now - start) / 1000);
        lastDraw = now;
      }
      frame = requestAnimationFrame(loop);
    };

    resize();
    window.addEventListener('resize', resize);
    let unsubscribe = () => {};
    if (reduced) {
      // Sem loop contínuo: redesenha só quando o estado ou a rolagem mudam.
      unsubscribe = subscribeCore(() => draw(0));
      const onScroll = () => draw(0);
      window.addEventListener('scroll', onScroll, { passive: true });
      draw(0);
      return () => { unsubscribe(); window.removeEventListener('scroll', onScroll); window.removeEventListener('resize', resize); };
    }
    const onVisibility = () => {
      running = document.visibilityState === 'visible';
      cancelAnimationFrame(frame);
      if (running) frame = requestAnimationFrame(loop);
    };
    document.addEventListener('visibilitychange', onVisibility);
    frame = requestAnimationFrame(loop);
    // Só em desenvolvimento: avança quadros à mão para testes em abas sem foco (rAF pausado).
    if (process.env.NODE_ENV !== 'production') {
      (window as unknown as { __lpCoreTick?: (n: number) => void }).__lpCoreTick = n => {
        for (let k = 0; k < n; k++) draw((performance.now() - start) / 1000 + k / 60);
      };
    }
    return () => {
      running = false;
      cancelAnimationFrame(frame);
      window.removeEventListener('resize', resize);
      document.removeEventListener('visibilitychange', onVisibility);
    };
  }, []);

  return <canvas ref={canvasRef} className="lp-core-canvas" aria-hidden="true" />;
}
