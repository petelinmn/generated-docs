import { useEffect, useState } from 'react';

export type User = { name: string };

export function Profile({ id, load }: { id: string; load: (id: string, signal: AbortSignal) => Promise<User> }) {
  const [user, setUser] = useState<User>();

  useEffect(() => {
    load(id, new AbortController().signal).then(setUser);
  }, [id]);

  return <h1>{user ? user.name : 'Loading…'}</h1>;
}
