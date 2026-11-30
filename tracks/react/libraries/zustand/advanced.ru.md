---
title: "Zustand: продвинутая теория"
lang: ru
track: react
kind: library
doc: advanced
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Хранилище `useCounter` — из [базовой теории](basics.ru.md).

## Селектор с новой ссылкой

В Zustand 5 селектор, возвращающий каждый раз новый массив или объект, вызывает бесконечный цикл:

```tsx
const [n, label] = useCounter((s) => [s.n, s.label]);
// Error: Maximum update depth exceeded...
```

Оберните его в `useShallow`:

```tsx
import { useShallow } from 'zustand/shallow';

const [label] = useCounter(useShallow((s) => [s.label]));
```

## persist

```ts
import { persist, createJSONStorage } from 'zustand/middleware';

const useSaved = create<{ theme: string; secret: string; set: (t: string) => void }>()(
  persist((set) => ({ theme: 'light', secret: 's', set: (theme) => set({ theme }) }), {
    name: 'prefs',
    storage: createJSONStorage(() => storage),   // localStorage by default
    partialize: (s) => ({ theme: s.theme }),
  }),
);
```

Пока ничего не менялось, в хранилище записи нет; после `set('dark')` там `{"state":{"theme":"dark"},"version":0}`. `partialize` не дал записать `secret`. Для смены формата есть `version` и `migrate`. Прочитанные из хранилища данные не проверяются — проверяйте сами.

## Асинхронность

```ts
const useUsers = create<{ names: string[]; load: () => Promise<void> }>()((set) => ({
  names: [],
  load: async () => set({ names: await fetchNames() }),
}));
```

Серверные данные с кэшем лучше держать в [TanStack Query](../tanstack-query/overview.ru.md).

## Лучшие практики

- Маленькие селекторы; действия внутри хранилища.
- Несколько хранилищ по доменам.
- Для SSR и тестов — хранилище на запрос, а не модульный синглтон.

## Частые ошибки

- ❌ Селектор с новым объектом без `useShallow`.
- ❌ Секреты в `persist`.

## Связанные материалы

- [Производительность](../../modules/11-performance/overview.ru.md)

## Источники

- [Migrating to v5](https://zustand.docs.pmnd.rs/reference/migrations/migrating-to-v5)
- [persist](https://zustand.docs.pmnd.rs/reference/middlewares/persist)
