---
title: "Components and JSX: basics"
lang: en
track: react
kind: module
doc: basics
slug: 01-components-and-jsx
part: 1
tags: [react, jsx, components, rendering]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Components and JSX: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** JavaScript functions, arrays, modules; basic HTML · **Time:** ~2 h

## What this module is about

This module opens the React track. The task: describe the interface of an online shop as a set of small parts, each of which receives data and returns markup. By the end of the module the reader can:

- create a project and write a component in JSX syntax;
- apply the JSX rules (one root, `className`, expressions in braces);
- render lists and conditions and explain how render differs from commit.

## The model: a blueprint and assembly

A component is a blueprint function: it takes data and returns a description of how a piece of the page should look. React calls it, compares the new description with the previous one and applies only the differences to the page. **JSX** is a syntax resembling HTML inside JavaScript; the compiler turns tags into function calls that create **elements** — light description objects. Two phases: **render** (React calls your functions and gets a description) and **commit** (React applies the differences to the DOM). So the body of a component must not change the page or external data: the function must be **pure** (the same data gives the same markup).

```mermaid
flowchart LR
  D["data: props, state"] --> C["component function"]
  C --> E["elements: description"]
  E --> R["render: compare with the previous"]
  R --> M["commit: update the DOM"]
```

## Creating a project

The React documentation recommends starting production applications with a framework. For learning, a plain Vite project is enough. Create React App is deprecated.

```bash
npm create vite@latest my-app -- --template react-ts
cd my-app
npm install
npm run dev
```

The examples in this module were run with React 19.3.1. To show the produced HTML they use `renderToStaticMarkup`.

## A component

```tsx
import { renderToStaticMarkup } from 'react-dom/server';

function Greeting() {
  const name = 'Ann';
  return <h1 className="title">Hello, {name}!</h1>;
}

console.log(renderToStaticMarkup(<Greeting />));
// <h1 class="title">Hello, Ann!</h1>
```

A component is a function. Its name starts with a capital letter, and you use it as a tag. In an application a root renders the top component into a DOM node:

```tsx
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <Greeting />
  </StrictMode>,
);
```

## JSX rules

| HTML | JSX |
|---|---|
| several top-level elements | one root, or a fragment `<>...</>` |
| `<img>` may stay open | every tag closed: `<img />` |
| `class`, `for` | `className`, `htmlFor` |
| `tabindex`, `maxlength` | `tabIndex`, `maxLength` |
| `style="color:red"` | `style={{ color: 'red' }}` |

`aria-*` and `data-*` keep their dashes.

```tsx
// one root: a fragment adds no DOM node
<>
  <li>a</li>
  <li>b</li>
</>
// <li>a</li><li>b</li>

<a href="/x" aria-label="go" data-id="7" tabIndex={0}>go</a>
<label htmlFor="n">N<input id="n" disabled /></label>
<div style={{ color: 'red', fontSize: 12, lineHeight: 2 }} />
// <div style="color:red;font-size:12px;line-height:2"></div>
```

## Curly braces

Inside braces goes any **expression**: a variable, a calculation, a function call. Statements such as `if` and `for` cannot be written there.

## Lists and conditions

```tsx
const products = [
  { id: 1, name: 'Pen', inStock: true },
  { id: 2, name: 'Book', inStock: false },
];

function Product({ name, inStock }: { name: string; inStock: boolean }) {
  return <li className={inStock ? 'in' : 'out'}>{name}{!inStock && ' (sold out)'}</li>;
}

<ul>{products.map(p => <Product key={p.id} name={p.name} inStock={p.inStock} />)}</ul>
// <ul><li class="in">Pen</li><li class="out">Book (sold out)</li></ul>
```

`map` turns data into elements, each with a stable `key`. For conditions use `? :` or `&&`.

## Beginner mistakes

- ❌ `function button()` used as `<button />` → ✅ capitalise component names.
- ❌ `class=` → ✅ `className=`.
- ❌ A list without `key` → ✅ a stable identifier from the data.
- ❌ Calling a component as `Greeting()` → ✅ use it as `<Greeting />`.

## A scenario: a product catalog

The online-shop catalog is the running example of the track: the catalog consists of product rows and each row depends on data. The code prints HTML so the result of the components is visible.

