---
title: "TanStack Query: базовая теория"
lang: ru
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

# TanStack Query: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../../modules/06-effects/basics.ru.md), промисы · **Время:** ~3 ч

Данные сервера принадлежат серверу: приложение держит их **копию**, которая устаревает. TanStack Query берёт на себя загрузку, кэш, повторы и обновление.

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

- `queryKey` — адрес данных в кэше; всё, от чего зависит запрос, должно быть в ключе: `['user', id]`.
- Два `List` с одним ключом делают **один** запрос.
- `queryFn` должна бросить ошибку при неудаче: `fetch` сам этого не делает при статусе 404 или 500.

## Ошибки новичка

- ❌ Не включить параметр в ключ → ✅ данные перепутаются.
- ❌ Копировать `data` в `useState` → ✅ читать из запроса.
- ❌ Создавать `QueryClient` внутри компонента → ✅ один на приложение.

## Связанные материалы

- [Загрузка данных](../../recipes/data-fetching/overview.ru.md)

## Источники

- [Queries](https://tanstack.com/query/latest/docs/framework/react/guides/queries)
