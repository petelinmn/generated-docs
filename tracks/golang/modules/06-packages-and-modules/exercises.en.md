---
title: "Exercises: 06 · Packages and modules"
lang: en
track: golang
kind: module
doc: exercises
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# Exercises: 06 · Packages and modules

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Parsing a version

**Task:** compare versions like `v1.10.0` and `v1.9.3` numerically, not as strings.

**Expected result:** `string: false, numeric: true`.

<details><summary>Hint</summary>

`strings.Split` and `slices.Compare`.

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

func parse(v string) []int {
	var out []int
	for _, part := range strings.Split(strings.TrimPrefix(v, "v"), ".") {
		n, _ := strconv.Atoi(part)
		out = append(out, n)
	}
	return out
}

func main() {
	a, b := "v1.10.0", "v1.9.3"
	fmt.Printf("string: %t, numeric: %t\n", a > b, slices.Compare(parse(a), parse(b)) > 0)
}
```

```text
string: false, numeric: true
```

</details>

## 2. Version selection

**Task:** from a list of requirements pick each module's version by "highest required" (same major).

**Expected result:** `log=4 net=2`.

<details><summary>Hint</summary>

`max` of the minor version in a map.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"maps"
	"slices"
)

func main() {
	requirements := []struct {
		module string
		minor  int
	}{{"log", 2}, {"net", 2}, {"log", 4}, {"net", 1}}

	selected := map[string]int{}
	for _, r := range requirements {
		selected[r.module] = max(selected[r.module], r.minor)
	}
	for _, m := range slices.Sorted(maps.Keys(selected)) {
		fmt.Printf("%s=%d ", m, selected[m])
	}
	fmt.Println()
}
```

```text
log=4 net=2 
```

</details>

## 3. Finding a cycle

**Task:** detect a cycle in an import graph.

**Expected result:** `true false`.

<details><summary>Hint</summary>

Depth-first search with three states.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
)

func hasCycle(graph map[string][]string) bool {
	state := map[string]int{} // 1 = visiting, 2 = done
	var visit func(string) bool
	visit = func(p string) bool {
		switch state[p] {
		case 1:
			return true
		case 2:
			return false
		}
		state[p] = 1
		if slices.ContainsFunc(graph[p], visit) {
			return true
		}
		state[p] = 2
		return false
	}
	for p := range graph {
		if visit(p) {
			return true
		}
	}
	return false
}

func main() {
	fmt.Println(
		hasCycle(map[string][]string{"a": {"b"}, "b": {"a"}}),
		hasCycle(map[string][]string{"a": {"b", "c"}, "b": {"c"}}),
	)
}
```

```text
true false
```

</details>
