import { useState } from 'react';
import { ArrowUpRight, Layers3, Store } from 'lucide-react';
import { catalog, hasRetailData, productSales, retailPeriods, type Product, type SalesMeasure } from '@/lib/retail-demo';
import { MotionNumber, MotionSurface } from './hub-motion';
import type { BusinessUnit } from './hub-company-setup';
import type { Navigate } from './hub-navigation';

const brl = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL', maximumFractionDigits: 0 });
const display = (value: number, measure: SalesMeasure) => measure === 'quantity' ? `${value} un.` : brl.format(value);
const picture = (product: Product) => `/products/${product.id}.webp`;

export function RetailStudio({ units, onNavigate, detail = false }: { units: BusinessUnit[]; onNavigate: Navigate; detail?: boolean }) {
  const [unitId, setUnit] = useState('all');
  const [month, setMonth] = useState(1);
  const [measure, setMeasure] = useState<SalesMeasure>('quantity');
  const [selected, setSelected] = useState<Product['id'] | null>(null);
  const stores = units.filter(unit => (unitId === 'all' || unit.id === unitId) && hasRetailData(unit.id));
  const ids = stores.map(store => store.id);
  const ranked = catalog.map(product => ({ product, ...productSales(product, ids, month) }))
    .sort((a, b) => b[measure] - a[measure] || a.product.name.localeCompare(b.product.name, 'pt-BR'));
  const active = ranked.find(row => row.product.id === selected) ?? ranked[0];
  const total = ranked.reduce((sum, row) => sum + row[measure], 0);
  const context = `${retailPeriods[month]} · ${unitId === 'all' ? 'Todas as lojas' : units.find(u => u.id === unitId)?.name}`;
  return <section className="retail-studio" aria-label="Vendas de produtos nas lojas físicas">
    <header className="studio-toolbar"><div><span className="motion-overline"><Store size={14}/> VAREJO FÍSICO</span><h2>Vendas por produto</h2></div>
      <div className="studio-controls"><select aria-label="Loja do ranking" value={unitId} onChange={e => { setUnit(e.target.value); setSelected(null); }}>
        <option value="all">Todas as lojas</option>{units.map(unit => <option key={unit.id} value={unit.id}>{unit.name}</option>)}</select>
        <select aria-label="Mês das vendas" value={month} onChange={e => { setMonth(Number(e.target.value)); setSelected(null); }}>
          {retailPeriods.map((period, i) => <option key={period} value={i}>{period}</option>)}</select></div>
    </header>
    {!stores.length ? <div className="insight-panel"><h3>Sem vendas de exemplo nesta unidade</h3><p>Selecione uma das lojas com dados de catálogo.</p></div> : <>
      <div className="storefront-grid">
        <MotionSurface className="product-stage" tone="gold"><div className="product-caption">
          <span className="studio-kicker">{active === ranked[0] ? 'LÍDER DO RANKING' : 'PRODUTO SELECIONADO'}</span>
          <h3>{active.product.name}</h3><p>{active.product.finish}</p>
          <strong><MotionNumber value={active[measure]} kind={measure === 'quantity' ? 'integer' : 'currency'}/>{measure === 'quantity' && <small> un.</small>}</strong>
          <small>{measure === 'quantity' ? 'Volume vendido' : 'Receita do produto'}</small>
        </div><div className="product-plinth"><i aria-hidden="true"/><img key={active.product.id} src={picture(active.product)} alt={`${active.product.name}, ${active.product.finish}`} width="230" height="255"/></div>
          <footer>{context} · amostra fictícia</footer>
        </MotionSurface>
        <MotionSurface className="product-rank" tone="violet"><div className="studio-heading"><h3>Ranking do catálogo</h3><Layers3 size={18}/></div>
          <div className="motion-chart-mode" role="group" aria-label="Critério do ranking">{(['quantity','revenue'] as const).map(key =>
            <button key={key} type="button" aria-pressed={key === measure} onClick={() => { setMeasure(key); setSelected(null); }}>{key === 'quantity' ? 'Unidades' : 'Receita'}</button>)}</div>
          <ol>{ranked.map(({ product, ...row }, i) => <li key={product.id}><button type="button" aria-pressed={active.product.id === product.id} onClick={() => setSelected(product.id)}>
            <small>{String(i + 1).padStart(2, '0')}</small><img src={picture(product)} width="32" height="36" alt=""/><span>{product.name}<i className="rank-track"><b style={{ transform: `scaleX(${row[measure] / (ranked[0][measure] || 1)})`, background: product.color }}/></i></span><strong>{display(row[measure], measure)}</strong>
          </button></li>)}</ol>
        </MotionSurface>
      </div>
      {detail && <div className="storefront-grid"><MotionSurface className="sales-mix" tone="cyan"><div className="studio-heading"><div><span className="motion-overline">COMPOSIÇÃO</span><h3>Mix por loja</h3></div><Store size={19}/></div>
        {stores.map(store => {
          const rows = catalog.map(product => ({ product, value: productSales(product, [store.id], month)[measure] }));
          const sum = rows.reduce((n, row) => n + row.value, 0);
          return <div className="mix-row" key={store.id}><header><strong>{store.name}</strong><span>{display(sum, measure)}</span></header><div className="mix-stack">{rows.map(({product,value}) =>
            <button type="button" key={product.id} style={{ flexGrow: value, background: product.color }} onClick={() => setSelected(product.id)} aria-label={`${store.name}, ${product.name}, ${display(value, measure)}`} title={`${product.name} · ${display(value, measure)}`}/>)}</div></div>;
        })}<div className="mix-legend">{catalog.map(p => <span key={p.id}><i style={{ background:p.color }}/>{p.name}</span>)}</div>
      </MotionSurface><MotionSurface className="sales-mix"><span className="motion-overline">COMPARATIVO DO PRODUTO</span><h3>{active.product.name}</h3>
        {retailPeriods.map((period, i) => {
          const value = productSales(active.product, ids, i)[measure];
          const max = Math.max(1, ...retailPeriods.map((_, m) => productSales(active.product, ids, m)[measure]));
          return <div key={period} className="mix-row"><header><strong>{period}</strong><span>{display(value, measure)}</span></header><div className="rank-track"><b style={{transform:`scaleX(${value/max})`, background:active.product.color}}/></div></div>;
        })}<p>Total dos quatro produtos em {retailPeriods[month]}: {display(total, measure)}.</p>
      </MotionSurface></div>}
    </>}
    <div className="studio-foot"><small>Recorte de quatro produtos · vendas simuladas por loja</small><button className="hub-shortcut" type="button" onClick={e => onNavigate(detail ? 'dimension-comercial' : 'retail', e.currentTarget)}>{detail ? 'Dimensão Comercial' : 'Comparar lojas e produtos'} <ArrowUpRight size={15}/></button></div>
  </section>;
}
