import { useEffect, useState } from 'react';

export type User = { name: string };

type State = { status: 'loading' } | { status: 'ready'; user: User } | { status: 'error' };

export function Profile({ id, load }: { id: string; load: (id: string, signal: AbortSignal) => Promise<User> }) {
  const [state, setState] = useState<State>({ status: 'loading' });

  useEffect(() => {
    const controller = new AbortController();
    setState({ status: 'loading' });
    load(id, controller.signal).then(
      (user) => {
        if (!controller.signal.aborted) setState({ status: 'ready', user });
      },
      () => {
        if (!controller.signal.aborted) setState({ status: 'error' });
      },
    );
    return () => controller.abort();
  }, [id, load]);

  if (state.status === 'error') return <h1>Failed to load</h1>;
  return <h1>{state.status === 'ready' ? state.user.name : 'Loading…'}</h1>;
}
