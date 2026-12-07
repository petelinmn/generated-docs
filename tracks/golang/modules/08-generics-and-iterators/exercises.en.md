---
title: "Exercises: 08 · Generics and iterators"
lang: en
track: golang
kind: module
doc: exercises
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 08 · Generics and iterators

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Group by

**Task:** write `GroupBy` with a key function and group words by length.

**Expected result:** `map[1:[a] 2:[go be] 3:[run]]`.

<details><summary>Hint</summary>

`func GroupBy[T any, K comparable]`.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func GroupBy[T any, K comparable](in []T, key func(T) K) map[K][]T {
	out := map[K][]T{}
	for _, v := range in {
		k := key(v)
		out[k] = append(out[k], v)
	}
	return out
}

func main() {
	fmt.Println(GroupBy([]string{"go", "a", "run", "be"}, func(s string) int { return len(s) }))
}
```

```text
map[1:[a] 2:[go be] 3:[run]]
```

</details>

## 2. Take

**Task:** write an iterator yielding at most `n` elements of another and apply it to an infinite sequence.

**Expected result:** `[0 1 2 3]`.

<details><summary>Hint</summary>

A counter and an early `return`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"iter"
	"slices"
)

func Take[T any](in iter.Seq[T], n int) iter.Seq[T] {
	return func(yield func(T) bool) {
		if n <= 0 {
			return
		}
		count := 0
		for v := range in {
			if !yield(v) {
				return
			}
			if count++; count == n {
				return
			}
		}
	}
}

func naturals(yield func(int) bool) {
	for i := 0; yield(i); i++ {
	}
}

func main() {
	fmt.Println(slices.Collect(Take(naturals, 4)))
}
```

```text
[0 1 2 3]
```

</details>

## 3. A type-safe cache

**Task:** make `Cache[K, V]` with `GetOrCompute` computing a value once.

**Expected result:** `4 4 computed: 1`.

<details><summary>Hint</summary>

A `map[K]V` and an `ok` check.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

type Cache[K comparable, V any] struct{ data map[K]V }

func (c *Cache[K, V]) GetOrCompute(key K, compute func(K) V) V {
	if v, ok := c.data[key]; ok {
		return v
	}
	if c.data == nil {
		c.data = map[K]V{}
	}
	v := compute(key)
	c.data[key] = v
	return v
}

func main() {
	var cache Cache[int, int]
	calls := 0
	square := func(n int) int { calls++; return n * n }
	a := cache.GetOrCompute(2, square)
	b := cache.GetOrCompute(2, square)
	fmt.Println(a, b, "computed:", calls)
}
```

```text
4 4 computed: 1
```

</details>
