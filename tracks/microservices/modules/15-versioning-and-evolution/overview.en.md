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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

```python
# Tolerant reader: a consumer that ignores unknown fields survives additive changes.
import json

def strict(payload):                       # breaks on any new field
    allowed = {"id", "name"}
    data = json.loads(payload)
    extra = set(data) - allowed
    if extra:
        raise ValueError(f"unexpected fields: {sorted(extra)}")
    return data["name"]

def tolerant(payload):                     # reads only what it needs
    return json.loads(payload)["name"]

v1 = '{"id": 1, "name": "Ada"}'
v2 = '{"id": 1, "name": "Ada", "vip": true}'     # additive change
v3 = '{"id": 1, "full_name": "Ada"}'             # breaking: rename

for label, payload in (("v1", v1), ("v2", v2), ("v3", v3)):
    for reader in (strict, tolerant):
        try:
            result = reader(payload)
        except (ValueError, KeyError) as e:
            result = f"{type(e).__name__} {e}"
        print(f"{label} {reader.__name__:8} -> {result}")
```

Output:

```text
v1 strict   -> Ada
v1 tolerant -> Ada
v2 strict   -> ValueError unexpected fields: ['vip']
v2 tolerant -> Ada
v3 strict   -> ValueError unexpected fields: ['full_name']
v3 tolerant -> KeyError 'name'
```

## When to use and when not

- ✅ Services are released independently and have consumers you do not control.
- ✅ Events live long: schemas must evolve compatibly.
- ❌ Do not create a new API version for every change: versions multiply maintenance.
- ❌ Do not remove fields without measuring usage.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | compatible changes, tolerant reader, parallel field, schema checks on models |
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
