---
title: "02 · Templates: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Templates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). What expressions allow, typical errors and reference.

## Expressions

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `
    <p>{{ user.address?.city }} | {{ user.address?.city ?? 'unknown' }}</p>
    <p>{{ \`\${user.name}!\` }} {{ typeof user.name }} {{ 'name' in user }}</p>
    <p>{{ numbers.filter((n) => n % 2 === 1).join() }} {{ 2 ** 3 }}</p>
    <p>{{ [...numbers, 4].length }}</p>
  `,
})
class App {
  protected readonly user: { name: string; address?: { city: string } } = { name: 'Ann' };
  protected readonly numbers = [1, 2, 3];
}

console.log(html(await render(App)));
```

```text
<p> | unknown</p><p>Ann! string true</p><p>1,3 8</p><p>4</p>
```

## No globals

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ Math.round(value) }}`,
})
export class App {
  protected readonly value = 1.5;
}
```

```text
main.ts:5:17 - error TS2339: Property 'Math' does not exist on type 'App'.

5   template: `{{ Math.round(value) }}`,
                  ~~~~
```

A template sees component members, template variables, `undefined` and `$any`. Pass anything else through a class field or a pipe.

## Assignment only in event handlers

```ts
import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `{{ count = 5 }}`,
})
export class App {
  protected count = 0;
}
```

```text
main.ts:5:14 - error NG5002: Parser Error: Bindings cannot contain assignments at column 10 in [ count = 5 ] in main.ts@4:13

5   template: `{{ count = 5 }}`,
               ~~~~~~~~~~~~~~~
```

## A signal without parentheses

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({
  selector: 'app-root',
  template: `<button [disabled]="busy">Send</button>`, // should be busy()
})
class App {
  protected readonly busy = signal(false);
}

console.log(html(await render(App)));
```

```text
<button disabled="">Send</button>
```

The button is disabled although the signal holds `false`: a function is truthy. The build still succeeds, the compiler only warns `NG8109: busy is a function and should be invoked`. Read the warnings. In `@if` the same mistake does stop compilation:

```ts
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `@if (busy) { <p>Wait</p> }`,
})
export class App {
  protected readonly busy = signal(false);
}
```

```text
main.ts:5:19 - error TS2774: This condition will always return true since this function is always defined. Did you mean to call it instead?

5   template: `@if (busy) { <p>Wait</p> }`,
                    ~~~~

main.ts:5:19 - warning NG8109: busy is a function and should be invoked: busy()}. Find more at https://v22.angular.dev/extended-diagnostics/NG8109

5   template: `@if (busy) { <p>Wait</p> }`,
                    ~~~~
```

## Reference

| Syntax | Purpose |
|---|---|
| `{{ expr }}` | text |
| `[prop]="expr"` | a DOM property or component input |
| `[attr.name]` | an attribute; `null` and `undefined` remove it |
| `[class.x]`, `[class]` | classes |
| `[style.x.unit]`, `[style]` | styles |
| `(event)="statement"` | a handler |
| `[(x)]` | two-way binding |
| `#ref` | a reference to an element or component |
| `@let a = expr;` | a local variable |

| `@for` variable | Meaning |
|---|---|
| `$index` | zero-based position |
| `$count` | total number |
| `$first`, `$last` | the ends |
| `$even`, `$odd` | parity of the position |

Expressions have no `new`, bitwise operators, destructuring, declarations or block-body arrow functions. `@for` has no `break` or `continue`. Since version 22 `?.` yields `undefined` as in JavaScript; before it yielded `null`.

> ⚠️ Check: The list of unsupported constructs and the former `?.` behaviour come from the documentation; each one was not compiled here.

## The old syntax

Existing projects contain the `*ngIf`, `*ngFor`, `*ngSwitch` structural directives and `ngClass`, `ngStyle` from `CommonModule`. The new `@if`, `@for`, `@switch` blocks need no imports and use a `track` expression instead of `trackBy`.

Arrays and objects bound to `[class]` and `[style]` are compared by reference: mutating one in place will not update the DOM, so create a new one.

> ⚠️ Check: The old directives and the mutation behaviour were not run here.

## Interview questions

<details><summary>1. Is HTML from `{{ }}` executed?</summary>

No.

→ [basics](basics.en.md#interpolation)

</details>

<details><summary>2. What does `[attr.title]="null"` do?</summary>

Removes the attribute.

→ [basics](basics.en.md#properties-and-attributes)

</details>

<details><summary>3. How to catch only Enter?</summary>

`(keyup.enter)`.

→ [basics](basics.en.md#events)

</details>

<details><summary>4. What does `as` do in `@if`?</summary>

Names the result.

→ [basics](basics.en.md#conditions)

</details>

<details><summary>5. When is `@empty` shown?</summary>

When the list is empty.

→ [basics](basics.en.md#lists)

</details>

<details><summary>6. Why `track`?</summary>

To match items to DOM nodes.

→ [advanced](advanced.en.md#why-track)

</details>

<details><summary>7. Does `@switch` fall through?</summary>

No.

→ [advanced](advanced.en.md#switch)

</details>

<details><summary>8. What does `@default never;` check?</summary>

That every variant is handled.

→ [advanced](advanced.en.md#exhaustiveness)

</details>

<details><summary>9. Is `Math` available in a template?</summary>

No.

→ [expert](expert.en.md#no-globals)

</details>

<details><summary>10. Forgetting a signal's parentheses in `[disabled]`?</summary>

Only a warning, and the button is always disabled.

→ [expert](expert.en.md#a-signal-without-parentheses)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Basics and the CLI](../../modules/01-basics-and-cli/overview.en.md)
- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [JSX and components in React](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Binding](https://angular.dev/guide/templates/binding)
- [Event listeners](https://angular.dev/guide/templates/event-listeners)
- [Control flow](https://angular.dev/guide/templates/control-flow)
- [Variables](https://angular.dev/guide/templates/variables)
- [Expression syntax](https://angular.dev/guide/templates/expression-syntax)
