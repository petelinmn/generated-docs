---
title: "Security of a React application: expert"
lang: en
track: react
kind: module
doc: expert
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Security of a React application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Text and attributes are encoded during server rendering, and on the client they are written through DOM properties, where no HTML parsing happens. React elements are marked with a `$$typeof` symbol; JSON cannot contain a symbol, so an object from the network is not accepted as an element.

## Reference: where React does not protect

| Place | Risk | Measure |
|---|---|---|
| `dangerouslySetInnerHTML` | markup execution | DOMPurify |
| `href`, `src`, `action` | foreign scheme or site | list of schemes and origins |
| `ref` + `innerHTML` | the same | `textContent` |
| `{...data}` | attribute injection | explicit fields |
| JSON in `<script>` | escaping the tag | `\u003c` |
| `eval`, `new Function` | code execution | do not use |
| `target="_blank"` | access to `opener` in old browsers | `rel="noopener"` |
| `VITE_*` variables | leak | secrets on the server |

React escapes text inside `<style>` by CSS rules:

```text
<style>a::after{content:"</\73 tyle><script>1</script>"}</style>
```

This prevents breaking out of the tag but does not make foreign CSS safe.

## Gotchas

### `//host` is not a relative path

`new URL('//evil.example', base)` gives another site.

### A sanitizer without a DOM

On the server DOMPurify needs a `window` (jsdom). Without it the instance is unsupported and does not clean the string: check `DOMPurify.isSupported`.

### Changes after sanitizing

Any processing of the string after `sanitize` can restore dangerous markup.

## Code review example

```tsx
function Review({ review }) {
  return (
    <div {...review.attrs}>
      <a href={review.site}>site</a>
      <div dangerouslySetInnerHTML={{ __html: review.text.replace(/<script>/g, '') }} />
    </div>
  );
}
```

Comments: a foreign object is spread; `href` is unchecked; replacing `<script>` does not protect against `onerror`.

```tsx
function Review({ review }) {
  return (
    <div>
      <a href={safeUrl(review.site)} rel="noopener noreferrer">site</a>
      <p>{review.text}</p>
    </div>
  );
}
```

## Code review checklist

- [ ] Every `dangerouslySetInnerHTML` receives a sanitized string.
- [ ] Links from data are checked.
- [ ] No `{...untrusted}`.
- [ ] Serialization into HTML escapes `<`.
- [ ] Server Functions check the user, permissions and types.
- [ ] No secrets in client code or props.

## Trade-offs and alternatives

Markdown without raw HTML is simpler than sanitizing. A strict CSP gets in the way of third-party scripts but limits the damage. Trusted Types forbid writing strings into dangerous DOM sinks at the browser level.

## Interview questions

**1. Does React protect against XSS?**

<details><summary>Answer</summary>

Only text and attribute values.

</details>

**2. What does React 19 do with `javascript:` in `href`?**

<details><summary>Answer</summary>

Replaces it with one that throws.

</details>

**3. And with `data:`?**

<details><summary>Answer</summary>

Outputs it as is.

</details>

**4. What is dangerous about `JSON.stringify` in SSR?**

<details><summary>Answer</summary>

It does not escape `</script>`.

</details>

**5. Where should a token be stored?**

<details><summary>Answer</summary>

Usually in an `HttpOnly` cookie with CSRF protection.

</details>

**6. Can an element be forged through JSON?**

<details><summary>Answer</summary>

No: there is no `$$typeof` symbol.

</details>

**7. Does a hidden button protect?**

<details><summary>Answer</summary>

No, the request can be sent directly.

</details>

**8. What is CSP?**

<details><summary>Answer</summary>

A header that restricts script sources and execution.

</details>

**9. Why is spread dangerous?**

<details><summary>Answer</summary>

Data controls attributes, including raw HTML.

</details>

**10. Are client environment variables safe?**

<details><summary>Answer</summary>

No, they are in the bundle.

</details>

## Cheat sheet

- Text goes through `{}`.
- HTML only sanitized.
- Permissions on the server.

## Related materials

- [Application security](../../../application-security/overview.en.md)

## Sources

- [react.dev: createElement, `$$typeof`](https://react.dev/reference/react/createElement)
- [OWASP: DOM-based XSS](https://cheatsheetseries.owasp.org/cheatsheets/DOM_based_XSS_Prevention_Cheat_Sheet.html)
- [MDN: Trusted Types](https://developer.mozilla.org/en-US/docs/Web/API/Trusted_Types_API)
