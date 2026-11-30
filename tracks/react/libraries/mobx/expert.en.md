---
title: "MobX: expert"
lang: en
track: react
kind: library
doc: expert
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Observable properties report reads and writes to the system. While a reaction runs (`autorun`, an `observer` render) MobX records everything read and builds a dependency graph. Writes inside an action are batched, and reactions run after the outermost action ends.

## What changed in MobX 7

| MobX 6 | Now |
|---|---|
| `observable.ref`, `.shallow`, `.struct` | `observableRef`, `observableShallow`, `observableStruct` |
| `computed.struct`, `action.bound`, `flow.bound` | `computedStruct`, `actionBound`, `flowBound` |
| `comparer.structural` | `compareStructural` |
| experimental TypeScript decorators | Stage 3 decorators only: `@observable accessor x`, no `makeObservable(this)` |
| `useProxies`, `{ proxy: false }` | removed, `Proxy` required |
| `trace` | removed; use `getDependencyTree`, `getObserverTree`, `spy` |
| `useLocalStore`, `useObserver`, `Provider`/`inject` | removed; `useLocalObservable`, `observer`, context |

## Reference

| Annotation | Meaning |
|---|---|
| `observable` | deeply observable |
| `observableRef` | only reassignment is tracked |
| `observableShallow` | the collection is observable, not its items |
| `observableStruct` | structurally equal values are ignored |
| `computed`, `computedStruct` | derived |
| `action`, `actionBound` | change; `Bound` binds `this` |
| `flow`, `flowBound` | async generator with cancellation |
| `false` | do not annotate |

```ts
import { action, actionBound, autorun, isObservable, makeObservable, observable, observableRef, observableStruct, toJS } from 'mobx';

class S {
  raw = { a: 1 }; pos = { x: 0 }; list = [{ n: 1 }]; count = 0;
  constructor() {
    makeObservable(this, { raw: observableRef, pos: observableStruct, list: observable,
                           count: observable, inc: actionBound, move: action });
  }
  inc() { this.count++; }
  move(x: number) { this.pos = { x }; }
}

const s = new S();
let runs = 0;
const d = autorun(() => { s.pos; runs++; });
s.move(0); s.move(0); s.move(1);
console.log('struct runs', runs, isObservable(s.raw), isObservable(s.list[0]));
const inc = s.inc; inc();
console.log(s.count);
const copy = toJS(s.list);
console.log(isObservable(copy), copy, Array.isArray(s.list));
d();
```

```text
struct runs 2 false true
1
false [ { n: 1 } ] true
```

`configure`: `enforceActions` (`'observed'` by default, `'never'`, `'always'`), `computedRequiresReaction`, `reactionRequiresObservable`, `observableRequiresReaction`, `disableErrorBoundaries`, `isolateGlobalState` (all `false`), `safeDescriptors` (`true`), `reactionScheduler`. `enforceActions` warnings appear only in development and do not block the change. `observableRequiresReaction` logs many warnings with React 19.2+.

`mobx-react-lite` supports function components (`observer`, `Observer`, `useLocalObservable`, `enableStaticRendering` for SSR); `mobx-react` adds class components.

## Gotchas

### A field added after makeAutoObservable

```ts
import { isObservableProp, makeAutoObservable, observable, runInAction } from 'mobx';

const late = makeAutoObservable({} as any);
late.added = 1;
console.log(isObservableProp(late, 'added'));    // false

const dyn = observable({} as any);
runInAction(() => (dyn.x = 1));
console.log(isObservableProp(dyn, 'x'));         // true
```

### makeAutoObservable and inheritance

In a class with a parent: `'makeAutoObservable' can only be used for classes that don't have a superclass`. Use `makeObservable` with an annotation map.

### A component without observer

It shows the value of its last render and does not update.

### observer and a memo child

When passing a primitive to a child (`<Row qty={item.qty} />`), read it in the observer parent: the parent re-renders and passes the new value. If you pass the `item` object, the child that reads it must be an `observer` too.

### enforceActions ignores unobserved data

Changing a value nobody subscribes to raises no warning.

## Trade-offs and alternatives

| | MobX | [Redux Toolkit](../redux/overview.en.md) | [Zustand](../zustand/overview.en.md) |
|---|---|---|---|
| Style | objects and classes | actions and reducers | functions |
| Code | little | more | little |
| Debugging | dependency graph | action log | simple |
| Risk | implicit links | boilerplate | manual selectors |

## Interview questions

**1. How does MobX know what to re-render?**

<details><summary>Answer</summary>

It records the properties read during an `observer` render.

</details>

**2. Why actions?**

<details><summary>Answer</summary>

They batch changes: reactions see one consistent result.

</details>

**3. `autorun` versus `reaction`?**

<details><summary>Answer</summary>

`reaction` separates tracked data from the effect and does not run the effect at once.

</details>

**4. What is a computed and when is it cached?**

<details><summary>Answer</summary>

A derived value; cached while observed.

</details>

**5. Trick: why a warning after `await`?**

<details><summary>Answer</summary>

The continuation runs outside the action.

</details>

**6. When `observableRef`?**

<details><summary>Answer</summary>

Large immutable data where only replacing the reference matters.

</details>

**7. Why does destructuring break reactivity?**

<details><summary>Answer</summary>

The value is read outside a reaction and copied.

</details>

**8. Do you need `memo` with `observer`?**

<details><summary>Answer</summary>

No: `observer` already memoizes by props.

</details>

**9. MobX versus Redux?**

<details><summary>Answer</summary>

Mutable reactivity versus immutable state with explicit actions.

</details>

**10. How do you cancel an async action?**

<details><summary>Answer</summary>

`flow` and `cancel()`.

</details>

## Cheat sheet

- `makeAutoObservable(this)`; `observer`.
- After `await` use `runInAction`, or `flow`.
- Read properties inside the reaction.
- Dispose `autorun`/`reaction`.

## Related materials

- [Redux Toolkit](../redux/overview.en.md)
- [Server rendering](../../modules/14-server-rendering/overview.en.md)

## Sources

- [Migrating from 6 to 7](https://mobx.js.org/migrating-from-6-to-7.html)
- [Configuration](https://mobx.js.org/configuration.html)
- [MobX API](https://mobx.js.org/api.html)
