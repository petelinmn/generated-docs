---
title: "MobX: advanced"
lang: en
track: react
kind: library
doc: advanced
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `Cart` class comes from [basics](basics.en.md).

## What exactly is tracked

MobX tracks **property reads** while a reaction runs, not variables:

```ts
const store = makeAutoObservable({ user: { name: 'Ann' } });
const log: string[] = [];
const name = store.user.name;                       // read outside any reaction
autorun(() => log.push('d1 ' + name));
autorun(() => log.push('d2 ' + store.user.name));
const user = store.user;
autorun(() => log.push('d3 ' + user.name));
runInAction(() => { store.user.name = 'Ben'; });
runInAction(() => { store.user = { name: 'Cid' }; });
console.log(log);
```

```text
[ 'd1 Ann', 'd2 Ann', 'd3 Ann', 'd2 Ben', 'd3 Ben', 'd2 Cid' ]
```

- `d1` copied the string beforehand and never updates.
- `d3` holds the old object and misses the replacement of `user`.
- `d2` reads the whole chain inside the reaction: only it is reliable.

Dependencies are dynamic: whatever was read in the last run counts. Reads inside `setTimeout` or after `await` are not tracked.

## Actions and strict mode

By default `enforceActions: 'observed'`: changing an **observed** value outside an action logs a warning, but the value still changes. Code after `await` is already outside the action:

```ts
class Users {
  names: string[] = [];
  loading = false;
  constructor() { makeAutoObservable(this); }
  async load() {
    this.loading = true;               // inside the action
    const data = await fetchNames();
    runInAction(() => {                // required after await
      this.names = data;
      this.loading = false;
    });
  }
}
```

The alternative is `flow`: a generator instead of `async`, with cancellation.

```ts
import { flowResult, makeAutoObservable, reaction, when } from 'mobx';

const s = makeAutoObservable({
  n: 0, status: 'idle',
  *load() { this.status = 'loading'; const v: number = yield Promise.resolve(5); this.n = v; this.status = 'done'; },
});
const seen: string[] = [];
const stop = reaction(() => s.n > 3, (big, prev) => seen.push(`big ${prev}->${big}`));
const done = when(() => s.status === 'done').then(() => seen.push('done'));
const p = flowResult(s.load());
console.log(s.status);
await p; await done;
console.log(s.status, s.n, seen);
stop();

const again = flowResult(s.load()) as any;
again.cancel();
await again.catch((e: Error) => console.log('cancel', e.message, s.status));
```

```text
loading
done 5 [ 'big false->true', 'done' ]
cancel FLOW_CANCELLED loading
```

Cancelling does not undo what was done: the status stayed `loading`.

| Reaction | When |
|---|---|
| `autorun(effect)` | at once and on every change of what it read |
| `reaction(data, effect)` | only when the result of `data` changes |
| `when(cond, effect)` / `await when(cond)` | once, when the condition becomes true |

## Computeds

An observed computed is cached; an unobserved one is calculated on every read:

```ts
let n = 0;
const s = makeAutoObservable({ a: 1, get double() { n++; return this.a * 2; } });
s.double; s.double;
console.log('unobserved', n);        // unobserved 2
n = 0;
const d = autorun(() => s.double);
s.double; s.double;
console.log('observed', n);          // observed 1
d();
```

## Local store and context

```tsx
const Counter = observer(() => {
  const s = useLocalObservable(() => ({ n: 0, inc() { this.n++; } }));
  return <button onClick={s.inc}>n {s.n}</button>;
});

const CartContext = createContext<Cart | null>(null);
const Items = observer(() => {
  const cart = useContext(CartContext)!;
  return <p>items {cart.items.length}</p>;
});
```

Context passes a **reference** to the store, which does not change, while `observer` delivers updates.

## Best practices

- Pass the object and read the property as low in the tree as possible.
- Derive with `computed`, not with copies in state.
- Stores per domain, combined in a root store and provided through context.
- Dispose reactions that have side effects.

## Common mistakes

- ❌ `const { total } = cart` at module level → ✅ read inside an observer component.
- ❌ Changes after `await` without `runInAction`.
- ❌ `useEffect` for calculations that should be `computed`.

## Comparison

[Redux](../redux/overview.en.md) requires explicit actions and selectors and gives a change log; MobX is shorter and subscribes more precisely, but the flow of changes is less explicit.

## Related materials

- [Rendering performance](../../modules/11-performance/overview.en.md)
- [Context](../../modules/08-context-and-reducers/overview.en.md)

## Sources

- [React integration](https://mobx.js.org/react-integration.html)
- [Configuration](https://mobx.js.org/configuration.html)
- [MobX API](https://mobx.js.org/api.html)