```tsx
import { renderToStaticMarkup } from 'react-dom/server';

interface Product { id: number; name: string; price: number; stock: number }

const catalog: Product[] = [
  { id: 1, name: 'Notebook', price: 4.5, stock: 12 },
  { id: 2, name: 'Pen <b>gel</b>', price: 1.2, stock: 0 },   // text with markup characters
];

// A component is a function from data to a description of the screen
function ProductRow({ product }: { product: Product }) {
  const soldOut = product.stock === 0;
  return (
    <li className={soldOut ? 'row sold-out' : 'row'} data-id={product.id}>
      <strong>{product.name}</strong>
      <span style={{ marginLeft: 8 }}>${product.price.toFixed(2)}</span>
      {soldOut && <em> sold out</em>}
    </li>
  );
}

function Catalog({ items }: { items: Product[] }) {
  return (
    <>
      <h1>Catalog ({items.length})</h1>
      <ul>
        {items.map((p) => (
          <ProductRow key={p.id} product={p} />
        ))}
      </ul>
    </>
  );
}

console.log(renderToStaticMarkup(<Catalog items={catalog} />));

// The same component with no data renders an empty list, not an error
console.log(renderToStaticMarkup(<Catalog items={[]} />));

// JSX only creates a description of a call; React calls the function itself during rendering
const element = <ProductRow product={catalog[0]} />;
console.log(element.type === ProductRow, Object.keys(element.props));
```

```text
<h1>Catalog (2)</h1><ul><li class="row" data-id="1"><strong>Notebook</strong><span style="margin-left:8px">$4.50</span></li><li class="row sold-out" data-id="2"><strong>Pen &lt;b&gt;gel&lt;/b&gt;</strong><span style="margin-left:8px">$1.20</span><em> sold out</em></li></ul>
<h1>Catalog (0)</h1><ul></ul>
true [ 'product' ]
```

### Walkthrough

- `ProductRow` is a function: data (`product`) goes in and a description of the screen comes out. The same data always gives the same markup: a component must be a pure function.
- The condition `soldOut && <em>…</em>` adds the element only for a product without stock; the class `sold-out` is chosen by a `? :` expression. Only expressions are allowed inside braces.
- The name of the second product contains `<b>` but in the HTML it became `&lt;b&gt;`: React escapes text so foreign markup cannot be inserted into the page by ordinary output. This protects against XSS.
- `<>…</>` (a fragment) gives two adjacent elements (`h1` and `ul`) without an extra DOM node. `key={p.id}` helps React tell rows apart when the list changes ([module 04](../04-lists-and-keys/basics.en.md)).
- An empty list gives `<ul></ul>` and not an error.
- JSX only creates a description of a call: `element.type === ProductRow`. React itself calls the function when rendering; that is why a component is written as a tag and not called as `ProductRow(...)`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an interface that depends on changing data | React components | manual DOM changes |
| one static page without logic | HTML | React (excessive) |
| a content-focused site with SEO needs | a framework (Next.js, Astro) | client-only React without server rendering ([module 14](../14-server-rendering/basics.en.md)) |
| a native mobile app | React Native, native tools | web React |
| a little interactivity on a ready page | Vanilla JS, Alpine | a full React project |

Comparison with analogues: React describes an interface with functions and updates the DOM by the difference between descriptions; Angular ([Angular](../../../angular/overview.en.md)) is a full framework with templates and dependency injection; Vue and Svelte are close in idea but differ in templates and reactivity; without a library an interface is built by hand with the DOM API ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.en.md)). React is most often chosen for its ecosystem and the many ready components.

## Try it yourself

1. What does the scenario print if `className` in `ProductRow` is replaced with `class`?
2. What happens if a component returns two adjacent elements without a wrapper?
3. How to output a product name as markup (without escaping) and why avoid it?

<details>
<summary>Answers</summary>

1. TypeScript flags an error (in JSX the property is `className`) and React 19 in a browser warns; the HTML would get a `class` attribute but it should not be written this way.
2. A syntax error: a JSX expression must have one root. The fix: a fragment `<>…</>` or a common parent.
3. With the `dangerouslySetInnerHTML` property; it turns escaping off and opens the way to XSS so it is acceptable only with verified and sanitised text.

</details>

## Summary

- A component is a function with a capitalised name: data in, a description of the screen out; it is used as a tag.
- JSX: one root or a fragment, `className`, `htmlFor`, `style={{ … }}` and only expressions in braces.
- Lists are built with `map` and `key` and conditions with `? :` and `&&`.
- Text is escaped automatically: this protects against XSS.
- Render describes the screen and commit applies differences to the DOM; a component body must be pure.

**Next:** how to pass data into a component and nest components in one another — in [module 02](../02-props-and-composition/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: writing markup with JSX](https://react.dev/learn/writing-markup-with-jsx)
- [React: render and commit](https://react.dev/learn/render-and-commit)
- [React: StrictMode](https://react.dev/reference/react/StrictMode)
- [React: creating an app](https://react.dev/learn/creating-a-react-app)
- [React: build from scratch](https://react.dev/learn/build-a-react-app-from-scratch)
