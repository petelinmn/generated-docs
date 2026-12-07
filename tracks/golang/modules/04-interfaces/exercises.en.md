---
title: "Exercises: 04 · Interfaces"
lang: en
track: golang
kind: module
doc: exercises
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 04 · Interfaces

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Sorting Stringers

**Task:** sort `fmt.Stringer` values by their string form.

**Expected result:** `[v1 v2 v3]`.

<details><summary>Hint</summary>

`slices.SortFunc` and `strings.Compare`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
	"strconv"
	"strings"
)

type version int

func (v version) String() string { return "v" + strconv.Itoa(int(v)) }

func main() {
	list := []fmt.Stringer{version(3), version(1), version(2)}
	slices.SortFunc(list, func(a, b fmt.Stringer) int { return strings.Compare(a.String(), b.String()) })
	fmt.Println(list)
}
```

```text
[v1 v2 v3]
```

</details>

## 2. Byte counter

**Task:** make an `io.Writer` that counts written bytes and pass it to `fmt.Fprintf`.

**Expected result:** `11`.

<details><summary>Hint</summary>

A pointer receiver; `Write` returns `len(p)`.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

type counter struct{ n int }

func (c *counter) Write(p []byte) (int, error) {
	c.n += len(p)
	return len(p), nil
}

func main() {
	var c counter
	fmt.Fprintf(&c, "hello %s", "world")
	fmt.Println(c.n)
}
```

```text
11
```

</details>

## 3. An optional capability

**Task:** a `shutdown` function calls `Close()` if the value has it.

**Expected result:** `closed db`, `nothing to close`.

<details><summary>Hint</summary>

Assert to `interface{ Close() error }`.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

type db struct{}

func (db) Close() error { fmt.Println("closed db"); return nil }

type cache struct{}

func shutdown(v any) {
	if c, ok := v.(interface{ Close() error }); ok {
		if err := c.Close(); err != nil {
			fmt.Println(err)
		}
		return
	}
	fmt.Println("nothing to close")
}

func main() {
	shutdown(db{})
	shutdown(cache{})
}
```

```text
closed db
nothing to close
```

</details>
