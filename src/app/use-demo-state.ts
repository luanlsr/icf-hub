import { useCallback, useSyncExternalStore, type Dispatch, type SetStateAction } from 'react';
import { demoData, demoStorageFailed, readDemoState, subscribeToDemo, writeDemoState } from '@/lib/demo-store';

export function useDemoState<T>(key: keyof typeof demoData): [T, Dispatch<SetStateAction<T>>] {
  const getSnapshot = useCallback(() => readDemoState<T>(key), [key]);
  const getServerSnapshot = useCallback(() => demoData[key] as T, [key]);
  const value = useSyncExternalStore(subscribeToDemo, getSnapshot, getServerSnapshot);
  const update = useCallback((next: SetStateAction<T>) => writeDemoState<T>(key, next), [key]);
  return [value, update];
}

export function useDemoStorageWarning() {
  return useSyncExternalStore(subscribeToDemo, demoStorageFailed, () => false);
}
