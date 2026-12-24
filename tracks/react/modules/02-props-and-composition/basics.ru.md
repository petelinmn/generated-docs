---
title: "Props и композиция: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 02-props-and-composition
part: 1
tags: [react, props, composition, children, typescript]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Props и композиция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компоненты и JSX](../01-components-and-jsx/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Компонент из [модуля 01](../01-components-and-jsx/basics.ru.md) пока показывал одни и те же данные. Реальные компоненты получают данные и подстраиваются под них. К концу модуля читатель умеет:

- передавать данные свойствами (props), задавать значения по умолчанию и типы;
- принимать содержимое через `children` и другие свойства-«слоты»;
- строить поток «данные вниз, события вверх» и поднимать состояние к общему родителю.

## Модель: конструктор

Свойства (props) — параметры функции-компонента: родитель передаёт их, компонент только читает. Компонент — деталь конструктора с разъёмами. Один разъём — обычное значение (`name`, `price`), другой — функция-колбэк (`onChange`), третий — содержимое (`children`, `actions`). **Композиция** — сборка интерфейса вложением компонентов, гибче, чем наследование и флаги. Поток данных односторонний: родитель отдаёт значения вниз, ребёнок сообщает о событиях вверх вызовом колбэка. Когда двум компонентам нужны одни и те же данные, их хранят в ближайшем общем родителе (**подъём состояния**, lifting state up).

```mermaid
flowchart TD
  P["ProductCard: state quantity"] -->|value, onChange| Q[QuantityPicker]
  P -->|price, quantity| T[Total]
  Q -.->|onChange: event up| P
```

## Props — аргументы компонента

```tsx
function Avatar({ name, size = 40 }: { name: string; size?: number }) {
  return <img alt={name} width={size} />;
}

<Avatar name="Ann" />                     // <img alt="Ann" width="40"/>
<Avatar name="Bob" size={undefined} />    // <img alt="Bob" width="40"/>
<Avatar name="Eve" size={null} />         // <img alt="Eve"/>   (a type error in TypeScript)
```

Компонент получает один объект, который обычно деструктурируют прямо в списке параметров. Prop, записанный без значения (`<input disabled />`), равен `true`.

## Типы

```tsx
function Avatar({ name }: { name: string; size?: number }) { return <img alt={name} />; }

<Avatar />                       // error TS2741: Property 'name' is missing
<Avatar name="x" colour="red" /> // error TS2322: Property 'colour' does not exist
<Avatar name={5} />              // error TS2322: Type 'number' is not assignable to type 'string'
```

TypeScript проверяет место вызова: пропущенный, неизвестный или неверно типизированный prop — ошибка компиляции. Во время выполнения типов нет, поэтому данные извне всё равно нужно проверять.

## children

Всё, что стоит между открывающим и закрывающим тегами, приходит в prop `children`. Элементы может нести и любой другой prop:

```tsx
function Card({ title, actions, children }: { title: string; actions?: ReactNode; children: ReactNode }) {
  return (
    <section>
      <h2>{title}</h2>
      {children}
      {actions && <footer>{actions}</footer>}
    </section>
  );
}

<Card title="T" actions={<Button>OK</Button>}><p>Body</p></Card>
// <section><h2>T</h2><p>Body</p><footer><button type="button" class="btn plain">OK</button></footer></section>
```

## Данные вниз, события вверх

```tsx
function Child({ value, onIncrement }: { value: number; onIncrement: () => void }) {
  return <button onClick={onIncrement}>{value}</button>;
}

function Parent() {
  const [v, setV] = useState(0);          // state lives in the common parent
  return <><Child value={v} onIncrement={() => setV(x => x + 1)} /><p>{v}</p></>;
}
```

Потомок ничем не владеет: показывает `value` и вызывает `onIncrement`. Когда двум компонентам нужны одни данные, их переносят в ближайшего общего родителя («подъём состояния»).

## Ошибки новичка

- ❌ `props.title = 'x'` → ✅ props только для чтения; попросите владельца изменить данные.
- ❌ `onClick={onSave()}` → ✅ `onClick={onSave}` или `onClick={() => onSave(id)}`.
- ❌ Один компонент с десятью булевыми флагами → ✅ передавайте содержимое или напишите несколько компонентов.
- ❌ Ждать значение по умолчанию для `null` → ✅ оно подставляется только вместо `undefined`.

## Подготовка: DOM для запуска примеров

Примеры с событиями запускаются в Node, поэтому им нужен DOM. Его даёт `jsdom`. Установка и файл `setup.ts` (его подключают первой строкой примера):

```bash
npm install react react-dom @testing-library/react @testing-library/dom jsdom tsx typescript
```

```ts
import { JSDOM } from 'jsdom';
const dom = new JSDOM('<!doctype html><html><body></body></html>', { url: 'http://localhost/' });
const g = globalThis as any;
g.window = dom.window; g.document = dom.window.document;
for (const k of ['HTMLElement','Node','Event','MouseEvent','KeyboardEvent','getComputedStyle','MutationObserver','HTMLInputElement','HTMLButtonElement','Element','SVGElement','DocumentFragment']) g[k] = (dom.window as any)[k];
Object.defineProperty(globalThis, 'navigator', { value: dom.window.navigator, configurable: true });
g.IS_REACT_ACT_ENVIRONMENT = true;
```

В `tsconfig.json` нужен параметр `"jsx": "react-jsx"`; пример запускается командой `npx tsx main.tsx`.

## Сценарий: карточка товара с количеством

Карточка товара состоит из контейнера `Card`, переключателя количества и итоговой суммы. Переключатель и сумма зависят от одного числа, поэтому оно хранится в их общем родителе.

```tsx
import './setup';                       // a DOM for the example (jsdom), see "Preparation"
import { useState, type ReactNode } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

// A reusable container: the content and the actions come from outside
function Card({ title, actions, children }: { title: string; actions?: ReactNode; children: ReactNode }) {
  return (
    <section>
      <h2>{title}</h2>
      {children}
      {actions && <footer>{actions}</footer>}
    </section>
  );
}

// A presentational component: shows a value, reports a wish to change it
function QuantityPicker({ value, onChange, min = 1 }: { value: number; onChange: (next: number) => void; min?: number }) {
  return (
    <span>
      <button onClick={() => onChange(Math.max(min, value - 1))}>-</button>
      <output>{value}</output>
      <button onClick={() => onChange(value + 1)}>+</button>
    </span>
  );
}

function Total({ price, quantity }: { price: number; quantity: number }) {
  return <p>Total: ${(price * quantity).toFixed(2)}</p>;
}

// The state lives in the closest common parent of the two components that need it
function ProductCard({ name, price }: { name: string; price: number }) {
  const [quantity, setQuantity] = useState(1);
  return (
    <Card title={name} actions={<button>Add to cart</button>}>
      <QuantityPicker value={quantity} onChange={setQuantity} />
      <Total price={price} quantity={quantity} />
    </Card>
  );
}

render(<ProductCard name="Notebook" price={4.5} />);
const show = () => console.log(screen.getByRole('status').textContent, '|', screen.getByText(/Total/).textContent);
screen.getByRole('status');   // <output> has the role "status"
show();
fireEvent.click(screen.getByText('+'));
fireEvent.click(screen.getByText('+'));
show();
fireEvent.click(screen.getByText('-'));
fireEvent.click(screen.getByText('-'));
fireEvent.click(screen.getByText('-'));          // the minimum is 1: the picker clamps it
show();
console.log(document.body.innerHTML);
```

```text
1 | Total: $4.50
3 | Total: $13.50
1 | Total: $4.50
<div><section><h2>Notebook</h2><span><button>-</button><output>1</output><button>+</button></span><p>Total: $4.50</p><footer><button>Add to cart</button></footer></section></div>
```

### Разбор

- `Card` не знает, что внутри: заголовок передан свойством `title`, тело — как `children`, кнопки — свойством `actions`. Так компоненты собирают из частей (композиция), без десятков флагов.
- `QuantityPicker` ничем не владеет: показывает `value` и сообщает о желании изменить его через `onChange`. Кнопка `-` считает `Math.max(min, value - 1)`, поэтому после трёх нажатий количество равно 1, а не −2; значение по умолчанию `min = 1` действует, если свойство не передано.
- Состояние `quantity` живёт в `ProductCard`, ближайшем общем родителе `QuantityPicker` и `Total`. Данные идут вниз свойствами, события — вверх колбэком. Поэтому сумма меняется вместе с количеством: 3 × 4,50 = 13,50.
- Свойства только для чтения: компонент не меняет `value`, а просит родителя.
- В итоговой разметке видно, как `children` и `actions` встали на свои места.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| компонент, который показывает разные данные | свойства | константы внутри компонента |
| контейнер с произвольным содержимым (карточка, диалог) | `children` и свойства-слоты | флаги `hasHeader`, `hasFooter` |
| два компонента зависят от одного значения | подъём состояния в общего родителя | дублирование состояния |
| данные нужны очень глубоко в дереве | контекст ([модуль 08](../08-context-and-reducers/basics.ru.md)) | передача через десять уровней |
| проверка формы внешних данных | валидатор (zod и др.) | только типы TypeScript (исчезают при запуске) |

Сравнение с аналогами: Композиция через `children` заменяет наследование классов: React не рекомендует делать компоненты наследниками друг друга. Колбэки вверх похожи на события `EventEmitter` ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.ru.md)), но идут по дереву компонентов явно. Для общего состояния на всё приложение есть контекст и библиотеки ([Zustand](../../libraries/zustand/overview.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет сценарий, если в `QuantityPicker` убрать `Math.max`?
2. Что произойдёт, если передать `onChange={setQuantity(2)}`?
3. Почему `size={null}` не берёт значение по умолчанию?

<details>
<summary>Ответы</summary>

1. Третье нажатие на `-` даст 0, затем −1 и отрицательную сумму: минимум нигде не проверяется.
2. `setQuantity(2)` вызовется во время отрисовки (не по событию), вызовет новую отрисовку и бесконечный цикл; нужна функция: `onChange={setQuantity}` или `() => setQuantity(2)`.
3. Значения по умолчанию подставляются только вместо `undefined`; `null` — явное значение.

</details>

## Итоги

- Свойства — аргументы компонента, только для чтения; значения по умолчанию задаются в деструктуризации и действуют только для `undefined`.
- `children` и свойства с элементами позволяют собирать контейнеры без флагов.
- Данные идут вниз свойствами, события — вверх колбэками.
- Общее состояние хранят в ближайшем общем родителе.
- Типы TypeScript проверяют вызовы при сборке, но на границе с внешними данными нужна проверка при запуске.

**Дальше:** как компонент помнит значения между отрисовками и что происходит при клике — в [модуле 03](../03-state-and-events/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: передача props компоненту](https://react.dev/learn/passing-props-to-a-component)
- [React: мышление в стиле React](https://react.dev/learn/thinking-in-react)
- [React: общее состояние компонентов](https://react.dev/learn/sharing-state-between-components)
