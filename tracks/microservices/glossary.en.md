---
title: "Glossary: microservices"
lang: en
track: microservices
kind: track
doc: glossary
slug: microservices
tags: [microservices, glossary]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Glossary: microservices

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Microservice

<!-- match: microservice, microservices -->

A small service around one business capability: it owns its data, is deployed independently and talks to others over the network. [More](modules/01-what-are-microservices/basics.en.md)

## Monolith

<!-- match: monolith, monoliths, monolithic -->

An application built and deployed as a single unit, usually with one database. [More](modules/01-what-are-microservices/basics.en.md)

## Modular monolith

<!-- match: modular monolith, modular monoliths -->

A monolith with clear module boundaries inside: each module owns its data and talks to others through an explicit interface. [More](modules/01-what-are-microservices/basics.en.md)

## Distributed monolith

<!-- match: distributed monolith, distributed monoliths -->

A system of services that cannot be deployed or changed separately: all the cost of microservices and none of the gains. [More](modules/01-what-are-microservices/advanced.en.md)

## Conway's law

<!-- match: Conway's law, Conway’s law -->

A system's architecture mirrors the communication structure of the organization that builds it. [More](modules/01-what-are-microservices/advanced.en.md)

## Independent deployment

<!-- match: independent deployment, independently deployable, deployed independently -->

The ability to release a new version of one service without touching the others. The main sign of a real microservice. [More](modules/01-what-are-microservices/basics.en.md)

## Bounded context

<!-- match: bounded context, bounded contexts -->

An area inside which terms and the data model have one meaning. A context boundary is a candidate for a service boundary. [More](modules/02-decomposition/basics.en.md)

## Business capability

<!-- match: business capability, business capabilities -->

What a business does to deliver value: "accept an order", "issue an invoice". Systems are cut into services along capabilities. [More](modules/02-decomposition/basics.en.md)

## Change coupling

<!-- match: change coupling, co-change -->

How often two services are changed in the same changes. A high value signals a wrong boundary. [More](modules/02-decomposition/basics.en.md)

## Synchronous call

<!-- match: synchronous call, synchronous calls -->

The caller waits for the answer. Simple, but it couples services in time. [More](modules/03-communication/basics.en.md)

## Asynchronous message

<!-- match: asynchronous message, asynchronous messages, asynchronous exchange, message queue -->

The sender puts a message into a queue and does not wait for the receiver. The message survives receiver downtime. [More](modules/03-communication/basics.en.md)

## Idempotent consumer

<!-- match: idempotent consumer, idempotent consumers -->

A consumer whose processing of a duplicate does not change the result. Needed with at-least-once delivery. [More](modules/03-communication/basics.en.md)

## Database per service

<!-- match: database per service, database-per-service -->

A pattern: each service owns its data, and others access it only through an API or events. [More](modules/04-data-management/basics.en.md)

## API composition

<!-- match: api composition -->

A read pattern: a separate component assembles an answer by calling several services and combining the results. [More](modules/04-data-management/basics.en.md)

## Eventual consistency

<!-- match: eventual consistency -->

Copies of data may temporarily diverge but converge to one value when no new changes arrive. [More](modules/04-data-management/basics.en.md)

## API gateway

<!-- match: api gateway, gateway -->

A single entry point for clients: it routes requests to services and performs shared checks. [More](modules/05-gateway-and-discovery/basics.en.md)

## BFF

<!-- match: bff, backend for frontend -->

A gateway for a specific kind of client (web, mobile app) that assembles and trims data for its screens. [More](modules/05-gateway-and-discovery/basics.en.md)

## Service discovery

<!-- match: service discovery, service registry -->

