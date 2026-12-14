---
title: "Exercises: cross-site scripting"
lang: en
track: application-security
kind: module
doc: exercises
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Exercises: cross-site scripting

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A safe comment

**Task:** build the HTML of a comment from a name, a text and a site address. The address is only `http` or `https`.

**Expected result:**

```text
<article><a href="#" rel="nofollow noopener">Bob &lt;b&gt;</a><p>1 &lt; 2 &amp; 3</p></article>
<article><a href="https://a.example/?q=&quot;&gt;&lt;script&gt;" rel="nofollow noopener">&quot;x</a><p>ok</p></article>
```

<details><summary>Hint</summary>

A scheme check and encoding are two different measures, both are needed.

</details>

<details><summary>Solution</summary>

```python
import html

def comment(author, text, site):
    safe_site = site if site.lower().startswith(("http://", "https://")) else "#"
    return (f'<article><a href="{html.escape(safe_site)}" rel="nofollow noopener">{html.escape(author)}</a>'
            f"<p>{html.escape(text)}</p></article>")

print(comment("Bob <b>", "1 < 2 & 3", "javascript:alert(1)"))
print(comment('"x', "ok", 'https://a.example/?q="><script>'))
```

Every value is encoded, and the address is additionally checked by its scheme.

</details>

## 2. 🟡 Data for a script

**Task:** insert JSON into a page so that no value can close the `script` element and the data does not change after parsing.

**Expected result:**

```text
<script type="application/json" id="data">{"bio": "</script><script>alert(1)</script> & <!--"}</script>
1 True
```

<details><summary>Hint</summary>

Inside a JSON string `<` means the same character `<`.

</details>

<details><summary>Solution</summary>

```python
import json

def embed_json(data):
    text = json.dumps(data)
    text = text.replace("<", "\\u003c").replace(">", "\\u003e").replace("&", "\\u0026")
    return f'<script type="application/json" id="data">{text}</script>'

value = {"bio": "</script><script>alert(1)</script> & <!--"}
page = embed_json(value)
print(page)
print(page.count("</script>"), json.loads(page[page.index(">") + 1:page.rindex("<")]) == value)
```

Exactly one `</script>` remains in the page text, the real one.

</details>

## 3. 🔴 A strict CSP

**Task:** a function returns a new nonce and a policy header for every response.

**Expected result:**

```text
24 True script-src 'nonce-RANDOM' 'strict-dynamic'; object-src 'none'; base-uri 'none'
```

<details><summary>Hint</summary>

A cryptographically strong generator is needed.

</details>

<details><summary>Solution</summary>

```python
import secrets

def csp():
    nonce = secrets.token_urlsafe(18)
    policy = f"script-src 'nonce-{nonce}' 'strict-dynamic'; object-src 'none'; base-uri 'none'"
    return nonce, policy

n1, p1 = csp()
n2, _ = csp()
print(len(n1), n1 != n2, p1.replace(n1, "RANDOM"))
```

The same nonce must be put into the attribute of your own `script` elements; such HTML must not be cached by a shared cache.

</details>
