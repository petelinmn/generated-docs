---
title: "Glossary: distributed systems"
lang: en
track: distributed-systems
kind: track
doc: glossary
slug: distributed-systems
tags: [distributed-systems, glossary]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Glossary: distributed systems

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Partial failure

<!-- match: partial failure, partial failures -->

One part of the system fails while the rest keeps working and cannot always tell the failure from a delay. [More](modules/01-fundamentals/basics.en.md)

## Failure model

<!-- match: failure model, failure models, crash-stop, crash-recovery, omission -->

An assumption about how nodes may fail: stop, come back with their disk, lose messages or behave arbitrarily. [More](modules/01-fundamentals/basics.en.md)

## Tail latency

<!-- match: tail latency -->

The latency of the slowest requests, for example the 99th percentile. [More](modules/01-fundamentals/basics.en.md)

## Lamport clock

<!-- match: Lamport clock, Lamport clocks -->

A counter advanced by events and messages; it preserves causal order but cannot tell that events are concurrent. [More](modules/02-time-and-ordering/basics.en.md)

## Vector clock

<!-- match: vector clock, vector clocks -->

A set of per-node counters that shows whether one event happened before another or they are concurrent. [More](modules/02-time-and-ordering/basics.en.md)

## Hybrid logical clock

<!-- match: hybrid logical clock, hybrid logical clocks, HLC -->

