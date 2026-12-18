// Estado compartilhado do Intelligence Core.
// As seções não animam o núcleo diretamente: elas escrevem aqui (normalmente
// dentro de um onUpdate do ScrollTrigger) e o canvas lê a cada quadro.
// Isso garante uma única instância visual que atravessa a página inteira.

export type CoreShape = 'scatter' | 'sphere' | 'ring' | 'orbit' | 'radar';

export interface CoreState {
  /** Forma de origem e de destino da transição em curso. */
  from: CoreShape;
  to: CoreShape;
  /** Progresso da transição entre `from` e `to` (0–1). */
  t: number;
  /** Elementos que definem centro e raio de cada forma. */
  fromAnchor: HTMLElement | null;
  toAnchor: HTMLElement | null;
  /** Dimensão iluminada na forma "orbit" (0–6). */
  active: number;
  /** Intensidade do brilho central (0–1). */
  glow: number;
  /** Opacidade geral do canvas (0–1). */
  opacity: number;
  /** Pontuações fictícias de 0 a 1 por dimensão, usadas na forma "radar". */
  values: number[];
}

export const coreState: CoreState = {
  from: 'scatter',
  to: 'sphere',
  t: 0,
  fromAnchor: null,
  toAnchor: null,
  active: 0,
  glow: 0.4,
  opacity: 1,
  values: [0.66, 0.46, 0.42, 0.52, 0.62, 0.38, 0.4],
};

type Listener = () => void;
const listeners = new Set<Listener>();

export function setCore(patch: Partial<CoreState>) {
  Object.assign(coreState, patch);
  listeners.forEach(listener => listener());
}

export function subscribeCore(listener: Listener) {
  listeners.add(listener);
  return () => { listeners.delete(listener); };
}
