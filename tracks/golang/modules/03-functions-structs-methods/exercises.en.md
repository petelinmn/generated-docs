---
title: "Exercises: 03 · Functions, structs and methods"
lang: en
track: golang
kind: module
doc: exercises
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 03 · Functions, structs and methods

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A stack

**Task:** make an int stack with `Push` and `Pop() (int, bool)` usable from its zero value.

**Expected result:** `2 true`, `1 true`, `0 false`.

<details><summary>Hint</summary>

A pointer receiver and a slice.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

type Stack struct{ items []int }

func (s *Stack) Push(v int) { s.items = append(s.items, v) }

func (s *Stack) Pop() (int, bool) {
	if len(s.items) == 0 {
		return 0, false
	}
	last := s.items[len(s.items)-1]
	s.items = s.items[:len(s.items)-1]
	return last, true
}

func main() {
	var s Stack
	s.Push(1)
	s.Push(2)
	for range 3 {
		fmt.Println(s.Pop())
	}
}
```

```text
2 true
1 true
0 false
```

</details>

## 2. A timer wrapper

**Task:** write `trace(name)` returning a function for `defer` that prints entry and exit.

**Expected result:** `enter load`, `working`, `exit load`.

<details><summary>Hint</summary>

`defer trace("load")()` — note the double parentheses.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func trace(name string) func() {
	fmt.Println("enter", name)
	return func() { fmt.Println("exit", name) }
}

func load() {
	defer trace("load")()
	fmt.Println("working")
}

func main() {
	load()
}
```

```text
enter load
working
exit load
```

</details>

## 3. Composing filters

**Task:** write `all(...func(int) bool) func(int) bool` and select even positive numbers.

**Expected result:** `[2 8]`.

<details><summary>Hint</summary>

A closure over the predicate slice.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func all(predicates ...func(int) bool) func(int) bool {
	return func(v int) bool {
		for _, p := range predicates {
			if !p(v) {
				return false
			}
		}
		return true
	}
}

func main() {
	keep := all(
		func(v int) bool { return v > 0 },
		func(v int) bool { return v%2 == 0 },
	)
	var out []int
	for _, v := range []int{-2, 2, 3, 8} {
		if keep(v) {
			out = append(out, v)
		}
	}
	fmt.Println(out)
}
```

```text
[2 8]
```

</details>
