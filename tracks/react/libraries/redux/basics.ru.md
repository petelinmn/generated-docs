---
title: "Redux Toolkit: базовая теория"
lang: ru
track: react
kind: library
doc: basics
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние](../../modules/03-state-and-events/basics.ru.md), [context и редьюсеры](../../modules/08-context-and-reducers/basics.ru.md) · **Время:** ~3 ч

## Зачем это нужно

Когда одно состояние нужно далёким друг от друга частям приложения и меняется множеством способов, удобно держать его в одном хранилище (store) вне компонентов. Redux задаёт строгий поток: компонент отправляет **действие** (action), **редьюсер** вычисляет новое состояние, подписчики получают его. Redux Toolkit (RTK) — рекомендуемый способ писать Redux, а `react-redux` связывает его с React.

```mermaid
flowchart LR
  C["component"] -- dispatch(action) --> S["store"]
  S --> R["reducer"]
  R --> S
  S -- useSelector --> C
```

## Установка и первый срез

```bash
npm install @reduxjs/toolkit react-redux
```

Срез (slice) объединяет часть состояния, редьюсеры и создатели действий:

```ts
import { configureStore, createSlice, type PayloadAction } from '@reduxjs/toolkit';

const todos = createSlice({
  name: 'todos',
  initialState: [] as { id: number; title: string; done: boolean }[],
  reducers: {
    added(state, action: PayloadAction<string>) {
      state.push({ id: state.length + 1, title: action.payload, done: false });
    },
    toggled(state, action: PayloadAction<number>) {
      const todo = state.find((t) => t.id === action.payload);
      if (todo) todo.done = !todo.done;
    },
  },
  selectors: { selectCount: (s) => s.length },
});

const store = configureStore({ reducer: { todos: todos.reducer } });

console.log(JSON.stringify(todos.actions.added('milk')));
const before = store.getState();
store.dispatch(todos.actions.added('milk'));
store.dispatch(todos.actions.toggled(1));
console.log(JSON.stringify(store.getState()), before === store.getState(), before.todos.length);
console.log(todos.selectors.selectCount(store.getState()));
```

```text
{"type":"todos/added","payload":"milk"}
{"todos":[{"id":1,"title":"milk","done":true}]} false 0
1
```

`push` и присваивание выглядят как мутация, но редьюсер получает черновик Immer: из изменений строится **новый** объект, а старый `before` остаётся нетронутым. Вне редьюсера состояние заморожено:

```text
TypeError: Cannot add property 1, object is not extensible
```

## React

```tsx
import { Provider, useDispatch, useSelector } from 'react-redux';

type RootState = ReturnType<typeof store.getState>;

function Count() {
  const n = useSelector((s: RootState) => s.todos.length);
  return <p>count {n}</p>;
}
function Add() {
  const dispatch = useDispatch();
  return <button onClick={() => dispatch(todos.actions.added('a'))}>add</button>;
}
export function App() {
  return <Provider store={store}><Count /><Add /></Provider>;
}
```

`useSelector` подписывает компонент на результат селектора: рендер происходит, только когда результат изменился (сравнение `===`). Действие, не менявшее состояние, никого не перерендерит.

## Ошибки новичка

- ❌ Мутировать состояние вне редьюсера → ✅ только через действия.
- ❌ И изменить черновик, и вернуть новое значение → ✅ что-то одно.
- ❌ Переприсвоить `state = ...` → ✅ это не меняет состояние; верните значение.
- ❌ Класть в хранилище всё → ✅ локальное состояние формы остаётся в компоненте.

## Связанные материалы

- [Context и редьюсеры](../../modules/08-context-and-reducers/overview.ru.md)
- [MobX](../mobx/overview.ru.md)

## Источники

- [createSlice](https://redux.js.org/toolkit/api/createSlice)
- [configureStore](https://redux.js.org/toolkit/api/configureStore)
- [react-redux hooks](https://redux.js.org/react-redux/api/hooks)
