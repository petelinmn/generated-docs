---
title: "Versioning and contract evolution: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Versioning and contract evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Services are released independently ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), and consumers update at their own pace. A provider that renames a field breaks other people's systems. The module explains how to change interfaces and events safely. By the end the reader can:

- tell compatible changes from incompatible ones;
- read data "tolerantly" (tolerant reader);
- carry out a rename through a parallel field and deprecation;
- check the compatibility of event schemas.

The module relies on contracts and calls between services ([03 · Service communication](../03-communication/overview.en.md)), contract tests ([11 · Testing](../11-testing/overview.en.md)) and releases without stopping ([12 · Deployment and releases](../12-deployment/overview.en.md)).

## A contract as a promise

An analogy: a power socket. Makers of appliances count on the plug shape; if the standard changed, all appliances would stop working. A service interface is such a socket: it may have many consumers, and you do not control their releases.

A **contract** is the format of a request and response, an event, error codes. Contract changes divide into:

- **compatible**: adding an optional field, a new optional parameter, a new event type;
- **incompatible**: removing or renaming a field, changing a type, a new required field, a change of meaning.

## Tolerant reader

A **tolerant reader** is a consumer rule: read only the needed fields and ignore unknown ones. Then the provider adding fields does not break it.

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

### Walkthrough

- The strict reader fails on the new field `vip` (`v2 strict -> ValueError`) although the change is compatible. The tolerant reader reads `name` and does not notice `vip`.
- The rename (`v3`) breaks both: the tolerant one gets `KeyError 'name'` because the needed field vanished. Tolerance protects against additions, not against removals and renames.
- Conclusion: the consumer tolerates extras, the provider does not remove what is needed.

## Renaming through a parallel field

A rename is done safely in several steps (the "expand / contract" idea, [12 · Deployment and releases](../12-deployment/overview.en.md)): first **add** the new field beside the old one, move consumers over, and only then **remove** the old one.

```python
# Expand/contract for an API field: serve both names during the migration window.
def response(customer, version):
    base = {"id": customer["id"], "full_name": customer["name"]}
    if version == "1":
        base["name"] = customer["name"]        # deprecated alias, kept for old consumers
    return base

c = {"id": 1, "name": "Ada Lovelace"}
print("v1 consumer sees:", response(c, "1"))
print("v2 consumer sees:", response(c, "2"))

usage = {"1": 3, "2": 97}                       # share of calls per version, from metrics
print("calls still on v1:", f"{usage['1']}%", "->", "safe to remove" if usage["1"] == 0 else "keep alias")
```

Output:

```text
v1 consumer sees: {'id': 1, 'full_name': 'Ada Lovelace', 'name': 'Ada Lovelace'}
v2 consumer sees: {'id': 1, 'full_name': 'Ada Lovelace'}
calls still on v1: 3% -> keep alias
```

### Walkthrough

- A version 1 consumer sees both fields: `full_name` and the deprecated `name`. A version 2 consumer sees only `full_name`.
- While 3 % of calls still use version 1, `name` cannot be removed (`keep alias`). The decision is made from usage metrics ([09 · Observability](../09-observability/overview.en.md)), not by feel.
- When the share reaches zero, the field can be removed: old consumers will not suffer.

## Event schema compatibility

Events are stored and read for years ([08 · Event-driven architecture](../08-event-driven/overview.en.md)). A schema registry checks a change before publication.

```python
# Event schema compatibility check: a registry rejects incompatible changes.
def compatible(old, new):
    """Full compatibility for independent releases: old and new code can read each other's data."""
    old_f, new_f = old["fields"], new["fields"]
    problems = []
    for name, spec in new_f.items():
        if name not in old_f and spec.get("required"):
            problems.append(f"new required field '{name}'")
    for name, spec in old_f.items():
        if name not in new_f:
            problems.append(f"removed field '{name}'")
        elif new_f[name]["type"] != spec["type"]:
            problems.append(f"type of '{name}' changed")
    return problems or ["ok"]

v1 = {"fields": {"id": {"type": "int", "required": True}, "amount": {"type": "int", "required": True}}}
v2 = {"fields": {**v1["fields"], "coupon": {"type": "str", "required": False}}}
v3 = {"fields": {**v1["fields"], "currency": {"type": "str", "required": True}}}
v4 = {"fields": {"id": v1["fields"]["id"]}}
print("v1->v2 add optional  :", compatible(v1, v2))
print("v1->v3 add required  :", compatible(v1, v3))
print("v1->v4 remove field  :", compatible(v1, v4))
```

Output:

```text
v1->v2 add optional  : ['ok']
v1->v3 add required  : ["new required field 'currency'"]
v1->v4 remove field  : ["removed field 'amount'"]
```

### Walkthrough

- Adding an optional field (`coupon`) is allowed: `ok`.
- A new **required** field (`currency`) violates compatibility: old data does not contain it.
- Removing a field (`amount`) also violates it: consumers of the old schema expect it.
- The check runs in the provider's build: an incompatible change never reaches publication.

## API versioning

If an incompatible change is necessary, a new version is released: in the path (`/v2/orders`), a header or the content type. Versioning is a last resort: every version means maintaining two implementations. First try to make the change compatible.

## Deprecation

The order for retiring something old: 1) **announce** it deprecated (documentation, a response header); 2) **measure** usage; 3) contact consumers; 4) **remove** it at zero usage or by a deadline announced in advance.

## A scenario: adding a currency to the payment event

The `OrderPaid` event is published by the payment service and read by three consumers: stock, mailing and analytics. The requirement: add the payment currency. Let us look at how to carry out the change without breaking consumers.

