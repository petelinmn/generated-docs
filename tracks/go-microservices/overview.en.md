---
title: "Go: microservices"
lang: en
track: go-microservices
kind: track
doc: overview
slug: go-microservices
tags: [golang, microservices, grpc, messaging, observability]
versions: "Go 1.27, gRPC"
default_level: 4
status: draft
updated: 2027-01-01
---

# Go: microservices

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about implementing microservices in [Go](../golang/overview.en.md): contracts and gRPC, brokers, data consistency, resilience and observability. The patterns without code are covered in the [Microservice architecture](../microservices/overview.en.md) track.

**Prerequisites:** Go: modules 01–12; the Go web services and databases tracks help.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is an online shop made of order, stock and payment services.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | Go 1.27 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `go mod init learn`, paste the code into `main.go`, `go run .` |
| Servers | a broker and a database in Docker |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · A service skeleton](modules/01-service-skeleton/overview.en.md) — project layout, configuration, shutdown
- [02 · gRPC](modules/02-grpc/overview.en.md) — protobuf, server and client, errors and deadlines
- [03 · Contracts and evolution](modules/03-contracts/overview.en.md) — schema compatibility, versions, CI checks
- [04 · Messaging](modules/04-messaging/overview.en.md) — Kafka and NATS, acknowledgements, redelivery

### Part 2. Advanced topics

- [05 · Data and the outbox](modules/05-data-and-outbox/overview.en.md) — a database per service, transactional outbox, idempotency
- [06 · Sagas](modules/06-sagas/overview.en.md) — orchestration and choreography, compensations
- [07 · Resilience](modules/07-resilience/overview.en.md) — timeouts, retries, circuit breaker, load limiting
- [08 · Observability](modules/08-observability/overview.en.md) — `slog`, OpenTelemetry, metrics, traces

### Part 3. Expert topics

- [09 · Security](modules/09-security/overview.en.md) — mTLS, tokens, identity propagation
- [10 · Testing](modules/10-testing/overview.en.md) — contract and integration tests, testcontainers
- [11 · Delivery](modules/11-delivery/overview.en.md) — images, Kubernetes, health checks, releases

## Related tracks

- [Go](../golang/overview.en.md)
- [Go: web services](../go-web/overview.en.md)
- [Microservice architecture](../microservices/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Kafka](../kafka/overview.en.md)

## Sources

- [gRPC: Go](https://grpc.io/docs/languages/go/)
- [OpenTelemetry: Go](https://opentelemetry.io/docs/languages/go/)
