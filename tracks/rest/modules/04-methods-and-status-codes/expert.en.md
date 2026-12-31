---
title: "04 · Methods and status codes: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Methods and status codes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

Merge Patch according to RFC 7396 is a recursive algorithm:

```python
def merge_patch(target, patch):
    if not isinstance(patch, dict):
        return patch
    result = dict(target) if isinstance(target, dict) else {}
    for name, value in patch.items():
        if value is None:
            result.pop(name, None)
        else:
            result[name] = merge_patch(result.get(name), value)
    return result
```

Nested objects are merged, everything else is replaced. A patch that is not an object replaces the resource as a whole. The learning server merges only the top level.

## Reference

| Method | Request body | Success | Repetition |
|---|---|---|---|
| `GET` | no meaning | `200`, `304` | safe |
| `POST` | data | `201`, `200`, `202`, `303` | dangerous without a key |
| `PUT` | complete representation | `200`, `201`, `204` | safe |
| `PATCH` | a description of changes | `200`, `204` | depends on the patch |
| `DELETE` | no meaning | `204`, `200`, `202` | safe |

| JSON Patch operation | Action |
|---|---|
| `add` | insert or set a value |
| `remove` | delete |
| `replace` | replace an existing one |
| `move`, `copy` | move, copy from `from` |
| `test` | check equality |

## Gotchas

### null inside an array and an object

In Merge Patch `{"tags": [null]}` removes nothing: the array replaces the previous one as it is. But `{"meta": {"a": null}}` removes the key `a` inside `meta`.

### Absence and null in a language model

After parsing into an object with optional fields, "the field was not sent" and "null was sent" are often indistinguishable. For `PATCH`, the JSON itself is analysed or a type that records presence is used.

### Checking only what was sent

```bash
curl -X PUT http://127.0.0.1:8765/products/2 -H 'Content-Type: application/json' -d '{"name": "Assam", "price": -5, "color": "red"}' -w ' [%{http_code}]'
```

```text
{"name": "Assam", "price": -5, "color": "red"} [201]
```

The presence of fields is checked, the values are not. A product with a negative price got a `201` response.

## Code review checklist

- [ ] `PUT` neither silently keeps old values nor erases server fields.
- [ ] `PATCH` declares a format and rejects others.
- [ ] Changes are validated on the resulting object before writing.
- [ ] The list of client-changeable fields is explicit.
- [ ] Concurrent changes are protected by a version.
- [ ] `202` comes with a status address.

## Trade-offs and alternatives

`PUT` is simple and predictable but sends everything and easily overwrites other people's work without `If-Match`. Merge Patch is convenient for clients and cannot express operations on arrays. JSON Patch is expressive but harder for both client and server. Separate command subresources are verbose but have their own permissions, checks and log.

## Interview questions

**1. How does PUT differ from PATCH?**

<details><summary>Answer</summary>

`PUT` sends the new state as a whole and is idempotent. `PATCH` sends a description of changes and does not guarantee idempotency.

</details>

**2. Can PUT create?**

<details><summary>Answer</summary>

Yes, if the client chooses the address; then the response is `201`.

</details>

**3. How to remove a field in Merge Patch?**

<details><summary>Answer</summary>

Send `null`.

</details>

**4. What to return on PATCH with an unknown type?**

<details><summary>Answer</summary>

`415` with `Accept-Patch`.

</details>

**5. 400, 409 or 422?**

<details><summary>Answer</summary>

`400` — the request could not be parsed or is badly formed, `422` — parsed but the values are not allowed, `409` — a conflict with the current state.

</details>

**6. How to avoid a lost update?**

<details><summary>Answer</summary>

`ETag` and `If-Match` with an atomic version check.

</details>

**7. What does 202 mean?**

<details><summary>Answer</summary>

The request is accepted but not performed; the result is learned later.

</details>

**8. Trick question: is the PATCH "price = 500" idempotent?**

<details><summary>Answer</summary>

This patch is idempotent in effect, but the method gives no such guarantee, and an intermediary has no right to repeat it on its own.

</details>

**9. Why is assigning all fields of the body dangerous?**

<details><summary>Answer</summary>

The client will change fields it must not: role, owner, the price in an order. This is mass assignment.

</details>

**10. What is 428 for?**

<details><summary>Answer</summary>

To require a conditional request where a blind change is dangerous.

</details>

## Cheat sheet

```text
create, server picks the address   POST /products        -> 201 + Location
create or replace, client picks    PUT  /products/2      -> 201 / 200
change a part                      PATCH /products/2     -> 200
remove                             DELETE /products/2    -> 204
long operation                     POST /price-imports   -> 202 + Location
stale version                      If-Match              -> 412
```

## Related materials

- [REST constraints: conditional requests](../02-rest-constraints/expert.en.md)

## Sources

- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396.html)
- [RFC 9110: status codes](https://www.rfc-editor.org/rfc/rfc9110.html#name-status-codes)
