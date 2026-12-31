---
title: "04 · Methods and status codes: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Methods and status codes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Protection against a lost update

Two managers opened a card and saved in turn. The second `PUT` silently erased the edits of the first. This is a **lost update**.

```mermaid
sequenceDiagram
    participant A
    participant S as Server
    participant B
    A->>S: GET -> ETag "v1"
    B->>S: GET -> ETag "v1"
    A->>S: PUT If-Match "v1" -> 200, ETag "v2"
    B->>S: PUT If-Match "v1" -> 412
```

The client sends the mark of the version it read in `If-Match`; the server changes the resource only if the mark matches, otherwise it answers `412 Precondition Failed`. So that clients do not forget the condition, the server may answer `428 Precondition Required` to a change without one. The comparison and the write must be atomic, for example `UPDATE ... WHERE id = ? AND version = ?`.

## Long operations

Recalculating the prices of the whole catalogue will not fit into one response:

```text
POST /price-imports          -> 202 Accepted, Location: /price-imports/8
GET  /price-imports/8        -> 200 {"status": "running"}
GET  /price-imports/8        -> 200 {"status": "done", "updated": 120}
```

`202` means only "accepted": success is not promised yet. The outcome, errors included, is read from the job resource.

## Limits of Merge Patch

| What is impossible | Why |
|---|---|
| storing the value `null` | `null` means removal |
| changing an array element | an array is replaced as a whole |
| doing "increase by 1" | values are sent, not operations |

## JSON Patch

**JSON Patch** (`application/json-patch+json`) sends a list of operations with paths:

```text
[
  {"op": "test",    "path": "/price", "value": 450},
  {"op": "replace", "path": "/price", "value": 500},
  {"op": "add",     "path": "/tags/-", "value": "new"}
]
```

The operations are performed in order and all together: a failed `test` cancels the whole patch. `add` to the end of an array is not idempotent.

## What to return after a change

`200` with the new representation saves a second read and shows the fields computed by the server. `204` saves traffic. A client may express a preference with the `Prefer: return=minimal` or `return=representation` header if the API supports it.

## Best practices

- Describe what `PUT` does with absent optional fields.
- Do not allow changing through `PATCH` the fields the server computes.
- Require `If-Match` for changes where the version matters.
- Make commands with side effects separate resources.

## Common mistakes

- ❌ Accepting `PATCH` with `application/json` without an agreement on the meaning → ✅ declare a specific type.
- ❌ Assigning all fields of the body to a database object → ✅ an explicit list of changeable fields, otherwise the client will change `role` too.
- ❌ `201` for a repeated `PUT` → ✅ `201` only on creation.

## Related materials

- [REST constraints: cache and ETag](../02-rest-constraints/basics.en.md)
- [API design](../../../system-design/modules/05-api-design/advanced.en.md)

## Sources

- [RFC 9110: If-Match](https://www.rfc-editor.org/rfc/rfc9110.html#name-if-match)
- [RFC 6902: JSON Patch](https://www.rfc-editor.org/rfc/rfc6902.html)
- [RFC 6585: additional codes](https://www.rfc-editor.org/rfc/rfc6585.html)
