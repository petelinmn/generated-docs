---
title: "Testing: basics"
lang: en
track: react
kind: module
doc: basics
slug: 10-testing
part: 2
tags: [react, testing, vitest, testing-library, unit-testing]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [forms](../05-forms/overview.en.md) · **Time:** ~2 h

## What this module is about

Components from modules 01–09 were checked manually in a browser. As an application grows manual checking cannot keep up with changes. By the end of the module the reader can:

- set up Vitest and Testing Library for components;
- write a test by the scheme “render, act, check” and find elements by role, label and text;
- replace dependencies with stubs and test asynchronous behaviour (loading, an error).

## The model: a user behind glass

A Testing Library test behaves like a user: it sees the screen, finds a button by name, presses it and reads the result. It knows nothing about state or function names. So a test survives refactoring: while the screen is the same the test is green. **Vitest** runs tests, **jsdom** provides a DOM in Node (no browser needed), **Testing Library** gives queries and actions, `userEvent` imitates real input and **jest-dom** adds checks like `toBeInTheDocument`. External dependencies (the network) are replaced with stubs so a test is fast and repeatable.

```mermaid
flowchart LR
  R["render(<Component />)"] --> A["act: userEvent click, type"]
  A --> Q["query: getByRole, findBy..."]
  Q --> E["expect(...).toBeInTheDocument()"]
```

## Setup

```bash
npm install -D vitest jsdom @testing-library/react @testing-library/dom \
  @testing-library/user-event @testing-library/jest-dom
```

`vitest.config.ts`:

```ts
import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    setupFiles: ['./vitest.setup.ts'],
  },
});
```

`vitest.setup.ts`:

```ts
import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

afterEach(() => { cleanup(); });
```

The setup file adds matchers such as `toBeInTheDocument` and clears the document after each test. Automatic cleanup needs a global `afterEach`, which Vitest does not add unless its `globals` option is on. jest-dom 8 requires Vitest 5 or later. Run with `npx vitest run`.

## A first test

```tsx
function Counter() {
  const [n, setN] = useState(0);
  return (
    <>
      <p>Count: {n}</p>
      <button onClick={() => setN(n + 1)}>Add</button>
    </>
  );
}

test('increments on click', async () => {
  const user = userEvent.setup();
  render(<Counter />);

  await user.click(screen.getByRole('button', { name: 'Add' }));

  expect(screen.getByText('Count: 1')).toBeInTheDocument();
});
```

Three steps: render, act, check.

## Finding elements

| Query | Use |
|---|---|
| `getByRole` | the first choice: buttons, headings, textboxes by name |
| `getByLabelText` | form fields |
| `getByText` | non-interactive content |
| `getByTestId` | the last resort |

## A form

```tsx
function Login({ onSubmit }: { onSubmit: (email: string) => void }) {
  const [email, setEmail] = useState('');
  return (
    <form onSubmit={e => { e.preventDefault(); onSubmit(email); }}>
      <label>
        Email <input type="email" value={email} onChange={e => setEmail(e.target.value)} />
      </label>
      <button disabled={!email}>Sign in</button>
    </form>
  );
}
```

```tsx
test('submits the typed email', async () => {
  const user = userEvent.setup();
  const onSubmit = vi.fn();
  render(<Login onSubmit={onSubmit} />);
  const button = screen.getByRole('button', { name: 'Sign in' });
  expect(button).toBeDisabled();

  await user.type(screen.getByRole('textbox', { name: 'Email' }), 'a@b.co');
  await user.click(button);

  expect(onSubmit).toHaveBeenCalledExactlyOnceWith('a@b.co');
});
```

`userEvent.setup()` is called before rendering, and every interaction is awaited. `vi.fn()` records how it was called.

## A scenario: tests of the product catalog

The `Catalog` component loads products through the passed `load` function, shows the states “loading”, “list” and “error” and computes the cart total. The `vitest.config.ts` and `vitest.setup.ts` configuration is from the “Setup” section above. The component (`Catalog.tsx`):

```tsx
import { useEffect, useState } from 'react';

export type Product = { id: number; name: string; price: number };

export function Catalog({ load }: { load: () => Promise<Product[]> }) {
  const [products, setProducts] = useState<Product[] | null>(null);
  const [error, setError] = useState('');
  const [cart, setCart] = useState<number[]>([]);

  useEffect(() => {
    load().then(setProducts, () => setError('Could not load the catalog'));
  }, [load]);

  if (error) return <p role="alert">{error}</p>;
  if (!products) return <p>Loading...</p>;
  const total = cart.reduce((sum, id) => sum + (products.find((p) => p.id === id)?.price ?? 0), 0);
  return (
    <>
      <ul>
        {products.map((p) => (
          <li key={p.id}>
            {p.name} ${p.price}
            <button onClick={() => setCart([...cart, p.id])}>Add {p.name}</button>
          </li>
        ))}
      </ul>
      <p>Total: ${total.toFixed(2)}</p>
    </>
  );
}
```

The tests (`Catalog.test.tsx`):

