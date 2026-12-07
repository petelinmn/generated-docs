---
title: "Exercises: 18 · Reflection, unsafe and code generation"
lang: en
track: golang
kind: module
doc: exercises
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 18 · Reflection, unsafe and code generation

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Names from tags

**Task:** return the names of exported fields from the `json` tag, or the field name without one.

**Expected result:** `[id Name]`.

<details><summary>Hint</summary>

`IsExported` and `strings.Cut`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"cmp"
	"fmt"
	"reflect"
	"strings"
)

type User struct {
	ID     int `json:"id,omitempty"`
	Name   string
	secret string
}

func names(v any) (out []string) {
	for field := range reflect.TypeOf(v).Fields() {
		if !field.IsExported() {
			continue
		}
		name, _, _ := strings.Cut(field.Tag.Get("json"), ",")
		out = append(out, cmp.Or(name, field.Name))
	}
	return out
}

func main() {
	fmt.Println(names(User{}))
}
```

```text
[id Name]
```

</details>

## 2. Generics instead of reflect

**Task:** write `isZero` without `reflect` for comparable types.

**Expected result:** `true false true`.

<details><summary>Hint</summary>

`var zero T`.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

type P struct{ X int }

func isZero[T comparable](v T) bool {
	var zero T
	return v == zero
}

func main() {
	fmt.Println(isZero(0), isZero("a"), isZero(P{}))
}
```

```text
true false true
```

</details>

## 3. Required fields

**Task:** a function reports every empty field tagged `required:"true"`.

**Expected result:** `[Name Email]`.

<details><summary>Hint</summary>

`value.IsZero()`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"reflect"
)

type Form struct {
	Name  string `required:"true"`
	Email string `required:"true"`
	Note  string
}

func missing(v any) (out []string) {
	for field, value := range reflect.ValueOf(v).Fields() {
		if field.Tag.Get("required") == "true" && value.IsZero() {
			out = append(out, field.Name)
		}
	}
	return out
}

func main() {
	fmt.Println(missing(Form{}))
}
```

```text
[Name Email]
```

</details>
