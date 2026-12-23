---
title: "Glossary: Architecture and system design"
lang: en
track: system-design
kind: track
doc: glossary
slug: system-design
tags: [system-design, glossary]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-23
---

# Glossary: Architecture and system design

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Requirements

<!-- match: non-functional requirements, functional requirements -->

Functional — what the system does; non-functional — how fast, reliable and scalable it is. [More](modules/01-design-process/basics.en.md)

## Back-of-envelope

<!-- match: back-of-the-envelope, back-of-envelope, capacity planning -->

A quick order-of-magnitude estimate: requests per second, data volume, traffic. [More](modules/01-design-process/basics.en.md)

## Scalability

<!-- match: scalability, scalable -->

The ability to handle growing load by adding resources. [More](modules/02-scalability-and-load-balancing/basics.en.md)

## Scale up and out

<!-- match: scale up, scale out, horizontal scaling, vertical scaling -->

Vertical — a bigger server; horizontal — more servers. [More](modules/02-scalability-and-load-balancing/basics.en.md)

## Load balancer

<!-- match: load balancer, load balancers, load balancing -->

Spreads requests across servers; L4 works on the connection, L7 on the request content. [More](modules/02-scalability-and-load-balancing/basics.en.md)

## Stateless

<!-- match: stateless, stateful -->

A server keeps no session state between requests, so any instance can serve any request. [More](modules/02-scalability-and-load-balancing/basics.en.md)

## Cache

<!-- match: ~cache, ~caches, ~caching -->

A fast store of copies of frequently needed data. [More](modules/03-caching/basics.en.md)

## Cache invalidation

<!-- match: cache invalidation, ttl, =TTL -->

Removing or refreshing stale entries; TTL sets an entry's lifetime. [More](modules/03-caching/basics.en.md)

## Cache-aside

<!-- match: cache-aside, write-through, write-back, write-behind -->

Cache strategies: the application reads and fills the cache itself (cache-aside) or writes go through the cache. [More](modules/03-caching/basics.en.md)

## CDN

<!-- match: =CDN, content delivery network -->

A distributed network of servers that serves content from the point closest to the user. [More](modules/03-caching/basics.en.md)

## Relational database

<!-- match: relational database, relational databases, nosql -->

Tables with a strict schema, relations and transactions; NoSQL is a family of non-relational models. [More](modules/04-data-storage/basics.en.md)

## Index

<!-- match: ~index, ~indexes -->

A structure that speeds up lookups at the cost of space and write speed. [More](modules/04-data-storage/basics.en.md)

## LSM tree

<!-- match: lsm tree, lsm-tree, b-tree -->

An LSM tree optimises writes (sequential writes and merges), a B-tree optimises reads. [More](modules/04-data-storage/basics.en.md)

## REST

<!-- match: =REST, restful, grpc, graphql -->

API styles: REST — resources over HTTP; gRPC — binary calls; GraphQL — queries for exactly the fields needed. [More](modules/05-api-design/basics.en.md)

## Idempotency

<!-- match: idempotent, idempotency -->

Repeating a request does not change the result; needed for safe retries. [More](modules/05-api-design/basics.en.md)

## Pagination

<!-- match: pagination, cursor pagination -->

Returning large lists in pieces; cursor-based holds up better under changes than offset-based. [More](modules/05-api-design/basics.en.md)

## Replication

<!-- match: replication -->

Keeping copies of data on several nodes for fault tolerance and read speed. [More](modules/06-replication-and-partitioning/basics.en.md)

## Sharding

<!-- match: sharding, shard, shards -->

Splitting data across nodes by a key. [More](modules/06-replication-and-partitioning/basics.en.md)

## Consistent hashing

<!-- match: consistent hashing -->

A key placement scheme in which adding a node moves only a small share of data. [More](modules/06-replication-and-partitioning/basics.en.md)

## CAP theorem

<!-- match: cap theorem, =CAP -->

During a network partition you must choose between consistency and availability. [More](modules/07-consistency-and-cap/basics.en.md)

## Eventual consistency

<!-- match: eventual consistency, eventually consistent -->

If no new writes arrive, all replicas eventually converge to the same value. [More](modules/07-consistency-and-cap/basics.en.md)

## Linearizability

<!-- match: linearizability, linearizable, serializability -->

