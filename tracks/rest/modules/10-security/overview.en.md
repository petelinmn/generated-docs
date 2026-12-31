---
title: "10 · Security"
lang: en
track: rest
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 10 · Security

🌐 [Русский](overview.ru.md) · **English**

## In short

An API is open to anyone who can send HTTP. Protection starts with **TLS**, then the server finds out who came (**authentication**) and checks whether this action **on this object** is allowed (**authorization**). The last one breaks most often: a user substitutes someone else's `id`. **CORS** is a separate topic: it is a browser rule, not protection of the API.

## Key ideas

- HTTPS only.
- `401` — we do not know who it is; `403` or `404` — we know, but it is not allowed.
- Permissions are checked on every object, not only at the entrance.
- A client may change only allowed fields.
- CORS does not stop `curl` or other servers.

## Minimal example

```text
GET /orders/2
Authorization: Bearer alice-token

HTTP/1.1 404 Not Found
```

## When to use it and when not

- ✅ Any API whose users are strangers to each other.
- ❌ An API key in page or mobile app code is not a secret.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | token, `401`, other people's objects, fields, CORS |
| [2. Advanced](advanced.en.md) | API keys, OAuth 2.0, JWT, limits |
| [3. Expert](expert.en.md) | pitfalls, OWASP API Top 10, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [06 · Errors](../06-errors/overview.en.md), [09 · Reliability](../09-reliability/overview.en.md)
- Deeper: [API security](../../../application-security/modules/11-api-security/overview.en.md), [OAuth 2.0 and OpenID Connect](../../../identity/overview.en.md)
