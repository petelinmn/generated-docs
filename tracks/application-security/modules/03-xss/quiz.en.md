---
title: "Quiz: cross-site scripting"
lang: en
track: application-security
kind: module
doc: quiz
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Quiz: cross-site scripting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A comment with a script is stored in the database and visible to everyone. It is

- A) reflected XSS
- B) stored XSS
- C) CSRF
- D) SQL injection

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What does this code print?

```javascript
box.innerHTML = "<img src=x onerror=\"log('onerror ran')\"><script>log('script ran')<\/script>";
```

<details><summary>Answer</summary>

```text
onerror ran
```

A `script` inserted through `innerHTML` does not run; an event handler does. → [Basics](basics.en.md)

</details>

## 3. 🟢 Select the safe ways to show user text

- [ ] A) `element.textContent = text`
- [ ] B) `element.innerHTML = text`
- [ ] C) `@text` in Razor
- [ ] D) `new MarkupString(text)`

<details><summary>Answer</summary>

**A, C.** B and D parse the string as HTML. → [Basics](basics.en.md)

</details>

## 4. 🟡 Find the bug

```html
<a href="@Model.Website">site</a>
```

<details><summary>Answer</summary>

Razor encodes HTML but does not check the scheme: `javascript:` runs on click. Allow only `http` and `https`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What does this code print?

```python
print(json.dumps("</script>"))
```

<details><summary>Answer</summary>

```text
"</script>"
```

`json.dumps` does not escape `<`; inside a `script` such a value closes the element. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which policy limits XSS best?

- A) `script-src *`
- B) `script-src 'self' 'unsafe-inline'`
- C) `script-src 'nonce-{RANDOM}' 'strict-dynamic'; object-src 'none'; base-uri 'none'`
- D) `img-src 'self'`

<details><summary>Answer</summary>

**C.** A and B allow injected code, D does not concern scripts. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `HttpOnly` give?

- A) forbids XSS
- B) does not let a script read the cookie
- C) forbids sending over HTTP
- D) protects from CSRF

<details><summary>Answer</summary>

**B.** C is `Secure`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does this code print?

```javascript
box.innerHTML = "<form id=config><input name=apiUrl value=//evil.example></form>";
log(typeof window.config + " " + window.config.apiUrl.value);
```

<details><summary>Answer</summary>

```text
object //evil.example
```

DOM clobbering: an element with an `id` is available as a property of `window`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Why is a string with `x onmouseover=alert(1)` dangerous after HTML encoding?

<details><summary>Key points of a good answer</summary>

- it has no characters that get encoded;
- in an unquoted attribute a space starts a new attribute;
- attributes are always quoted.

→ [Expert](expert.en.md)

</details>

## 10. 🟡 Open question: users write formatted articles. How to protect?

<details><summary>Key points of a good answer</summary>

- a sanitizer with an allowlist of elements and attributes;
- sanitizing before output, no changes after it;
- CSP and Trusted Types where possible;
- updating the sanitizer, a separate domain for files.

→ [Advanced](advanced.en.md)

</details>
