---
title: "Distributed systems"
lang: en
track: distributed-systems
kind: track
doc: overview
slug: distributed-systems
tags: [distributed-systems, consensus, raft, consistency, replication]
versions: ""
default_level: 4
status: draft
updated: 2026-12-28
---

# Distributed systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A distributed system is a set of machines that communicate over a network and act as one. The network loses messages, machines crash and clocks drift, so simple things (event order, an agreed value, a transaction) become hard. The track provides the theory behind [Kafka](../kafka/overview.en.md), databases and [system design](../system-design/overview.en.md): failure models, consistency, consensus, replication and ways to test.

**Prerequisites:** [Networks](../networks/overview.en.md), [System design](../system-design/overview.en.md) (modules 01–08), [Algorithms](../algorithms/overview.en.md).

## Environment

The track is theoretical: there is nothing to install or run.

| What | How it is covered |
|---|---|
| Algorithms and protocols | diagrams, step-by-step traces, tables and calculations; pseudocode only where the idea cannot be conveyed without it |
| Real systems | from papers and documentation, such places are marked ⚠️ |
| Exercises | design and analysis tasks, answers under spoilers |

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Distributed systems fundamentals](modules/01-fundamentals/overview.en.md) — why it is hard, failure models, fallacies of networking
- [02 · Time and ordering](modules/02-time-and-ordering/overview.en.md) — physical clocks, Lamport clocks, vector and hybrid clocks
- [03 · Communication](modules/03-communication/overview.en.md) — RPC, delivery semantics, idempotence, timeouts and retries
- [04 · Failure detection](modules/04-failure-detection/overview.en.md) — heartbeat, phi accrual, gossip
- [05 · Replication basics](modules/05-replication-basics/overview.en.md) — primary-backup, chain replication, quorums

### Part 2. Advanced topics

- [06 · Consistency models](modules/06-consistency-models/overview.en.md) — linearizability, sequential, causal, eventual
- [07 · CAP and PACELC](modules/07-cap-and-pacelc/overview.en.md) — what the theorems actually claim
- [08 · Consensus and Raft](modules/08-consensus-and-raft/overview.en.md) — the FLP impossibility, leader election, log replication
- [09 · Paxos and related protocols](modules/09-paxos-and-relatives/overview.en.md) — Multi-Paxos, Viewstamped Replication, Zab
- [10 · Distributed transactions](modules/10-distributed-transactions/overview.en.md) — 2PC, 3PC, sagas, outbox
- [11 · CRDTs and conflict resolution](modules/11-crdt/overview.en.md) — G-Counter, OR-Set, last-write-wins, operational transformation

### Part 3. Expert topics

- [12 · Partitioning and hashing](modules/12-partitioning-and-hashing/overview.en.md) — consistent hashing, rendezvous hashing, rebalancing
- [13 · Leaderless systems](modules/13-dynamo-and-leaderless/overview.en.md) — sloppy quorum, hinted handoff, read repair, anti-entropy
- [14 · Spanner and NewSQL](modules/14-spanner-and-newsql/overview.en.md) — TrueTime, distributed SQL
- [15 · Byzantine faults](modules/15-byzantine-faults/overview.en.md) — PBFT, blockchain consensus (an overview)
- [16 · Testing distributed systems](modules/16-testing-distributed-systems/overview.en.md) — Jepsen, deterministic simulation, fault injection, TLA+

## Related tracks

- [Microservices architecture](../microservices/overview.en.md) — the theory applied to services
- [System design](../system-design/overview.en.md) — scaling in practice
- [Networks](../networks/overview.en.md) — the unreliable network as the starting model
- [Database internals](../databases-internals/overview.en.md) — replication and transactions
- [Kafka](../kafka/overview.en.md) — a replicated log
- [Kubernetes](../kubernetes/overview.en.md) — etcd and Raft under the hood
- [Redis](../redis/overview.en.md) — replication and cluster
- [Observability](../observability/overview.en.md) — tracing distributed requests
- [Testing](../testing/overview.en.md) — deterministic tests
- [Glossary](glossary.en.md) — short explanations of concepts used in the track
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [In Search of an Understandable Consensus Algorithm (Raft)](https://raft.github.io/raft.pdf)
- [Lamport. Time, Clocks, and the Ordering of Events in a Distributed System](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
- Martin Kleppmann. Designing Data-Intensive Applications (O'Reilly)
