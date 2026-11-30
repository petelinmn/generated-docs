---
title: "Redux Toolkit: экспертная теория"
lang: ru
track: react
kind: library
doc: expert
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`store.dispatch` проходит цепочку middleware и доходит до редьюсера, который возвращает следующее состояние; затем вызываются подписчики. `useSelector` подписывается на хранилище и перерендеривает компонент, если выбранное значение изменилось. Immer отслеживает изменения черновика и копирует только затронутые ветки, поэтому нетронутые объекты сохраняют ссылку.

## Справочник

### configureStore

| Параметр | Назначение |
|---|---|
| `reducer` | функция или объект срезов (объединяется `combineReducers`) |
| `middleware` | функция от `getDefaultMiddleware`: `.concat`, `.prepend` |
| `enhancers` | `getDefaultEnhancers().concat(...)` |
| `devTools` | по умолчанию `true` |
| `preloadedState` | начальное состояние |
| `duplicateMiddlewareCheck` | по умолчанию `true` |

По умолчанию подключён thunk, а в разработке — проверки случайных мутаций и несериализуемых значений. Старый `createStore` помечен устаревшим, но продолжает работать.

### createSlice

| Часть | Что даёт |
|---|---|
| `name`, `initialState` (значение или функция) | префикс типов действий и начало |
| `reducers` | объект или колбэк `create => ({...})` |
| `extraReducers` | реакция на чужие действия: `addCase`, `addMatcher`, `addDefaultCase` |
| `selectors` | селекторы над состоянием среза |
| `reducerPath` | ключ в корневом состоянии, по умолчанию `name` |
| результат | `actions`, `reducer`, `caseReducers`, `getInitialState`, `selectors`, `getSelectors`, `injectInto` |

`create.asyncThunk` внутри `reducers` требует своей сборки:

```ts
import { buildCreateSlice, asyncThunkCreator } from '@reduxjs/toolkit';

const createAppSlice = buildCreateSlice({ creators: { asyncThunk: asyncThunkCreator } });
const counter = createAppSlice({
  name: 'n',
  initialState: { v: 0 },
  reducers: (create) => ({
    get: create.asyncThunk(async () => 7, { fulfilled: (s, a) => { s.v = a.payload; } }),
  }),
});
```

### createAsyncThunk

Аргументы `thunkAPI`: `dispatch`, `getState`, `extra`, `requestId`, `signal`, `rejectWithValue`, `fulfillWithValue`. Опции: `condition` (не запускать), `idGenerator`, `serializeError`, `getPendingMeta`. `promise.abort()` отменяет.

### createEntityAdapter и listener middleware

```ts
const adapter = createEntityAdapter<{ id: string; title: string; tags?: { a?: number; b?: number } }>({
  sortComparer: (a, b) => a.title.localeCompare(b.title),
});
const entities = createSlice({
  name: 'e',
  initialState: adapter.getInitialState(),
  reducers: { add: adapter.addOne, upsert: adapter.upsertOne, set: adapter.setOne },
});

const listener = createListenerMiddleware();
const log: string[] = [];
listener.startListening({
  actionCreator: entities.actions.add,
  effect: async (action, api) => { await api.delay(5); log.push('saved ' + action.payload.id); },
});
const store = configureStore({ reducer: entities.reducer, middleware: (g) => g().prepend(listener.middleware) });

store.dispatch(entities.actions.add({ id: '2', title: 'b', tags: { a: 1 } }));
store.dispatch(entities.actions.add({ id: '1', title: 'a' }));
store.dispatch(entities.actions.add({ id: '1', title: 'IGNORED' }));
console.log(JSON.stringify(store.getState()));
store.dispatch(entities.actions.upsert({ id: '2', title: 'b', tags: { b: 2 } }));
console.log(JSON.stringify(store.getState().entities['2']));
store.dispatch(entities.actions.set({ id: '2', title: 'c' }));
console.log(JSON.stringify(store.getState().entities['2']));
await new Promise((r) => setTimeout(r, 30));
console.log(log);
```

```text
{"ids":["1","2"],"entities":{"1":{"id":"1","title":"a"},"2":{"id":"2","title":"b","tags":{"a":1}}}}
{"id":"2","title":"b","tags":{"b":2}}
{"id":"2","title":"c"}
[ 'saved 2', 'saved 1', 'saved 1' ]
```

| Метод адаптера | Если `id` уже есть |
|---|---|
| `addOne`, `addMany` | ничего не делает |
| `setOne`, `setMany`, `setAll` | заменяет |
| `upsertOne`, `upsertMany` | поверхностно объединяет |
| `updateOne`, `updateMany` | поверхностно меняет поля существующего |
| `removeOne`, `removeMany`, `removeAll` | удаляет |