A timestamp made of physical time and a logical counter: close to the wall clock and never going back. [More](modules/02-time-and-ordering/basics.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

A property of an operation: repeating it gives the same result as running it once. [More](modules/03-communication/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker, circuit breakers -->

After a series of errors it stops sending requests for a while and then probes again. [More](modules/03-communication/basics.en.md)

## Heartbeat

<!-- match: heartbeat, heartbeats -->

A periodic "I am alive" message; a node is suspected when it stops arriving. [More](modules/04-failure-detection/basics.en.md)

## Failure detector

<!-- match: failure detector, failure detectors -->

A component that suspects nodes of having failed; it can be wrong because a slow node looks like a dead one. [More](modules/04-failure-detection/basics.en.md)

## Gossip

<!-- match: gossip -->

Spreading information by exchanging it with random nodes: it reaches the cluster in a logarithmic number of rounds. [More](modules/04-failure-detection/basics.en.md)

## Replication

<!-- match: replication -->

Keeping copies of data on several nodes for availability and read scaling. [More](modules/05-replication-basics/basics.en.md)

## Quorum

<!-- match: quorum, quorums -->

The minimum number of nodes whose answers complete an operation; write and read quorums overlap when W + R > N. [More](modules/05-replication-basics/basics.en.md)

## Split brain

<!-- match: split brain -->

Two nodes consider themselves the leader at once and both accept writes. [More](modules/05-replication-basics/basics.en.md)

## Linearizability

<!-- match: linearizability, linearizable -->

The system behaves like a single copy: operations are ordered consistently with real time. [More](modules/06-consistency-models/basics.en.md)

## Causal consistency

<!-- match: causal consistency -->

Everyone sees causally related operations in the same order; concurrent ones may be seen in any order. [More](modules/06-consistency-models/basics.en.md)

## Eventual consistency

<!-- match: eventual consistency, eventually consistent -->

If writes stop, replicas eventually converge; there is no guarantee about reads in between. [More](modules/06-consistency-models/basics.en.md)

## CAP theorem

<!-- match: CAP theorem, =CAP -->

During a network partition a system cannot keep both linearizability and an answer from every live node. [More](modules/07-cap-and-pacelc/basics.en.md)

## PACELC

<!-- match: =PACELC -->

An extension of CAP: under a partition choose availability or consistency, else latency or consistency. [More](modules/07-cap-and-pacelc/basics.en.md)

## Consensus

<!-- match: consensus -->

Getting nodes to agree on one value despite failures. [More](modules/08-consensus-and-raft/basics.en.md)

## Raft

<!-- match: =Raft -->

A consensus algorithm with leader election and log replication. [More](modules/08-consensus-and-raft/basics.en.md)

## FLP

<!-- match: =FLP -->

The result that in an asynchronous model, with even one possible crash, no deterministic consensus always terminates. [More](modules/08-consensus-and-raft/basics.en.md)

## Paxos

<!-- match: =Paxos, Multi-Paxos -->

A family of consensus protocols: the prepare phase collects promises and the accept phase gets a value chosen. [More](modules/09-paxos-and-relatives/basics.en.md)

## Two-phase commit

<!-- match: two-phase commit, =2PC -->

An atomic commit protocol: participants vote and a coordinator announces the decision; a coordinator failure can block them. [More](modules/10-distributed-transactions/basics.en.md)

## Saga

<!-- match: saga, sagas -->

A chain of local transactions in which compensating actions run on failure. [More](modules/10-distributed-transactions/basics.en.md)

## Transactional outbox

<!-- match: outbox -->

The message is written to a table in the same transaction as the data and sent separately. [More](modules/10-distributed-transactions/basics.en.md)

## CRDT

<!-- match: =CRDT, CRDTs -->

A data type whose replicas converge without coordination thanks to a commutative, associative and idempotent merge. [More](modules/11-crdt/basics.en.md)

## Last-writer-wins

<!-- match: last-writer-wins, =LWW -->

Conflict resolution by timestamp: the write with the larger one stays, the others are lost. [More](modules/11-crdt/basics.en.md)

## Consistent hashing

<!-- match: consistent hashing -->

Assigning keys on a hash ring so that changing the node count moves only a small share of keys. [More](modules/12-partitioning-and-hashing/basics.en.md)

## Virtual nodes

<!-- match: virtual nodes, vnodes -->

Many ring points for one physical node: they even out the load. [More](modules/12-partitioning-and-hashing/basics.en.md)

## Hot key

<!-- match: hot key, hot keys -->

A key receiving a disproportionately large share of requests. [More](modules/12-partitioning-and-hashing/basics.en.md)

## Sloppy quorum

<!-- match: sloppy quorum -->

Writing to stand-in nodes instead of unreachable owners for availability. [More](modules/13-dynamo-and-leaderless/basics.en.md)

## Merkle tree

<!-- match: Merkle tree, Merkle trees -->

A tree of hashes by which replicas find differences without sending all the data. [More](modules/13-dynamo-and-leaderless/basics.en.md)

## Tombstone

<!-- match: tombstone, tombstones -->

A write with a new version meaning "deleted", so an old copy cannot bring the data back. [More](modules/13-dynamo-and-leaderless/basics.en.md)

## TrueTime

<!-- match: =TrueTime -->

The Spanner clock API returning an interval that contains the true time. [More](modules/14-spanner-and-newsql/basics.en.md)

## Commit wait

<!-- match: commit wait -->

A pause before announcing a commit until the transaction timestamp is certainly in the past. [More](modules/14-spanner-and-newsql/basics.en.md)

## Byzantine fault

<!-- match: Byzantine fault, Byzantine faults, Byzantine node -->

Arbitrary behaviour of a node, including lying differently to different receivers. [More](modules/15-byzantine-faults/basics.en.md)

## PBFT

<!-- match: =PBFT -->

Leader-based BFT consensus with pre-prepare, prepare and commit phases over 3f+1 replicas. [More](modules/15-byzantine-faults/basics.en.md)

## Deterministic simulation

<!-- match: deterministic simulation -->

Running a system with substituted network, time and randomness, reproducible by a seed. [More](modules/16-testing-distributed-systems/basics.en.md)

## Jepsen

<!-- match: =Jepsen -->

Testing live distributed systems: load, fault injection and analysis of the operation history. [More](modules/16-testing-distributed-systems/basics.en.md)
