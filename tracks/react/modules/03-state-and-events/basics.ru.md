---
title: "Состояние и события: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 03-state-and-events
part: 1
tags: [react, state, use-state, events, hooks]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Состояние и события: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [props и композиция](../02-props-and-composition/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Компоненты из [модуля 02](../02-props-and-composition/basics.ru.md) показывали данные, которые передал родитель. Интерфейсу также нужна собственная память: введённый текст, число в корзине, открытое меню. К концу модуля читатель умеет:

- хранить значения между отрисовками через `useState` и понимать, почему обычная переменная не подходит;
- обрабатывать события: передавать функцию, останавливать всплытие, отменять действие браузера по умолчанию;
- объяснять, что состояние — снимок на момент отрисовки, и обновлять его без мутаций.

## Модель: тетрадь и фотографии

Компонент вызывается заново при каждой отрисовке, поэтому обычные переменные в нём «забываются». **Состояние** (state) — память, которой управляет React: он хранит значение отдельно от вызовов функции. Каждая отрисовка получает **снимок** состояния, как фотографию: внутри одной отрисовки (и всех её обработчиков) значение не меняется. Вызов сеттера не меняет переменную, а ставит в очередь новую отрисовку с новым снимком. Несколько вызовов подряд React объединяет в одну отрисовку (**пакетная обработка**). **Событие** (клик, ввод) — сообщение от браузера: React вызывает переданный обработчик.

```mermaid
sequenceDiagram
  participant U as User
  participant H as Handler
  participant R as React
  U->>H: click
  H->>R: setCount(c => c + 1), three times
  R->>R: queue the updates
  R->>R: one render with the new snapshot
  R-->>U: the new screen
```

## Почему переменной недостаточно

```tsx
function Local() {
  let n = 0;
  return <button onClick={() => { n++; }}>{n}</button>;   // the screen stays 0
}
```

Переменная создаётся заново при каждом рендере, а её изменение не заставляет React рендерить.

## useState

```tsx
function Counter() {
  const [n, setN] = useState(0);
  return <button onClick={() => setN(n + 1)}>{n}</button>;
}
```

`useState(0)` даёт пару: значение для этого рендера и функцию установки. Её вызов планирует рендер, в котором значение уже новое. У каждого экземпляра компонента своё состояние. Хуки вроде `useState` вызывают только на верхнем уровне компонента.

## Обработчики событий

Передавайте функцию, а не вызывайте её.

```tsx
<button onClick={log.push('called during render')}>p</button>
// the function runs while rendering, and React reports:
// Expected `onClick` listener to be a function, instead got a value of `number` type.
```

Событие идёт от цели вверх к предкам (все события React всплывают, кроме `onScroll`). `stopPropagation` останавливает его, а `onClickCapture` срабатывает на пути вниз.

```tsx
<div onClick={() => log.push('div')}>
  <button onClick={() => log.push('button')}>p</button>
  <button onClick={e => { e.stopPropagation(); log.push('stopped'); }}>s</button>
</div>
// click p, then s:  button,div,stopped

<div onClickCapture={() => log.push('capture div')}>
  <button onClick={() => log.push('button')}>p</button>
</div>
// click:  capture div,button
```

## Форма

```tsx
function NameForm() {
  const [name, setName] = useState('');
  const [sent, setSent] = useState('');

  function submit(e: SubmitEvent<HTMLFormElement>) {   // SubmitEvent from 'react'
    e.preventDefault();                                // no page reload
    setSent(name);
  }

  return (
    <form onSubmit={submit}>
      <input value={name} onChange={e => setName(e.target.value)} />
      <button>ok</button>
      <p>{sent}</p>
    </form>
  );
}
```

`preventDefault` отменяет собственную реакцию браузера. `value` вместе с `onChange` делает поле управляемым состоянием.

## Ошибки новичка

- ❌ `onClick={save()}` → ✅ `onClick={save}`.
- ❌ Локальная переменная для данных на экране → ✅ состояние.
- ❌ Забыть `preventDefault` при отправке → ✅ иначе страница перезагрузится.
- ❌ Читать новое значение сразу после установки → ✅ сначала вычислите его в переменную.

## Сценарий: счётчик и список корзины

Два типичных заблуждения о состоянии: «`setCount(count + 1)` три раза даст +3» и «можно изменить массив на месте». Код запускается с `jsdom` ([подготовка](../02-props-and-composition/basics.ru.md)); массив `renders` считает вызовы функции компонента.

```tsx
import './setup';                       // jsdom, see module 02
import { useState } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

const renders: string[] = [];

function Cart() {
  const [count, setCount] = useState(0);
  const [items, setItems] = useState<string[]>([]);
  renders.push(`render count=${count} items=${items.length}`);

  function addThreeWrong() {
    // every call sees the same snapshot: count is 0 in all three
    setCount(count + 1);
    setCount(count + 1);
    setCount(count + 1);
  }
  function addThree() {
    // the updater receives the latest pending value
    setCount((c) => c + 1);
    setCount((c) => c + 1);
    setCount((c) => c + 1);
  }
  function addItemMutating() {
    items.push('pen');                 // same array: React sees no change
    setItems(items);
  }
  function addItem() {
    setItems([...items, 'pen']);       // a new array: React renders
  }

  return (
    <div>
      <output>{count}</output>
      <button onClick={addThreeWrong}>wrong +3</button>
      <button onClick={addThree}>+3</button>
      <button onClick={addItemMutating}>mutate</button>
      <button onClick={addItem}>add item</button>
      <ul>{items.map((item, i) => <li key={i}>{item}</li>)}</ul>
    </div>
  );
}

render(<Cart />);
const state = () => `count=${screen.getByRole('status').textContent}, list items=${document.querySelectorAll('li').length}`;
const click = (name: string) => { renders.length = 0; fireEvent.click(screen.getByText(name)); console.log(`${name.padEnd(9)} -> ${state()} | renders: ${renders.length}`); };

click('wrong +3');
click('+3');
click('mutate');       // the array changed but the screen did not
click('add item');     // the screen shows the earlier mutation too
```

```text
wrong +3  -> count=1, list items=0 | renders: 1
+3        -> count=4, list items=0 | renders: 1
mutate    -> count=4, list items=0 | renders: 1
add item  -> count=4, list items=2 | renders: 1
```

### Разбор

- **Состояние — снимок.** В обработчике `addThreeWrong` переменная `count` равна 0 во всех трёх вызовах, поэтому `setCount(count + 1)` трижды ставит 1: счётчик вырос на 1. Колбэк `setCount((c) => c + 1)` получает последнее значение из очереди, и три вызова дали +3 (1 → 4).
- Три вызова сеттеров в одном обработчике приводят к **одной** отрисовке (пакетная обработка, batching): `renders: 1`.
- `items.push('pen')` меняет массив на месте, а `setItems(items)` передаёт ту же ссылку: React сравнивает значения по ссылке и считает, что ничего не изменилось. Функцию компонента он вызвал один раз, но экран (список `li`) остался пустым. Состояние при этом уже испорчено: следующий `setItems([...items, 'pen'])` скопировал массив вместе с «лишним» элементом, и на экране два.
- Правило: состояние не изменяют, а заменяют новым значением (новый массив, новый объект).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| значение, которое показывается на экране и меняется | `useState` | обычная переменная, поле объекта |
| значение выводится из других данных (сумма, фильтр) | вычислить при отрисовке | отдельное состояние (рассинхронизируется) |
| значение не влияет на экран (таймер, предыдущее) | `useRef` ([модуль 07](../07-refs-and-dom/basics.ru.md)) | `useState` (лишние отрисовки) |
| много связанных переходов | `useReducer` ([модуль 08](../08-context-and-reducers/basics.ru.md)) | много `useState` |
| состояние нужно многим компонентам | подъём состояния, контекст, библиотека | копии в каждом |

Сравнение с аналогами: `useState` проще `useReducer`, пока логика обновления короткая. Состояние в компоненте локально и сбрасывается при удалении компонента; состояние сервера (данные с API) лучше держать в специальных библиотеках ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)), общее клиентское — в [Zustand](../../libraries/zustand/overview.ru.md) или [Redux](../../libraries/redux/overview.ru.md). Обработчики событий DOM работают иначе: React использует собственные «синтетические» события и делегирование ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.ru.md)).

