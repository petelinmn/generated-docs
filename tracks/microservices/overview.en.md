---
title: "Microservices architecture"
lang: en
track: microservices
kind: track
doc: overview
slug: microservices
tags: [microservices, architecture, patterns, distributed-systems, saga, api-gateway]
versions: "Python 3.13"
default_level: 4
status: draft
updated: 2026-12-23
---

# Microservices architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microservices are a way to build a system from small services, each responsible for its own part of the business, owning its own data, deployed independently and talking to the others over the network. The gain is independent teams and releases, scaling by parts and fault isolation. The price is that everything a function call and a single transaction solved in a monolith now has to be solved explicitly: network failures, data consistency, observability, deployment. The track treats the architecture as a catalog of **patterns**: what the problem is, what the solution is, what it costs and when not to apply it.

**Prerequisites:** [Architecture and system design](../system-design/overview.en.md) (modules 01–09), [Distributed systems](../distributed-systems/overview.en.md) (modules 01–03). The track builds on them and does not repeat the theory.

## How to read the track

Read the modules in order: part one explains why and how to cut a system and how services talk; part two covers the patterns microservices cannot live without in production; part three covers migration, organization and dangerous spots. The **running example** is an online shop: orders, stock, payment, shipping. The same shop first lives as a monolith, then is cut into services, and every pattern solves a concrete problem of this system. The examples in the texts are Python models in a single process: the network, failures and delays are simulated, so everything runs without infrastructure.

## Environment

| What | Tool |
|---|---|
| Example language | Python 3.13: models of services and the network in one process, `sqlite3` from the standard library |
| Real systems | [Docker](../docker/overview.en.md) and [Kubernetes](../kubernetes/overview.en.md), linked from the deployment modules |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Run an example | save the block to a file and run `py -3 file.py` (Windows) or `python3 file.py` |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). The default module detail level is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · What microservices are](modules/01-what-are-microservices/overview.en.md) — monolith, modular monolith, microservices, the price of distribution, when to choose them
- [02 · Decomposition](modules/02-decomposition/overview.en.md) — by business capability and subdomain, bounded contexts, service size, signs of a bad cut
- [03 · Service communication](modules/03-communication/overview.en.md) — synchronous calls (REST, gRPC), asynchronous messages and events, choosing a style
- [04 · Data in microservices](modules/04-data-management/overview.en.md) — database per service, data ownership, API composition, replicated views
- [05 · Gateway and service discovery](modules/05-gateway-and-discovery/overview.en.md) — API gateway, BFF, service discovery, load balancing, configuration

### Part 2. Advanced topics

- [06 · Resilience](modules/06-resilience/overview.en.md) — timeout, retry, circuit breaker, bulkhead, load limiting, fallback
- [07 · Sagas and consistency](modules/07-sagas-and-consistency/overview.en.md) — saga, choreography and orchestration, transactional outbox, inbox, idempotent consumers
- [08 · Event-driven architecture](modules/08-event-driven/overview.en.md) — kinds of events, event sourcing, CQRS, event schema evolution
- [09 · Observability](modules/09-observability/overview.en.md) — logs, metrics, tracing, correlation id, health checks
- [10 · Security](modules/10-security/overview.en.md) — authentication at the edge, identity propagation, mTLS, zero trust, secrets
- [11 · Testing](modules/11-testing/overview.en.md) — test pyramid, contract tests, component tests, testing in production
- [12 · Deployment and releases](modules/12-deployment/overview.en.md) — containers, orchestrator, blue-green, canary, feature flags, GitOps

### Part 3. Expert topics

- [13 · Migration from a monolith](modules/13-migration/overview.en.md) — strangler fig, anti-corruption layer, branch by abstraction, splitting the database
- [14 · Sidecar and service mesh](modules/14-sidecar-and-service-mesh/overview.en.md) — sidecar, ambassador, mesh, the platform team
- [15 · Versioning and contract evolution](modules/15-versioning-and-evolution/overview.en.md) — API and event compatibility, expanding and narrowing, deprecation
- [16 · Organization and ownership](modules/16-organization/overview.en.md) — Conway's law, Team Topologies, service ownership, the platform
- [17 · Anti-patterns](modules/17-antipatterns/overview.en.md) — distributed monolith, chatty services, shared database, nano-services
- [18 · Multi-region and cost](modules/18-multi-region-and-cost/overview.en.md) — multi-region, performance, cost of operation
- [19 · A whole system walk-through](modules/19-case-study/overview.en.md) — the shop from monolith to services with all the patterns

## Related tracks

- [Architecture and system design](../system-design/overview.en.md) — [architecture styles](../system-design/modules/11-architecture-styles/overview.en.md), [reliability](../system-design/modules/09-reliability-patterns/overview.en.md), [distributed transactions](../system-design/modules/10-distributed-transactions/overview.en.md)
- [Distributed systems](../distributed-systems/overview.en.md) — the theory of failures, time and consistency
- [Software design](../software-design/overview.en.md) — DDD and separation principles
- [Kubernetes](../kubernetes/overview.en.md), [Docker](../docker/overview.en.md) — deployment
- [Kafka](../kafka/overview.en.md), [RabbitMQ](../rabbitmq/overview.en.md) — message brokers
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md) — synchronous calls between services
- [Observability](../observability/overview.en.md), [Identity](../identity/overview.en.md), [Testing](../testing/overview.en.md)
- [Glossary](glossary.en.md) — short explanations of the track's concepts

## Sources

- [Microservices.io — Chris Richardson, Pattern language](https://microservices.io/patterns/index.html)
- [Fowler, Lewis. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microsoft. Architecting cloud-native .NET apps](https://learn.microsoft.com/dotnet/architecture/cloud-native/)