### What makes a change compatible

The new field `currency` is added as **optional** with a default value (for example the shop's main currency). Old consumers do not know the field and ignore it: a tolerant reader. New consumers read the field and, when it is missing (in earlier recorded events), use the default. The change is compatible in both directions.

### What would be incompatible

If `currency` were made required, events already in storage do not conform to it, and old producers stop passing the schema registry check. If `amount` were also renamed to `amount_minor` "for clarity", all three consumers would break at once.

### A step-by-step plan

1. A new version with an optional `currency` is registered in the schema registry. The compatibility check passes.
2. The payment service starts filling the field. Consumers do not change.
3. Analytics is updated and starts using `currency`. The other consumers are not affected.
4. When consumers are ready, the field can be made required in a new event version (if really needed), after making sure all producers fill it.

### If the change is truly incompatible

For example the meaning of the amount must change: from roubles to kopecks. The schema will not notice (the type stays a number). The safe path is a new field `amount_minor` beside the old `amount`, documented deprecation of the old one, measuring who still reads it, and removal at zero usage. An alternative is a new event `OrderPaidV2` and migrating consumers one by one.

### How not to forget the consumers

Consumers you do not know are the main risk. Three practices help:

- **Consumer contract tests** ([11 · Testing](../11-testing/overview.en.md)): the provider sees who reads what.
- **Usage metrics** of versions and fields: it is visible who still reads the deprecated one.
- **A service catalogue** with owners ([16 · Organization and ownership](../16-organization/overview.en.md)): there is someone to warn.

### Deadlines and communication

Deprecation is a process with dates: announced, a deadline given, reminded, measured, removed. Without a deadline the deprecated lives forever, and supporting two formats becomes a permanent cost. The deadline depends on consumers: for internal services weeks are enough, for external clients months are needed.

### What to remember

A safe change is an addition. A dangerous one is removal, renaming, a change of type and meaning. Everything dangerous goes through the parallel existence of old and new and is removed only by data on actual usage.

## A scenario: how to change an event with ten subscribers

The "order paid" event is read by stock, bonuses, analytics, notifications and six more consumers. The "amount" field (a number) must be replaced by "amount and currency" (an object). If the type is simply changed, all ten break. Let us consider a safe path.

### The principle: add first, remove later

The change is split into phases, in each of which both old and new participants work.

1. **Expand.** We publish the event with both fields: the old "amount" stays, a new "amount with currency" is added. Old consumers read the old field and do not notice the new one if they ignore unknown fields.
2. **Migrate consumers.** Each team moves to the new field on its own schedule. The sender keeps a list of consumers and tracks who still reads the old field.
3. **Contract.** When the last consumer has moved, the old field is removed. This phase is a separate release, after checking that nobody uses it.

### The tolerant reader rule

A consumer must ignore fields it does not know and must not fail on missing optional ones. Then the sender can add fields without coordination. If a reader is strict and breaks on an unknown field, any extension becomes an event for the whole organisation.

### When a change is incompatible

Sometimes the meaning of a field changes so that compatibility is impossible: for example, the amount used to be in roubles and is now in kopecks. Then a new version of the event or a new event type is created. The old version is published in parallel during the migration period. The sender bears the cost of publishing two versions, but consumers move without haste.

### What to automate

| Check | Where |
|---|---|
| compatibility of the new schema with the previous one | at the sender's build |
| consumer contracts | in the provider's pipeline |
| the list of subscribers and the versions they read | a schema registry and metrics |
| the support period of the old version | a policy and a reminder |

### What not to do

- Change a field's type in place.
- Reuse a field name with a different meaning.
- Remove a field without making sure nobody reads it.
- Assume that all consumers are known: a service the sender does not know about could have become a subscriber.

The answer to "who reads my field" is part of operating an event. Without it any removal remains a bet.

## When to use

| Situation | Approach |
|---|---|
| data must be added to a response | add an optional field |
| a field must be renamed | a parallel field, migration, removal |
| consumers outside your control | an API version and a support period |
| events in a broker | a schema registry with compatibility checks |
| not suitable: removing a field "because nobody uses it" without metrics | breaks an unknown consumer |

Comparison of approaches:

| Criterion | A new API version | A compatible change | Releasing everyone at once |
|---|---|---|---|
| release independence | yes | yes | no |
| maintenance cost | high (two versions) | low | one-off but risky |
| risk of breakage | low | low | high |
| when appropriate | an incompatible change | almost always | one team and one release |

## Try it yourself

1. In the tolerant reader model add one more field `tags` to the response. What does the tolerant reader return?
2. In the parallel field model set the version 1 share to 0. What does the output show?
3. In the schema model change the type of `amount` from `int` to `str`. What does the check return?

<details><summary>Answers</summary>

1. The same `Ada`: extra fields are ignored.
2. `calls still on v1: 0% -> safe to remove`: the old field can be removed.
3. `type of 'amount' changed`: a type change is incompatible.

</details>

## Common beginner mistakes

- ❌ Renaming a field in one step.
- ❌ Strict consumers that fail on extra fields.
- ❌ A new API version for every change.
- ❌ Removing deprecated things without measuring usage.
- ❌ Not checking event schema compatibility before publication.

## Summary

- A compatible change adds; an incompatible one removes, renames or changes a type.
- A tolerant reader protects the consumer from additions.
- Renaming: a parallel field, migration, removal by metrics.
- A schema registry checks event compatibility before publication.
- An API version is a last resort; deprecation follows a procedure.

**Next:** how teams and responsibility for services are organised is in module [16 · Organization and ownership](../16-organization/overview.en.md).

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
