---
title: "03 · Contracts and evolution: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Contracts and evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [gRPC](../02-grpc/overview.en.md), [protobuf schema evolution](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.en.md) · **Time:** ~45 min

## What this module is about

The orders team renamed a field, released on Friday, and the warehouse stopped reserving tea. The build passed, the tests of each team are green: the error lives **between** the services. By the end of the module the reader can:

- tell a safe change from a dangerous one;
- put an automatic check in place;
- change a contract in several steps.

## Model: a bus timetable

A timetable is printed and hangs in thousands of homes. A bus may be added: the old timetable stays true. The 9:00 bus cannot simply be removed: someone will come to the stop. First it is announced that the bus will disappear, then everyone is given time to take the new timetable, and only then it is cancelled.

```mermaid
flowchart LR
  A["add the new"] --> B["move everyone"] --> C["make sure the old is not used"] --> D["remove the old"]
```

## Two sides of compatibility

During a release old and new copies work together, so both are needed:

- **backward**: new code reads old messages;
- **forward**: old code reads new messages.

| Change | Protobuf | JSON |
|---|---|---|
| add a field | ✅ | ✅ if the reader tolerates the unknown |
| remove a field | ⚠️ occupy the number (`reserved`) | ❌ if it is read |
| rename | ✅ in binary form, ❌ in JSON | ❌ |
| change the type | ❌ almost always | ❌ |
| change the number | ❌ | — |
| a new required field in a request | ❌ | ❌ |
| a new enum value | ⚠️ the reader must expect the unknown | ⚠️ |

## Checking with a tool

The saved snapshot of the released version is in the [overview](overview.en.md): `v1.binpb`. The configuration of the check:

`buf.yaml`:

```yaml
version: v2
modules:
  - path: proto
breaking:
  use: [WIRE_JSON]
```

Now an unlucky attempt: the type of the number was changed, `sku` removed, `count` renamed.

`broken.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  string number = 1; // was int64
  int32 quantity = 3; // was count
}
```

```bash
cp broken.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb || echo "exit code $?"
```

```text
proto/shop/orders/v1/orders.proto:5:1:Previously present field "2" with name "sku" on message "OrderCreated" was deleted without reserving the name "sku".
proto/shop/orders/v1/orders.proto:5:1:Previously present field "2" with name "sku" on message "OrderCreated" was deleted without reserving the number "2".
proto/shop/orders/v1/orders.proto:6:3:Field "1" with name "number" on message "OrderCreated" changed type from "int64" to "string".
proto/shop/orders/v1/orders.proto:7:3:Field "3" with name "quantity" on message "OrderCreated" changed option "json_name" from "count" to "quantity".
proto/shop/orders/v1/orders.proto:7:9:Field "3" on message "OrderCreated" changed name from "count" to "quantity".
exit code 100
```

Every line is a breakage at a neighbour's:

- `sku` disappeared, and the number 2 is free: someone will take it for another field, and old messages will be read wrong.
- `int64` → `string`: old data cannot be parsed.
- `count` → `quantity`: everything is fine in binary form, but the name in JSON is different. The rule `WIRE_JSON` checks both forms.

The exit code is not zero, so CI stops the merge. The comparison is made with the main branch: `buf breaking --against '.git#branch=main'`.

## Removing correctly

`reserved.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderCreated {
  reserved 2;
  reserved "sku";
  int64 number = 1;
  int32 count = 3;
}
```

```bash
cp reserved.proto proto/shop/orders/v1/orders.proto
buf breaking --against v1.binpb && echo "compatible on the wire"
```

```text
compatible on the wire
```

`reserved` forbids the number and the name for ever. The tool is content, but it does not know whether anyone **reads** `sku`. This is found out separately: by metrics, by the code of neighbours, by a question in a common channel.

## When to use

| Tool | What for |
|---|---|
| `buf breaking` | protobuf |
| `oasdiff` | OpenAPI |
| a schema registry ([Kafka](../../../kafka/modules/06-schemas-and-serialization/overview.en.md)) | Avro, Protobuf, JSON Schema events |
| [contract tests](../10-testing/overview.en.md) | the meaning and not only the form |

**Does not fit:** a check of the form does not notice that `price` became kopecks instead of roubles. That needs a new field and tests.

## Try it yourself

<details>
<summary>Replace the rule in `buf.yaml` with `WIRE` and check the renaming of `count`.</summary>


The complaints about the name disappear: the binary form does not care about it. If someone reads JSON, the protection is gone.


</details>

<details>
<summary>Add a field with the number 2 and the type `string` instead of the removed `sku`.</summary>


`buf` complains about another name of a field with the same number. Without the check old messages would show the article number in a foreign field.


</details>

## Beginner mistakes

- ❌ "We warned everyone" → ✅ a check in CI.
- ❌ Reusing a field number → ✅ `reserved`.
- ❌ Changing the meaning of a field → ✅ a new field with a new name.
- ❌ Releasing all services at once → ✅ changes that do not require it.

## Summary

- Add; do not remove or rename without preparation.
- Compatibility is checked by a machine, usage by people.
- Removal is the last of four steps.

**Next:** not all neighbours need an answer at once, see [module 04](../04-messaging/overview.en.md).

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Message brokers](../04-messaging/overview.en.md)
- [Versioning and evolution of microservices](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)
- [Protobuf schema evolution](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.en.md)

## Sources

- [Buf: breaking change detection](https://buf.build/docs/breaking/)
- [Protocol Buffers: updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [oasdiff](https://github.com/oasdiff/oasdiff)