## Попробуйте сами

1. Что покажет счётчик после `addThree`, если вызвать его дважды подряд (два клика)?
2. Почему `onClick={addThree()}` ломает компонент?
3. Как заменить в состоянии-объекте `{ name, qty }` только `qty`, не потеряв `name`?

<details>
<summary>Ответы</summary>

1. Шесть: каждый клик ставит три функции-обновления, они применяются к последнему значению (0 → 3 → 6).
2. Функция вызывается во время отрисовки, а не по клику; она сразу ставит обновление и запускает новую отрисовку, возникает цикл («Too many re-renders»). Нужно передать саму функцию: `onClick={addThree}`.
3. Скопировать объект: `setItem({ ...item, qty: item.qty + 1 })`; изменять `item.qty` на месте нельзя.

</details>

## Итоги

- Обычная переменная не переживает отрисовку; значения, влияющие на экран, хранятся в `useState`.
- Состояние — снимок: в пределах одной отрисовки значение не меняется, сеттер ставит следующую отрисовку.
- Для обновления по предыдущему значению используют функцию `setX((x) => …)`.
- Состояние заменяют новым значением (копии массивов и объектов), а не изменяют на месте.
- В обработчик передают функцию, а не её вызов; `preventDefault` отменяет действие браузера, `stopPropagation` останавливает всплытие.

**Дальше:** как отрисовывать списки так, чтобы React не путал элементы, — в [модуле 04](../04-lists-and-keys/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: useState](https://react.dev/reference/react/useState)
- [React: реакция на события](https://react.dev/learn/responding-to-events)
- [React: состояние как снимок](https://react.dev/learn/state-as-a-snapshot)
- [React: сохранение и сброс состояния](https://react.dev/learn/preserving-and-resetting-state)
