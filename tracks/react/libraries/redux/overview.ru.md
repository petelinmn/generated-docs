---
title: "Redux Toolkit"
lang: ru
track: react
kind: library
doc: overview
slug: redux
part: 2
levels: [1, 2, 3, 4]
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit

🌐 **Русский** · [English](overview.en.md)

## Коротко

Redux хранит состояние приложения в одном хранилище и меняет его только действиями через редьюсеры. Redux Toolkit убирает шаблонный код, `react-redux` связывает хранилище с компонентами.

## Ключевые идеи

- Действие описывает событие, редьюсер вычисляет новое состояние.
- Immer позволяет писать «мутирующий» код в редьюсерах.
- `useSelector` перерендеривает только при изменении результата.
- Производные данные — через `createSelector`.
- Асинхронность: `createAsyncThunk` или RTK Query.

## Минимальный пример

```ts
const counter = createSlice({ name: 'c', initialState: 0, reducers: { inc: (n) => n + 1 } });
const store = configureStore({ reducer: counter.reducer });
store.dispatch(counter.actions.inc());
```

## Когда применять, а когда нет

- ✅ Сложное общее клиентское состояние, нужна история действий и отладка.
- ❌ Пара значений или только серверные данные.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | срезы, хранилище, React |
| [2. Продвинутая теория](advanced.ru.md) | селекторы, thunk, RTK Query |
| [3. Экспертная теория](expert.ru.md) | справочник, адаптер, listener, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react redux level 5` |
| 6. Тесты | ещё не созданы — `/learn react redux level 6` |

## Связанные материалы

- Пререквизиты: [context и редьюсеры](../../modules/08-context-and-reducers/overview.ru.md)
- Альтернативы: [MobX](../mobx/overview.ru.md), [Zustand](../zustand/overview.ru.md), [TanStack Query](../tanstack-query/overview.ru.md)
