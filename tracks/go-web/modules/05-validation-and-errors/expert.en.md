---
title: "05 · Validation and errors: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Validation and errors: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Absence and the zero value

```go
package main

import (
	"encoding/json"
	"fmt"
)

type Patch struct {
	Price *int    `json:"price"`
	Note  *string `json:"note"`
}

type Flat struct {
	Price int `json:"price"`
}

func main() {
	for _, body := range []string{`{}`, `{"price":0}`, `{"price":null,"note":""}`} {
		var patch Patch
		var flat Flat
		json.Unmarshal([]byte(body), &patch)
		json.Unmarshal([]byte(body), &flat)
		price, note := "absent", "absent"
		if patch.Price != nil {
			price = fmt.Sprint(*patch.Price)
		}
		if patch.Note != nil {
			note = fmt.Sprintf("%q", *patch.Note)
		}
		fmt.Printf("%-26s flat=%d price=%s note=%s\n", body, flat.Price, price, note)
	}

	var p struct{ Name string }
	json.Unmarshal([]byte(`{"NAME":"case"}`), &p)
	fmt.Printf("%q\n", p.Name)
}
```

```text
{}                         flat=0 price=absent note=absent
{"price":0}                flat=0 price=0 note=absent
{"price":null,"note":""}   flat=0 price=absent note=""
"case"
```

- An ordinary field does not tell "not sent" from 0.
- A pointer distinguishes absence from a value, but `null` and absence give the same — `nil`.
- `encoding/json` matches names **case-insensitively**: `NAME` filled `Name`. For a partial update where `null` means "clear", your own type with `UnmarshalJSON` is needed.

## Gotchas

- `required` on an `int` rejects zero, on a `bool` `false`: where "0 is allowed" take a pointer or `gte=0`.
- `validator` does not go into slice elements without `dive`.
- Repeated keys in JSON are not an error: the last one wins.
- Numbers in `any` become `float64`, and large identifiers lose precision; there is `UseNumber`.
- Go has a new `encoding/json/v2` package with stricter defaults; check its status in your version.

## Interview questions

<details>
<summary>400 or 422?</summary>


Not parsed; parsed but wrong in meaning.


</details>

<details>
<summary>How to limit a body?</summary>


`http.MaxBytesReader`.


</details>

<details>
<summary>How to forbid extra fields?</summary>


`DisallowUnknownFields`.


</details>

<details>
<summary>`errors.Is` and `errors.As`?</summary>


Comparison with a particular error and extraction by type.


</details>

<details>
<summary>Why `%w`?</summary>


To keep the chain.


</details>

<details>
<summary>How to tell absence from zero?</summary>


A pointer.


</details>

<details>
<summary>Why not return `err.Error()`?</summary>


It leaks internal details.


</details>

<details>
<summary>How to check uniqueness?</summary>


With a database constraint and handling its error.


</details>

<details>
<summary>What does `dive` do?</summary>


Applies rules to elements.


</details>

<details>
<summary>The case of names in `encoding/json`?</summary>


Ignored.


</details>

## Code review checklist

- There is a body limit.
- Unknown fields are rejected deliberately.
- Errors have one format.
- Internal errors are logged, not returned.
- Data rules are backed by database constraints.

## Related materials

- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)

## Sources

- [encoding/json: Unmarshal](https://pkg.go.dev/encoding/json#Unmarshal)
- [encoding/json/v2](https://pkg.go.dev/encoding/json/v2)
- [Working with errors in Go 1.13](https://go.dev/blog/go1.13-errors)
