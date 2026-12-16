---
title: "Glossary: MongoDB"
lang: en
track: mongodb
kind: track
doc: glossary
slug: mongodb
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Glossary: MongoDB

🌐 [Русский](glossary.ru.md) · **English**

## BSON

<!-- match: =BSON -->

The binary format of MongoDB documents: JSON with extra types such as date, ObjectId and Decimal128. [Read more](modules/01-document-model/basics.en.md)

## ObjectId

<!-- match: =ObjectId -->

The default 12-byte document identifier; it starts with the creation time. [Read more](modules/01-document-model/basics.en.md)

## Embedding and referencing

<!-- match: embedding -->

Two ways to model a relation: nest the data inside a document or keep the identifier of another one. [Read more](modules/04-data-modeling/basics.en.md)

## ESR rule

<!-- match: =ESR -->

The order of fields in a compound index: Equality, Sort, Range. [Read more](modules/05-indexes/advanced.en.md)

## Multikey index

<!-- match: multikey -->

An index on an array field: each element gets its own entry. [Read more](modules/05-indexes/basics.en.md)

## Aggregation pipeline

<!-- match: aggregation pipeline, aggregation pipelines -->

A chain of document processing stages on the server: filtering, grouping, joining. [Read more](modules/06-aggregation/basics.en.md)

## Write concern

<!-- match: write concern -->

How many members must acknowledge a write before it is reported as successful. [Read more](modules/08-transactions-and-consistency/basics.en.md)

## Read concern

<!-- match: read concern -->

How well-confirmed the data returned by a read must be. [Read more](modules/08-transactions-and-consistency/advanced.en.md)

## Replica set

<!-- match: replica set, replica sets -->

A group of MongoDB servers with the same data: the primary takes writes, secondaries repeat them. [Read more](modules/09-replication/basics.en.md)

## Oplog

<!-- match: oplog -->

The operation log of a replica set from which secondaries repeat the changes of the primary. [Read more](modules/09-replication/basics.en.md)

## Change stream

<!-- match: change stream, change streams -->

A subscription to changes of a collection, a database or a cluster. [Read more](modules/11-change-streams/basics.en.md)

## Resume token

<!-- match: resume token -->

A position mark in a change stream from which reading can continue after a break. [Read more](modules/11-change-streams/advanced.en.md)

## Shard key

<!-- match: shard key, shard keys -->

The field or fields by whose values documents are spread over shards. [Read more](modules/12-sharding/basics.en.md)

## mongos

<!-- match: mongos -->

The router of a sharded cluster through which the application works. [Read more](modules/12-sharding/basics.en.md)

## WiredTiger

<!-- match: WiredTiger -->

The default MongoDB storage engine: cache, journal, compression, MVCC. [Read more](modules/13-storage-engine/basics.en.md)
