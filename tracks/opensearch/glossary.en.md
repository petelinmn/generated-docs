---
title: "Glossary: OpenSearch"
lang: en
track: opensearch
kind: track
doc: glossary
slug: opensearch
tags: [opensearch, glossary]
versions: "OpenSearch 3.10; Python opensearch-py 3.2"
status: draft
updated: 2026-12-09
---

# Glossary: OpenSearch

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Index

<!-- match: ~index, ~indices, ~indexes -->

A logical collection of documents split into shards; roughly the analogue of a table in a relational database. [More](modules/01-opensearch-basics/basics.en.md)

## Document

<!-- match: ~document, ~documents -->

The unit of data in an index — a JSON object with an ID. [More](modules/01-opensearch-basics/basics.en.md)

## Shard

<!-- match: shard, shards -->

A slice of an index — a standalone Lucene index; searches run on all shards in parallel. [More](modules/07-cluster-and-shards/basics.en.md)

## Replica

<!-- match: replica, replicas -->

A copy of a shard on another node: it adds fault tolerance and speeds up reads. [More](modules/07-cluster-and-shards/basics.en.md)

## Lucene

<!-- match: lucene -->

The full-text search library that OpenSearch shards are built on. [More](modules/01-opensearch-basics/basics.en.md)

## Inverted index

<!-- match: inverted index -->

A "term → list of documents" structure that finds documents by words quickly. [More](modules/01-opensearch-basics/basics.en.md)

## Mapping

<!-- match: mapping, mappings -->

The index schema: field types and how they are indexed. [More](modules/02-mappings-and-analysis/basics.en.md)

## Analyzer

<!-- match: analyzer, analyzers -->

A chain of character filters → tokenizer → token filters that turns text into terms. [More](modules/02-mappings-and-analysis/basics.en.md)

## Tokenizer

<!-- match: tokenizer, tokenizers -->

The part of an analyzer that splits text into tokens. [More](modules/02-mappings-and-analysis/basics.en.md)

## Text and keyword

<!-- match: `text`, `keyword` -->

`text` is analyzed for full-text search; `keyword` is stored as is for exact matching, sorting and aggregations. [More](modules/02-mappings-and-analysis/basics.en.md)

## Query DSL

<!-- match: query dsl -->

The OpenSearch JSON query language: `match`, `term`, `bool` and others. [More](modules/03-search-queries/basics.en.md)

## Bool query

<!-- match: bool query, bool queries, `bool` -->

Combines queries with `must`, `should`, `filter` and `must_not`. [More](modules/03-search-queries/basics.en.md)

## Relevance

<!-- match: relevance, relevancy -->

How well a document matches a query; in OpenSearch it is expressed as the `_score`. [More](modules/06-relevance-tuning/basics.en.md)

## BM25

<!-- match: bm25 -->

The default scoring function: it accounts for term frequency, term rarity and field length. [More](modules/06-relevance-tuning/basics.en.md)

## Aggregation

<!-- match: aggregation, aggregations -->

A computation over search results: buckets, metrics and pipeline calculations. [More](modules/04-aggregations/basics.en.md)

## Bulk API

<!-- match: bulk api, `_bulk` -->

A single request carrying a batch of index, update or delete operations — the main way to load data fast. [More](modules/05-indexing-at-scale/basics.en.md)

## Refresh

<!-- match: refresh, refresh_interval -->

The operation that makes written documents visible to search; once a second by default. [More](modules/05-indexing-at-scale/basics.en.md)

## Segment

<!-- match: segment, segments -->

An immutable index file inside a shard; segments are merged in the background. [More](modules/05-indexing-at-scale/basics.en.md)

## Translog

<!-- match: translog, transaction log -->

A shard's log of recent operations from which data is recovered after a crash until the next flush. [More](modules/05-indexing-at-scale/basics.en.md)

## Cluster

<!-- match: ~cluster, ~clusters -->

A group of OpenSearch nodes that store data and serve queries together. [More](modules/07-cluster-and-shards/basics.en.md)

## Node

<!-- match: ~node, ~nodes -->

A single OpenSearch instance in a cluster; it can be cluster manager, data, ingest and so on. [More](modules/07-cluster-and-shards/basics.en.md)

## Cluster manager

<!-- match: cluster manager, cluster_manager -->

The node that manages cluster state: it creates indexes and allocates shards (formerly master). [More](modules/07-cluster-and-shards/basics.en.md)

## Cluster health

<!-- match: cluster health, `green`, `yellow` -->

The `green`, `yellow` or `red` status: all shards allocated / replicas missing / primary shards missing. [More](modules/07-cluster-and-shards/basics.en.md)

## Index State Management

<!-- match: index state management, ism, index lifecycle -->

Plugin policies that automatically move an index between states: rollover, close, delete. [More](modules/08-index-lifecycle/basics.en.md)

## Rollover

<!-- match: rollover -->

Creating a new index once a size, age or document-count limit is reached. [More](modules/08-index-lifecycle/basics.en.md)

## Alias

<!-- match: alias, aliases -->

A stable name pointing to one or more indexes; it lets you swap indexes without changing clients. [More](modules/08-index-lifecycle/basics.en.md)

## Vector search

<!-- match: vector search, k-nn, knn, `knn_vector` -->

Finding the nearest vectors (embeddings) by distance rather than by words. [More](modules/09-vector-search/basics.en.md)

## HNSW

<!-- match: hnsw -->

A graph-based approximate nearest neighbour algorithm: fast, with tunable accuracy. [More](modules/09-vector-search/basics.en.md)

## Embedding

<!-- match: embedding, embeddings -->

A numeric vector representing the meaning of text or another object. [More](modules/09-vector-search/basics.en.md)

## Ingest pipeline

<!-- match: ingest pipeline, ingest pipelines -->

A chain of processors that transforms a document before indexing. [More](modules/13-ingest-pipelines/basics.en.md)

## Snapshot

<!-- match: snapshot, snapshots -->

A backup of indexes or cluster state in a repository (S3, file system). [More](modules/12-monitoring-and-snapshots/basics.en.md)

## Security plugin

<!-- match: security plugin -->

The plugin for authentication, role-based authorization and TLS encryption. [More](modules/11-security/basics.en.md)

## Role

<!-- match: ~role, ~roles -->

A set of cluster and index permissions assigned to users through role mapping. [More](modules/11-security/basics.en.md)

## Elasticsearch

<!-- match: elasticsearch -->

The project OpenSearch was forked from; the APIs are largely compatible but diverge in new features. [More](modules/15-elasticsearch/basics.en.md)

## Deep pagination

<!-- match: scroll, search_after, `search_after`, `scroll` -->

Ways to page deeply without the expensive `from`/`size`. [More](modules/05-indexing-at-scale/basics.en.md)

## Doc values

<!-- match: doc values, doc_values, fielddata -->

An on-disk columnar structure used for sorting and aggregations; `fielddata` is the in-memory equivalent for `text`. [More](modules/04-aggregations/basics.en.md)
