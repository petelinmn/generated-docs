---
title: "Zustand: базовая теория"
lang: ru
track: react
kind: library
doc: basics
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние](../../modules/03-state-and-events/basics.ru.md), [пользовательские хуки](../../modules/09-custom-hooks/basics.ru.md) · **Время:** ~2 ч

Zustand — небольшая библиотека хранилища: функция `create` возвращает хук, никакого провайдера не нужно.

```bash
npm install zustand
```

```tsx
import { create } from 'zustand';

type Counter = { n: number; label: string; inc: () => void };
export const useCounter = create<Counter>()((set) => ({
  n: 0,
  label: 'x',
  inc: () => set((s) => ({ n: s.n + 1 })),
}));

function Label() {
  const label = useCounter((s) => s.label);     // re-renders only when label changes
  return <p>{label}</p>;
}
```

- `set` **поверхностно объединяет** объект с состоянием: `setState({ label: 'y' })` не трогает `n`.
- Состояние неизменяемо: возвращайте новые объекты.
- Компонент, выбравший `label`, не рендерится при изменении `n`.
- Вне React: `useCounter.getState()`, `setState`, `subscribe`.

## Ошибки новичка

- ❌ `useCounter()` без селектора → ✅ компонент подписан на всё.
- ❌ Мутировать вложенный объект → ✅ копировать.
- ❌ Забыть `()` в `create<T>()(...)` → ✅ это форма для TypeScript.

## Связанные материалы

- [Redux Toolkit](../redux/overview.ru.md)
- [MobX](../mobx/overview.ru.md)

## Источники

- [create](https://zustand.docs.pmnd.rs/reference/apis/create)
