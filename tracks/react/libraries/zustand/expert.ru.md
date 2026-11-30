---
title: "Zustand: экспертная теория"
lang: ru
track: react
kind: library
doc: expert
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Хранилище — это объект с `getState`, `setState`, `subscribe`, `getInitialState`; хук подписывается на него через `useSyncExternalStore`. Поэтому нестабильный результат селектора ведёт к циклу.

## Хранилище на поддерево

```tsx
import { createContext, useContext, useState } from 'react';
import { createStore, useStore } from 'zustand';

const makeStore = (start: number) => createStore<{ v: number }>()(() => ({ v: start }));
const Ctx = createContext<ReturnType<typeof makeStore> | null>(null);

function Provider({ start, children }: { start: number; children: React.ReactNode }) {
  const [store] = useState(() => makeStore(start));
  return <Ctx.Provider value={store}>{children}</Ctx.Provider>;
}
function V() {
  const v = useStore(useContext(Ctx)!, (s) => s.v);
  return <p>v{v}</p>;
}
// <Provider start={1}><V/></Provider> and <Provider start={2}><V/></Provider> show v1 and v2
```

## Справочник

| API | Назначение |
|---|---|
| `create` (`zustand`) | хук-хранилище |
| `createStore` (`zustand/vanilla`), `useStore` | хранилище без привязки к React |
| `set(partial, replace?)` | объединить или заменить целиком (`replace: true` требует полного состояния) |
| `get` | прочитать внутри действий |
| `useShallow` (`zustand/shallow`) | поверхностное сравнение результата |
| `createWithEqualityFn` (`zustand/traditional`) | своя функция сравнения |
| `persist`, `devtools`, `immer`, `subscribeWithSelector` | middleware |

`devtools` требует пакет `@redux-devtools/extension`, `immer` — пакет `immer`. В v5 убраны default-экспорты, а `create` не принимает функцию сравнения.

## Подвохи

- Селектор с новой ссылкой — бесконечный цикл (в v4 был только лишний рендер).
- `persist` не записывает начальное состояние при создании.
- Модульное хранилище живёт между тестами: сбрасывайте `setState(getInitialState(), true)`.
- На сервере модульное хранилище общее для всех запросов.

## Компромиссы и альтернативы

Меньше кода, чем [Redux Toolkit](../redux/overview.ru.md), но меньше структуры; в отличие от [MobX](../mobx/overview.ru.md) подписки задаются селекторами вручную.

## Вопросы с собеседований

**1. Нужен ли провайдер?**

<details><summary>Ответ</summary>

Нет, пока хранилище глобальное.

</details>

**2. Что делает `set` с объектом?**

<details><summary>Ответ</summary>

Поверхностно объединяет.

</details>

**3. Почему возникает цикл с `[s.a, s.b]`?**

<details><summary>Ответ</summary>

Новый массив каждый раз; нужен `useShallow`.

</details>

**4. Когда хранилище через context?**

<details><summary>Ответ</summary>

Несколько экземпляров, SSR, изоляция тестов.

</details>

**5. Как сохранять часть состояния?**

<details><summary>Ответ</summary>

`persist` с `partialize`.

</details>

## Шпаргалка

`create<T>()(...)`, селекторы, `useShallow`, `persist`.

## Связанные материалы

- [Context и редьюсеры](../../modules/08-context-and-reducers/overview.ru.md)

## Источники

- [createStore](https://zustand.docs.pmnd.rs/reference/apis/create-store)
- [Migrating to v5](https://zustand.docs.pmnd.rs/reference/migrations/migrating-to-v5)
- [devtools](https://zustand.docs.pmnd.rs/reference/middlewares/devtools)
- [immer](https://zustand.docs.pmnd.rs/reference/middlewares/immer)
