---
title: "TanStack Query: basics"
lang: en
track: react
kind: library
doc: basics
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# TanStack Query: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../../modules/06-effects/basics.en.md), promises · **Time:** ~3 h

Server data belongs to the server: the application holds a **copy** that goes stale. TanStack Query takes care of fetching, caching, retries and refreshing.

```bash
npm install @tanstack/react-query
```

```tsx
import { QueryClient, QueryClientProvider, useQuery } from '@tanstack/react-query';

const client = new QueryClient();

function List() {
  const q = useQuery({ queryKey: ['todos'], queryFn: fetchTodos });
  if (q.isPending) return <p>pending</p>;
  if (q.isError) return <p>{q.error.message}</p>;
  return <p>list {q.data.join(',')}</p>;
}

export const App = () => <QueryClientProvider client={client}><List /><List /></QueryClientProvider>;
```

- `queryKey` is the address of data in the cache; everything the request depends on must be in the key: `['user', id]`.
- Two `List`s with one key make **one** request.
- `queryFn` must throw on failure: `fetch` does not do so for a 404 or 500 status.

## Beginner mistakes

- ❌ Leaving a parameter out of the key → ✅ data gets mixed up.
- ❌ Copying `data` into `useState` → ✅ read it from the query.
- ❌ Creating `QueryClient` inside a component → ✅ one per application.

## Related materials

- [Data fetching](../../recipes/data-fetching/overview.en.md)

## Sources

- [Queries](https://tanstack.com/query/latest/docs/framework/react/guides/queries)
