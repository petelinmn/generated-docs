---
title: "Versioning and contract evolution: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Versioning and contract evolution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): compatible and incompatible changes, tolerant reader, parallel field, schema registry.

## Kinds of compatibility

| Kind | What it means | Needed when |
|---|---|---|
| backward | a new reader reads old data | consumers update before providers or read an archive |
| forward | an old reader reads new data | providers update before consumers |
| full | both | independent releases in any order |

Stored events need backward compatibility (new code reads old records), independent releases need full.

## API versioning strategies

| Way | Example | Remark |
|---|---|---|
| in the path | `/v2/orders` | simple, visible, duplicates routes |
| in a header | `Api-Version: 2` | clean URLs, harder to cache |
| in the content type | `application/vnd.shop.v2+json` | flexible, harder for clients |
| no versions (evolution) | only compatible changes | needs discipline and a tolerant reader |

## Events: what to change carefully

- Add optional fields with a default value.
- Do not change the meaning and type of existing fields.
- For an incompatible change publish a **new event** (`OrderPaidV2`) or a parallel topic and migrate consumers.
- Stored events are brought to the current shape on read (upcasting, [08 · Event-driven architecture](../08-event-driven/overview.en.md)).

## Deprecation in practice

Deprecation signals: a note in the documentation, a `Deprecation`/`Sunset` header in the response, warnings in logs for callers. The deadline is communicated in advance; usage is measured by client.

## Consumer-driven contracts

Contract tests ([11 · Testing](../11-testing/overview.en.md)) record which fields consumers actually use. The provider checks a change against them and sees who it affects before release.

## Compatibility in both directions

During a gradual rollout and when reading old messages two questions matter: will a new reader read an old message, and will an old reader read a new one. The model answers them for a schema of field names and defaults.

```python
# Can a new schema and an old one read each other's messages?
def can_read(reader, writer):
    """reader and writer: field -> default value, or REQUIRED."""
    return [f for f, default in reader.items() if f not in writer and default is REQUIRED]

REQUIRED = object()
v1 = {"id": REQUIRED, "total": REQUIRED}
changes = {
    "add optional field": {**v1, "note": ""},
    "add required field": {**v1, "currency": REQUIRED},
    "remove field": {"id": REQUIRED},
    "rename field": {"id": REQUIRED, "amount": REQUIRED},
}

print(f"{'change':<20}{'new reads old':<16}{'old reads new'}")
for name, v2 in changes.items():
    backward = "yes" if not can_read(v2, v1) else "no"
    forward = "yes" if not can_read(v1, v2) else "no"
    print(f"{name:<20}{backward:<16}{forward}")
```

Output:

```text
change              new reads old   old reads new
add optional field  yes             yes
add required field  no              yes
remove field        yes             no
rename field        no              no
```

| Compatible | What it lets you deploy first |
|---|---|
| new reads old (backward) | consumers |
| old reads new (forward) | the producer |
| both ways (full) | any order |

A rename is incompatible both ways: for a reader it is the removal of one field and the addition of another. It is done by adding the new field, writing both for a while and removing the old one. Real formats have their own rules (in Protocol Buffers a field is identified by number, not name), so the check is left to a schema registry or a linter of your format.

## When to use

| Situation | Approach |
|---|---|
| independent releases in any order | full compatibility |
| stored events | backward compatibility and upcasting |
| a public API with external clients | a version and a support period |
| an internal API with known consumers | evolution and contract tests |
| not suitable: changing a field's meaning under the same name | consumers break silently |

## Try it yourself

1. Which compatibility is needed for events read from an archive?
2. What does the `Sunset` header communicate?
3. How to carry out an incompatible event change without stopping consumers?

<details><summary>Answers</summary>

1. Backward: new code reads old records.
2. The date after which a resource or version will no longer be supported.
3. Publish a new event or a parallel topic, migrate consumers and remove the old one by metrics.

</details>

## Common mistakes

- ❌ Changing a field's meaning under the same name.
- ❌ An API version without a support period for the old one.
- ❌ An event changed incompatibly "in place".

## Related materials

- [Previous module: sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)
- Next module: [16 · Organization and ownership](../16-organization/overview.en.md)
- [Testing: contract tests](../11-testing/overview.en.md)
- [Event-driven architecture](../08-event-driven/overview.en.md)
- [Deployment](../12-deployment/overview.en.md)

## Sources

- [Martin Fowler. TolerantReader](https://martinfowler.com/bliki/TolerantReader.html)
- [Confluent. Schema Evolution and Compatibility](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
- [Microsoft. REST API design: versioning](https://learn.microsoft.com/azure/architecture/best-practices/api-design#versioning-a-restful-web-api)
- [Semantic Versioning 2.0.0](https://semver.org/)