Operations appear to take effect instantly in one order consistent with real time. [More](modules/07-consistency-and-cap/basics.en.md)

## Message queue

<!-- match: message queue, message queues, kafka, rabbitmq, pub/sub -->

A broker that decouples sender and receiver in time and speed. [More](modules/08-messaging-and-events/basics.en.md)

## At-least-once

<!-- match: at-least-once, at-most-once, exactly-once -->

Delivery guarantees: duplicates possible, loss possible, or exactly-once effect. [More](modules/08-messaging-and-events/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker -->

Stops calls to a failing dependency for a while so as not to worsen the failure. [More](modules/09-reliability-patterns/basics.en.md)

## Retry with backoff

<!-- match: exponential backoff, jitter, backoff -->

Retries with a growing, randomised pause so clients do not all hit the server at once. [More](modules/09-reliability-patterns/basics.en.md)

## Bulkhead

<!-- match: bulkhead, rate limiting, rate limiter -->

Isolating resources so a failure in one part does not drag down the rest; rate limiting protects against overload. [More](modules/09-reliability-patterns/basics.en.md)

## Distributed transaction

<!-- match: distributed transaction, distributed transactions, 2pc, two-phase commit -->

A data change across several systems that must apply everywhere or nowhere. [More](modules/10-distributed-transactions/basics.en.md)

## Saga

<!-- match: saga, sagas -->

A chain of local transactions with compensating actions instead of a global lock. [More](modules/10-distributed-transactions/basics.en.md)

## Microservices

<!-- match: microservice, microservices, monolith -->

A system of small independently deployable services; a monolith is a single application. [More](modules/11-architecture-styles/basics.en.md)

## Consensus

<!-- match: consensus, raft, paxos -->

Agreeing on a value across nodes despite failures; Raft and Paxos solve it. [More](modules/12-consensus-and-coordination/basics.en.md)

## Leader election

<!-- match: leader election -->

Nodes pick one that makes decisions; a lease with a timeout guards against two leaders. [More](modules/12-consensus-and-coordination/basics.en.md)

## Event sourcing

<!-- match: event sourcing -->

State is stored as a sequence of events from which it can be rebuilt. [More](modules/13-event-sourcing-and-cqrs/basics.en.md)

## CQRS

<!-- match: =CQRS -->

Separate models for writing (commands) and reading (queries). [More](modules/13-event-sourcing-and-cqrs/basics.en.md)

## SLI, SLO, SLA

<!-- match: =SLI, =SLO, =SLA, error budget -->

SLI is a measured indicator, SLO a target for it, SLA a contractual commitment; the error budget is the permitted unavailability. [More](modules/14-observability-and-slo/basics.en.md)

## Observability

<!-- match: observability, tracing, metrics -->

The ability to understand a system's state from its metrics, logs and traces. [More](modules/14-observability-and-slo/basics.en.md)

## Zero trust

<!-- match: zero trust, mtls, oauth, =OAuth -->

Every request is verified regardless of which network it came from. [More](modules/15-security-architecture/basics.en.md)

## Multi-region

<!-- match: multi-region, active-active, active-passive, =RPO, =RTO -->

Running in several regions; RPO is tolerable data loss, RTO tolerable recovery time. [More](modules/16-multi-region-and-dr/basics.en.md)

## Rate limiting

<!-- match: rate limit, rate limiting -->

Capping how many requests a client may send per time unit, to protect a service from overload and abuse. [More](modules/09-reliability-patterns/basics.en.md)

## Cache stampede

<!-- match: cache stampede, thundering herd -->

Many requests miss the cache at once after an entry expires and all hit the database together. [More](modules/03-caching/basics.en.md)

## Write-ahead log (WAL)

<!-- match: write-ahead log, WAL -->

A log to which a change is written before the data files, so a crash can be recovered from. [More](modules/04-data-storage/basics.en.md)

## Two-phase commit

<!-- match: two-phase commit, 2PC -->

A protocol where a coordinator asks all participants to prepare and then commits only if all agreed. [More](modules/10-distributed-transactions/basics.en.md)

## Idempotency key

<!-- match: idempotency key -->

A unique id sent with a request so the server can recognize a repeat and not apply the operation twice. [More](modules/05-api-design/basics.en.md)
