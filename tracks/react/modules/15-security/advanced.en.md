---
title: "Security of a React application: advanced"
lang: en
track: react
kind: module
doc: advanced
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Security of a React application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Spreading foreign objects

```tsx
const fromServer = JSON.parse('{"dangerouslySetInnerHTML":{"__html":"<img src=x onerror=alert(2)>"},"className":"note"}');
console.log(renderToStaticMarkup(<div {...fromServer} />));
```

```text
<div class="note"><img src=x onerror=alert(2)></div>
```

The data itself switched raw HTML on. Pick fields explicitly: `<div className={fromServer.className} />`.

Forging a React element with a JSON object does not work, though:

```tsx
const fake = JSON.parse('{"type":"div","props":{"children":"x"}}');
renderToStaticMarkup(<p>{fake}</p>); // throws "Objects are not valid as a React child ..."
```

## State in HTML during SSR

```tsx
const state = { name: '</script><script>alert(1)</script>' };
console.log(`<script>window.state = ${JSON.stringify(state)}</script>`);
console.log(`<script>window.state = ${JSON.stringify(state).replace(/</g, '\\u003c')}</script>`);
```

```text
<script>window.state = {"name":"</script><script>alert(1)</script>"}</script>
<script>window.state = {"name":"\u003c/script>\u003cscript>alert(1)\u003c/script>"}</script>
```

In the first line the data closes the tag and starts its own script: `JSON.stringify` knows nothing about HTML. Replacing `<` with `\u003c` does not change the object's value.

## Tokens and cookies

Any script on the page can read a token in `localStorage`. A cookie with `HttpOnly`, `Secure`, `SameSite` is unavailable to scripts, but the browser sends it by itself, so you need protection against [CSRF](../../../application-security/modules/04-cross-site-requests/overview.en.md). `HttpOnly` does not cancel XSS: an injected script still sends requests as the user.

## Server Functions

A function with `'use server'` is a public entry point. Its arguments come from anyone:

```ts
'use server';
export async function deleteReview(id: unknown) {
  const user = await requireUser();           // authentication
  if (typeof id !== 'string') throw new Error('Bad request');
  const review = await reviews.find(id);
  if (review?.authorId !== user.id) throw new Error('Forbidden'); // authorization
  await reviews.delete(id);
}
```

The fragment shows the order of checks; the application provides `requireUser` and `reviews`. A value that reaches a client component's props goes to the browser entirely: do not pass a database record with internal fields.

## Best practices

- A Content Security Policy without `unsafe-inline` as a second line.
- One `SafeHtml` component per project and the `react/no-danger` lint rule.
- `npm audit`, versions pinned by a lock file, updating `react-server-dom-*` when fixes are released.

## Common mistakes

- ❌ Checking the role only in the interface → ✅ on the server.
- ❌ Putting a secret in `VITE_*` → ✅ these variables end up in the bundle.
- ❌ Sanitizing HTML on save and trusting it forever → ✅ sanitize on output.

## Comparison with other tracks

Razor in [Blazor](../../../blazor/modules/18-security/overview.en.md) also encodes output by default; its counterpart of raw HTML is `MarkupString`.

## Related materials

- [Server rendering](../14-server-rendering/advanced.en.md)

## Sources

- [react.dev: 'use server', security](https://react.dev/reference/rsc/use-server#security)
- [Vite: env and modes](https://vite.dev/guide/env-and-mode)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
