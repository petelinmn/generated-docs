---
title: "03 · Contracts and evolution: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Contracts and evolution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Unknown fields in JSON

```go
package main

import (
	"encoding/json"
	"fmt"
	"strings"
)

type OrderV1 struct {
	Number int64  `json:"number"`
	City   string `json:"city"`
}

func main() {
	fromNewVersion := `{"number":1001,"city":"Omsk","gift":true}`

	var order OrderV1
	fmt.Println(json.Unmarshal([]byte(fromNewVersion), &order), order)

	strict := json.NewDecoder(strings.NewReader(fromNewVersion))
	strict.DisallowUnknownFields()
	fmt.Println(strict.Decode(&order))

	back, _ := json.Marshal(order)
	fmt.Println("passed on:", string(back)) // the gift is lost
}
```

```text
<nil> {1001 Omsk}
json: unknown field "gift"
passed on: {"number":1001,"city":"Omsk"}
```

- An ordinary `Unmarshal` skips the unknown: forward compatibility comes for free.
- `DisallowUnknownFields` turns any added field into a breakage. It suits a settings file but not a neighbour.
- A service that reads a message and **passes it on** loses the unknown: the gift disappeared.

Hence the rule: a mediator keeps the original bytes or passes them as they are.

## "Zero" and "was not sent"

```go
package main

import (
	"encoding/json"
	"fmt"
)

type Patch struct {
	Count *int    `json:"count"`
	City  *string `json:"city"`
}

func main() {
	for _, body := range []string{`{}`, `{"count":0}`, `{"count":3}`} {
		var patch Patch
		if err := json.Unmarshal([]byte(body), &patch); err != nil {
			fmt.Println(err)
			continue
		}
		if patch.Count == nil {
			fmt.Println(body, "→ the count was not sent")
		} else {
			fmt.Println(body, "→ count", *patch.Count)
		}
	}
}
```

```text
{} → the count was not sent
{"count":0} → count 0
{"count":3} → count 3
```

An old sender does not have a new field. For an `int` it looks like 0, and "they did not say how many" turns into "zero pieces". A pointer tells them apart. In protobuf the word `optional` does the same: a method `HasCount()` or a pointer appears.

## Events: a version is for ever

A request lives for a second, an event lies in a broker for months. The reader gets versions of all that time. Let us bring them to one form at the entrance:

```go
package main

import (
	"encoding/json"
	"fmt"
)

type OrderCreated struct { // the only form the business code knows
	Number int64
	City   string
	Cents  int64
}

func Decode(version int, data []byte) (OrderCreated, error) {
	switch version {
	case 1: // price in roubles, no city
		var v1 struct {
			Number int64 `json:"number"`
			Price  int64 `json:"price"`
		}
		err := json.Unmarshal(data, &v1)
		return OrderCreated{Number: v1.Number, City: "unknown", Cents: v1.Price * 100}, err
	case 2:
		var v2 struct {
			Number int64  `json:"number"`
			City   string `json:"city"`
			Cents  int64  `json:"cents"`
		}
		err := json.Unmarshal(data, &v2)
		return OrderCreated(v2), err
	default:
		return OrderCreated{}, fmt.Errorf("version %d is not supported", version)
	}
}

func main() {
	fmt.Println(Decode(1, []byte(`{"number":1001,"price":900}`)))
	fmt.Println(Decode(2, []byte(`{"number":1002,"city":"Omsk","cents":90050}`)))
	fmt.Println(Decode(3, nil))
}
```

```text
{1001 unknown 90000} <nil>
{1002 Omsk 90050} <nil>
{0  0} version 3 is not supported
```

All the code after `Decode` knows only the last form. An unknown version is an error and not a guess: the message is set aside and looked into.

The version number is put into a message header or the name of the type (`orders.created.v2`) and is not deduced from the presence of fields.

## OpenAPI

`v1.yaml`:

```yaml
openapi: 3.0.3
info: {title: orders, version: "1"}
paths:
  /orders/{id}:
    get:
      parameters:
        - {name: id, in: path, required: true, schema: {type: integer}}
      responses:
        "200":
          description: order
          content:
            application/json:
              schema:
                type: object
                required: [number, city]
                properties:
                  number: {type: integer}
                  city: {type: string}
```

```bash
sed -e 's/required: \[number, city\]/required: [number]/' -e '/city: {type/d' v1.yaml > v2.yaml   # the city is removed
oasdiff breaking v1.yaml v2.yaml --fail-on ERR --color never || echo "exit code $?"
```

```text
1 changes: 1 error, 0 warning, 0 info
error	[response-required-property-removed] at v1.yaml
	in API GET /orders/{id}
		removed the required property `city` from the response with the `200` status


exit code 1
```

The city was removed from the answer; `oasdiff` found it and named the place. If the description is created from code, CI compares the created file with the one of the main branch.

## A big change: a version next door

An address turns from a string into a structure. One field is not enough:

1. The package `v2` has the new contract; `v1` works.
2. The server keeps the new form inside and can give both.
3. Neighbours move one by one. A counter of `v1` calls by the name of the caller shows who is left.
4. The counter is at zero for two weeks, and `v1` is removed.

The third step lasts for months. Agree on a date beforehand.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a common Go struct in a common package | everyone is updated together | the contract is a schema, everyone has their own code |
| `v2` for the sake of one field | two versions for years | add a field |
| a string instead of an enum | misprints | an enum with `UNSPECIFIED` |
| money in `double` | kopecks are lost | a whole number of kopecks and a currency |
| time without a zone | a shift of hours | `Timestamp`, RFC 3339 |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Message brokers](../04-messaging/overview.en.md)
- [Versioning and evolution of microservices](../../../microservices/modules/15-versioning-and-evolution/overview.en.md)
- [Protobuf schema evolution](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.en.md)

## Sources

- [encoding/json: Decoder.DisallowUnknownFields](https://pkg.go.dev/encoding/json#Decoder.DisallowUnknownFields)
- [Protocol Buffers: field presence](https://protobuf.dev/programming-guides/field_presence/)
- [oasdiff: breaking changes](https://github.com/oasdiff/oasdiff/blob/main/docs/BREAKING-CHANGES.md)
