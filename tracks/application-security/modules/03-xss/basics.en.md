---
title: "Cross-site scripting: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Cross-site scripting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTML, JavaScript basics, [injection](../02-injection/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A browser trusts everything your site sends. The browser does not let another page read your data (same-origin policy), but a script injected into your own page is already "one of yours": it reads the content, sends requests on the user's behalf and replaces forms.

## Three kinds of XSS

| Kind | Where the input comes from | Example |
|---|---|---|
| reflected | from the current request straight into the response | a search shows the query |
| stored | from the database, visible to others | a comment |
| DOM | a script on the page inserts the data itself | a value from the address into `innerHTML` |

## Output encoding

Encoding turns special characters into safe representations: the browser shows them as text.

```csharp
var p = "<script>alert(1)</script>";
Console.WriteLine(HtmlEncoder.Default.Encode(p));
Console.WriteLine(HtmlEncoder.Default.Encode("\" onmouseover=\"alert(1)"));
```

```text
&lt;script&gt;alert(1)&lt;/script&gt;
&quot; onmouseover=&quot;alert(1)
```

Razor (`@value`) and Blazor encode by themselves. A check with Blazor:

```csharp
var p = "<img src=x onerror=alert(1)>";
b.OpenElement(0, "p"); b.AddContent(1, p); b.CloseElement();
b.OpenElement(2, "p"); b.AddContent(3, new MarkupString(p)); b.CloseElement();
```

```text
<p>&lt;img src=x onerror=alert(1)&gt;</p><p><img src=x onerror=alert(1)></p>
```

`MarkupString` switches the protection off; `Html.Raw` does the same.

## DOM XSS

```javascript
const name = "<img src=x onerror=\"log('onerror ran')\"><script>log('script ran')<\/script>";

const a = document.createElement("div");
a.textContent = name;
log("textContent creates elements: " + a.children.length);

box.innerHTML = name;
log("innerHTML creates elements: " + box.children.length);
```

`log` prints a line on the page, `box` is an empty `div`. The result in Edge:

```text
textContent creates elements: 0
innerHTML creates elements: 2
onerror ran
```

A `<script>` inserted through `innerHTML` did not run, but the `onerror` handler did. Filtering only the `script` tag is useless.

## Beginner mistakes

- ❌ `element.innerHTML = userText` → ✅ `textContent`.
- ❌ Cutting out the word `script` → ✅ encode output.
- ❌ Encoding when saving to the database → ✅ encode on output, where the context is known.
- ❌ An attribute without quotes → ✅ always quoted.

## Related materials

- [DOM and events](../../../javascript/modules/17-browser-dom-and-events/overview.en.md)
- [UI protection in Blazor](../../../blazor/modules/18-security/overview.en.md)

## Sources

- [OWASP: XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [ASP.NET Core: Prevent Cross-Site Scripting](https://learn.microsoft.com/en-us/aspnet/core/security/cross-site-scripting)
- [MDN: innerHTML, security considerations](https://developer.mozilla.org/en-US/docs/Web/API/Element/innerHTML#security_considerations)
