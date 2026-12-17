import { useState } from 'react';
import { ArrowUpRight } from 'lucide-react';
import type { Area, Tab } from './hub-navigation';
import type { AiOrigin } from '@/lib/ai-preview';
import { AiOriginNotice } from './hub-ai-origin';

export type NotificationTarget = { kind:'goal'|'action'|'support'|'company'|'subscription'|'analysis'|'privacy'|'incident'; id:string };
export type NotificationAttempt = { id:string; state:'created'|'delivered'|'failed'; at:string; completedAt?:string; error?:string; simulateFailure:boolean };

export type HubNotification = {
  id: string;
  title: string;
  detail: string;
  createdAt: string;
  page: Tab;
  read: boolean;
  area: Area;
  target?:NotificationTarget;
  attempts:NotificationAttempt[];
  aiOrigin?:AiOrigin;
};
export type NotificationDraft = Pick<HubNotification, 'title' | 'detail' | 'page' | 'target' | 'aiOrigin'>;

const date = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short', timeStyle: 'short', timeZone: 'America/Cuiaba',
});

export function NotificationsView({ notifications, onRead, onReadAll, onOpen, onRetry, failNext, onFailNext }: {
  notifications: HubNotification[];
  onRead: (id: string, read: boolean) => void;
  onReadAll: () => void;
  onOpen: (notification:HubNotification, button:HTMLElement) => void;
  onRetry: (id:string)=>void;
  failNext:boolean;
  onFailNext:(value:boolean)=>void;
}) {
  const [unreadOnly, setUnreadOnly] = useState(false);
  const unreadCount = notifications.filter(item => !item.read).length;
  const visible = notifications.filter(item => !unreadOnly || !item.read);

  return <div className="hub-dashboard">
    <section className="insight-panel">
      <header className="insight-heading">
        <div><h2>Central de avisos</h2><p>{unreadCount} não lidas · registros da demonstração · horário de Cuiabá</p></div>
        <button type="button" className="secondary-button" disabled={unreadCount === 0} onClick={onReadAll}>Marcar todas como lidas</button>
      </header>
      <div className="dashboard-tabs" role="group" aria-label="Filtrar notificações">
        <button type="button" aria-pressed={!unreadOnly} onClick={()=>setUnreadOnly(false)}>Todas</button>
        <button type="button" aria-pressed={unreadOnly} onClick={()=>setUnreadOnly(true)}>Não lidas</button>
      </div>
      <details className="goal-details"><summary>Teste de disponibilização dos avisos</summary>
        <p className="helper">Canal interno simulado. Nenhum e-mail, SMS ou push é enviado. O erro afeta apenas o aviso, sem desfazer a ação registrada.</p>
        <label className="execution-checkbox"><input type="checkbox" checked={failNext} onChange={event=>onFailNext(event.target.checked)}/>Simular falha no próximo aviso</label>
      </details>
    </section>
    {visible.length === 0 && <p className="helper" role="status">
      {unreadOnly ? 'Todas as notificações foram lidas.' : 'Nenhuma notificação registrada.'}
    </p>}
    <ol className="session-notifications">
      {visible.map(item => <li key={item.id} className="insight-panel" data-unread={!item.read}>
        <div className="notification-content">
          <h2>{item.title}{!item.read && <span className="notification-unread-label">Não lida</span>}</h2>
          <p>{item.detail}</p>
          <AiOriginNotice origin={item.aiOrigin}/>
          <time dateTime={item.createdAt}>{date.format(new Date(item.createdAt))}</time>
          <p className="notification-delivery" role="status">Disponibilização simulada: {item.attempts[0].state==='created'?'Preparando':item.attempts[0].state==='failed'?'Falhou':'Disponível'}</p>
          <details className="goal-details"><summary>Tentativas ({item.attempts.length})</summary><ol className="evidence-history">{item.attempts.map((attempt,index)=><li key={attempt.id}>
            <strong>Tentativa {item.attempts.length-index} · {attempt.state==='created'?'Criada':attempt.state==='failed'?'Falha':'Disponibilizada'}</strong>
            <p>{date.format(new Date(attempt.at))}{attempt.completedAt && ` → ${date.format(new Date(attempt.completedAt))}`}</p>
            {attempt.error && <p className="data-field-error">{attempt.error}</p>}
          </li>)}</ol></details>
        </div>
        <div className="priority-actions">
          <button type="button" className="hub-shortcut" onClick={event=>{
            onOpen(item,event.currentTarget);
          }}>Abrir {item.target ? 'item relacionado' : 'área relacionada'} <ArrowUpRight size={16} aria-hidden="true"/></button>
          {item.attempts[0].state==='failed' && <button className="secondary-button" type="button" onClick={()=>onRetry(item.id)}>Reprocessar aviso</button>}
          <button type="button" className="secondary-button" onClick={()=>onRead(item.id,!item.read)}>
            {item.read ? 'Marcar como não lida' : 'Marcar como lida'}
          </button>
        </div>
      </li>)}
    </ol>
  </div>;
}
