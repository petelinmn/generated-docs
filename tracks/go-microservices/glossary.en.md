---
title: "Glossary: Go: microservices"
lang: en
track: go-microservices
kind: track
doc: glossary
slug: go-microservices
tags: [go-microservices, glossary]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Glossary: Go: microservices

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Graceful shutdown

<!-- match: graceful shutdown, graceful stop -->

A service stops taking new work, finishes what was begun and exits. [More](modules/01-service-skeleton/basics.en.md)

## Readiness check

<!-- match: `/readyz`, readiness -->

The answer to the platform's question whether requests may be sent to a service. [More](modules/01-service-skeleton/basics.en.md)

## SIGTERM

<!-- match: SIGTERM -->

A system signal asking to finish; after a while a forced one follows. [More](modules/01-service-skeleton/basics.en.md)

## Contract

<!-- match: contract, contracts -->

An agreement between services: which calls, fields and errors are possible. [More](modules/02-grpc/basics.en.md)

## Deadline

<!-- match: deadline, deadlines -->

The moment after which an answer is not needed; it is passed along the chain. [More](modules/02-grpc/basics.en.md)

## Interceptor

<!-- match: interceptor, interceptors -->

Code that runs around every gRPC call. [More](modules/02-grpc/advanced.en.md)

## buf

<!-- match: `buf` -->

A tool for `.proto` files: style, code generation, a compatibility check. [More](modules/02-grpc/basics.en.md)

## Backward compatibility

<!-- match: backward compatibility -->

New code understands messages created by the old one. [More](modules/03-contracts/basics.en.md)

## Forward compatibility

<!-- match: forward compatibility -->

Old code understands messages created by the new one. [More](modules/03-contracts/basics.en.md)

## Tolerant reader

<!-- match: tolerant reader -->

A reader that takes the needed fields and skips unknown ones. [More](modules/03-contracts/expert.en.md)

## Stream

<!-- match: JetStream, stream `ORDERS` -->

A message store in NATS: messages lie there until the term or the space runs out. [More](modules/04-messaging/basics.en.md)

## Consumer

<!-- match: consumer, consumers -->

A service's bookmark in a stream: how far it has read and what is not acknowledged yet. [More](modules/04-messaging/basics.en.md)

## Dead letter queue

<!-- match: dead letter queue, DLQ -->

A place for messages that could not be handled; a human looks into them. [More](modules/04-messaging/basics.en.md)

## At least once

<!-- match: at least once -->

A delivery guarantee: a message is not lost but may come again. [More](modules/04-messaging/basics.en.md)

## Saga

<!-- match: saga, sagas -->

A chain of transactions of different services; on a refusal what was done is undone with reverse actions. [More](modules/06-sagas/basics.en.md)

## Compensation

<!-- match: compensation, compensations -->

An action that undoes a done step in meaning. [More](modules/06-sagas/basics.en.md)

## Pivot step

<!-- match: pivot step, pivot -->

A step after which a saga is no longer undone but only brought to the end. [More](modules/06-sagas/basics.en.md)

## Orchestrator

<!-- match: orchestrator, orchestration -->

The participant that knows the order of a saga's steps and stores its state. [More](modules/06-sagas/advanced.en.md)

## Outbox

<!-- match: outbox -->

A table of outgoing events: written in one transaction with the data, sent separately. [More](modules/05-data-and-outbox/basics.en.md)

## Inbox

<!-- match: inbox -->

A table of numbers of already handled messages; repeats are recognised by it. [More](modules/05-data-and-outbox/basics.en.md)

## Idempotency key

<!-- match: idempotency key -->

The number of an intention that a client repeats so that an action is not done twice. [More](modules/05-data-and-outbox/advanced.en.md)

## CDC

<!-- match: CDC -->

Reading changes from a database log instead of polling tables. [More](modules/05-data-and-outbox/expert.en.md)

## Circuit breaker

<!-- match: circuit breaker, breaker -->

Stops calls to a neighbour after a series of failures and tries again from time to time. [More](modules/07-resilience/basics.en.md)

## Jitter

<!-- match: jitter -->

A random part of a pause, so that clients do not repeat at the same time. [More](modules/07-resilience/basics.en.md)

## Bulkhead

<!-- match: bulkhead, bulkheads -->

A separate limit of simultaneous calls for every neighbour. [More](modules/07-resilience/advanced.en.md)

## Load shedding

<!-- match: load shedding -->

A quick refusal of extra requests so that the others are served in time. [More](modules/07-resilience/advanced.en.md)

## Trace

<!-- match: trace, traces -->

The way of one request through all services. [More](modules/08-observability/basics.en.md)

## Span

<!-- match: span, spans -->

One operation within a trace: a name, a start, an end, a parent. [More](modules/08-observability/basics.en.md)

## Series

<!-- match: series -->

A sequence of numbers for one combination of metric labels. [More](modules/08-observability/advanced.en.md)

## Error budget

<!-- match: error budget -->

The share of failures allowed by a reliability promise. [More](modules/08-observability/expert.en.md)

## mTLS

<!-- match: mTLS -->

TLS in which both sides show a certificate. [More](modules/09-security/basics.en.md)

## Zero trust

<!-- match: zero trust -->

An approach in which every call is checked, even an internal one. [More](modules/09-security/basics.en.md)

## JWT

<!-- match: JWT -->

A signed note about who its owner is, for whom it is and until when. [More](modules/09-security/advanced.en.md)

## BOLA

<!-- match: BOLA -->

A hole that opens someone else's object by its number. [More](modules/09-security/expert.en.md)

## Contract test

<!-- match: contract test, contract tests -->

A check of each side separately against a common description of requests and answers. [More](modules/10-testing/basics.en.md)

## Fake

<!-- match: fake -->

A replacement for a neighbour in a test. [More](modules/10-testing/basics.en.md)

## Golden file

<!-- match: golden file, golden files -->

A saved correct output with which a test compares a new one. [More](modules/10-testing/expert.en.md)

## Distroless

<!-- match: distroless -->

An image base without a shell and utilities. [More](modules/11-delivery/basics.en.md)

## Readiness

<!-- match: readiness -->

Whether requests may be sent to a copy. [More](modules/11-delivery/advanced.en.md)

## Expand and contract

<!-- match: expand and contract -->

Changing a database in small steps with which both the old and the new version work. [More](modules/11-delivery/advanced.en.md)

## Canary release

<!-- match: canary -->

A new version that gets a small share of requests. [More](modules/11-delivery/expert.en.md)
