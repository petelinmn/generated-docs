---
title: "04 · chi, Gin and Echo: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin and Echo: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## How routing works

`ServeMux` picks the most specific pattern and panics when conflicting ones are registered. chi, Gin and Echo build a prefix tree of paths: the lookup depends on the path length, not on the number of routes.

## The context

`gin.Context` and `echo.Context` come from a pool and are reused after the response. A reference to them in a background goroutine points at someone else's request. Request cancellation is carried by `c.Request.Context()` (Gin) and `c.Request().Context()` (Echo).

## Gotchas

- `Use` after routes are declared: chi panics, Gin applies it only to routes declared later.
- Gin trusts all proxies when parsing `X-Forwarded-For` until `SetTrustedProxies` is called: `ClientIP` can be forged.
- `c.Set` values are untyped; shared data is better put into `context.Context` under your own keys.
- `middleware.RealIP` in chi trusts client headers; a proxy that overwrites them must stand in front.
- Echo 5 is incompatible with 4: a handler takes `*echo.Context`, examples from old articles do not compile.

## Interview questions

<details>
<summary>What is a router in `net/http` terms?</summary>


A `Handler` choosing another `Handler`.


</details>

<details>
<summary>What can `ServeMux` do since Go 1.22?</summary>


Methods and parameters in patterns.


</details>

<details>
<summary>The main difference between chi and Gin?</summary>


chi keeps the standard signatures.


</details>

<details>
<summary>What does returning `error` from a handler give?</summary>


Uniform error handling.


</details>

<details>
<summary>Why not keep a `gin.Context`?</summary>


It is reused.


</details>

<details>
<summary>How to plug a standard handler into Gin?</summary>


`gin.WrapH`.


</details>

<details>
<summary>404 or 405 for a wrong method?</summary>


`ServeMux` 405; Gin 404 by default.


</details>

<details>
<summary>What does `Abort` do?</summary>


Keeps the following handlers of the chain from running.


</details>

<details>
<summary>The danger of `ClientIP`?</summary>


A forged header without a list of trusted proxies.


</details>

<details>
<summary>When is a framework not needed?</summary>


Few routes and `ServeMux` is enough.


</details>

## Code review checklist

- `http.Server` timeouts are set.
- Panic recovery is connected.
- The admin group is protected by middleware, not a check in every handler.
- The framework context does not go into goroutines.
- Trusted proxies are configured.

## Related materials

- [net/http inside](../01-net-http/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)

## Sources

- [Gin: trusted proxies](https://pkg.go.dev/github.com/gin-gonic/gin#Engine.SetTrustedProxies)
- [Echo API](https://pkg.go.dev/github.com/labstack/echo/v5)
- [chi middleware](https://pkg.go.dev/github.com/go-chi/chi/v5/middleware)
