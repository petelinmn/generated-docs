---
title: "Quiz: REST as an architectural style"
lang: en
track: software-design
kind: module
doc: quiz
slug: 15-rest-architecture
part: 4
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# Quiz: REST as an architectural style

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

Helper functions for the questions with code (from the [advanced](advanced.en.md) and [expert](expert.en.md) theory):

```python
def cache_decision(response_headers, age_seconds):
    """What a cache may do with a stored response (simplified from RFC 9111)."""
    directives = {d.strip().split("=")[0]: d.strip().partition("=")[2]
                  for d in response_headers.get("Cache-Control", "").split(",") if d.strip()}
    if "no-store" in directives:
        return "do not store"
    if "no-cache" in directives:
        return "store, but revalidate before every use"
    if "max-age" in directives:
        lifetime = int(directives["max-age"])
        if age_seconds < lifetime:
            return f"fresh: serve from cache ({lifetime - age_seconds} s left)"
        return "stale: revalidate with If-None-Match" if "ETag" in response_headers else "stale: fetch again"
    return "no explicit lifetime: heuristics may apply"

```

```python
import copy


def merge_patch(target, patch):
    """JSON Merge Patch (RFC 7396): null deletes a member, objects merge, everything else replaces."""
    if not isinstance(patch, dict):
        return patch
    result = copy.deepcopy(target) if isinstance(target, dict) else {}
    for key, value in patch.items():
        if value is None:
            result.pop(key, None)
        else:
            result[key] = merge_patch(result.get(key), value)
    return result


def json_patch(doc, operations):
    """A tiny subset of JSON Patch (RFC 6902): add, remove, replace on objects and arrays."""
    doc = copy.deepcopy(doc)
    for op in operations:
        *parents, last = op["path"].strip("/").split("/")
        node = doc
        for part in parents:
            node = node[int(part)] if isinstance(node, list) else node[part]
        if isinstance(node, list):
            index = len(node) if last == "-" else int(last)
            if op["op"] == "add":
                node.insert(index, op["value"])
            elif op["op"] == "remove":
                node.pop(index)
            elif op["op"] == "replace":
                node[index] = op["value"]
        else:
            if op["op"] in ("add", "replace"):
                node[last] = op["value"]
            elif op["op"] == "remove":
                del node[last]
    return doc


```

## 1. 🟢 Which of these is a constraint of REST?

- [ ] A) no server-side state between requests
- [ ] B) mandatory use of JSON
- [ ] C) a uniform interface
- [ ] D) cacheability of responses

<details><summary>Answer</summary>

**A, C, D.** The data format is not set by the style: JSON, XML and others are just representations.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is level 0 of the Richardson model?

- A) HTTP is used as a transport: one address, one method, the action in the body
- B) each entity has its own address
- C) HTTP methods are used by meaning
- D) responses contain links

<details><summary>Answer</summary>

**A.** This is "RPC over HTTP"; B is level 1, C is level 2, D is level 3.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which address fits REST best for cancelling order 42?

- A) `POST /cancelOrder?id=42`
- B) `GET /orders/42/cancel`
- C) `POST /orders/42/cancellation` (or changing the order's state)
- D) `POST /api` with `{"action": "cancel"}`

<details><summary>Answer</summary>

**C.** The action is expressed by a noun resource. A and D are verbs and RPC, B — `GET` must not change state.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the server return when a resource is created with `POST /orders`?

- A) `200 OK` with no headers
- B) `201 Created` and a `Location` header with the address of the new resource
- C) `204 No Content`
- D) `302 Found`

<details><summary>Answer</summary>

**B.** `Location` lets the client find the created resource at once.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Which status to return for `PATCH /orders/5` if only `GET`, `PUT`, `DELETE` are allowed for the resource?

- A) `404 Not Found`
- B) `400 Bad Request`
- C) `405 Method Not Allowed` with an `Allow` header
- D) `500 Internal Server Error`

<details><summary>Answer</summary>

**C.** The resource exists but the method is not supported; `Allow` lists the permitted ones.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What will the code print?

```python
print(cache_decision({"Cache-Control": "max-age=30, must-revalidate"}, 45))
print(cache_decision({"Cache-Control": "max-age=30", "ETag": '"x"'}, 45))
```

<details><summary>Answer</summary>

```text
stale: fetch again
stale: revalidate with If-None-Match
```

The response is stale in both cases (age 45 > 30), but with an `ETag` it can be cheaply validated with a conditional request, and without one it has to be downloaded again.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which request returns `304 Not Modified`?

- A) `GET` with an `If-None-Match` header equal to the current `ETag`
- B) `PUT` with no headers
- C) `GET` with a stale `If-Match`
- D) `POST` with a body

<details><summary>Answer</summary>

**A.** A conditional `GET` with the current tag: no body is sent and the client takes the copy from its cache. A stale `If-Match` gives `412`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Two clients read a document with the same `ETag`. The first writes a change with `If-Match`. What does the second get with the same header?

- A) `200 OK`, its change overwrites the first
- B) `412 Precondition Failed`
- C) `304 Not Modified`
- D) `409 Conflict` always

<details><summary>Answer</summary>

**B.** The tag has already changed: the second writer learns that it worked with an old version and can re-read the document. This is how the lost update is prevented.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is the right way to start a long-running operation?

- A) hold the connection open until the end
- B) return `202 Accepted` with a `Location` to an operation resource and `Retry-After`
- C) return `200` and an "empty" body, and send the result by email
- D) return `500` so the client retries

<details><summary>Answer</summary>

**B.** The client polls the operation resource, and after completion gets the result (`303 See Other` or a link).
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Which change to a response will break existing clients?

- A) adding an optional field
- B) removing a field that clients read
- C) adding a new resource
- D) adding a new optional header

<details><summary>Answer</summary>

**B.** Removing and renaming fields and changing a type are incompatible; additions are usually compatible with "tolerant readers".
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What will the code print?

```python
print(merge_patch({"a": 1, "b": {"c": 2}}, {"b": {"c": None}, "d": [1]}))
```

<details><summary>Answer</summary>

```text
{'a': 1, 'b': {}, 'd': [1]}
```

`null` removes the member `c`, but the object `b` remains (empty), and the array `d` is added whole. Merge Patch cannot change individual array elements.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

Your public API serves JSON and has dozens of external clients. You need to replace the `price` field (a number) with an object `{amount, currency}`. How do you carry out the change without breaking clients?

<details><summary>Key points of the answer</summary>

- First the compatible path: add a new field (for example `money`) next to the old `price`, without removing it.
- If the new shape must replace the old one, introduce a new version of the representation (in the address or content type) and content negotiation with `Vary: Accept`.
- Announce deprecation of the old version with the `Deprecation` and `Sunset` headers, publish documentation and deadlines.
- Measure who still uses the old version and contact clients before switching off.
- Check compatibility automatically (schema comparison / contract tests).

</details>
