---
title: "Versioning and contract evolution: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Versioning and contract evolution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

Compatibility is a property of a "writer – reader" pair, not of a schema by itself. **Postel's law** (be conservative in what you send, liberal in what you accept) explains the tolerant reader: the reader must withstand extras, the writer must not remove what is needed. In binary formats (Avro, Protobuf) compatibility is defined by schema resolution rules: field numbers, default values, order. A schema registry compares the new schema with previous versions in the chosen mode and rejects an incompatible one.

## Reference

| Change | Backward | Forward |
|---|---|---|
| add an optional field with a default | yes | yes |
| add a required field | no | yes |
| remove an optional field | yes | yes |
| remove a required field | yes | no |
| rename a field | no | no |
| change a type | no | no |
| change the meaning | not defined by the schema | not defined by the schema |

(The table describes the general principle; exact rules depend on the format and the registry. ⚠️ Проверить: in the system you use.)

## Gotchas

### Meaning is not checked by the schema

A schema does not distinguish "amount in roubles" from "amount in kopecks": a change of units under the same type passes the check and breaks calculations. Such changes need a new field and documentation.

### Default values

A new field without a default breaks reading old data. The value must be meaningful ("not set") and must not replace missing data with a false fact.

### Enumerations

A new enumeration value breaks consumers with a strict `switch`. Consumers must have an "unknown value" branch.

### Errors as part of the contract

Error codes and format are a contract too: changing an error code breaks retry and handling logic in clients.

### A support period without an owner

Deprecated things without an owner and a deadline live forever. An owner, a date and measurement are needed.

### Mixed versions

During a release ([12 · Deployment and releases](../12-deployment/overview.en.md)) old and new versions of the provider and consumers run at once; compatibility must withstand all combinations.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| evolution without versions | one implementation | discipline, limited changes |
| a new API version | freedom of change | two implementations to maintain, migrations |
| a schema registry | automatic check | does not check meaning |
| a coordinated release of everyone | simple | independence is lost |

The trade-off: **freedom to change versus the cost of supporting the old**. Compatible evolution plus contract tests is cheaper than versions.

## Interview questions

## Contract evolution checklist

1. Changes are made by adding; removal and renaming go through a parallel migration.
2. Consumers ignore unknown fields.
3. Schema compatibility of events and APIs is checked automatically in the build.
4. Consumer contract tests pass before the provider is released.
5. Usage of deprecated things is measured before removal.
6. Incompatible changes have a version and a support period for the old one.
7. Storage and messages support the old and new formats during a release.

## Interview questions

<details><summary>1. Which contract changes are compatible and which are not?</summary>

Compatible: adding optional fields, parameters and event types. Incompatible: removing and renaming fields, changing a type, a new required field, a change of meaning.

</details>

<details><summary>2. What is a tolerant reader?</summary>

A consumer rule: read only the needed fields and ignore unknown ones so that added fields do not break it.

</details>

<details><summary>3. How to rename a field safely?</summary>

Add the new one beside the old one, move consumers over, measure usage of the old one and remove it at zero (expand/contract).

</details>

<details><summary>4. How do backward and forward compatibility differ?</summary>

Backward: a new reader reads old data. Forward: an old reader reads new data. Independent releases need full compatibility.

</details>

<details><summary>5. What is a schema registry for?</summary>

It stores message schemas and checks the compatibility of a new change with previous versions before publication.

</details>

<details><summary>6. When should a new API version be released?</summary>

When a change is truly incompatible and cannot be done by adding; a version implies a support period for the old one.

</details>

<details><summary>7. How is deprecation carried out?</summary>

Announce (documentation, headers), measure usage, contact consumers and remove at zero usage or by a deadline announced in advance.

</details>

<details><summary>8. How to change an event incompatibly?</summary>

Publish a new event or a parallel topic, migrate consumers, remove the old one by metrics; stored events are brought to the current shape on read.

</details>

<details><summary>9. Gotcha: does a schema check the meaning of a field?</summary>

No: a change of units under the same type passes the check and breaks calculations; a new field and documentation are needed.

</details>

<details><summary>10. Gotcha: is adding a value to an enumeration safe?</summary>

Not always: consumers with strict handling break; an "unknown value" branch is needed.

</details>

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
