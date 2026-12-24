---
title: "Props and composition: basics"
lang: en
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

# Props and composition: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [components and JSX](../01-components-and-jsx/overview.en.md) · **Time:** ~2 h

## What this module is about

The component from [module 01](../01-components-and-jsx/basics.en.md) so far showed the same data. Real components receive data and adapt to it. By the end of the module the reader can:

- pass data with props, set default values and types;
- accept content through `children` and other "slot" props;
- build the "data down, events up" flow and lift state to a common parent.

## The model: a construction kit

Props are the parameters of a component function: the parent passes them and the component only reads. A component is a kit part with sockets. One socket is an ordinary value (`name`, `price`), another a callback function (`onChange`) and a third content (`children`, `actions`). **Composition** is assembling an interface by nesting components, more flexible than inheritance and flags. The data flow is one-way: the parent hands values down and the child reports events up by calling a callback. When two components need the same data it is stored in the closest common parent (**lifting state up**).

```mermaid
flowchart TD
  P["ProductCard: state quantity"] -->|value, onChange| Q[QuantityPicker]
  P -->|price, quantity| T[Total]
  Q -.->|onChange: event up| P
```

## Props are the arguments of a component

```tsx
function Avatar({ name, size = 40 }: { name: string; size?: number }) {
  return <img alt={name} width={size} />;
}

<Avatar name="Ann" />                     // <img alt="Ann" width="40"/>
<Avatar name="Bob" size={undefined} />    // <img alt="Bob" width="40"/>
<Avatar name="Eve" size={null} />         // <img alt="Eve"/>   (a type error in TypeScript)
```

A component receives one object, usually destructured right in the parameter list. A prop written without a value (`<input disabled />`) is `true`.

## Types

```tsx
function Avatar({ name }: { name: string; size?: number }) { return <img alt={name} />; }

<Avatar />                       // error TS2741: Property 'name' is missing
<Avatar name="x" colour="red" /> // error TS2322: Property 'colour' does not exist
<Avatar name={5} />              // error TS2322: Type 'number' is not assignable to type 'string'
```

TypeScript checks the call site: a missing, unknown or wrongly typed prop is a compile error. Types disappear at run time, so data from outside still has to be validated.

## children

Whatever stands between the opening and closing tags arrives as the `children` prop. Any other prop may hold elements too:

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

## Data down, events up

```tsx
function Child({ value, onIncrement }: { value: number; onIncrement: () => void }) {
  return <button onClick={onIncrement}>{value}</button>;
}

function Parent() {
  const [v, setV] = useState(0);          // state lives in the common parent
  return <><Child value={v} onIncrement={() => setV(x => x + 1)} /><p>{v}</p></>;
}
```

The child owns nothing: it shows `value` and calls `onIncrement`. When two components need the same data, move it to their closest common parent ("lifting state up").

## Beginner mistakes

- ❌ `props.title = 'x'` → ✅ props are read-only; ask the owner to change the data.
- ❌ `onClick={onSave()}` → ✅ `onClick={onSave}` or `onClick={() => onSave(id)}`.
- ❌ One component with ten boolean flags → ✅ pass content or write several components.
- ❌ Expecting a default for `null` → ✅ defaults cover only `undefined`.

## Preparation: a DOM to run the examples

Examples with events run in Node so they need a DOM. `jsdom` provides it. The installation and the `setup.ts` file (it is imported on the first line of an example):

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

`tsconfig.json` needs the option `"jsx": "react-jsx"`; an example runs with `npx tsx main.tsx`.

## A scenario: a product card with a quantity

A product card consists of a `Card` container, a quantity picker and a total. The picker and the total depend on one number so it is stored in their common parent.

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

### Walkthrough

- `Card` does not know what is inside: the title comes via the `title` prop, the body as `children` and the buttons via the `actions` prop. This is how components are assembled from parts (composition) without dozens of flags.
- `QuantityPicker` owns nothing: it shows `value` and reports a wish to change it through `onChange`. The `-` button computes `Math.max(min, value - 1)` so after three clicks the quantity is 1 and not −2; the default `min = 1` works when the prop is not passed.
- The `quantity` state lives in `ProductCard`, the closest common parent of `QuantityPicker` and `Total`. Data goes down through props and events go up through a callback. That is why the total changes with the quantity: 3 × 4.50 = 13.50.
- Props are read-only: the component does not change `value` but asks the parent.
- The final markup shows how `children` and `actions` took their places.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a component that shows different data | props | constants inside the component |
| a container with arbitrary content (a card, a dialog) | `children` and slot props | flags `hasHeader`, `hasFooter` |
| two components depend on one value | lifting state to a common parent | duplicated state |
| data needed deep in the tree | context ([module 08](../08-context-and-reducers/basics.en.md)) | passing through ten levels |
| validating the shape of external data | a validator (zod etc.) | TypeScript types alone (they vanish at run time) |

Comparison with analogues: Composition through `children` replaces class inheritance: React does not recommend making components inherit from each other. Upward callbacks resemble `EventEmitter` events ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.en.md)) but go explicitly along the component tree. For state shared by the whole app there are context and libraries ([Zustand](../../libraries/zustand/overview.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the scenario show if `Math.max` is removed from `QuantityPicker`?
2. What happens if `onChange={setQuantity(2)}` is passed?
3. Why does `size={null}` not take the default value?

<details>
<summary>Answers</summary>

1. The third click on `-` gives 0, then −1 and a negative total: the minimum is checked nowhere.
2. `setQuantity(2)` runs during rendering (not on an event), triggers a new render and an infinite loop; a function is needed: `onChange={setQuantity}` or `() => setQuantity(2)`.
3. Defaults are substituted only for `undefined`; `null` is an explicit value.

</details>

## Summary

- Props are the arguments of a component and read-only; defaults are set in destructuring and apply only to `undefined`.
- `children` and props holding elements let containers be assembled without flags.
- Data goes down through props and events go up through callbacks.
- Shared state is kept in the closest common parent.
- TypeScript types check calls at build time but run-time validation is needed at the border with external data.

**Next:** how a component remembers values between renders and what happens on a click — in [module 03](../03-state-and-events/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: passing props to a component](https://react.dev/learn/passing-props-to-a-component)
- [React: thinking in React](https://react.dev/learn/thinking-in-react)
- [React: sharing state between components](https://react.dev/learn/sharing-state-between-components)
