---
title: "Exercises: 02 · Slices, maps and strings"
lang: en
track: golang
kind: module
doc: exercises
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 02 · Slices, maps and strings

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Word count

**Task:** count words case-insensitively and print them alphabetically.

**Expected result:** `be=2 not=1 or=1 to=2`.

<details><summary>Hint</summary>

`strings.Fields`, `map[string]int`, `slices.Sorted(maps.Keys(m))`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"maps"
	"slices"
	"strings"
)

func main() {
	counts := map[string]int{}
	for _, w := range strings.Fields("To be or not to BE") {
		counts[strings.ToLower(w)]++
	}
	var parts []string
	for _, w := range slices.Sorted(maps.Keys(counts)) {
		parts = append(parts, fmt.Sprintf("%s=%d", w, counts[w]))
	}
	fmt.Println(strings.Join(parts, " "))
}
```

```text
be=2 not=1 or=1 to=2
```

</details>

## 2. Reversing a string

**Task:** reverse a string by runes.

**Expected result:** `界世 ,olléh`.

<details><summary>Hint</summary>

`[]rune` and `slices.Reverse`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
)

func reverse(s string) string {
	r := []rune(s)
	slices.Reverse(r)
	return string(r)
}

func main() {
	fmt.Println(reverse("héllo, 世界"))
}
```

```text
界世 ,olléh
```

</details>

## 3. Unique without touching the input

**Task:** return unique elements in order of appearance without modifying the input.

**Expected result:** `[3 1 2] [3 1 3 2 1]`.

<details><summary>Hint</summary>

A `map[int]struct{}` set and a new slice.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func unique(in []int) []int {
	seen := make(map[int]struct{}, len(in))
	out := make([]int, 0, len(in))
	for _, v := range in {
		if _, ok := seen[v]; !ok {
			seen[v] = struct{}{}
			out = append(out, v)
		}
	}
	return out
}

func main() {
	in := []int{3, 1, 3, 2, 1}
	fmt.Println(unique(in), in)
}
```

```text
[3 1 2] [3 1 3 2 1]
```

</details>