Селекторы: `selectIds`, `selectEntities`, `selectAll`, `selectTotal`, `selectById`.

`listenerApi`: `dispatch`, `getState`, `getOriginalState`, `delay`, `take`, `condition`, `fork`, `cancelActiveListeners`, `unsubscribe`, `signal`. Middleware ставят через `.prepend`, до проверки сериализуемости.

### RTK Query

`build.query`, `build.mutation`, `build.infiniteQuery`; `providesTags` и `invalidatesTags`; `keepUnusedDataFor` 60; `refetchOnMountOrArgChange`, `refetchOnFocus`, `refetchOnReconnect` — `false`. Один `createApi` на базовый URL: теги не пересекают границы api.

### Проверки в разработке

`useSelector` по умолчанию один раз проверяет стабильность селектора и селектор-тождество (`stabilityCheck`, `identityFunctionCheck`: `'never'`, `'once'`, `'always'`). Проверка сериализуемости настраивается `ignoredActions`, `ignoredPaths`.

## Подвохи

### Мутация и возврат одновременно

```text
[Immer] An immer producer returned a new value *and* modified its draft.
```

### Переприсваивание state

`reassign(state) { state = { n: 5 }; }` ничего не меняет: состояние остаётся `{ n: 0 }`.

### Несериализуемые значения

`dispatch` с `new Date(0)` выводит в консоль два предупреждения: о действии (`payload`) и о состоянии.

### listener видит и «пустые» действия

В примере выше `saved 1` напечатано дважды: адаптер проигнорировал дубликат, но действие всё равно отправлено, и эффект отработал.

### upsert поверхностен

Вложенный объект `tags` заменён целиком, а не объединён.

## Компромиссы и альтернативы

Redux даёт предсказуемость, журнал действий и отладку «по шагам» ценой большего количества кода. Для серверных данных без остального Redux подойдёт [TanStack Query](../tanstack-query/overview.ru.md), для небольшого клиентского состояния — [Zustand](../zustand/overview.ru.md) или context.

## Вопросы с собеседований

**1. Три принципа Redux?**

<details><summary>Ответ</summary>

Один источник правды, состояние только для чтения (меняется действиями), изменения — чистыми редьюсерами.

</details>

**2. Почему редьюсер должен быть чистым?**

<details><summary>Ответ</summary>

Результат зависит только от входа: это даёт предсказуемость и воспроизведение действий.

</details>

**3. Как RTK позволяет «мутировать»?**

<details><summary>Ответ</summary>

Immer: изменяется черновик, строится новое неизменяемое состояние.

</details>

**4. Что такое middleware?**

<details><summary>Ответ</summary>

Слой между `dispatch` и редьюсером: логирование, thunk, асинхронность.

</details>

**5. Как `useSelector` решает, рендерить ли?**

<details><summary>Ответ</summary>

Сравнивает результат по `===` (или своей функцией).

</details>

**6. Подвох: отклоняется ли промис `dispatch(thunk())` при ошибке?**

<details><summary>Ответ</summary>

Нет, нужен `.unwrap()`.

</details>

**7. Зачем `createSelector`?**

<details><summary>Ответ</summary>

Мемоизация производных данных и стабильные ссылки.

</details>

**8. Зачем нормализация?**

<details><summary>Ответ</summary>

Нет дублей, быстрый доступ по `id`, простые обновления.

</details>

**9. Когда Redux не нужен?**

<details><summary>Ответ</summary>

Локальное состояние, редкие глобальные значения, чисто серверные данные.

</details>

**10. Чем RTK Query отличается от thunk?**

<details><summary>Ответ</summary>

Сам управляет кэшем, статусами, дедупликацией и инвалидацией.

</details>

**11. Можно ли держать в состоянии промис или функцию?**

<details><summary>Ответ</summary>

Не стоит: значения несериализуемы, ломаются отладка и сохранение.

</details>

## Шпаргалка

- `createSlice` → `actions`, `reducer`.
- `configureStore` + `Provider`.
- `useSelector`, `useDispatch`, `.withTypes`.
- `createAsyncThunk` / `createApi`; `.unwrap()`.

## Связанные материалы

- [MobX](../mobx/overview.ru.md)
- [Event sourcing](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md)

## Источники

- [createEntityAdapter](https://redux.js.org/toolkit/api/createEntityAdapter)
- [createListenerMiddleware](https://redux.js.org/toolkit/api/createListenerMiddleware)
- [Serializability middleware](https://redux.js.org/toolkit/api/serializabilityMiddleware)
- [createStore](https://redux.js.org/api/createstore)
