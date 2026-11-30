---
title: "Redux Toolkit: продвинутая теория"
lang: ru
track: react
kind: library
doc: advanced
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Redux Toolkit: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Хранилище `todos` — из [базовой теории](basics.ru.md).

## Типизированные хуки

Объявите их один раз и импортируйте вместо обычных:

```ts
export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
export const useAppSelector = useSelector.withTypes<RootState>();
export const useAppDispatch = useDispatch.withTypes<AppDispatch>();
```

## Селекторы и лишние рендеры

Селектор, создающий новый массив при каждом вызове, перерендеривает компонент при любом действии. В разработке react-redux об этом предупреждает:

```tsx
const t = useSelector((s: any) => s.todos.filter((x: any) => !x.done));
// warning: Selector unknown returned a different result when called with the same parameters...
```

Мемоизируйте вывод через `createSelector`:

```ts
import { createSelector } from '@reduxjs/toolkit';

const selectOpen = createSelector([(s: RootState) => s.todos], (list) => list.filter((t) => !t.done));
const state = store.getState();
console.log(selectOpen(state) === selectOpen(state), selectOpen.recomputations());
```

```text
true 1
```

Если селектор возвращает объект из готовых значений, передайте `shallowEqual` вторым аргументом `useSelector`.

## Асинхронность: createAsyncThunk

`createAsyncThunk` отправляет действия `pending`, `fulfilled` и `rejected`; редьюсеры для них пишете вы:

```ts
const load = createAsyncThunk('user/load', async (id: number, api) => {
  if (id < 0) return api.rejectWithValue('bad id');
  if (id === 0) throw new Error('boom');
  return { id, name: 'Ann' };
});

const user = createSlice({
  name: 'user',
  initialState: { status: 'idle', name: '', error: '' },
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(load.pending, (s) => { s.status = 'loading'; })
      .addCase(load.fulfilled, (s, a) => { s.status = 'done'; s.name = a.payload.name; })
      .addCase(load.rejected, (s, a) => { s.status = 'error'; s.error = String(a.payload ?? a.error.message); });
  },
});
```

Промис, который возвращает `dispatch`, **не отклоняется**. `await store.dispatch(load(-1))` даст действие `user/load/rejected` с `payload` `'bad id'`; при `throw` — `error.message` `'boom'`. Чтобы получить исключение, вызовите `.unwrap()`:

```ts
try { await store.dispatch(load(-1)).unwrap(); }
catch (e) { console.log('unwrap threw', e); }   // unwrap threw bad id
```

## RTK Query: серверные данные

RTK Query из того же пакета загружает, кэширует и инвалидирует данные. Описываете конечные точки, получаете хуки:

```tsx
import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

export const api = createApi({
  reducerPath: 'api',
  baseQuery: fetchBaseQuery({ baseUrl: '/api' }),
  tagTypes: ['Post'],
  endpoints: (build) => ({
    posts: build.query<string[], void>({ query: () => 'posts', providesTags: ['Post'] }),
    addPost: build.mutation<null, string>({
      query: (title) => ({ url: 'posts', method: 'POST', body: { title } }),
      invalidatesTags: ['Post'],
    }),
  }),
});
export const { usePostsQuery, useAddPostMutation } = api;

const store = configureStore({
  reducer: { [api.reducerPath]: api.reducer },
  middleware: (gDM) => gDM().concat(api.middleware),
});
```

Два компонента с `usePostsQuery()` делят **один** запрос. Мутация с `invalidatesTags` заставляет подписанные запросы с тем же тегом загрузиться заново. Неиспользуемые данные хранятся 60 секунд (`keepUnusedDataFor`). Обновление при фокусе окна и восстановлении сети по умолчанию выключено и требует `setupListeners`.

## Лучшие практики

- Нормализуйте коллекции (`createEntityAdapter`), а не вложенные массивы.
- Храните минимум; производное вычисляйте селекторами.
- Для серверных данных — RTK Query, а не самописные `status`/`error`.
- Структура по фичам: файл со срезом рядом с компонентами.

## Частые ошибки

- ❌ Забыть `api.middleware` → ✅ без него кэш не работает как надо.
- ❌ `Date`, `Map`, классы в состоянии → ✅ только сериализуемые значения.
- ❌ `await dispatch(...)` и `catch` → ✅ `.unwrap()`.

## Сравнение

| | Redux Toolkit | [MobX](../mobx/overview.ru.md) | [Zustand](../zustand/overview.ru.md) |
|---|---|---|---|
| Модель | действия и редьюсеры | наблюдаемые объекты | функция-хранилище |
| Изменения | только через действия | прямое присваивание в actions | `set` |
| Подписка | селекторы | автоматическое отслеживание | селекторы |
| Серверные данные | RTK Query | вручную | вручную |

## Связанные материалы

- [TanStack Query](../tanstack-query/overview.ru.md)
- [Производительность рендера](../../modules/11-performance/overview.ru.md)

## Источники

- [createAsyncThunk](https://redux.js.org/toolkit/api/createAsyncThunk)
- [createApi](https://redux.js.org/toolkit/rtk-query/api/createApi)
- [react-redux hooks](https://redux.js.org/react-redux/api/hooks)
