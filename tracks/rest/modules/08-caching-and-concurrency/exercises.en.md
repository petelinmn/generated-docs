---
title: "Exercises: 08 · Caching and concurrency"
lang: en
track: rest
kind: module
doc: exercises
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Caching and concurrency

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. Exercises 2 and 3 change the server from the [basics](basics.en.md).

## 1. 🟢 Cache policies

**Task:** set `Cache-Control` for an image with a hash in its name, the product list and the buyer profile.

<details><summary>Hint</summary>

Does the content at this address change, and whom does it belong to?

</details>

<details><summary>Solution</summary>

| Resource | Header | Why |
|---|---|---|
| `/img/sencha.3f9a.png` | `public, max-age=31536000, immutable` | new content gets a new address |
| `/products` | `public, max-age=60` | a minute of delay is acceptable |
| `/me` | `private, no-cache` | personal, always revalidate |

`immutable` is defined in RFC 8246. For especially sensitive data `no-store` is taken instead of `no-cache`.

</details>

## 2. 🟡 A correct If-None-Match

**Task:** support a list of tags, the `W/` prefix and `*`.

<details><summary>Hint</summary>

Split the value by commas and strip `W/`.

</details>

<details><summary>Solution</summary>

```python
def matches(header, tag):
    """Weak comparison of If-None-Match: a list of tags or *."""
    if header is None:
        return False
    if header.strip() == "*":
        return True
    return tag in (item.strip().removeprefix("W/") for item in header.split(","))
```

In `do_GET`: `if matches(self.headers.get("If-None-Match"), tag):`. Requests with `W/"x", W/"5c4e55cb"` and with `*` get `304`.

</details>

## 3. 🔴 If-Match: *

**Task:** `If-Match: *` should pass for an existing product.

<details><summary>Hint</summary>

A missing product already got `404` above.

</details>

<details><summary>Solution</summary>

```python
            if expected not in ("*", etag(product)):
                return self.problem(412, "Precondition Failed")
```

`*` means "change it whatever the version", that is, giving up protection against a lost update. An API that requires the protection may reject such a request.

</details>
