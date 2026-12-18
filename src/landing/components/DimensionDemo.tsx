// Microdemonstrações das sete dimensões. São SVG leves animados por CSS
// (classe .is-live no contêiner); com movimento reduzido mostram o estado final.

function Positioning() {
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      {[46, 32, 18].map((r, i) => <circle key={r} cx="110" cy="60" r={r} className="d-ring" style={{ '--i': i } as React.CSSProperties} />)}
      <circle cx="110" cy="60" r="5" className="d-core" />
      {[[40, 22], [182, 30], [36, 100], [184, 96]].map(([x, y], i) => <rect key={i} x={x - 9} y={y - 6} width="18" height="12" rx="3" className="d-chip d-converge" style={{ '--i': i, '--dx': `${110 - x}px`, '--dy': `${60 - y}px` } as React.CSSProperties} />)}
    </svg>
  );
}

function Marketing() {
  const nodes = [[40, 30], [40, 90], [110, 18], [110, 102], [180, 30], [180, 90]];
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      {nodes.map(([x, y], i) => <line key={`l${i}`} x1="110" y1="60" x2={x} y2={y} className="d-link" pathLength="1" style={{ '--i': i } as React.CSSProperties} />)}
      {nodes.map(([x, y], i) => <rect key={i} x={x - 13} y={y - 9} width="26" height="18" rx="4" className="d-chip d-pop" style={{ '--i': i } as React.CSSProperties} />)}
      <circle cx="110" cy="60" r="9" className="d-core" />
    </svg>
  );
}

function Traffic() {
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      <path d="M20 14 H200 L140 66 V106 H80 V66 Z" className="d-funnel" />
      {Array.from({ length: 9 }, (_, i) => <circle key={i} r="3" className="d-flow" style={{ '--i': i, offsetPath: `path('M${30 + i * 18} 8 L110 70 L110 112')` } as React.CSSProperties} />)}
    </svg>
  );
}

function Commercial() {
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      {['Lead', 'Proposta', 'Fechado'].map((label, i) => (
        <g key={label}><rect x={10 + i * 70} y="14" width="62" height="96" rx="6" className="d-column" /><text x={41 + i * 70} y="30" className="d-label">{label}</text></g>
      ))}
      <rect x="16" y="40" width="50" height="22" rx="4" className="d-chip d-card-move" />
      <rect x="86" y="72" width="50" height="22" rx="4" className="d-chip d-muted" />
      <rect x="156" y="40" width="50" height="22" rx="4" className="d-chip d-muted" />
    </svg>
  );
}

function Operation() {
  const steps = [30, 80, 130, 180];
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      <line x1="30" y1="60" x2="180" y2="60" className="d-link" pathLength="1" style={{ '--i': 0 } as React.CSSProperties} />
      {steps.map((x, i) => (
        <g key={x} className="d-step" style={{ '--i': i } as React.CSSProperties}>
          <circle cx={x} cy="60" r="14" className="d-node" />
          <path d={`M${x - 6} 60 l4 4 l8 -8`} className="d-check" pathLength="1" />
        </g>
      ))}
    </svg>
  );
}

function Data() {
  const bars = [38, 54, 46, 70, 62, 84];
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      {bars.map((h, i) => <rect key={i} x={22 + i * 32} y={110 - h} width="18" height={h} rx="3" className="d-bar" style={{ '--i': i } as React.CSSProperties} />)}
      <path d="M31 78 L63 62 L95 70 L127 46 L159 54 L191 30" className="d-trend" pathLength="1" />
    </svg>
  );
}

function Intelligence() {
  return (
    <svg viewBox="0 0 220 120" aria-hidden="true">
      {[[24, 20], [24, 60], [24, 100]].map(([x, y], i) => <g key={i}><rect x={x - 12} y={y - 8} width="24" height="16" rx="3" className="d-chip" /><path d={`M${x + 14} ${y} C 80 ${y}, 80 60, 120 60`} className="d-link" pathLength="1" style={{ '--i': i } as React.CSSProperties} /></g>)}
      <rect x="122" y="38" width="88" height="44" rx="8" className="d-decision" />
      <text x="166" y="56" className="d-label d-strong">Prioridade</text>
      <text x="166" y="72" className="d-label">Dados · 90 dias</text>
    </svg>
  );
}

const demos = [Positioning, Marketing, Traffic, Commercial, Operation, Data, Intelligence];

export function DimensionDemo({ index }: { index: number }) {
  const Demo = demos[index] ?? Positioning;
  return <div className="lp-dim-demo is-live" key={index}><Demo /></div>;
}
