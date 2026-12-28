import { useEffect, useState } from 'react';
import type { PlanAction } from '@/lib/mock';

const calendar = new Intl.DateTimeFormat('en-CA', {
  timeZone: 'America/Cuiaba',
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
});

export function useBusinessDate() {
  const [today, setToday] = useState<string | null>(null);
  useEffect(() => {
    function refresh() {
      const parts = calendar.formatToParts(new Date());
      const part = (type: string) => parts.find(item => item.type === type)?.value;
      setToday(`${part('year')}-${part('month')}-${part('day')}`);
    }
    refresh();
    const interval = window.setInterval(refresh, 60_000);
    document.addEventListener('visibilitychange', refresh);
    return () => {
      window.clearInterval(interval);
      document.removeEventListener('visibilitychange', refresh);
    };
  }, []);
  return today;
}

export function isOverdue(action: PlanAction, today: string | null) {
  return Boolean(today && !action.completed && action.due < today);
}

export function getOverdueActions(actions: PlanAction[], today: string | null) {
  return actions.filter(action => isOverdue(action, today))
    .sort((first, second) => first.due.localeCompare(second.due));
}

export function actionStatus(action: PlanAction, today: string | null) {
  if (action.completed) return 'Concluída';
  if (isOverdue(action, today)) return 'Atrasada';
  if (action.due === today) return 'Vence hoje';
  return action.status;
}
