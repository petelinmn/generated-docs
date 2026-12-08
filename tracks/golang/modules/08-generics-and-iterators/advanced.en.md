---
title: "08 · Generics and iterators: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 08 · Generics and iterators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Methods with type parameters, and iterators.

## Generic methods

```go
package main

import (
	"fmt"
	"strconv"
)

type List[T any] struct{ items []T }

// Since Go 1.27 a method may declare its own type parameters.
func (l List[T]) Map[U any](f func(T) U) List[U] {
	var out List[U]
	for _, v := range l.items {
		out.items = append(out.items, f(v))
	}
	return out
}

func main() {
	words := List[int]{items: []int{1, 22, 333}}.
		Map(func(n int) string { return strconv.Itoa(n) }).
		Map(func(s string) int { return len(s) })
	fmt.Println(words.items)
}
```

```text
[1 2 3]
```

Before Go 1.27 this had to be a separate function. One limit remains: an **interface** method cannot have type parameters, and a generic method does not implement an interface.

## Iterators

`iter.Seq[V]` is `func(yield func(V) bool)`; `iter.Seq2[K, V]` yields pairs.

```go
package main

import (
	"fmt"
	"iter"
)

func Countdown(from int) iter.Seq[int] {
	return func(yield func(int) bool) {
		defer fmt.Println("iterator finished")
		for i := from; i > 0; i-- {
			if !yield(i) { // false means the loop was left early
				return
			}
		}
	}
}

func Filter[T any](in iter.Seq[T], keep func(T) bool) iter.Seq[T] {
	return func(yield func(T) bool) {
		for v := range in {
			if keep(v) && !yield(v) {
				return
			}
		}
	}
}

func main() {
	even := Filter(Countdown(7), func(n int) bool { return n%2 == 0 })
	for n := range even {
		fmt.Println(n)
		if n == 4 {
			break
		}
	}
}
```

```text
6
4
iterator finished
```

A `break` in the loop makes `yield` return `false`, and the iterator must finish; its `defer` runs.

## Iterators in the standard library

```go
package main

import (
	"fmt"
	"maps"
	"slices"
	"strings"
)

func main() {
	ages := map[string]int{"bob": 31, "ann": 28}
	names := slices.Sorted(maps.Keys(ages))
	fmt.Println(names)

	for i, name := range slices.All(names) {
		fmt.Println(i, name, ages[name])
	}
	for line := range strings.SplitSeq("a;b;c", ";") {
		fmt.Print("[", line, "]")
	}
	fmt.Println()

	squares := func(yield func(int) bool) {
		for i := 1; ; i++ { // infinite: the consumer decides when to stop
			if !yield(i * i) {
				return
			}
		}
	}
	for v := range squares {
		if v > 30 {
			break
		}
		fmt.Print(v, " ")
	}
	fmt.Println()
}
```

```text
[ann bob]
0 ann 28
1 bob 31
[a][b][c]
1 4 9 16 25 
```

## iter.Pull

```go
package main

import (
	"fmt"
	"iter"
	"slices"
)

// Merge needs to look at two sequences at once, so it pulls values.
func Merge(a, b iter.Seq[int]) iter.Seq[int] {
	return func(yield func(int) bool) {
		nextA, stopA := iter.Pull(a)
		defer stopA()
		nextB, stopB := iter.Pull(b)
		defer stopB()

		x, okX := nextA()
		y, okY := nextB()
		for okX || okY {
			if okX && (!okY || x <= y) {
				if !yield(x) {
					return
				}
				x, okX = nextA()
			} else {
				if !yield(y) {
					return
				}
				y, okY = nextB()
			}
		}
	}
}

func main() {
	a := slices.Values([]int{1, 4, 5})
	b := slices.Values([]int{2, 3, 9})
	fmt.Println(slices.Collect(Merge(a, b)))
}
```

```text
[1 2 3 4 5 9]
```

`Pull` turns a push iterator into a `next` function. Always call `stop`, or the internal coroutine is left unfinished.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Python iterators and generators](../../../python/modules/07-iterators-and-generators/overview.en.md)
- [LINQ](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [Type parameters](https://go.dev/ref/spec#Type_parameter_declarations)
- [Generics tutorial](https://go.dev/doc/tutorial/generics)
- [When to use generics](https://go.dev/blog/when-generics)
- [iter package](https://pkg.go.dev/iter)
- [Range over function types](https://go.dev/blog/range-functions)
- [cmp package](https://pkg.go.dev/cmp)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
