---
title: "Exercises: 17 · Performance and profiling"
lang: en
track: golang
kind: module
doc: exercises
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 17 · Performance and profiling

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Remove Sprintf

**Task:** replace `fmt.Sprintf("%d:%d", a, b)` with a variant allocating less and show the difference.

**Expected result:** Equal results, fewer allocations.

<details><summary>Hint</summary>

`strconv.Itoa` or `AppendInt`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"strconv"
	"testing"
)

var sink string

func main() {
	a, b := 100_000, 200_000
	slow := testing.AllocsPerRun(100, func() { a++; sink = fmt.Sprintf("%d:%d", a, b) })
	buf := make([]byte, 0, 32)
	fast := testing.AllocsPerRun(100, func() {
		a++
		buf = strconv.AppendInt(buf[:0], int64(a), 10)
		buf = append(buf, ':')
		buf = strconv.AppendInt(buf, int64(b), 10)
		sink = string(buf)
	})
	fmt.Println(fast < slow, fast)
}
```

```text
true 1
```

</details>

## 2. The algorithm matters

**Task:** find duplicates in two ways and count the operations for 1000 unique elements.

**Expected result:** `499500 1000`.

<details><summary>Hint</summary>

A nested loop versus a `map`.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func main() {
	items := make([]int, 1000)
	for i := range items {
		items[i] = i
	}
	nested := 0
	for i := range items {
		for j := i + 1; j < len(items); j++ {
			nested++
			if items[i] == items[j] {
				return
			}
		}
	}
	seen := map[int]bool{}
	lookups := 0
	for _, v := range items {
		lookups++
		if seen[v] {
			return
		}
		seen[v] = true
	}
	fmt.Println(nested, lookups)
}
```

```text
499500 1000
```

</details>

## 3. Measure inside a program

**Task:** run a benchmark without `go test` and confirm it did iterations.

**Expected result:** `true 0`.

<details><summary>Hint</summary>

`testing.Benchmark`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"strings"
	"testing"
)

func main() {
	result := testing.Benchmark(func(b *testing.B) {
		for b.Loop() {
			strings.Contains("performance", "man")
		}
	})
	fmt.Println(result.N > 0, result.AllocsPerOp())
}
```

```text
true 0
```

</details>
