---
title: "Go: web services"
lang: en
track: go-web
kind: track
doc: overview
slug: go-web
tags: [golang, web, net-http, chi, gin, echo]
versions: "Go 1.27, chi 5.5, Gin 1.13, Echo 5.5"
default_level: 4
status: draft
updated: 2026-12-30
---

# Go: web services

🌐 [Русский](overview.ru.md) · **English**

## In short

HTTP services in [Go](../golang/overview.en.md) are built on the standard `net/http`, while routers and frameworks (chi, Gin, Echo) add route groups, middleware and data binding. The track covers a whole service, from a handler to observability and shutdown. [Module 12 of the Go track](../golang/modules/12-http-services/overview.en.md) is the first look.

**Prerequisites:** Go: modules 01–07 and 10 (context); HTTP.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the API of the "Tea Shop" online store.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | Go 1.27 |
| Libraries | `net/http`, chi 5.5, Gin 1.13, Echo 5.5 |
| Tests | `testing`, `net/http/httptest` |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · net/http from the inside](modules/01-net-http/overview.en.md) — `Handler`, `ServeMux`, route patterns, `Server`
- [02 · Requests and responses](modules/02-requests-and-responses/overview.en.md) — JSON, forms, files, body limits
- [03 · Middleware](modules/03-middleware/overview.en.md) — chains, logging, recovery from `panic`
- [04 · chi, Gin and Echo](modules/04-routers-and-frameworks/overview.en.md) — what they add, how they differ, when the standard library is enough

### Part 2. Advanced topics

- [05 · Validation and errors](modules/05-validation-and-errors/overview.en.md) — input checks, one error format
- [06 · Authentication and security](modules/06-authentication/overview.en.md) — sessions, JWT, CORS, CSRF, TLS
- [07 · Contract and OpenAPI](modules/07-openapi/overview.en.md) — spec first, generating a server and a client
- [08 · HTTP client](modules/08-http-client/overview.en.md) — timeouts, connection pool, retries
- [09 · Testing](modules/09-testing/overview.en.md) — `httptest`, integration tests, fuzzing

### Part 3. Expert topics

- [10 · WebSockets and streaming](modules/10-realtime/overview.en.md) — SSE, WebSockets, `ResponseController`
- [11 · Reliability](modules/11-reliability/overview.en.md) — rate limiting, overload, graceful shutdown
- [12 · Observability](modules/12-observability/overview.en.md) — `slog`, metrics, OpenTelemetry, `pprof`

## Related tracks

- [Go](../golang/overview.en.md)
- [Go: databases](../go-databases/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Observability](../observability/overview.en.md)
- [Go: microservices](../go-microservices/overview.en.md)

## Sources

- [net/http](https://pkg.go.dev/net/http)
- [chi](https://go-chi.io/)
- [Gin documentation](https://gin-gonic.com/en/docs/)
- [Echo documentation](https://echo.labstack.com/docs)
