---
title: "03 · Middleware: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Chain order

A typical order from outside in:

| Layer | Why here |
|---|---|
| request id | all following layers need it |
| logging and metrics | they see the final status, rejections included |
| panic recovery | the 500 gets into the log |
| load limiting | reject before expensive work |
| CORS | the preflight request carries no token |
| authentication | before business code |
| CSRF, body limit | before reading the body |

## A panic after the response started

If the handler has already sent part of the body, `recovery` cannot change the status: `http.Error` only appends text. It is safer to abort the connection — `panic(http.ErrAbortHandler)` — so the client does not take a truncated response for a successful one.

## Goroutines

`recover` works only in its own goroutine. A goroutine started from a handler needs its own recovery and must not use `w` after the handler returns.

## The wrapper: what else to consider

- `WriteHeader` with 1xx codes may be called before the main status.
- `io.Copy` uses the original's `ReaderFrom`; a wrapper without it loses the file sending optimisation.
- `http.TimeoutHandler` buffers the response and is incompatible with streaming.

## Interview questions

<details>
<summary>What is middleware in Go?</summary>


`func(http.Handler) http.Handler`.


</details>

<details>
<summary>Which layer runs first?</summary>


The outer one.


</details>

<details>
<summary>How to stop a chain?</summary>


Respond and do not call `next`.


</details>

<details>
<summary>How to learn the response status?</summary>


Wrap the `ResponseWriter`.


</details>

<details>
<summary>Why `Unwrap`?</summary>


So that `ResponseController` reaches `Flush` and deadlines.


</details>

<details>
<summary>Why is the context key your own type?</summary>


Strings from different packages can coincide.


</details>

<details>
<summary>What goes into the context?</summary>


Data that lives with the request.


</details>

<details>
<summary>Does `recover` catch a panic in a child goroutine?</summary>


No.


</details>

<details>
<summary>How does CSRF differ from CORS?</summary>


CSRF is protection from unwanted actions, CORS is permission to read responses.


</details>

<details>
<summary>How to rate limit in a cluster?</summary>


A shared store or a gateway.


</details>

## Code review checklist

- `next` is not called after a rejection.
- Panic recovery exists and sits inside logging.
- The wrapper implements `Unwrap`.
- Context keys are private.
- Tokens and bodies with personal data are not logged.
- Metric labels come from `r.Pattern`.

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [http.TimeoutHandler](https://pkg.go.dev/net/http#TimeoutHandler)
- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
