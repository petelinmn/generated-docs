---
title: "Exercises: 15 · Memory and the garbage collector"
lang: en
track: golang
kind: module
doc: exercises
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 15 · Memory and the garbage collector

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Zero allocations

**Task:** format `id=N` into a reused buffer without allocating.

**Expected result:** `id=12345 0`.

<details><summary>Hint</summary>

`append` and `strconv.AppendInt`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"strconv"
	"testing"
)

func main() {
	buf := make([]byte, 0, 64)
	format := func() {
		buf = append(buf[:0], "id="...)
		buf = strconv.AppendInt(buf, 12345, 10)
	}
	n := testing.AllocsPerRun(100, format)
	fmt.Println(string(buf), n)
}
```

```text
id=12345 0
```

</details>

## 2. Field order

**Task:** reorder the fields `bool, int64, bool` to shrink the struct.

**Expected result:** `24 16`.

<details><summary>Hint</summary>

`unsafe.Sizeof`; put large fields first.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"unsafe"
)

type Loose struct {
	A bool
	N int64
	B bool
}

type Tight struct {
	N    int64
	A, B bool
}

func main() {
	fmt.Println(unsafe.Sizeof(Loose{}), unsafe.Sizeof(Tight{}))
}
```

```text
24 16
```

</details>

## 3. A bounded cache

**Task:** a cache keeps at most two entries and evicts the oldest.

**Expected result:** `2 false true`.

<details><summary>Hint</summary>

A `map` plus a slice with key order.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
)

type Cache struct {
	limit int
	order []string
	data  map[string]int
}

func (c *Cache) Put(k string, v int) {
	if _, ok := c.data[k]; !ok {
		if len(c.order) == c.limit {
			delete(c.data, c.order[0])
			c.order = slices.Delete(c.order, 0, 1) // also zeroes the freed slot
		}
		c.order = append(c.order, k)
	}
	c.data[k] = v
}

func main() {
	c := &Cache{limit: 2, data: map[string]int{}}
	for i, k := range []string{"a", "b", "c"} {
		c.Put(k, i)
	}
	_, a := c.data["a"]
	_, last := c.data["c"]
	fmt.Println(len(c.data), a, last)
}
```

```text
2 false true
```

</details>
