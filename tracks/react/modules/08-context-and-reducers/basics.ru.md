---
title: "Context и редьюсеры: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 08-context-and-reducers
part: 2
tags: [react, context, use-reducer, state-management, hooks]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Context и редьюсеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние и события](../03-state-and-events/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Состояние из [модуля 03](../03-state-and-events/basics.ru.md) хорошо подходит для одного компонента или пары соседей. Корзина интернет-магазина нужна сразу значку, списку и странице оформления, а правил её изменения много. К концу модуля читатель умеет:

- собирать логику обновления в редьюсер (`useReducer`) и отправлять действия через `dispatch`;
- передавать значение вглубь дерева через контекст (`createContext`, `useContext`);
- оформлять доступ в виде собственного хука, который проверяет наличие провайдера.

## Модель: касса и вывеска

**Редьюсер** — касса, в которой правила подсчёта записаны один раз: покупатель (компонент) говорит, что хочет (действие `add`), а касса по правилам выдаёт новый чек (новое состояние). Редьюсер — чистая функция `(состояние, действие) → новое состояние`: без запросов, таймеров и изменения аргументов. **Контекст** — вывеска, видная всему залу: значение, положенное провайдером, может прочитать любой компонент внутри него без передачи через промежуточные свойства. Комбинация «редьюсер + контекст» даёт небольшое глобальное хранилище.

```mermaid
flowchart TD
  P["CartProvider: useReducer"] -->|"context: lines, dispatch"| B[Badge]
  P --> S[Shelf]
  P --> L[Lines]
  S -- "dispatch(add)" --> P
```

## useReducer

```tsx
type State = { count: number };
type Action = { type: 'inc' } | { type: 'add'; by: number };

function reducer(state: State, action: Action): State {
  switch (action.type) {
    case 'inc': return { count: state.count + 1 };
    case 'add': return { count: state.count + action.by };
  }
}

function Counter() {
  const [state, dispatch] = useReducer(reducer, { count: 0 });
  return <button onClick={() => dispatch({ type: 'inc' })}>{state.count}</button>;
}
```

`dispatch` отправляет action; React вызывает редьюсер с текущим состоянием и рендерит с результатом. Объединённый тип actions позволяет TypeScript проверить каждую ветку.

```tsx
dispatch({ type: 'inc' }); dispatch({ type: 'inc' }); dispatch({ type: 'inc' });
console.log(state.count);   // 0: the current render still has the old state
// next screen: 3, one render
```

## Context

```tsx
const Theme = createContext('light');

function Label() {
  return <b>{useContext(Theme)}</b>;
}

<>
  <Label />
  <Theme value="dark">
    <Label />
    <Theme value="blue"><Label /></Theme>
  </Theme>
</>
// <b>light</b><b>dark</b><b>blue</b>
```

`createContext(default)` создаёт его, провайдер задаёт значение для поддерева, `useContext` читает ближайший. С React 19 провайдером служит сам context (`<Theme value=...>`); `Theme.Provider` — прежняя форма.

## Сценарий: корзина на редьюсере и контексте

Корзину читают три компонента (значок, список, полка), и «поднимать состояние» через промежуточные свойства неудобно. Логика обновления собрана в редьюсере, а доступ — через контекст ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { createContext, useContext, useReducer, type Dispatch, type ReactNode } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

interface Line { sku: string; qty: number }
type Action =
  | { type: 'add'; sku: string }
  | { type: 'remove'; sku: string }
  | { type: 'clear' };

// The reducer is a pure function: (state, action) => new state
function cartReducer(lines: Line[], action: Action): Line[] {
  switch (action.type) {
    case 'add':
      return lines.some((l) => l.sku === action.sku)
        ? lines.map((l) => (l.sku === action.sku ? { ...l, qty: l.qty + 1 } : l))
        : [...lines, { sku: action.sku, qty: 1 }];
    case 'remove':
      return lines.filter((l) => l.sku !== action.sku);
    case 'clear':
      return [];
  }
}

const CartContext = createContext<{ lines: Line[]; dispatch: Dispatch<Action> } | null>(null);

function CartProvider({ children }: { children: ReactNode }) {
  const [lines, dispatch] = useReducer(cartReducer, []);
  return <CartContext value={{ lines, dispatch }}>{children}</CartContext>;
}

// A hook that fails loudly when the provider is missing, instead of silently using a default
function useCart() {
  const cart = useContext(CartContext);
  if (!cart) throw new Error('useCart must be used inside <CartProvider>');
  return cart;
}

function Badge() {
  const { lines } = useCart();
  return <span data-testid="badge">{lines.reduce((sum, l) => sum + l.qty, 0)}</span>;
}

function Shelf() {
  const { dispatch } = useCart();
  return (
    <div>
      {['pen', 'ruler'].map((sku) => <button key={sku} onClick={() => dispatch({ type: 'add', sku })}>add {sku}</button>)}
      <button onClick={() => dispatch({ type: 'clear' })}>clear</button>
    </div>
  );
}

function Lines() {
  const { lines } = useCart();
  return <p data-testid="lines">{lines.map((l) => `${l.sku} x${l.qty}`).join(', ') || 'empty'}</p>;
}

render(<CartProvider><Badge /><Shelf /><Lines /></CartProvider>);
const view = () => console.log(`badge=${screen.getByTestId('badge').textContent}, lines: ${screen.getByTestId('lines').textContent}`);
view();
for (const name of ['add pen', 'add pen', 'add ruler']) fireEvent.click(screen.getByText(name));
view();
fireEvent.click(screen.getByText('clear'));
view();

// Using the hook outside the provider
const spy = console.error; console.error = () => {};        // React logs the error; keep the output short
try { render(<Badge />); } catch (e) { console.log('without provider:', (e as Error).message); }
console.error = spy;
```

```text
badge=0, lines: empty
badge=3, lines: pen x2, ruler x1
badge=0, lines: empty
without provider: useCart must be used inside <CartProvider>
```

### Разбор

- Редьюсер `cartReducer` — чистая функция «старое состояние + действие → новое состояние». Все правила изменения корзины находятся в одном месте, а компоненты только отправляют действия (`dispatch({ type: 'add', sku })`): их проще читать и тестировать, чем россыпь `setState`.
- Три клика (`pen`, `pen`, `ruler`) дали состояние `pen x2, ruler x1` и значок `3`: повторный `add` увеличил `qty` существующей строки, а не добавил дубликат. `clear` вернул пустую корзину.
- `CartProvider` кладёт `{ lines, dispatch }` в контекст, `useContext` в хуке `useCart` достаёт ближайшее значение. Компоненты `Badge`, `Shelf`, `Lines` не получают свойств и всё же видят одну корзину.
- Хук `useCart` бросает ошибку, если провайдера нет: без неё компонент молча работал бы с `null` или значением по умолчанию. В выводе виден текст ошибки при использовании вне провайдера.
- Все потребители контекста перерисовываются при любом изменении его значения: для больших объёмов состояния контекст разбивают или берут библиотеку ([Zustand](../../libraries/zustand/overview.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| много связанных переходов состояния | `useReducer` | много `useState` |
| значение нужно далеко вниз по дереву (тема, пользователь, язык) | контекст | цепочка свойств через десять компонентов |
| часто меняющееся общее состояние большого размера | библиотека ([Zustand](../../libraries/zustand/overview.ru.md), [Redux](../../libraries/redux/overview.ru.md)) | один большой контекст |
| значение нужно соседу | подъём состояния и свойства ([модуль 02](../02-props-and-composition/basics.ru.md)) | контекст (избыточно) |
| данные с сервера | библиотека ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) | редьюсер с запросами |

Сравнение с аналогами: `useReducer` по смыслу близок к Redux, но локален в компоненте; контекст — это не менеджер состояния, а способ **доставки** значения, и любое изменение значения перерисовывает всех потребителей. В Angular для той же роли служат сервисы и внедрение зависимостей ([Angular](../../../angular/overview.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет сценарий, если в `add` вместо `map` изменить `l.qty += 1` на месте?
2. Что вернёт `useContext(CartContext)`, если провайдера нет и `createContext(null)`?
3. Почему запрос к серверу не кладут в редьюсер?

<details>
<summary>Ответы</summary>

1. Редьюсер изменит старое состояние, а React сравнивает ссылки: в строгом режиме разработки редьюсер вызывается дважды, и `qty` вырастет на 2; кроме того, возможны пропущенные обновления. Редьюсер должен возвращать новые объекты.
2. `null`: поэтому хук `useCart` проверяет это значение и бросает понятную ошибку.
3. Редьюсер должен быть чистой функцией: React может вызвать его повторно, а побочный эффект выполнился бы дважды. Запрос выполняют в обработчике или эффекте, а редьюсеру передают результат действием.

</details>

## Ошибки новичка

- ❌ Изменять `state` внутри редьюсера → ✅ возвращать новый объект.
- ❌ Запрос или таймер внутри редьюсера → ✅ в обработчике или эффекте.
- ❌ Забыть провайдер и молча получить значение по умолчанию → ✅ хук с проверкой.
- ❌ Context вместо одного prop → ✅ передать prop.

## Итоги

- `useReducer(reducer, initial)` даёт состояние и `dispatch`; редьюсер — чистая функция, возвращающая новое состояние.
- Действия описывают, **что произошло**; правила изменения собраны в одном месте.
- Контекст (`createContext`, провайдер, `useContext`) доставляет значение вглубь без цепочки свойств.
- Доступ оформляют хуком, который бросает ошибку, если провайдера нет.
- Любое изменение значения контекста перерисовывает всех потребителей; для частых обновлений берут другие решения.

**Дальше:** как выносить такую логику в собственные хуки и переиспользовать её — в [модуле 09](../09-custom-hooks/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: useReducer](https://react.dev/reference/react/useReducer)
- [React: createContext](https://react.dev/reference/react/createContext)
- [React: useContext](https://react.dev/reference/react/useContext)
- [React: передача данных вглубь через context](https://react.dev/learn/passing-data-deeply-with-context)
