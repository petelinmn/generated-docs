---
title: "Пользовательские хуки: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 09-custom-hooks
part: 2
tags: [react, custom-hooks, hooks, use-sync-external-store, reuse]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Пользовательские хуки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../06-effects/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

К [модулю 08](../08-context-and-reducers/basics.ru.md) компоненты накопили повторяющиеся куски: чтение из `localStorage`, ожидание паузы, подписка на событие. Копировать их в каждый компонент — значит копировать ошибки. К концу модуля читатель умеет:

- выносить логику с состоянием и эффектами в собственный хук;
- соблюдать правила хуков и понимать, чем они вызваны;
- отличать общий код от общего состояния.

## Модель: инструмент, а не склад

Хук — переносной инструмент: его берут в любом компоненте, и у каждого владельца он работает со своими материалами. **Пользовательский хук** — функция с именем `useЧто-то`, которая внутри вызывает другие хуки (`useState`, `useEffect`) и возвращает результат. React хранит состояние хуков в списке по порядку вызовов в компоненте, поэтому порядок и число вызовов не должны меняться между отрисовками: отсюда правила (верхний уровень, не в условиях и циклах). Хук делится **логикой**, но не состоянием: два компонента с одним хуком получают независимые копии.

```mermaid
flowchart TD
  A["SearchBox"] --> H1["useLocalStorage → useState, useEffect"]
  A --> H2["useDebouncedValue → useState, useEffect"]
  B["another component"] --> H1
  H1 -.->|"own state per call"| S1["state of SearchBox"]
```

## Первый свой хук

```tsx
export function useToggle(initial = false) {
  const [on, setOn] = useState(initial);
  const toggle = useCallback(() => setOn(v => !v), []);
  return [on, toggle] as const;
}
```

`as const` сохраняет тип кортежа, поэтому вызывающий деструктурирует с правильными типами.

## Каждый вызов отдельный

```tsx
function Two({ id }: { id: string }) {
  const [on, toggle] = useToggle();
  return <button id={id} onClick={toggle}>{String(on)}</button>;
}
// <Two id="a" /><Two id="b" />, click a:  true false
```

## Правила

- Вызывайте хуки на верхнем уровне: не в условиях, циклах, вложенных функциях и блоках `try` и не после раннего `return`.
- Вызывайте их только из компонентов или других хуков.
- Называйте хук `use` плюс заглавная буква, чтобы его узнавали люди и линтер.

## Сценарий: поиск с памятью последнего запроса

Две повторяющиеся задачи — хранить значение в `localStorage` и ждать паузу в вводе — вынесены в хуки и собраны в компоненте поиска ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useEffect, useState } from 'react';
import { act, fireEvent, render, screen } from '@testing-library/react';

// A hook = a function that calls other hooks. It returns what the component needs.
function useLocalStorage(key: string, initial: string) {
  const [value, setValue] = useState(() => window.localStorage.getItem(key) ?? initial);   // lazy init: read once
  useEffect(() => {
    window.localStorage.setItem(key, value);                                                 // sync after each change
  }, [key, value]);
  return [value, setValue] as const;
}

function useDebouncedValue<T>(value: T, delayMs: number): T {
  const [debounced, setDebounced] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delayMs);
    return () => clearTimeout(id);                                                           // a new value restarts the wait
  }, [value, delayMs]);
  return debounced;
}

function SearchBox({ name }: { name: string }) {
  const [query, setQuery] = useLocalStorage('last-query', '');
  const settled = useDebouncedValue(query, 30);
  return (
    <div>
      <input aria-label={name} value={query} onChange={(e) => setQuery(e.target.value)} />
      <p data-testid={`${name}-settled`}>{settled}</p>
    </div>
  );
}

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
const settled = (name: string) => screen.getByTestId(`${name}-settled`).textContent;

const first = render(<SearchBox name="box" />);
for (const text of ['n', 'no', 'note']) fireEvent.change(screen.getByLabelText('box'), { target: { value: text } });
console.log('right after typing, settled =', JSON.stringify(settled('box')));
await act(async () => { await sleep(60); });
console.log('after the pause, settled =', JSON.stringify(settled('box')));
console.log('localStorage:', window.localStorage.getItem('last-query'));
first.unmount();

