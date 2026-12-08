---
title: "12 · HTTP services: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-08
---

# 12 · HTTP services: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Server behaviour and common mistakes.

## Server and client timeouts

| Field | Limits |
|---|---|
| `Server.ReadHeaderTimeout` | reading headers (slowloris protection) |
| `Server.ReadTimeout` | reading the whole request |
| `Server.WriteTimeout` | writing the response |
| `Server.IdleTimeout` | an idle keep-alive connection |
| `Server.MaxHeaderBytes` | header size |
| `Client.Timeout` | the whole request including reading the body |
| `Transport.MaxIdleConnsPerHost` | reused connections per host (2 by default) |

A small `MaxIdleConnsPerHost` under heavy load towards one service keeps opening new connections.

> ⚠️ Check: Transport defaults and the effect under load were not measured here.

## Common mistakes

- No `return` after `http.Error`: the handler keeps writing.
- `w.Header().Set` after `Write` or `WriteHeader` has no effect.
- Shared handler state without synchronization.
- `http.ListenAndServe(":8080", nil)` in production: no timeouts, and `DefaultServeMux` can be extended by any imported package (`net/http/pprof`, for instance).
- A goroutine using `r` or `w` after the handler returned.
- Internal errors in the client response.

## Pattern rules

- `{id}` is one segment, `{path...}` the rest, `{$}` only the exact path with a trailing `/`.
- `/items/` matches the whole subtree; `/items` only that path.
- The most specific pattern wins; two overlapping equals panic at registration.
- `GET` also serves `HEAD`.
- A host may be given: `"GET api.example.com/x"`.
- A panic in a handler does not crash the server: the connection is closed and the stack logged — but the client gets no meaningful response without your own middleware.

> ⚠️ Check: The points about `{$}`, `HEAD`, hosts and the conflict panic were not run here.

## Interview questions

<details><summary>1. What is `http.Handler`?</summary>

An interface with `ServeHTTP`.

→ [basics](basics.en.md#routing)

</details>

<details><summary>2. When to set the status?</summary>

Before writing the body.

→ [basics](basics.en.md#a-json-api)

</details>

<details><summary>3. Is a 404 a client error value?</summary>

No, `err == nil`.

→ [basics](basics.en.md#the-client)

</details>

<details><summary>4. Why close `Body`?</summary>

To release and reuse the connection.

→ [basics](basics.en.md#the-client)

</details>

<details><summary>5. What is middleware?</summary>

A function from `Handler` to `Handler`.

→ [advanced](advanced.en.md#middleware)

</details>

<details><summary>6. What does `Shutdown` do?</summary>

Waits for active requests, accepting no new ones.

→ [advanced](advanced.en.md#timeouts-and-graceful-shutdown)

</details>

<details><summary>7. When is `r.Context()` cancelled?</summary>

When the client leaves or the handler returns.

→ [advanced](advanced.en.md#request-cancellation)

</details>

<details><summary>8. What does `CrossOriginProtection` guard?</summary>

State-changing cross-site requests.

→ [advanced](advanced.en.md#csrf-protection)

</details>

<details><summary>9. Why `ReadHeaderTimeout`?</summary>

Against slow clients.

→ [expert](expert.en.md#server-and-client-timeouts)

</details>

<details><summary>10. What is wrong with `DefaultServeMux`?</summary>

It is global and other packages add to it.

→ [expert](expert.en.md#common-mistakes)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)

## Sources

- [net/http](https://pkg.go.dev/net/http)
- [Routing enhancements](https://go.dev/blog/routing-enhancements)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [Go 1.25 release notes](https://go.dev/doc/go1.25)
