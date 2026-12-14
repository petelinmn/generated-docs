---
title: "Cross-site scripting: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site scripting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Contexts

| Where we insert | What to do |
|---|---|
| element text | HTML encoding |
| a quoted attribute value | attribute encoding |
| a JavaScript string | JavaScript encoding |
| a URL parameter | URL encoding |
| a CSS value | CSS encoding, property values only |

There are places where encoding does not help and data must not be inserted: directly inside `<script>` or `<style>`, in an HTML comment, in a tag or attribute name.

```csharp
Console.WriteLine(JavaScriptEncoder.Default.Encode("';alert(1)//"));
Console.WriteLine(UrlEncoder.Default.Encode("a&admin=1 #x"));
```

```text
';alert(1)//
a%26admin%3D1%20%23x
```

## Links

HTML encoding does not change `javascript:alert(1)`:

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("javascript:alert(1)"));
```

```text
javascript:alert(1)
```

The browser executes such an address on click:

```javascript
const link = document.createElement("a");
link.textContent = "my site";
link.href = "javascript:log('link ran')";
document.body.append(link);
link.click();
```

```text
link ran
```

Blazor does not check the scheme either: an attribute with the value `javascript:alert(1)` is rendered as is. Allow only the schemes you need:

```csharp
foreach (var s in new[] { "https://example.com/a", "/local", "javascript:alert(1)", "JaVaScRiPt:alert(1)", "data:text/html,x", "//evil.example" })
    Console.WriteLine($"{s} -> {IsSafeLink(s)}");
static bool IsSafeLink(string s) => Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
```

```text
https://example.com/a -> True
/local -> False
javascript:alert(1) -> False
JaVaScRiPt:alert(1) -> False
data:text/html,x -> False
//evil.example -> False
```

This function rejects relative links; if they are needed, check them separately and remember that `//evil.example` leads to another site.

## JSON inside a script

The browser looks for the end of a `script` element before it parses JavaScript:

```python
import json

print(json.dumps("</script><script>alert(1)</script>"))
print(json.dumps("</script>").replace("<", "\\u003c"))
```

```text
"</script><script>alert(1)</script>"
"</script>"
```

`System.Text.Json` escapes `<` and `>` by default, while `UnsafeRelaxedJsonEscaping` does not:

```csharp
Console.WriteLine(JsonSerializer.Serialize("</script><script>alert(1)</script>"));
Console.WriteLine(JsonSerializer.Serialize("</script>", new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
```

```text
"</script><script>alert(1)</script>"
"</script>"
```

## Sanitization

When markup is needed, do not write cleaning with regular expressions. In the browser there is DOMPurify, for Python `nh3`:

```python
import nh3

dirty = '<b onclick=alert(1)>hi</b><script>alert(2)</script><a href="javascript:alert(3)">x</a><a href="https://example.com">ok</a><img src=x onerror=alert(4)>'
print(nh3.clean(dirty))
```

```text
<b>hi</b><a rel="noopener noreferrer">x</a><a href="https://example.com" rel="noopener noreferrer">ok</a><img src="x">
```

Sanitize right before output and do not change the string after sanitizing. Update the sanitizer: bypasses are found in them.

## Content Security Policy

A strict policy allows only scripts with a one-time nonce:

```text
Content-Security-Policy: script-src 'nonce-{RANDOM}' 'strict-dynamic'; object-src 'none'; base-uri 'none';
```

A check on a page with the policy `script-src 'nonce-r4nd0m'; object-src 'none'; base-uri 'none'`: the script with the nonce runs, the injected `script` and `onerror` are blocked.

```text
nonce script ran
blocked: script-src-elem
blocked: script-src-attr
```

The nonce must be new and unpredictable in every response. `'unsafe-inline'` without a nonce or hashes makes the policy pointless.

## Best practices

- Rely on the framework's encoding and look in review for every way of switching it off.
- Mark session cookies `HttpOnly`, `Secure`, `SameSite`: a script cannot read a cookie with `HttpOnly`.
- Start CSP in `Content-Security-Policy-Report-Only` mode.
- Serve user files from a separate domain.

## Common mistakes

- ❌ Treating `HttpOnly` as protection from XSS → ✅ the script still acts on the user's behalf.
- ❌ One "universal" encoder → ✅ an encoder per context.
- ❌ A CSP with a list of domains as the main defence → ✅ a nonce or hashes.

## Related materials

- [Protection in Angular](../../../angular/modules/18-security/overview.en.md)
- [JavaScript security](../../../javascript/modules/20-security/overview.en.md)

## Sources

- [OWASP: Content Security Policy Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [nh3](https://nh3.readthedocs.io/en/latest/)
- [DOMPurify](https://github.com/cure53/DOMPurify)
