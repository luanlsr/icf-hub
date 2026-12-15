import { Trophy, X } from 'lucide-react';

export const rewards = {
  diagnostic: { name: 'Bússola inicial', requirement: 'Salve um ciclo de diagnóstico e conclua seu processamento demonstrativo.', position: '0% 0%' },
  metric: { name: 'Primeiro indicador', requirement: 'Registre um indicador com período e origem identificados.', position: '100% 0%' },
  action: { name: 'Primeiro avanço', requirement: 'Conclua uma ação e registre ao menos uma evidência textual.', position: '0% 100%' },
  plan: { name: 'Plano completo', requirement: 'Conclua todas as ações do plano com evidência em cada uma.', position: '100% 100%' },
} as const;
export type Reward = keyof typeof rewards;
const rewardIds = Object.keys(rewards) as Reward[];

function Crest({ reward }: { reward: Reward }) {
  return <span className="reward-crest" style={{ backgroundPosition: rewards[reward].position }} aria-hidden="true" />;
}

export function RewardCollection({ earned }: { earned: Reward[] }) {
  return <section className="insight-panel reward-collection">
    <header className="insight-heading">
      <div><h2><Trophy size={19} aria-hidden="true" /> Coleção de brasões</h2><p>Conquistas desta sessão de demonstração</p></div>
      <strong>{earned.length} de {rewardIds.length}</strong>
    </header>
    <ul>
      {rewardIds.map(reward => <li key={reward} data-earned={earned.includes(reward)}>
        <Crest reward={reward} />
        <strong>{rewards[reward].name}</strong>
        <small>{earned.includes(reward) ? 'Conquistado' : rewards[reward].requirement}</small>
      </li>)}
    </ul>
  </section>;
}

export function RewardNotice({ reward, onClose }: { reward: Reward; onClose: () => void }) {
  return <div className="reward-notice" onKeyDown={event => { if (event.key === 'Escape') onClose(); }}>
    <Crest reward={reward} />
    <div role="status"><span>Conquista desbloqueada</span><strong>{rewards[reward].name}</strong></div>
    <button type="button" onClick={onClose} aria-label="Fechar conquista"><X size={18} /></button>
  </div>;
}

