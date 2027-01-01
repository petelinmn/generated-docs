---
title: "Security of a React application"
lang: en
track: react
kind: module
doc: overview
slug: 15-security
part: 3
levels: [1, 2, 3, 4]
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Security of a React application

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

React escapes text by default, so the most common kind of XSS appears in a React application only where the protection is bypassed: raw HTML, a URL from data, a user object spread into props, and state serialization on the server. And nothing that only the browser checks is a protection.

## Key ideas

- A string in JSX is always text.
- `dangerouslySetInnerHTML` turns the protection off: use a proven sanitizer.
- URLs are checked against allowed schemes.
- Do not spread unchecked objects into attributes.
- JSON inside `<script>` needs `<` escaped.
- The server checks permissions, including in Server Functions.

## Minimal example

```tsx
const review = '<img src=x onerror="alert(1)">';
renderToStaticMarkup(<p>{review}</p>);
// <p>&lt;img src=x onerror=&quot;alert(1)&quot;&gt;</p>
```

## When to use and when not

- ✅ Whenever data from outside is shown.
- ✅ Sanitizing HTML only if HTML is really needed.
- ❌ Your own regular expressions to sanitize HTML.
- ❌ Hiding a button instead of checking permissions on the server.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | JSX escaping, URLs and HTML |
| [2. Advanced](advanced.en.md) | sanitizing, SSR, tokens, dependencies |
| [3. Expert](expert.en.md) | reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn react 15-security level 5` |
| 6. Tests | not generated yet — `/learn react 15-security level 6` |

## Related materials

- Prerequisites: [01 · Components and JSX](../01-components-and-jsx/overview.en.md), [14 · Server rendering](../14-server-rendering/overview.en.md)
- In other tracks: [XSS](../../../application-security/modules/03-xss/overview.en.md), [cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md), [Blazor: security](../../../blazor/modules/18-security/overview.en.md)
- [15 · Architecture and security (Vue)](../../../vue/modules/15-architecture-and-security/overview.en.md)
