---
title: "Application architecture: basics"
lang: en
track: react
kind: module
doc: basics
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Application architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [custom hooks](../09-custom-hooks/basics.en.md), [context](../08-context-and-reducers/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The earlier modules showed separate techniques. The question here is different: how to lay out a store of dozens of components so that changing the cart does not break the catalog. By the end you can split code into features and layers and tell a calculation from its display.

## Preparation

A Vite project with TypeScript; for the output examples, `tsx` and `react-dom`.

## The model: departments of a store

A store is divided into departments, not into "all shelves", "all price tags" and "all sellers". A department holds everything it needs, and neighbours are approached over the counter.

```mermaid
flowchart TD
  A["app: routes, providers"] --> C["features/cart"]
  A --> K["features/catalog"]
  C --> S["shared: ui, lib"]
  K --> S
```

The arrows show the allowed imports: `shared` knows nothing about features, features know nothing about `app`.

## The calculation apart from the screen

```ts
type Line = { price: number; quantity: number };

export const cartTotal = (lines: Line[]) =>
  lines.reduce((sum, line) => sum + line.price * line.quantity, 0);

console.log(cartTotal([{ price: 750, quantity: 2 }, { price: 690, quantity: 1 }]));
```

```text
2190
```

The function knows nothing about React: it is tested without rendering and used anywhere. Prices are stored in cents as integers. A component only shows the result:

```tsx
function CartSummary({ lines }: { lines: Line[] }) {
  return <p>Total: {(cartTotal(lines) / 100).toFixed(2)} EUR</p>;
}
```

## Roles inside one feature

| File | Responsible for | Knows React |
|---|---|---|
| `total.ts` | rules and calculations | no |
| `api.ts` | requests and response mapping | no |
| `useCart.ts` | state and actions | yes |
| `CartPage.tsx` | markup | yes |
| `index.ts` | what is visible outside | — |

The rest of the code imports from `features/cart`, not from internal files. Then anything inside can be rearranged.

## When to use

| Size | Structure |
|---|---|
| prototype | a few files side by side |
| application | folders by feature and `shared` |
| several teams | packages in a monorepo with explicit dependencies |

Grouping by type (`components/`, `hooks/`, `utils/`) suits a component library, but in an application one change spreads over all the folders.

## Try it yourself

<details>
<summary>The cart needs a product card from the catalog. What do you do?</summary>

Import it from the catalog's public entry, or accept it as `children`/a prop and assemble at screen level. The second creates no dependency between features.

</details>

<details>
<summary>Where does money formatting go?</summary>

Into `shared/lib`: it does not belong to one feature.

</details>

## Beginner mistakes

- ❌ `shared/` as a dump → ✅ only things that know nothing about the domain.
- ❌ A calculation right in JSX → ✅ a function.
- ❌ All state in a global store → ✅ next to where it is used.

## Summary

- Group by feature.
- Rules live outside components.
- Imports point downwards.

**Next:** where to keep different data and how to replace dependencies — in [advanced theory](advanced.en.md).

## Related materials

- [Custom hooks](../09-custom-hooks/basics.en.md)

## Sources

- [react.dev: Thinking in React](https://react.dev/learn/thinking-in-react)
- [react.dev: Choosing the state structure](https://react.dev/learn/choosing-the-state-structure)
