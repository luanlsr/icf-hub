import { useCallback, useEffect, useRef, useState, type Dispatch, type SetStateAction } from 'react';
import type { HubNotification, NotificationDraft } from './hub-notifications';
import type { Area } from './hub-navigation';

export function useNotificationDelivery(notifications: HubNotification[], setNotifications: Dispatch<SetStateAction<HubNotification[]>>) {
  const [failNext, setFailNextState] = useState(false);
  const nextFailure = useRef(false);
  function setFailNext(value: boolean) { nextFailure.current = value; setFailNextState(value); }
  const send = useCallback((draft: NotificationDraft, area: Area = 'client') => {
    const simulateFailure = nextFailure.current;
    nextFailure.current = false;
    setFailNextState(false);
    const at = new Date().toISOString();
    const id=crypto.randomUUID();
    setNotifications(current => [{ ...draft, id, createdAt:at, read:false, area,
      attempts:[{id:crypto.randomUUID(), state:'created', at, simulateFailure}],
    }, ...current]);
    return id;
  }, [setNotifications]);
  useEffect(() => {
    const timers = notifications.filter(item => item.attempts[0].state === 'created').map(item => {
      const attempt = item.attempts[0];
      return window.setTimeout(() => setNotifications(current => current.map(record => {
        if (record.id !== item.id || record.attempts[0].id !== attempt.id || record.attempts[0].state !== 'created') return record;
        return {...record, attempts:[{...attempt, state:attempt.simulateFailure?'failed':'delivered', completedAt:new Date().toISOString(),
          error:attempt.simulateFailure?'Falha de disponibilização simulada. Nenhum envio externo foi realizado.':undefined}, ...record.attempts.slice(1)]};
      })), Math.max(0, Date.parse(attempt.at) + 450 - Date.now()));
    });
    return () => timers.forEach(window.clearTimeout);
  }, [notifications, setNotifications]);
  function retry(id: string) {
    setNotifications(current => current.map(item => item.id === id && item.attempts[0].state === 'failed'
      ? {...item, attempts:[{id:crypto.randomUUID(), state:'created', at:new Date().toISOString(), simulateFailure:false}, ...item.attempts]}
      : item));
  }
  return { send, retry, failNext, setFailNext };
}
