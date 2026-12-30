---
title: "Security of a React application: basics"
lang: en
track: react
kind: module
doc: basics
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Security of a React application: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [JSX](../01-components-and-jsx/basics.en.md) · **Time:** ~1 h

## What this module is about

Reviews, product names, links in a profile are all sent by other people. XSS (cross-site scripting) is somebody else's script running on your page: it acts on behalf of the visitor. By the end you know where React protects you by itself and where the protection ends.

## Preparation

`npm i react react-dom dompurify` and `npm i -D tsx jsdom`. The examples print markup with `renderToStaticMarkup` from `react-dom/server`; run a file with `npx tsx app.tsx`, with `"jsx": "react-jsx"` in `tsconfig.json`.

## The model: a quote and a command

The text of a review must remain a quote. The attack works when the browser takes the quote for a command — markup or code.

```mermaid
flowchart LR
  U["user data"] --> T["JSX text and attributes: escaped"]
  U --> H["raw HTML, URL, spread, script JSON: check yourself"]
```

## What React escapes

```tsx
const review = '<img src=x onerror="alert(1)">';
console.log(renderToStaticMarkup(<p>{review}</p>));
console.log(renderToStaticMarkup(<p title={'" onmouseover="alert(1)'}>t</p>));
```

```text
<p>&lt;img src=x onerror=&quot;alert(1)&quot;&gt;</p>
<p title="&quot; onmouseover=&quot;alert(1)">t</p>
```

The `<` signs and quotes became entities: neither a new tag nor a new attribute appeared.

## Raw HTML

```tsx
console.log(renderToStaticMarkup(<div dangerouslySetInnerHTML={{ __html: review }} />));
```

```text
<div><img src=x onerror="alert(1)"></div>
```

The attribute's name is a warning. If HTML is needed (a product description from an editor), pass it through a sanitizer:

```tsx
import { JSDOM } from 'jsdom';
import createDOMPurify from 'dompurify';
const DOMPurify = createDOMPurify(new JSDOM('').window); // in a browser: import DOMPurify from 'dompurify'

console.log(DOMPurify.sanitize('<b>ok</b><img src=x onerror=alert(1)><script>1</script><a href="javascript:1">l</a><a href="https://e.com" target="_blank">t</a>'));
```

```text
<b>ok</b><img src="x"><a>l</a><a href="https://e.com">t</a>
```

The handler, the `<script>` and the dangerous `href` are removed. `target` disappeared too: the sanitizer keeps only what is allowed.

## Links from data

```tsx
console.log(renderToStaticMarkup(<a href="javascript:alert(1)">x</a>));
console.log(renderToStaticMarkup(<a href="data:text/html,<b>1</b>">x</a>));
```

```text
<a href="javascript:throw new Error(&#x27;React has blocked a javascript: URL as a security precaution.&#x27;)">x</a>
<a href="data:text/html,&lt;b&gt;1&lt;/b&gt;">x</a>
```

React 19 replaces `javascript:` but lets other schemes through. It is safer to allow the ones you need:

```tsx
function safeUrl(value: string): string | undefined {
  try {
    const url = new URL(value, 'https://teashop.example');
    return ['http:', 'https:'].includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}
for (const u of ['https://a.example/x', '/tea', 'javascript:alert(1)', ' JaVaScRiPt:alert(1)', '//evil.example']) {
  console.log(JSON.stringify(u), '->', safeUrl(u));
}
```

```text
"https://a.example/x" -> https://a.example/x
"/tea" -> https://teashop.example/tea
"javascript:alert(1)" -> undefined
" JaVaScRiPt:alert(1)" -> undefined
"//evil.example" -> https://evil.example/
```

Walkthrough: `new URL` itself strips spaces and lower-cases the scheme, so a `startsWith` check on the string is neither needed nor reliable. The last line shows that a "relative" address `//host` leads to another site: for redirects also check the `origin`.

## When to use

| To show | Way |
|---|---|
| Text | `{value}` |
| User's formatted text | a Markdown library without raw HTML |
| Ready HTML from a CMS | sanitizer + `dangerouslySetInnerHTML` |
| A link from data | scheme check |

## Try it yourself

<details>
<summary>Add the address <code>java\nscript:alert(1)</code> to the check.</summary>

`safeUrl` returns `undefined`: URL parsing removes the newline and the scheme becomes `javascript:`.

</details>

<details>
<summary>Sanitize a string and then append user data to it.</summary>

The appended part is not sanitized. Sanitize the final HTML right before insertion.

</details>

## Beginner mistakes

- ❌ Cleaning HTML by replacing `<script>` → ✅ a library.
- ❌ `href={user.site}` without a check → ✅ `safeUrl`.
- ❌ A secret key in client code → ✅ everything in the bundle is public.

## Summary

- Text in JSX is safe.
- The bypasses are checked explicitly.
- Code in the browser keeps no secrets and decides no permissions.

**Next:** SSR, spreading objects and tokens — in [advanced theory](advanced.en.md).

## Related materials

- [XSS](../../../application-security/modules/03-xss/overview.en.md)

## Sources

- [react.dev: dangerouslySetInnerHTML](https://react.dev/reference/react-dom/components/common#dangerously-setting-the-inner-html)
- [DOMPurify](https://github.com/cure53/DOMPurify)
- [OWASP: XSS Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
