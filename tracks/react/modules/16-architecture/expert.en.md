---
title: "Application architecture: expert"
lang: en
track: react
kind: module
doc: expert
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Application architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Architectural decisions run into how React updates the tree: a state change re-renders the component and its descendants, and a context value change re-renders all consumers. So the place of state affects both readability and [performance](../11-performance/overview.en.md).

## Reference

| Tool | Purpose |
|---|---|
| props, `children` | explicit dependencies and composition |
| context + `use` | dependencies and rarely changing values |
| `useReducer` | state transitions as data |
| `useSyncExternalStore` | subscribing to an external store |
| Error boundary | render errors |
| `Suspense`, `lazy` | waiting and code splitting |
| `'use client'` | the boundary of server and client components |

## Gotchas

### A barrel file drags in extra code

An `index.ts` that re-exports everything creates cycles and hinders code splitting. Export only what is needed outside.

### Context with an object literal

`value={{ api }}` is created anew on every provider render, and all consumers re-render. React Compiler or `useMemo` removes this.

### A boundary does not catch itself

An error in `fallback` or in the boundary component goes to the next boundary above.

## Code review example

```tsx
function Cart() {
  const [lines, setLines] = useState<Line[]>([]);
  const [total, setTotal] = useState(0);
  useEffect(() => setTotal(cartTotal(lines)), [lines]);
  return <p>{total}</p>;
}
```

Comments: a derived value in state; an extra effect and an extra render with the old total.

```tsx
function Cart() {
  const [lines] = useState<Line[]>([]);
  return <p>{cartTotal(lines)}</p>;
}
```

## Code review checklist

- [ ] No imports from the internals of another feature.
- [ ] Calculations are taken out of JSX.
- [ ] Derived values are not stored in state.
- [ ] Server data is not copied into a global store.
- [ ] There are error boundaries around independent blocks.
- [ ] `lazy` is declared at the top level.

## Trade-offs and alternatives

A framework (Next.js, React Router) imposes a structure of routes and loading: it saves decisions and limits freedom. A monorepo with packages keeps boundaries stricter than folders but complicates the build. Microfrontends solve an organizational problem and are expensive.

## Interview questions

**1. Why group by feature?**

<details><summary>Answer</summary>

A change stays in one place.

</details>

**2. Where do you keep a catalog filter?**

<details><summary>Answer</summary>

In the URL.

</details>

**3. What does an error boundary catch?**

<details><summary>Answer</summary>

Render and lifecycle errors of descendants.

</details>

**4. What does it not catch?**

<details><summary>Answer</summary>

Event handlers, asynchronous code, its own errors.

</details>

**5. Why put the API into context?**

<details><summary>Answer</summary>

To replace the implementation in tests.

</details>

**6. Is context a state store?**

<details><summary>Answer</summary>

No, it is a way to deliver a value.

</details>

**7. Why not `useEffect` for derived values?**

<details><summary>Answer</summary>

An extra render and drift.

</details>

**8. What is wrong with a barrel file?**

<details><summary>Answer</summary>

Cycles and extra code in the bundle.

</details>

**9. How do you stop `shared` from depending on features?**

<details><summary>Answer</summary>

With a lint rule or a separate package.

</details>

**10. When is a global state library needed?**

<details><summary>Answer</summary>

When client state is needed by many distant components and changes often.

</details>

## Cheat sheet

- Features → layers → public entry.
- State close to its use.
- Compute derived values.

## Related materials

- [Performance](../11-performance/expert.en.md)

## Sources

- [react.dev: createContext](https://react.dev/reference/react/createContext)
- [react.dev: useSyncExternalStore](https://react.dev/reference/react/useSyncExternalStore)
- [react.dev: You might not need an effect](https://react.dev/learn/you-might-not-need-an-effect)
