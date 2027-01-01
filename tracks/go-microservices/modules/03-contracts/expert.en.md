---
title: "03 · Contracts and evolution: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Contracts and evolution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## The unknown is kept in protobuf

`proto/shop/orders/v1/orders.proto`:

```protobuf
syntax = "proto3";
package shop.orders.v1;
option go_package = "shop/gen/orders/v1;ordersv1";

message OrderV1 { int64 number = 1; }
message OrderV2 { int64 number = 1; string city = 2; Status status = 3; }
enum Status { STATUS_UNSPECIFIED = 0; STATUS_PAID = 1; STATUS_GIFT = 2; }
```

`cmd/main.go`:

```go
package main

import (
	"fmt"

	"google.golang.org/protobuf/encoding/protojson"
	"google.golang.org/protobuf/proto"

	ordersv1 "shop/gen/orders/v1"
)

func main() {
	sent, _ := proto.Marshal(&ordersv1.OrderV2{Number: 1001, City: "Omsk", Status: ordersv1.Status_STATUS_GIFT})

	var old ordersv1.OrderV1 // an old service knows only the number
	fmt.Println(proto.Unmarshal(sent, &old), old.GetNumber(), "unknown bytes:", len(old.ProtoReflect().GetUnknown()))

	passed, _ := proto.Marshal(&old) // and passes the message on
	var again ordersv1.OrderV2
	proto.Unmarshal(passed, &again)
	fmt.Println("city survived:", again.GetCity(), again.GetStatus())

	text, _ := protojson.Marshal(&old)
	fmt.Println("through JSON:", string(text))
}
```

```bash
buf generate
go run ./cmd
```

```text
<nil> 1001 unknown bytes: 8
city survived: Omsk STATUS_GIFT
through JSON: {"number":"1001"}
```

The old service knows only the number. It kept the other 8 bytes in "unknown fields" and passed them on: the city and the status survived. But once it goes through JSON, they are gone. So a mediator must not turn protobuf into JSON and back.

It is also visible that `int64` in JSON is a string `"1001"`. JavaScript does not store big integers exactly, and `protojson` protects from this.

## Enums

A new value is a hidden breakage. An old reader gets the number 2 it does not know: a `switch` without `default` silently does nothing.

- The first value is `…_UNSPECIFIED = 0`: "was not sent".
- A `switch` has a `default` with clear behaviour: most often, set the message aside.
- First the readers are updated, then the sender begins to send the new value.

## The order of releases

| Change | Who goes first | Why |
|---|---|---|
| a new field in an answer | the server | clients skip it |
| a new optional field in a request | the server | the client has where to send it |
| a new required field | never at once | first optional, then the check |
| a new enum value | the readers | otherwise they meet the unknown |
| removing a field from an answer | the clients | not while they read it |
| a rollback | the previous version has to read what is already written | check before the release |

The last line is the most forgotten: the new version wrote a new form to the database or the broker, the release was rolled back, and the old code does not understand it.

## Reference of buf rules

| Group | What it forbids |
|---|---|
| `FILE` (default) | everything that breaks generated code, even a move to another file |
| `PACKAGE` | the same within a package |
| `WIRE_JSON` | breakages of the binary form and JSON |
| `WIRE` | only of the binary form |

`FILE` is needed if you hand generated code out to neighbours. `WIRE_JSON` is the minimum for services.

## Where to keep contracts

| Place | Plus | Minus |
|---|---|---|
| in the server's repository | next to the code, one merge | neighbours copy or pull a module |
| a separate repository | everything is visible, common rules | two merges for one change |
| a registry (BSR, Apicurio) | versions, a check at the entrance | one more system |

For Go the first way is convenient: the server publishes the package `gen` as a module with a version, a neighbour runs `go get`.

## Gotchas

- **A semantic breakage:** the field is the same, and the meaning is different. The tool is silent.
- **Tightening a check** is a breakage too: yesterday 300 characters were accepted, today 100.
- **The order in a list** is considered a promise by readers even if you never gave it (Hyrum's law).
- **Protobuf messages in a hash or a signature:** the order of bytes is not guaranteed between library versions.
- **`encoding/json` ignores the case** of names when reading: `City` and `city` get into one field.

## Interview questions

<details>
<summary>What is forward compatibility?</summary>


Old code reads new messages.


</details>

<details>
<summary>Why must a field number not be reused?</summary>


Old messages with this number would be read as another field.


</details>

<details>
<summary>Does renaming a protobuf field break anything?</summary>


The binary form, no; JSON and generated code, yes.


</details>

<details>
<summary>How to remove a field?</summary>


Make sure it is not read, remove it and occupy the number and the name with `reserved`.


</details>

<details>
<summary>What is dangerous about a new enum value?</summary>


An old reader does not know it; a `default` and updating the readers first are needed.


</details>

<details>
<summary>How to change the type of a field?</summary>


Add a new field, write both, move the readers, remove the old one.


</details>

<details>
<summary>What is a "tolerant reader"?</summary>


One that takes only the needed fields and skips unknown ones.


</details>

<details>
<summary>Why is `int64` a string in protojson?</summary>


So that JavaScript does not lose precision.


</details>

<details>
<summary>Where to check compatibility?</summary>


In CI, comparing with the released version.


</details>

<details>
<summary>What to check before a release besides the neighbours?</summary>


That the previous version can read the data of the new one on a rollback.


</details>

## Code review checklist

- A contract change passed `buf breaking` or `oasdiff`.
- What was removed is occupied with `reserved`.
- An enum has `UNSPECIFIED`, a `switch` has `default`.
- "Zero" and "was not sent" are different.
- The order of releases and the rollback are described.
- It is known who uses the old version.

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Message brokers](../04-messaging/overview.en.md)
- [Versioning and evolution of microservices](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)
- [Protobuf schema evolution](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.en.md)

## Sources

- [Protocol Buffers: proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Buf: breaking rules](https://buf.build/docs/breaking/rules/)
- [Protocol Buffers: unknown fields](https://protobuf.dev/programming-guides/proto3/#unknowns)
