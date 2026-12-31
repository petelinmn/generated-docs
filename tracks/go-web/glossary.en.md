---
title: "Glossary: Go web services"
lang: en
track: go-web
kind: track
doc: glossary
slug: go-web
tags: [go-web, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Glossary: Go web services

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## http.Handler

<!-- match: `http.Handler`, `Handler`, `HandlerFunc` -->

An interface with the `ServeHTTP` method: the basis of all HTTP in Go. [More](modules/01-net-http/basics.en.md)

## ServeMux

<!-- match: `ServeMux` -->

The standard Go router: chooses a handler by method, host and path. [More](modules/01-net-http/basics.en.md)

## Graceful shutdown

<!-- match: graceful shutdown, `Shutdown` -->

Stopping a server while letting current requests finish. [More](modules/01-net-http/advanced.en.md)

## multipart

<!-- match: multipart, `multipart/form-data` -->

A request body format of several parts: form fields and files. [More](modules/02-requests-and-responses/basics.en.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

A standard HTTP API error format (RFC 9457). [More](modules/02-requests-and-responses/advanced.en.md)

## Middleware

<!-- match: middleware -->

A function wrapping a handler and doing shared work before and after it. [More](modules/03-middleware/basics.en.md)

## CSRF

<!-- match: CSRF -->

Request forgery: another site sends a request on the user's behalf with their cookies. [More](modules/03-middleware/advanced.en.md)

## CORS

<!-- match: CORS -->

Browser rules allowing a page to read responses from another origin. [More](modules/03-middleware/advanced.en.md)

## Router

<!-- match: router, routers -->

A handler that picks another handler by method and path. [More](modules/04-routers-and-frameworks/basics.en.md)

## JWT

<!-- match: JWT, JWTs -->

A signed token with claims about a user in JSON form. [More](modules/06-authentication/basics.en.md)

## bcrypt

<!-- match: bcrypt -->

A deliberately slow salted password hashing function. [More](modules/06-authentication/basics.en.md)

## OpenAPI

<!-- match: =OpenAPI -->

A format for describing an HTTP API: addresses, parameters, bodies, answers. [More](modules/07-openapi/basics.en.md)

## Spec-first

<!-- match: spec-first -->

A contract file is agreed on first, then server and client code is created from it. [More](modules/07-openapi/basics.en.md)

## oapi-codegen

<!-- match: `oapi-codegen` -->

A generator of Go code from an OpenAPI file: types, a server interface, a client. [More](modules/07-openapi/basics.en.md)

## RoundTripper

<!-- match: `RoundTripper`, `RoundTrip` -->

An interface of one request–answer exchange; it is used to add tokens, retries and to fake the network in tests. [More](modules/08-http-client/advanced.en.md)

## Jitter

<!-- match: jitter -->

A random part of the pause before a retry so that clients do not come at once. [More](modules/08-http-client/advanced.en.md)

## SSRF

<!-- match: =SSRF -->

An attack that makes a server call an internal address. [More](modules/08-http-client/expert.en.md)

## httptest

<!-- match: `httptest`, `NewRecorder` -->

A package for checking handlers: an object that records an answer and a server on a random port. [More](modules/09-testing/basics.en.md)

## Fuzzing

<!-- match: fuzzing -->

Automatic search for input data that breaks a given rule. [More](modules/09-testing/advanced.en.md)

## synctest

<!-- match: `synctest` -->

A package with fake time: timers fire at once when all goroutines wait. [More](modules/09-testing/advanced.en.md)

## Golden file

<!-- match: golden file -->

A saved right answer that a test compares a new one with. [More](modules/09-testing/advanced.en.md)

## SSE

<!-- match: =SSE, `EventSource` -->

Server-sent events: an HTTP answer that does not end and consists of text messages. [More](modules/10-realtime/basics.en.md)

## WebSocket

<!-- match: =WebSocket, =WebSockets -->

A permanent connection between a browser and a server over which both sides speak. [More](modules/10-realtime/basics.en.md)

## ResponseController

<!-- match: `ResponseController`, `Flush`, `SetWriteDeadline` -->

Control over an answer: send the buffer, change the write deadline, take over the connection. [More](modules/10-realtime/advanced.en.md)

## Rate limiting

<!-- match: rate limiting, rate limit, rate limiter, `rate.Limiter` -->

A limit on the number of requests of one client over time; the one who exceeds it gets 429. [More](modules/11-reliability/basics.en.md)

## Load shedding

<!-- match: load shedding -->

A fast refusal of extra requests so that the server can serve the others. [More](modules/11-reliability/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker -->

Stops calling a crashed service after a series of errors and tries again later. [More](modules/11-reliability/advanced.en.md)

## slog

<!-- match: `slog` -->

A structured log from the Go standard library: a message and fields. [More](modules/12-observability/basics.en.md)

## Cardinality

<!-- match: cardinality -->

The number of label combinations of a metric; each is a separate series in memory. [More](modules/12-observability/expert.en.md)

## Trace

<!-- match: trace, traces, `traceparent` -->

A tree of spans of one request through all services. [More](modules/12-observability/advanced.en.md)

## pprof

<!-- match: `pprof` -->

Profiles of a running Go program: processor, memory, goroutines. [More](modules/12-observability/advanced.en.md)