render(<SearchBox name="again" />);                         // a new mount reads the saved value
console.log('after a new mount the field holds:', (screen.getByLabelText('again') as HTMLInputElement).value);
```

```text
right after typing, settled = ""
after the pause, settled = "note"
localStorage: note
after a new mount the field holds: note
```

### Разбор

- Хук — обычная функция, которая вызывает другие хуки. Она возвращает то, что нужно компоненту: пару `[value, setValue]` (с `as const`, чтобы сохранить тип кортежа) или значение. Каждый вызов хука в компоненте создаёт собственное состояние: общим у двух компонентов оно не становится.
- `useLocalStorage` читает хранилище **один раз** (ленивая инициализация `useState(() => …)`), а эффект записывает значение после каждого изменения. Новый монтаж «`again`» поэтому сразу получил `note`.
- `useDebouncedValue` ждёт паузы: сразу после ввода «settled» пуст, через 60 мс в поле значение `note`. Cleanup эффекта отменяет прежний таймер, и три быстрых нажатия дают одно обновление.
- Хуки вызываются на верхнем уровне компонента или другого хука, в одном и том же порядке при каждой отрисовке: иначе React перепутает состояния. Имя с префиксом `use` позволяет линтеру проверять эти правила.
- Хуки не делают общим **состояние**, они делают общей **логику**.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| логика с состоянием или эффектом повторяется в нескольких компонентах | пользовательский хук | копирование кода |
| чистая вспомогательная функция без хуков | обычная функция (`formatPrice`) | хук с префиксом `use` |
| нужно общее состояние для нескольких компонентов | подъём состояния, контекст, хранилище ([Zustand](../../libraries/zustand/overview.ru.md)) | хук (состояние у каждого своё) |
| подписка на внешний источник (размер окна, онлайн-статус) | хук на `useSyncExternalStore` | `useEffect` + `useState` вручную |
| загрузка данных | хук библиотеки ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) | собственный `useFetch` без кэша и отмены |

Сравнение с аналогами: Хуки заменили `mixin` и компоненты высшего порядка (HOC): логика переиспользуется без обёрток в дереве. В Angular аналоги — сервисы и внедрение зависимостей ([Angular](../../../angular/overview.ru.md)); в Vue — composable-функции. Свои хуки стоит заводить, когда логика повторилась, а не заранее. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если вызвать `useLocalStorage` внутри `if`?
2. Как изменится вывод, если убрать `return () => clearTimeout(id)` из `useDebouncedValue`?
3. Будут ли два компонента `<SearchBox>` на одной странице видеть один и тот же `query`?

<details>
<summary>Ответы</summary>

1. Порядок хуков изменится между отрисовками, и React перепутает состояния или выдаст ошибку; правила хуков требуют вызова на верхнем уровне. Условие нужно ставить внутри хука.
2. Таймер каждого ввода сработает: компонент получит три обновления (`n`, `no`, `note`) вместо одного. Итог тот же, но лишние отрисовки; при разных задержках устаревшее значение могло бы прийти последним.
3. Нет: у каждого компонента своё состояние `query`. Но записывают они в один ключ `localStorage`, поэтому при следующем монтировании увидят то, что сохранил последний.

</details>

## Ошибки новичка

- ❌ Ждать, что два компонента разделят состояние хука → ✅ поднять его или взять хранилище.
- ❌ Помощник без хуков с именем `useFormat` → ✅ `format`.
- ❌ Вызывать хук в обработчике события → ✅ вызвать в компоненте и использовать результат в обработчике.

## Итоги

- Пользовательский хук — функция с префиксом `use`, вызывающая другие хуки; она выносит логику с состоянием и эффектами.
- Хуки вызывают на верхнем уровне компонента или хука, в одном порядке при каждой отрисовке.
- Каждый вызов хука создаёт собственное состояние: делятся логикой, а не данными.
- Ленивая инициализация `useState(() => …)` выполняется один раз; эффект с cleanup управляет внешними ресурсами.
- Чистая функция без хуков остаётся обычной функцией.

**Дальше:** как проверять компоненты и хуки автоматически — в [модуле 10](../10-testing/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: повторное использование логики в собственных хуках](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [React: правила хуков](https://react.dev/reference/rules/rules-of-hooks)
- [React: useSyncExternalStore](https://react.dev/reference/react/useSyncExternalStore)
