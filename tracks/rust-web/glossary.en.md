---
title: "Glossary: Rust: web services"
lang: en
track: rust-web
kind: track
doc: glossary
slug: rust-web
tags: [rust-web, glossary]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Glossary: Rust: web services

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## hyper

<!-- match: hyper -->

A Rust library implementing the HTTP protocol. [More](modules/01-axum-hyper-tower/basics.en.md)

## Tower service

<!-- match: Tower service, `Service` -->

A trait "take a request and asynchronously return a response". [More](modules/01-axum-hyper-tower/basics.en.md)

## Handler

<!-- match: handler, handlers -->

An async function answering a route's request. [More](modules/01-axum-hyper-tower/basics.en.md)

## Extractor

<!-- match: extractor, extractors -->

A handler argument type that gets a value from the request. [More](modules/02-extractors-and-responses/basics.en.md)

## Rejection

<!-- match: rejection, rejections, `Rejection` -->

The response a client gets when an extractor cannot parse the request. [More](modules/02-extractors-and-responses/basics.en.md)

## Deserialization

<!-- match: deserialization -->

Turning text or bytes into a value of a type. [More](modules/02-extractors-and-responses/basics.en.md)

## Middleware

<!-- match: middleware -->

Code around a handler that sees the request and the response. [More](modules/03-middleware/basics.en.md)

## Request extensions

<!-- match: request extensions, extensions -->

A store of values travelling with a request inside the server. [More](modules/03-middleware/basics.en.md)

## Application state

<!-- match: application state, `State`, `with_state` -->

A value with shared dependencies, a copy of which every axum handler gets. [More](modules/04-state-and-configuration/basics.en.md)

## FromRef

<!-- match: `FromRef` -->

An axum trait: lets a handler extract a part of the state instead of the whole. [More](modules/04-state-and-configuration/advanced.en.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

A standard JSON format of an error answer, RFC 9457. [More](modules/05-errors-and-validation/expert.en.md)

## Parse, don't validate

<!-- match: parse, don't validate -->

An approach: turn input into a type unable to hold a wrong value. [More](modules/05-errors-and-validation/advanced.en.md)

## Argon2

<!-- match: Argon2, `Argon2` -->

A slow password hash that needs much memory. [More](modules/06-authentication/basics.en.md)

## JWT

<!-- match: JWT -->

A signed record about a user with a limited lifetime, checked without a database. [More](modules/06-authentication/advanced.en.md)

## CORS

<!-- match: CORS, `CorsLayer` -->

Rules by which a browser lets a page read answers from another address. [More](modules/06-authentication/advanced.en.md)

## OpenAPI

<!-- match: OpenAPI -->

A format for a machine-readable description of an HTTP API. [More](modules/07-openapi/basics.en.md)

## operationId

<!-- match: `operationId` -->

A unique name of an operation in an API description; client methods are named after it. [More](modules/07-openapi/basics.en.md)

## utoipa

<!-- match: `utoipa`, utoipa -->

A crate building an OpenAPI description from Rust types and handlers. [More](modules/07-openapi/basics.en.md)

## Idempotency key

<!-- match: idempotency key -->

A random value by which the server recognizes a repeat of the same request. [More](modules/08-http-client/advanced.en.md)

## Circuit breaker

<!-- match: circuit breaker, breaker -->

A wrapper of a call that refuses at once after a series of failures. [More](modules/08-http-client/advanced.en.md)

## Jitter

<!-- match: jitter -->

A random addition to the pause between retries. [More](modules/08-http-client/advanced.en.md)

## oneshot (Tower)

<!-- match: `oneshot` -->

A method that passes one request to a service and awaits the response without a network. [More](modules/09-testing/basics.en.md)

## Integration test

<!-- match: integration test, integration tests -->

A check of several parts together through the public API. [More](modules/09-testing/expert.en.md)

## Readiness

<!-- match: readiness, `/ready` -->

The service's answer to whether requests may be sent to it. [More](modules/10-reliability/basics.en.md)

## Liveness

<!-- match: liveness, `/live` -->

The answer to whether the process has hung; a negative one leads to a restart. [More](modules/10-reliability/basics.en.md)

## Rate limit

<!-- match: rate limit, rate limits -->

A limit on the number of requests of one client per time. [More](modules/10-reliability/advanced.en.md)

## Load shedding

<!-- match: load shedding, `load_shed` -->

An immediate refusal of extra requests instead of a queue. [More](modules/10-reliability/basics.en.md)

## Request identifier

<!-- match: request identifier, request id, `x-request-id` -->

A number linking all log records of one request. [More](modules/11-observability/basics.en.md)

## Trace

<!-- match: trace, traces -->

The tree of spans of one request, including those of different services. [More](modules/11-observability/advanced.en.md)

## traceparent

<!-- match: `traceparent` -->

An HTTP header that passes the numbers of the trace and the parent span. [More](modules/11-observability/advanced.en.md)

## Build profile

<!-- match: build profile, build profiles, `[profile.release]` -->

A set of compiler settings: optimization, debug data, size. [More](modules/12-delivery/basics.en.md)

## p99

<!-- match: p99 -->

The latency that 99% of requests did not exceed. [More](modules/12-delivery/basics.en.md)

## LTO

<!-- match: LTO, `lto` -->

Optimization across crate borders at link time. [More](modules/12-delivery/basics.en.md)

## Coordinated omission

<!-- match: coordinated omission -->

Understating the latency by a generator that waits for a response before a new request. [More](modules/12-delivery/expert.en.md)
