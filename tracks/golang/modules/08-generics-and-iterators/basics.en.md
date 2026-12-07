---
title: "08 · Generics and iterators: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 08 · Generics and iterators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Generic functions and types.

## Type parameters

Type parameters go in square brackets.

```go
package main

import (
	"fmt"
	"strconv"
)

func Map[T, U any](in []T, f func(T) U) []U {
	out := make([]U, 0, len(in))
	for _, v := range in {
		out = append(out, f(v))
	}
	return out
}

type Number interface {
	~int | ~int64 | ~float64 // ~ includes types defined on top of these
}

func Sum[T Number](values ...T) (total T) {
	for _, v := range values {
		total += v
	}
	return
}

type Cents int

func main() {
	fmt.Println(Map([]int{1, 2, 3}, strconv.Itoa))
	fmt.Println(Sum(1, 2, 3), Sum(1.5, 2), Sum[Cents](10, 20))
}
```

```text
[1 2 3]
6 3.5 30
```

## Constraints

A constraint is an interface. `any` permits only what every value supports; `comparable` adds `==`, `cmp.Ordered` adds `<`.

```go
package main

import (
	"cmp"
	"fmt"
)

func Index[T comparable](s []T, target T) int { // comparable allows ==
	for i, v := range s {
		if v == target {
			return i
		}
	}
	return -1
}

func Largest[T cmp.Ordered](s []T) (best T, ok bool) { // Ordered allows <
	for i, v := range s {
		if i == 0 || v > best {
			best = v
		}
	}
	return best, len(s) > 0
}

func main() {
	fmt.Println(Index([]string{"a", "b"}, "b"))
	fmt.Println(Largest([]string{"pear", "apple"}))
	fmt.Println(Largest([]float64{}))
}
```

```text
1
pear true
0 false
```

```go
package main

import "fmt"

func Add[T any](a, b T) T { return a + b }

func main() {
	fmt.Println(Add(1, 2))
}
```

```text
.\main.go:5:36: invalid operation: operator + not defined on a (variable of type T constrained by any)
```

## Generic types

```go
package main

import "fmt"

type Set[T comparable] struct{ items map[T]struct{} }

func NewSet[T comparable](values ...T) *Set[T] {
	s := &Set[T]{items: map[T]struct{}{}}
	for _, v := range values {
		s.Add(v)
	}
	return s
}

func (s *Set[T]) Add(v T)           { s.items[v] = struct{}{} }
func (s *Set[T]) Contains(v T) bool { _, ok := s.items[v]; return ok }
func (s *Set[T]) Len() int          { return len(s.items) }

func main() {
	s := NewSet("a", "b", "a")
	fmt.Println(s.Len(), s.Contains("a"), s.Contains("z"))
	var zero T0[int]
	fmt.Printf("%+v\n", zero)
}

type T0[V any] struct{ Value V }
```

```text
2 true false
{Value:0}
```

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Python iterators and generators](../../../python/modules/07-iterators-and-generators/overview.en.md)
- [LINQ](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [Generics tutorial](https://go.dev/doc/tutorial/generics)
- [When to use generics](https://go.dev/blog/when-generics)
- [iter package](https://pkg.go.dev/iter)
- [Range over function types](https://go.dev/blog/range-functions)
- [cmp package](https://pkg.go.dev/cmp)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
