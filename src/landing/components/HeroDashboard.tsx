import { dimensions } from '../content';

// Dashboard demonstrativo do hero, construído em HTML/SVG (nítido em qualquer
// tela e animável por camada). Valores fictícios, marcados na própria interface.
// Cada [data-layer] ganha profundidade diferente quando o hero rola.

const scores = [66, 46, 42, 52, 62, 38, 40];
const trend = [31, 34, 33, 38, 41, 40, 45, 49];

function trendPath(width: number, height: number) {
  const max = 60, min = 25;
  return trend.map((v, i) => `${i ? 'L' : 'M'}${(i / (trend.length - 1)) * width},${height - ((v - min) / (max - min)) * height}`).join(' ');
}

export function HeroDashboard() {
  const line = trendPath(260, 70);
  return (
    <div className="lp-dash" data-dash aria-label="Demonstração do painel do ICF Hub com dados fictícios" role="img">
      <div className="lp-dash-frame" data-layer="0">
        <aside className="lp-dash-side" aria-hidden="true">
          <img src="/icons/ilimit.svg" width="22" height="23" alt="" />
          {Array.from({ length: 6 }, (_, i) => <i key={i} className={i === 0 ? 'on' : ''} />)}
        </aside>
        <div className="lp-dash-main">
          <header className="lp-dash-head" data-dash-item>
            <div><small>Visão executiva</small><strong>Empresa Demonstração</strong></div>
            <span className="lp-chip">Dados fictícios</span>
          </header>
          <div className="lp-dash-grid">
            <section className="lp-card lp-card-score" data-layer="2" data-dash-item>
              <small>Maturidade ICF</small>
              <div className="lp-ring">
                <svg viewBox="0 0 100 100" aria-hidden="true">
                  <circle cx="50" cy="50" r="42" className="lp-ring-track" />
                  <circle cx="50" cy="50" r="42" className="lp-ring-value" pathLength="100" strokeDasharray="49 100" data-ring />
                </svg>
                <b><span data-count="49">49</span><em>/100</em></b>
              </div>
            </section>
            <section className="lp-card lp-card-dims" data-layer="1" data-dash-item>
              <small>Sete dimensões</small>
              <ul>
                {dimensions.map((d, i) => (
                  <li key={d.id}><span>{d.name}</span><i><b data-bar style={{ width: `${scores[i]}%` }} /></i></li>
                ))}
              </ul>
            </section>
            <section className="lp-card lp-card-trend" data-layer="1" data-dash-item>
              <small>Evolução da maturidade</small>
              <svg viewBox="0 0 260 80" preserveAspectRatio="none" aria-hidden="true">
                <defs><linearGradient id="lp-trend-fill" x1="0" x2="0" y1="0" y2="1"><stop stopColor="#f2c85d" stopOpacity=".28" /><stop offset="1" stopColor="#f2c85d" stopOpacity="0" /></linearGradient></defs>
                <path d={`${line} L260,80 L0,80 Z`} fill="url(#lp-trend-fill)" />
                <path d={line} className="lp-trend-line" pathLength="1" data-line />
              </svg>
            </section>
            <section className="lp-card lp-card-plan" data-layer="2" data-dash-item>
              <small>Plano de ação</small>
              <ol>
                <li className="done"><i />Revisar proposta de valor</li>
                <li className="doing"><i />Organizar pipeline comercial</li>
                <li><i />Conectar fonte de vendas</li>
              </ol>
            </section>
          </div>
        </div>
      </div>
      <div className="lp-float lp-float-a" data-layer="3" data-float>
        <small>Meta do trimestre</small><strong>Comercial +12 pts</strong>
      </div>
      <div className="lp-float lp-float-b" data-layer="3" data-float>
        <small>Prioridade sugerida</small><strong>Dados</strong>
      </div>
    </div>
  );
}
