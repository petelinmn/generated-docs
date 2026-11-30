---
title: "Упражнения: Redux Toolkit"
lang: ru
track: react
kind: library
doc: exercises
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Упражнения: Redux Toolkit

🌐 **Русский** · [English](exercises.en.md)

> Проверяйте решения обычным `console.log` на хранилище, без интерфейса.

## 1. 🟢 Счётчик с шагом

**Задача:** срез со значением и действием `addedBy(n)`.

<details><summary>Решение</summary>

```ts
import { configureStore, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const counter = createSlice({
  name: 'counter',
  initialState: { value: 0 },
  reducers: { addedBy(s, a: PayloadAction<number>) { s.value += a.payload; } },
});
const store = configureStore({ reducer: counter.reducer });
store.dispatch(counter.actions.addedBy(5));
console.log(store.getState().value);
```

</details>

## 2. 🟡 Мемоизированная сумма корзины

**Задача:** селектор суммы, пересчитывающийся только при изменении позиций.

<details><summary>Решение</summary>

```ts
import { createSelector } from '@reduxjs/toolkit';

const state = { items: [{ price: 2, qty: 3 }], theme: 'dark' };
const selectTotal = createSelector(
  [(s: typeof state) => s.items],
  (items) => items.reduce((sum, i) => sum + i.price * i.qty, 0),
);
console.log(selectTotal(state), selectTotal({ ...state, theme: 'light' }), selectTotal.recomputations());
```

Вывод `6 6 1`: изменение темы не затронуло `items`.

</details>

## 3. 🔴 Отмена устаревшего поиска

**Задача:** новый запрос поиска отменяет предыдущий.

<details><summary>Решение</summary>

```ts
import { configureStore, createListenerMiddleware, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const search = createSlice({
  name: 'search',
  initialState: { query: '', result: '' },
  reducers: {
    typed(s, a: PayloadAction<string>) { s.query = a.payload; },
    found(s, a: PayloadAction<string>) { s.result = a.payload; },
  },
});
const listener = createListenerMiddleware();
listener.startListening({
  actionCreator: search.actions.typed,
  effect: async (action, api) => {
    api.cancelActiveListeners();
    await api.delay(20);
    api.dispatch(search.actions.found('result for ' + action.payload));
  },
});
const store = configureStore({ reducer: search.reducer, middleware: (g) => g().prepend(listener.middleware) });
store.dispatch(search.actions.typed('re'));
store.dispatch(search.actions.typed('react'));
setTimeout(() => console.log(store.getState().result), 60);
```

Печатается `result for react`: первый эффект отменён во время `delay`.

</details>
