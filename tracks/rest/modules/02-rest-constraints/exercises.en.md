---
title: "Exercises: 02 · REST constraints"
lang: en
track: rest
kind: module
doc: exercises
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 02 · REST constraints

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve it yourself before opening the hints. All exercises run on the server from [basics](basics.en.md).

## 1. 🟢 Check the cache

**Task:** get the product mark and repeat the request so that `304` arrives.

<details><summary>Hint</summary>

The mark is passed in `If-None-Match` together with the quotes.

</details>

<details><summary>Solution</summary>

```bash
ETAG=$(curl -s -D - -o /dev/null http://127.0.0.1:8765/products/1 | tr -d '\r' | awk '/^ETag/{print $2}')
curl -i http://127.0.0.1:8765/products/1 -H "If-None-Match: $ETAG"
```

The quotes are part of the mark value.

</details>

## 2. 🟡 Parse If-None-Match

**Task:** `304` must also arrive for a list of marks, for a weak mark `W/"..."` and for `*`.

<details><summary>Hint</summary>

Split the value by commas and remove the `W/` prefix.

</details>

<details><summary>Solution</summary>

```python
    # add to Handler:
    def matches(self, etag):
        header = self.headers.get("If-None-Match", "")
        tags = [tag.strip().removeprefix("W/") for tag in header.split(",")]
        return "*" in tags or etag in tags

    # in send_cacheable, replace the condition with:
        if self.matches(etag):
```

Splitting by commas is enough for marks made of hexadecimal digits; in general a comma may occur inside the quotes.

</details>

## 3. 🔴 Order cancellation

**Task:** implement `POST /orders/7/cancellation`: a new order becomes `cancelled`, for others `409`. The links must disappear.

<details><summary>Hint</summary>

Both operations are allowed only for `new`; the resulting status differs.

</details>

<details><summary>Solution</summary>

```python
    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        target = {"/orders/7/payment": "paid", "/orders/7/cancellation": "cancelled"}.get(self.path)
        if target is None:
            return self.send_json(404, {"error": "not found"})
        if orders[7]["status"] != "new":
            return self.send_json(409, {"error": "order is already " + orders[7]["status"]})
        orders[7]["status"] = target
        self.send_json(200, order_view(orders[7]))
```

`order_view` needs no change: links are issued only for `new`.

</details>
