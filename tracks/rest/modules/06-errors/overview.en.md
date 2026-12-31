---
title: "06 · Errors"
lang: en
track: rest
kind: module
doc: overview
slug: 06-errors
part: 2
levels: [1, 2, 3, 4]
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 06 · Errors

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A status code reports the class of a problem but does not say what exactly is wrong. A client needs an error body of the same shape across the whole API. The standard format is **Problem Details** (RFC 9457): the problem type, a short title, the status, details and any additional fields.

## Key ideas

- The status is for the protocol, the body for a program and a human.
- `type` is a stable identifier of the kind of problem; the client branches on it.
- `title` describes the kind of problem, `detail` the particular occurrence.
- Validation errors are listed all at once, with their location.
- Internal details stay in the log; the client gets an identifier for the search.
- The framework's default responses are brought to the same format.

## Minimal example

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{"type": "https://api.tea.example/problems/out-of-stock",
 "title": "Not enough stock", "status": 409, "available": 1}
```

## When to use and when not

- ✅ Any HTTP API used by someone other than its author.
- ❌ If the platform already has its own adopted format, there is no need to mix two.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Problem Details fields, validation errors, `500` |
| [2. Advanced](advanced.en.md) | a catalogue of types, retries, localization |
| [3. Expert](expert.en.md) | the rules of RFC 9457, gotchas, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [04 · Methods and status codes](../04-methods-and-status-codes/overview.en.md), [05 · Representations](../05-representations/overview.en.md)
- In another stack: [Go web services](../../../go-web/overview.en.md)