```tsx
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { Catalog, type Product } from './Catalog';

const products: Product[] = [
  { id: 1, name: 'Notebook', price: 4.5 },
  { id: 2, name: 'Pen', price: 1.2 },
];

test('shows a loading state, then the products', async () => {
  render(<Catalog load={() => Promise.resolve(products)} />);
  expect(screen.getByText('Loading...')).toBeInTheDocument();
  expect(await screen.findAllByRole('listitem')).toHaveLength(2);       // waits until the list appears
  expect(screen.queryByText('Loading...')).not.toBeInTheDocument();     // queryBy: asserting absence
});

test('adds products to the total', async () => {
  const user = userEvent.setup();                                       // before render, and await every action
  render(<Catalog load={() => Promise.resolve(products)} />);
  await user.click(await screen.findByRole('button', { name: 'Add Notebook' }));
  await user.click(screen.getByRole('button', { name: 'Add Pen' }));
  await user.click(screen.getByRole('button', { name: 'Add Pen' }));
  expect(screen.getByText('Total: $6.90')).toBeInTheDocument();
});

test('shows an error when loading fails', async () => {
  const load = vi.fn().mockRejectedValue(new Error('500'));
  render(<Catalog load={load} />);
  expect(await screen.findByRole('alert')).toHaveTextContent('Could not load the catalog');
  expect(load).toHaveBeenCalledTimes(1);
});
```

Running `npx vitest run --reporter=verbose`:

```text
 ✓ Catalog.test.tsx > shows a loading state, then the products
 ✓ Catalog.test.tsx > adds products to the total
 ✓ Catalog.test.tsx > shows an error when loading fails
 Test Files  1 passed (1)
      Tests  3 passed (3)
   Duration  <time>
```

### Walkthrough

- Each test goes through three steps: render, act, check. What the user sees is checked (the text “Total: $6.90”, the `alert` role) and not internal state.
- Loading is asynchronous so the first state (“Loading...”) is checked at once with `getBy…` while the appearance of the list is checked with `findAllByRole`: `findBy…` waits until the element appears. Absence is checked with `queryBy…` (it returns `null` and does not throw).
- `userEvent.setup()` is called before rendering and every action is awaited: otherwise the check runs before the screen updates.
- `load` is passed as a prop so a test substitutes a stub: `Promise.resolve(products)` or `vi.fn().mockRejectedValue(...)`. No network is needed and the test is deterministic; `toHaveBeenCalledTimes(1)` checks the call.
- In the first version of the test the search was by text `findByText(/Notebook/)`; it failed with “Found multiple elements with the text: /Notebook/”: the name is in the list row and on the button. A query by role (`listitem`, `button` with a name) is more exact and closer to how a user perceives the element.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| component behaviour from the user's point of view | Testing Library + Vitest | checking internal state |
| pure logic (a reducer, formatting) | a plain unit test without rendering | a test through a component |
| an asynchronous component | `findBy…` / `waitFor` and a dependency stub | `setTimeout` in a test |
| an end-to-end scenario across several pages | Playwright, Cypress | jsdom (no real browser) |
| appearance (styles, layout) | visual tests, Storybook | jsdom (does not paint) |

Comparison with analogues: Testing Library encourages queries by role and label: they work like a screen reader and also check accessibility. Snapshots break easily on insignificant edits and check markup and not behaviour. Enzyme is obsolete and tied to component internals. End-to-end tests in a real browser are slower but find problems that jsdom lacks. Testing of RxJS streams is in [RxJS module 09](../../../rxjs/modules/09-testing/basics.en.md); general techniques are in [JavaScript testing](../../../javascript/modules/15-testing/basics.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if `await` is removed before `user.click(...)`?
2. How does `getByText` differ from `queryByText` and `findByText`?
3. Why is the `load` stub passed as a prop and not replaced globally?

<details>
<summary>Answers</summary>

1. The next check runs before the screen updates: the test will fail or (worse) pass by chance.
2. `getBy` throws if the element is missing; `queryBy` returns `null` (for asserting absence); `findBy` waits for it to appear and returns a promise.
3. This makes the dependency explicit: the component can be checked with any data source and tests do not affect each other; global replacements have to be restored.

</details>

## Beginner mistakes

- ❌ Forgetting `await` before `user.click` → ✅ await it.
- ❌ Selecting by CSS class → ✅ by role and name.
- ❌ Checking internal state → ✅ check what is on screen.

## Summary

- Vitest runs tests, jsdom gives a DOM and Testing Library finds elements and acts like a user.
- A test has three steps: render, act, check; what is visible on the screen is checked.
- Queries in order of preference: role, label, text and `data-testid` last.
- `userEvent.setup()` before rendering and every action with `await`; for asynchronous appearance `findBy…`.
- Dependencies are replaced with stubs (`vi.fn()`); the test stays fast and deterministic.

**Next:** how to find slow places in an application and speed up rendering — in [module 11](../11-performance/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [Testing Library: about queries](https://testing-library.com/docs/queries/about)
- [Testing Library: user-event](https://testing-library.com/docs/user-event/intro)
- [React Testing Library: API](https://testing-library.com/docs/react-testing-library/api)
- [Vitest: environment](https://vitest.dev/config/environment)
- [Vitest: vi](https://vitest.dev/api/vi)
- [jest-dom: with Vitest](https://github.com/testing-library/jest-dom#with-vitest)
