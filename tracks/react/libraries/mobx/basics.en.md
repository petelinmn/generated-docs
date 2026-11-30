---
title: "MobX: basics"
lang: en
track: react
kind: library
doc: basics
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state](../../modules/03-state-and-events/basics.en.md), JavaScript classes · **Time:** ~3 h

## Why it matters

MobX makes ordinary objects **observable**: whoever reads a value is subscribed to it automatically and updates when it changes. No hand-written selectors or dependency lists.

Concepts: `observable` is data; `computed` is derived from it; `action` changes it; a reaction is a side effect, including rendering a component.

```mermaid
flowchart LR
  A["action"] --> O["observable"]
  O --> C["computed"]
  O --> R["reaction / observer"]
  C --> R
```

## Install and the first store

```bash
npm install mobx mobx-react-lite
```

```ts
import { autorun, makeAutoObservable, runInAction } from 'mobx';

class Cart {
  items: { title: string; price: number; qty: number }[] = [];
  constructor() { makeAutoObservable(this); }
  get total() { return this.items.reduce((s, i) => s + i.price * i.qty, 0); }
  add(title: string, price: number) { this.items.push({ title, price, qty: 1 }); }
}

const cart = new Cart();
const dispose = autorun(() => console.log('total', cart.total));
cart.add('pen', 2);
runInAction(() => { cart.items[0].qty = 3; });
runInAction(() => { cart.items[0].title = 'ink'; });
runInAction(() => { cart.add('a', 1); cart.add('b', 1); });
dispose();
cart.add('c', 100);
console.log('after dispose', cart.total);
```

```text
total 0
total 2
total 6
total 8
after dispose 108
```

- `makeAutoObservable` turns fields into observables, getters into computeds, methods into actions.
- `autorun` runs at once and again when what it read changes.
- Changing `title` printed nothing: `total` does not read it.
- Two changes in one action produced **one** run (`8`, not `7` then `8`).
- After `dispose` the reaction is off.

## React

Wrap a component in `observer` and it re-renders when what it read changes:

```tsx
import { observer } from 'mobx-react-lite';

const cart = new Cart();
const Total = observer(() => <p>total {cart.total}</p>);

function App() {
  return <><Total /><button onClick={() => cart.add('x', 5)}>add</button></>;
}
```

After a click only `Total` updates: `App` reads no data and does not re-render. A component **without** `observer` keeps showing the old value.

## Beginner mistakes

- ❌ Forgetting `observer` → ✅ wrap every component that reads observables.
- ❌ Changing data outside an action → ✅ store methods or `runInAction`.
- ❌ Never calling the `autorun` disposer → ✅ call it on cleanup.

## Related materials

- [Redux Toolkit](../redux/overview.en.md)
- [Effects and cleanup](../../modules/06-effects/overview.en.md)

## Sources

- [MobX API](https://mobx.js.org/api.html)
- [React integration](https://mobx.js.org/react-integration.html)
