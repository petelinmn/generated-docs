---
title: "Versioning and contract evolution"
lang: en
track: microservices
kind: module
doc: overview
slug: 15-versioning-and-evolution
part: 3
levels: [1, 2, 3, 4]
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Versioning and contract evolution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Services are released independently, so their interfaces must change without breaking consumers. Safe changes add rather than remove or rename: the consumer reads only what it needs (tolerant reader), the old field lives beside the new one while it is still used. For events and APIs, schema compatibility is checked automatically, and deprecation follows an explicit procedure: announce, measure usage, remove.

## Key ideas

- A contract is a promise to consumers; breaking it breaks other people's releases.
- A compatible change adds something optional; an incompatible one removes, renames, changes a type or adds a required field.
- Tolerant reader: the consumer reads only the needed fields and ignores the rest.
- Parallel change: the old and new fields live together during the migration.
- A version in the URL or a header is for truly incompatible changes; it is used rarely.
- A schema registry checks event schema compatibility before publication.
- Deprecation: announce, measure usage, remove at zero.

## Minimal example

The same provider responses seen by a strict and a tolerant reader.

| Provider response | Change | Strict reader (allows only `id`, `name`) | Tolerant reader (takes `name`) |
|---|---|---|---|
| `id`, `name` | original | reads | reads |
| `id`, `name`, `vip` | field added | rejects: unknown field | reads |
| `id`, `full_name` | rename | rejects | rejects: no `name` |


## When to use and when not

- ✅ Services are released independently and have consumers you do not control.
- ✅ Events live long: schemas must evolve compatibly.
- ❌ Do not create a new API version for every change: versions multiply maintenance.
- ❌ Do not remove fields without measuring usage.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | compatible changes, tolerant reader, parallel field, schema checks by example |
| [2. Advanced](advanced.en.md) | kinds of compatibility, API versioning, events, deprecation |
| [3. Expert](expert.en.md) | evolution gotchas, storage and migrations, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)
- Next module: [16 · Organization and ownership](../16-organization/overview.en.md)
- [Testing: contract tests](../11-testing/overview.en.md)
- [Event-driven architecture](../08-event-driven/overview.en.md)
- [Deployment](../12-deployment/overview.en.md)
- [Track glossary](../../glossary.en.md)
- HTTP API versions: [REST API · Versioning and evolution](../../../rest/modules/12-versioning-and-evolution/overview.en.md)
- [03 · Contracts and evolution (Go microservices)](../../../go-microservices/modules/03-contracts/overview.en.md)
