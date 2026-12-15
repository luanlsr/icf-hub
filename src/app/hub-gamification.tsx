import { useState, type FormEvent } from 'react';
import type { AchievementEvent, XpRules } from '@/lib/gamification';
import { RewardCollection,rewards,type Reward } from './hub-rewards';
import type { Navigate } from './hub-navigation';
import { ExecutionHistory } from './hub-execution-history';
import { dataTimestamp } from '@/lib/data-workspace';
import './hub-membership.css';

export function GamificationView({events,earned,xp,rules,onNavigate}:{events:AchievementEvent[];earned:Reward[];xp:number;rules:XpRules;onNavigate:Navigate}) {
  const configured=Object.values(rules.points).some(value=>value!==null)||events.some(item=>item.points!==null);
  return <div className="hub-dashboard gamification-workspace">
    <section className="insight-panel game-hero"><div><span className="eyebrow">CONSISTÊNCIA E EXECUÇÃO</span><h2>Seu próximo avanço começa aqui.</h2><p>Conquistas validadas pelos registros desta sessão. XP não representa maturidade ICF ou resultado financeiro.</p></div><div className="game-xp" role="status"><strong>{configured&&Number.isSafeInteger(xp)?new Intl.NumberFormat('pt-BR').format(xp):'—'}</strong><span>{configured?'XP ativo na demonstração':'Pontuação não configurada'}</span></div></section>
    <section className="insight-panel"><h2>Missões da jornada</h2><p className="helper">Critérios visíveis da demonstração. A configuração de XP se aplica às novas conquistas; o histórico não é recalculado.</p>
      <div className="game-missions">{(Object.keys(rewards) as Reward[]).map(reward=>{const active=events.filter(item=>item.reward===reward&&item.active);return <article key={reward} data-mission={reward}>
        <span className="pill">{active.length?'Critério atendido':'Em aberto'}</span><h3>{rewards[reward].name}</h3><p>{rewards[reward].requirement}</p>
        <progress className="execution-progress-bar" max={1} value={active.length?1:0} aria-label={`Conclusão da missão ${rewards[reward].name}`}/>
        <p>{active.length} fontes elegíveis · {rules.points[reward]===null?'Sem pontuação definida':`${rules.points[reward]} XP por nova origem elegível`}</p>
        <button type="button" className="secondary-button" onClick={event=>onNavigate(reward==='diagnostic'?'diagnostic':reward==='metric'?'data':'actions',event.currentTarget)}>Ir para {reward==='diagnostic'?'diagnóstico':reward==='metric'?'indicadores':'ações'}</button>
      </article>;})}</div>
    </section>
    <RewardCollection earned={earned}/>
    <section className="insight-panel"><h2>Origem das conquistas</h2>{!events.length&&<p>Nenhuma conquista validada. Complete uma missão para registrar sua primeira origem.</p>}
      <ol className="game-events">{events.map(item=><li key={item.key} data-active={item.active}><header className="insight-heading"><div><h3>{rewards[item.reward].name}</h3><p>{item.label}</p></div><span className="pill">{item.active?'Ativa':'Suspensa'}</span></header>
        <p>{item.points===null?'Sem pontuação neste registro':`${item.points} XP registrados`} · regra de demonstração v{item.ruleVersion}</p><ExecutionHistory events={item.history}/>
        <button type="button" className="secondary-button" onClick={event=>onNavigate(item.page,event.currentTarget)}>Consultar origem</button>
      </li>)}</ol>
    </section>
  </div>;
}

export function XpRulesEditor({history,onPublish}:{history:XpRules[];onPublish:(points:XpRules['points'],reason:string)=>boolean}) {
  const [feedback,setFeedback]=useState('');const current=history[0];
  function submit(event:FormEvent<HTMLFormElement>) {
    event.preventDefault();const form=event.currentTarget;const fields=new FormData(form);const reason=String(fields.get('reason')??'').trim();
    const points=Object.fromEntries((Object.keys(rewards) as Reward[]).map(key=>{const raw=String(fields.get(key)??'').trim();return [key,raw===''?null:Number(raw)];})) as XpRules['points'];
    if(!reason||fields.get('confirm')!=='on'||Object.values(points).some(value=>value!==null&&(!Number.isSafeInteger(value)||value<0))){setFeedback('Informe pontos inteiros a partir de zero (ou deixe vazio), justificativa e confirmação.');form.querySelector<HTMLElement>('input')?.focus();return;}
    if(onPublish(points,reason)){setFeedback('Nova regra demonstrativa publicada. Conquistas anteriores preservadas.');form.reset();}
  }
  return <section className="insight-panel"><span className="eyebrow">CONFIGURAÇÃO DE DEMONSTRAÇÃO</span><h2>Pontuação de XP</h2><p>Sem valores oficiais presumidos. Campos vazios deixam a missão sem pontuação. Não há níveis ou faixas de maturidade associados a estes pontos.</p>
    <form key={current.version} className="data-form goal-form" aria-label="Configurar XP demonstrativo" onSubmit={submit}><div className="goal-fields">{(Object.keys(rewards) as Reward[]).map(key=><label key={key}>{rewards[key].name}<input name={key} type="number" min={0} step={1} defaultValue={current.points[key]??''}/></label>)}</div>
      <label>Justificativa<textarea name="reason" rows={3} maxLength={1000} required/></label><label className="membership-checkbox"><input type="checkbox" name="confirm" required/>Confirmo esta parametrização apenas para a demonstração.</label><button type="submit" className="primary-button">Publicar regra de XP</button>
    </form><p className="goal-feedback" role="status">{feedback}</p><ol className="evidence-history">{history.map(rule=><li key={rule.version}><strong>Versão {rule.version}{rule.version===0?' · não configurada':''}</strong><p>{rule.reason}</p><p>{(Object.keys(rewards) as Reward[]).map(key=>`${rewards[key].name}: ${rule.points[key]??'não definido'}`).join(' · ')}</p>{rule.at&&<small>{rule.author} · {dataTimestamp.format(new Date(rule.at))} · Cuiabá</small>}</li>)}</ol>
  </section>;
}
