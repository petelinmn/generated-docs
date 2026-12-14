---
title: "Cross-site scripting: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site scripting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A page is parsed by several parsers in turn: HTML, then inside values URL, JavaScript, CSS. The value of an `onclick` handler is first decoded by the HTML parser and then executed as JavaScript, so HTML encoding alone is not enough there. Browser receivers that turn a string into markup or code are called sinks, and the places data comes from are sources.

```mermaid
flowchart LR
    S[Source: URL, storage, message, server] --> J[Script] --> K[Sink: innerHTML, eval, href]
```

## Reference

### Sources and sinks

| Sources | Dangerous sinks | Safe replacement |
|---|---|---|
| `location`, `document.referrer` | `innerHTML`, `outerHTML`, `insertAdjacentHTML` | `textContent`, `insertAdjacentText` |
| `postMessage` | `document.write` | creating elements through the DOM |
| `localStorage` | `eval`, `new Function`, a string in `setTimeout` | functions and `JSON.parse` |
| an API response | `href`, `src` with a foreign scheme | a scheme check |

For `postMessage` check `event.origin`.

### CSP directives

| Directive | What it restricts |
|---|---|
| `default-src` | the default for loading directives |
| `script-src` | scripts |
| `object-src` | plugins |
| `base-uri` | the `base` element |
| `frame-ancestors` | who may embed the page |
| `form-action` | where forms are submitted |
| `require-trusted-types-for` | Trusted Types for dangerous sinks |

`base-uri`, `frame-ancestors` and `form-action` do not fall back to `default-src`.

### Trusted Types

With the directive `require-trusted-types-for 'script'` a sink does not accept an ordinary string:

```javascript
try { box.innerHTML = "<b>x</b>"; log("assigned"); } catch (e) { log(e.name); }
const policy = trustedTypes.createPolicy("escape", { createHTML: s => s.replaceAll("<", "&lt;") });
box.innerHTML = policy.createHTML("<b>x</b>");
log(box.textContent);
```

```text
TypeError
<b>x</b>
```

Now every conversion of a string into HTML goes through declared policies, and review comes down to them. According to MDN, Trusted Types became Baseline in 2026.

### Sanitizer API

`setHTML` inserts markup and removes the dangerous parts:

```javascript
box.setHTML("<b onclick=\"log(1)\">hi</b><script>log(2)<\/script><img src=x onerror=\"log(3)\">");
log(box.innerHTML);
```

```text
<b>hi</b>
```

It works in Edge 159, but according to MDN the API is not Baseline yet: support must be checked and a fallback provided. `setHTMLUnsafe` does not remove the dangerous parts.

## Gotchas

### An attribute without quotes

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("x onmouseover=alert(1)"));
```

```text
x onmouseover=alert(1)
```

There is nothing to encode, and without quotes a space starts a new attribute:

```javascript
box.innerHTML = "<div title=" + "x data-injected=yes" + ">";
log(box.firstChild.getAttribute("data-injected"));
```

```text
yes
```

### DOM clobbering

Markup without a single script can replace a variable, because elements with an `id` are available as properties of `window`:

```javascript
box.innerHTML = "<form id=config><input name=apiUrl value=//evil.example></form>";
log(typeof window.config + " " + window.config.apiUrl.value);
```

```text
object //evil.example
```

Code like `window.config || defaults` gets someone else's settings. Declare variables explicitly and forbid `id` and `name` in the sanitizer where they are not needed.

### html.escape without quotes

```python
import html

print(html.escape("\" x='1'", quote=False))
```

```text
" x='1'
```

`quote=False` is only suitable for element text, not for an attribute.

### Cyrillic in the source

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("Привет"));
```

```text
&#x41F;&#x440;&#x438;&#x432;&#x435;&#x442;
```

This is not an error: by default the .NET encoder leaves only basic Latin as is. The set can be widened with `TextEncoderSettings` or `UnicodeRanges`.

### Changes after sanitizing

A browser may parse already cleaned markup differently if it is inserted into another element or the string is changed (mutation XSS). Sanitize last and for the same context.

## Trade-offs and alternatives

- A strict CSP gets in the way of inline scripts and third-party widgets; adopting it in an old project takes long.
- A sanitizer is more convenient than Markdown but gives more attack surface; Markdown may also pass raw HTML, which must be disabled.
- A token in an `HttpOnly` cookie cannot be stolen by a script, but protection from [CSRF](../../../javascript/modules/20-security/overview.en.md) is needed.
- A separate domain or an `iframe` with `sandbox` isolates foreign HTML more reliably than a sanitizer.

## Interview questions

**1. What kinds of XSS are there?**

<details><summary>Answer</summary>

Reflected, stored and DOM.

</details>

**2. Why encode on output?**

<details><summary>Answer</summary>

Only there is the context known, and data may go to different places.

</details>

**3. Will a `script` inserted through `innerHTML` run?**

<details><summary>Answer</summary>

No, but event handlers such as `onerror` will.

</details>

**4. Does `HttpOnly` save from XSS?**

<details><summary>Answer</summary>

No. It prevents reading the cookie, but requests on the user's behalf remain possible.

</details>

**5. What is a nonce in CSP?**

<details><summary>Answer</summary>

A one-time random value: only scripts whose value matches the header run.

</details>

**6. What is `'strict-dynamic'` for?**

<details><summary>Answer</summary>

Trust is passed to scripts loaded by an already trusted script, and host lists are ignored.

</details>

**7. Is JSON inserted straight into a `script` safe?**

<details><summary>Answer</summary>

Only if `<` is escaped: otherwise `</script>` in a value closes the element.

</details>

**8. Can a React, Angular or Blazor application have XSS?**

<details><summary>Answer</summary>

Yes: through raw HTML sinks, links with a foreign scheme, direct DOM work and JS interop.

</details>

**9. What is DOM clobbering?**

<details><summary>Answer</summary>

Replacing script variables with elements that have a matching `id` or `name`.

</details>

**10. What do Trusted Types give?**

<details><summary>Answer</summary>

The browser does not accept strings in dangerous sinks, so all conversions are gathered in policies.

</details>

**11. How does XSS differ from CSRF?**

<details><summary>Answer</summary>

XSS runs code on the victim's page, CSRF makes the browser send a request from another page. XSS usually bypasses CSRF protection as well.

</details>

## Cheat sheet

| Situation | Solution |
|---|---|
| show text | template encoding, `textContent` |
| a user's link | only `http` and `https` |
| data for a script | `script type="application/json"` with `<` escaped |
| user markup | a sanitizer |
| the second layer | CSP with a nonce, Trusted Types |

## Related materials

- [Computer networks: HTTP](../../../networks/modules/05-http/overview.en.md)
- [UI protection in Blazor](../../../blazor/modules/18-security/overview.en.md)

## Sources

- [MDN: Trusted Types API](https://developer.mozilla.org/en-US/docs/Web/API/Trusted_Types_API)
- [MDN: HTML Sanitizer API](https://developer.mozilla.org/en-US/docs/Web/API/HTML_Sanitizer_API)
- [OWASP: DOM based XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/DOM_based_XSS_Prevention_Cheat_Sheet.html)
- [OWASP: DOM Clobbering Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/DOM_Clobbering_Prevention_Cheat_Sheet.html)