The mechanism by which clients find the addresses of live instances of a service while they come and go. [More](modules/05-gateway-and-discovery/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker -->

A pattern: after a series of failures calls to a dependency stop for a while and are rejected at once, letting it recover. [More](modules/06-resilience/basics.en.md)

## Bulkhead

<!-- match: bulkhead -->

An isolation pattern: each dependency has its own resource pool, and a failure of one does not exhaust the shared one. [More](modules/06-resilience/basics.en.md)

## Exponential backoff

<!-- match: exponential backoff, backoff, jitter -->

Each next attempt waits twice as long; randomness (jitter) keeps clients from retrying at the same time. [More](modules/06-resilience/basics.en.md)

## Fallback

<!-- match: fallback, substitute answer -->

A substitute answer when a dependency fails: a cached value, a default or a simplified mode. [More](modules/06-resilience/basics.en.md)

## Saga

<!-- match: saga, sagas -->

A sequence of local transactions in different services; when a step fails, compensating actions are executed. [More](modules/07-sagas-and-consistency/basics.en.md)

## Compensation

<!-- match: compensation, compensations, compensating action, compensating actions -->

A business action that undoes the result of an earlier saga step (refund, cancellation, releasing a reservation). [More](modules/07-sagas-and-consistency/basics.en.md)

## Transactional outbox

<!-- match: transactional outbox, outbox -->

A pattern: the event is written to a table in the same transaction as the data change, and a separate process publishes it to the broker. [More](modules/07-sagas-and-consistency/basics.en.md)

## Orchestration and choreography

<!-- match: orchestration, choreography -->

Two ways to coordinate a saga: a central coordinator or services reacting to each other's events. [More](modules/07-sagas-and-consistency/basics.en.md)

## Event sourcing

<!-- match: event sourcing, event log -->

Storing changes as an immutable sequence of events; the current state is obtained by folding them. [More](modules/08-event-driven/basics.en.md)

## CQRS

<!-- match: cqrs, command query responsibility segregation -->

A pattern: separate models for writes (commands) and reads (queries); the read side is usually built by projections. [More](modules/08-event-driven/basics.en.md)

## Projection

<!-- match: projection, projections, read model -->

A view of data for reads built from an event stream; it can be deleted and rebuilt. [More](modules/08-event-driven/basics.en.md)

## Upcasting

<!-- match: upcasting, upcaster -->

Converting an old event to the current schema version on read. [More](modules/08-event-driven/basics.en.md)

## Correlation id

<!-- match: correlation id, trace id -->

A request identifier passed between services and written into every log record so the records can be joined. [More](modules/09-observability/basics.en.md)

## Distributed tracing

<!-- match: distributed tracing, tracing, span, spans -->

A record of a request's path through services as a tree of spans with durations. [More](modules/09-observability/basics.en.md)

## SLO

<!-- match: slo, sli, error budget -->

A service quality target (for example 99.9 % successful requests) measured by an indicator, the SLI; the allowed error share is the error budget. [More](modules/09-observability/basics.en.md)

## Liveness and readiness

<!-- match: liveness, readiness, health check, health checks -->

Checks: is the process alive (liveness) and is it ready to accept traffic (readiness). [More](modules/09-observability/basics.en.md)

## Authentication and authorisation

<!-- match: authentication, authorization, authorisation -->

Authentication establishes who is calling; authorisation decides what that subject may do. [More](modules/10-security/basics.en.md)

## JWT

<!-- match: jwt, json web token, access token -->

A signed token with claims about the user; the receiver verifies the signature and does not call the issuing server. [More](modules/10-security/basics.en.md)

## Zero trust

<!-- match: zero trust -->

A security model: a position inside the internal network gives no trust, every call is authenticated and authorised. [More](modules/10-security/basics.en.md)

## mTLS

<!-- match: mtls, mutual tls -->

TLS in which both sides present certificates: services authenticate each other and encrypt traffic. [More](modules/10-security/basics.en.md)

## Test pyramid

<!-- match: test pyramid -->

The ratio of tests: many fast unit tests, fewer integration, few end-to-end. [More](modules/11-testing/basics.en.md)

## Contract test

<!-- match: contract test, contract tests, consumer-driven contract -->

A test checking that a provider meets the consumer's expectations described in a contract. [More](modules/11-testing/basics.en.md)

## Test double

<!-- match: test double, stub, mock, fake -->

A replacement of a real dependency in a test: a stub, a fake implementation, a spy. [More](modules/11-testing/basics.en.md)

## Component test

<!-- match: component test, component tests -->

A test of one service as a whole (with real logic) with its external dependencies replaced. [More](modules/11-testing/basics.en.md)

## Rolling update

<!-- match: rolling update, rolling -->

Replacing instances with a new version one by one, with a health check at every step. [More](modules/12-deployment/basics.en.md)

## Blue-green

<!-- match: blue-green, blue green -->

Two identical sets (current and new): traffic is switched over entirely, rollback is switching back. [More](modules/12-deployment/basics.en.md)

## Canary release

<!-- match: canary, canary release -->

Releasing a new version first to a small share of traffic, comparing metrics before a full release. [More](modules/12-deployment/basics.en.md)

## Feature flag

<!-- match: feature flag, feature toggle -->

A condition in code that enables a feature without a new deployment; separates releasing code from enabling a capability. [More](modules/12-deployment/basics.en.md)

## GitOps

<!-- match: gitops -->

An approach: the desired system state is stored in Git and an operator automatically brings the environment to it. [More](modules/12-deployment/basics.en.md)

## Strangler fig

<!-- match: strangler fig, strangler -->

A migration pattern: a facade routes routes to new services in parts until the old system is empty. [More](modules/13-migration/basics.en.md)

## Anti-corruption layer

<!-- match: anti-corruption layer, acl -->

A translating layer that converts the old model into the new context's clean model and keeps the old concepts out. [More](modules/13-migration/basics.en.md)

## Branch by abstraction

<!-- match: branch by abstraction -->

A technique: hide an implementation behind an interface, add a new one and switch without long-lived branches. [More](modules/13-migration/basics.en.md)

## Shadow mode

<!-- match: shadow mode, shadow traffic -->

The new implementation receives the same requests but its result is only compared with the old one and not returned to the user. [More](modules/13-migration/basics.en.md)

## Sidecar

<!-- match: sidecar -->

A helper process running beside a service instance and taking over cross-cutting concerns. [More](modules/14-sidecar-and-service-mesh/basics.en.md)

## Service mesh

<!-- match: service mesh -->

An infrastructure layer of proxies beside services and a common control plane; gives retries, mTLS, metrics and routing without code changes. [More](modules/14-sidecar-and-service-mesh/basics.en.md)

## Data plane and control plane

<!-- match: data plane, control plane -->

The data plane is the proxies through which traffic flows; the control plane hands them policies. [More](modules/14-sidecar-and-service-mesh/basics.en.md)

## Ambassador

<!-- match: ambassador -->

A proxy beside a client that serves its outgoing calls to external services. [More](modules/14-sidecar-and-service-mesh/basics.en.md)

## Tolerant reader

<!-- match: tolerant reader -->

A consumer approach: read only the needed fields and ignore unknown ones so that added fields do not break it. [More](modules/15-versioning-and-evolution/basics.en.md)

## Schema compatibility

<!-- match: schema compatibility, backward compatibility, forward compatibility -->

The property of a new schema to read old data (backward) or to be read by old code (forward). [More](modules/15-versioning-and-evolution/basics.en.md)

## Schema registry

<!-- match: schema registry -->

A store of message schemas that checks their compatibility before publication. [More](modules/15-versioning-and-evolution/basics.en.md)

## Deprecation

<!-- match: deprecation, deprecated -->

The decommissioning procedure: announce, measure usage, remove. [More](modules/15-versioning-and-evolution/basics.en.md)

## Inverse Conway manoeuvre

<!-- match: inverse conway maneuver, inverse conway manoeuvre -->

A technique: design the team structure so as to get the desired architecture. [More](modules/16-organization/basics.en.md)

## Cognitive load

<!-- match: cognitive load -->

The amount of information and tasks a team can hold and maintain; it limits the number of a team's services. [More](modules/16-organization/basics.en.md)

## Platform team

<!-- match: platform team, team topologies -->

A team that provides other teams with internal tools and a self-service platform. [More](modules/16-organization/basics.en.md)

## Nanoservices

<!-- match: nanoservices, nanoservice, nano services -->

Services split so finely that overhead and coupling outweigh the benefit. [More](modules/17-antipatterns/basics.en.md)

## Chatty services

<!-- match: chatty, chatty services, chattiness -->

Interaction in which one operation needs many small calls between services. [More](modules/17-antipatterns/basics.en.md)

## Dependency cycle

<!-- match: dependency cycle, circular dependency -->

A situation where services depend on each other in a loop, directly or through a chain; it requires coordinated deployment. [More](modules/17-antipatterns/basics.en.md)

## Active-active and active-passive

<!-- match: active-active, active-passive -->

Active-active: regions serve traffic at the same time. Active-passive: one serves, the others are on standby. [More](modules/18-multi-region-and-cost/basics.en.md)

## RPO and RTO

<!-- match: rpo, rto, recovery point objective, recovery time objective -->

RPO is the allowed data loss measured in time; RTO is the allowed recovery time. [More](modules/18-multi-region-and-cost/basics.en.md)

## Data residency

<!-- match: data residency -->

A requirement to store and process data in particular regions or countries. [More](modules/18-multi-region-and-cost/basics.en.md)

## FinOps

<!-- match: finops -->

The practice of managing cloud spending jointly by engineers, finance and the business. [More](modules/18-multi-region-and-cost/basics.en.md)

## Idempotency key

<!-- match: idempotency key -->

A unique operation identifier by which a repeated request returns the first result without performing the action again. [More](modules/19-case-study/basics.en.md)
