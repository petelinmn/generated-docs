---
title: "Exercises: 03 · Contracts and evolution"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Contracts and evolution

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Do not lose the unknown

**Task:** a service changes the city in JSON and passes the order on. Keep the fields it does not know.

<details>
<summary>Hint</summary>


Keep everything in a `map[string]json.RawMessage`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
)

type Order struct {
	Number int64  `json:"number"`
	City   string `json:"city"`

	extra map[string]json.RawMessage // what we do not understand but must not lose
}

func (o *Order) UnmarshalJSON(data []byte) error {
	type plain Order // without this method
	if err := json.Unmarshal(data, (*plain)(o)); err != nil {
		return err
	}
	if err := json.Unmarshal(data, &o.extra); err != nil {
		return err
	}
	delete(o.extra, "number")
	delete(o.extra, "city")
	return nil
}

func (o Order) MarshalJSON() ([]byte, error) {
	all := map[string]any{"number": o.Number, "city": o.City}
	for key, value := range o.extra {
		all[key] = value
	}
	return json.Marshal(all)
}

func main() {
	var order Order
	fmt.Println(json.Unmarshal([]byte(`{"number":1001,"city":"Omsk","gift":true}`), &order))
	order.City = "Tomsk"
	data, _ := json.Marshal(order)
	fmt.Println(string(data))
}
```

```text
<nil>
{"city":"Tomsk","gift":true,"number":1001}
```

The helper type `plain` does not have the methods of `Order`, so parsing does not go into endless recursion.


</details>

## 2. Judge changes

**Task:** which of them can be released at once? The contract is protobuf, some neighbours read JSON.

1. The field `string phone = 5` is added to an answer.
2. `int32 count` became `int64 count`.
3. The field `sku` is renamed to `article`.
4. The method `Reserve` now requires `city`.
5. The limit of the comment length is lowered from 500 to 200.

<details>
<summary>Hint</summary>


Think about the binary form, JSON and the meaning.


</details>

<details>
<summary>Solution</summary>

1. Yes.
2. It is compatible in binary form, but an old reader cuts a big number off, and in JSON `int64` becomes a string. A new field is better.
3. No: JSON breaks.
4. No: old clients do not send a city. First an optional field with a sensible value.
5. No, though the schema is the same: yesterday's requests begin to be refused.

</details>

## 3. A migration plan

**Task:** the field `string address` has to be replaced with a structure `Address {city, street, house}`. Three services read the event, it is stored for 30 days. Make a plan.

<details>
<summary>Hint</summary>


Write both fields. When may one stop?


</details>

<details>
<summary>Solution</summary>

1. Add `Address address_v2 = 7`; write **both** fields.
2. Readers move one by one: if there is `address_v2`, they take it, otherwise they parse the string.
3. When all three have moved and 30 days have passed, there are no messages without the new field: parsing the string is removed.
4. Stop writing `address`, check the metrics.
5. Remove the field, occupy the number and the name.

A rollback is possible at every step: neighbouring steps are compatible.

</details>
