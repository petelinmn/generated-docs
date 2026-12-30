---
title: "Application architecture: advanced"
lang: en
track: react
kind: module
doc: advanced
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Application architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Kinds of state

| Kind | Example | Where to keep it |
|---|---|---|
| local UI | is a list open | `useState` in the component |
| shared UI | theme, user | context or a small store |
| in the address | filter, page | URL ([React Router](../../libraries/react-router/overview.en.md)) |
| server | products, orders | [TanStack Query](../../libraries/tanstack-query/overview.en.md) or framework loaders |
| form | what was typed | fields or a form library |
| derived | cart total | compute, do not store |

Server data is a copy of somebody else's state: it goes stale, needs retries and fails. Putting it into an ordinary store means writing a cache by hand.

## Replacing dependencies

```tsx
type Api = { productName(id: number): string };
const ApiContext = createContext<Api | null>(null);

function useApi() {
  const api = use(ApiContext);
  if (!api) throw new Error('ApiContext is missing');
  return api;
}

function Title({ id }: { id: number }) {
  return <h1>{useApi().productName(id)}</h1>;
}

console.log(renderToStaticMarkup(
  <ApiContext value={{ productName: (id) => `Fake tea #${id}` }}><Title id={7} /></ApiContext>,
));
```

```text
<h1>Fake tea #7</h1>
```

The component takes the implementation from the tree: the real one in the application, a fake in a test. A hook with a check turns a forgotten provider into a clear `ApiContext is missing` error.

## Error and loading boundaries

An error boundary catches render errors below it and shows a fallback; `Suspense` does the same for waiting. Put them around meaningful blocks: broken recommendations must not take the cart away.

```tsx
<ErrorBoundary fallback={<p>Recommendations are unavailable</p>}>
  <Suspense fallback={<p>Loading…</p>}>
    <Recommendations />
  </Suspense>
</ErrorBoundary>
```

There is no built-in `ErrorBoundary` component: you write a class component with `static getDerivedStateFromError` or take `react-error-boundary`. A boundary does not catch errors in event handlers or asynchronous code.

## Code splitting

```tsx
const AdminPage = lazy(() => import('./features/admin/AdminPage'));
```

The screen's code is loaded on first display. Split by route; declare `lazy` at the top level of a module.

## Best practices

- Check import boundaries with a linter (`import/no-restricted-paths`).
- Map a server response into your own model at the edge.
- Write down architectural decisions.

## Common mistakes

- ❌ Copying props into state → ✅ compute or lift the state.
- ❌ One huge context → ✅ several, split by change frequency.
- ❌ A "container" and a "view" for every component → ✅ a hook where there is logic.

## Comparison with other tracks

[Angular](../../../angular/modules/19-architecture/overview.en.md) gives DI and structure out of the box; in React they are team agreements.

## Related materials

- [Testing](../10-testing/advanced.en.md)

## Sources

- [react.dev: Catching rendering errors](https://react.dev/reference/react/Component#catching-rendering-errors-with-an-error-boundary)
- [react.dev: lazy](https://react.dev/reference/react/lazy)
- [react.dev: Passing data deeply with context](https://react.dev/learn/passing-data-deeply-with-context)
