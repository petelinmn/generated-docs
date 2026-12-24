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
updated: 2026-12-24
---

# 08 · Generics and iterators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 07](../07-testing/basics.en.md) a function for integers was tested. If the same logic is needed for strings, earlier one had to copy code or accept `any` and lose type checking. The module shows generic code (generics): functions and types that work with different types and are checked by the compiler. By the end of the module the reader can:

- write functions and types with type parameters `[T any]`;
- constrain type parameters: `comparable`, `cmp.Ordered`, custom constraints with `~`;
- describe generic structures (`Set[T]`);
- write and use `iter.Seq` iterators in a `for range` loop.

## The model: a template with a blank

A **type parameter** is a blank in a function template: `func Map[T, U any](in []T, f func(T) U) []U`. At a call the compiler substitutes types (usually infers them itself: `Map([]int{1}, strconv.Itoa)`) and checks that the code is correct for them. An analogy: a baking mold: one mold, different filling. A **constraint** is an interface that describes which types are allowed and which operations can be done on them: `any` allows everything but only assignment; `comparable` adds `==`; `cmp.Ordered` adds comparison `<`. An **iterator** is a sequence function that `for range` walks over.

```mermaid
flowchart LR
  G["func Map[T, U any]"] -->|"T=int, U=string"| I1["Map[int,string]"]
  G -->|"T=string, U=int"| I2["Map[string,int]"]
  C["constraint: cmp.Ordered"] -->|"checks at compile time"| G
```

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
}
```

```text
2 true false
```

## A scenario: `iter.Seq` iterators

Since Go 1.23 `for range` works with functions. An iterator is a function that calls the `yield` passed to it for every element. The type `iter.Seq[T]` is `func(yield func(T) bool)`. The program builds a lazy pipeline from a generator and a generic filter.

```go
package main

import (
	"fmt"
	"iter"
	"slices"
)

// Count yields 0..n-1 and stops as soon as the consumer breaks out.
func Count(n int) iter.Seq[int] {
	return func(yield func(int) bool) {
		for i := 0; i < n; i++ {
			fmt.Println("  produce", i)
			if !yield(i) {
				return
			}
		}
	}
}

// Filter is generic over the element type.
func Filter[T any](seq iter.Seq[T], keep func(T) bool) iter.Seq[T] {
	return func(yield func(T) bool) {
		for v := range seq {
			if keep(v) && !yield(v) {
				return
			}
		}
	}
}

func main() {
	even := func(n int) bool { return n%2 == 0 }

	for v := range Filter(Count(10), even) {
		fmt.Println("got", v)
		if v >= 2 {
			break // the producer stops too
		}
	}

	fmt.Println(slices.Collect(Filter(Count(5), even)))
}
```

```text
  produce 0
got 0
  produce 1
  produce 2
got 2
  produce 0
  produce 1
  produce 2
  produce 3
  produce 4
[0 2 4]
```

### Walkthrough

- Elements are produced on demand: the `produce` line is printed only before the consumer needs the value. When the loop left via `break`, `yield` returned `false` and the generator stopped at `produce 2`: the remaining values were never created.
- `Filter` is generic over the element type: one piece of code works for `iter.Seq[int]`, `iter.Seq[string]` and any other type.
- `slices.Collect` gathers a sequence into a slice; `maps.Keys`, `slices.Values` and similar functions of the standard library also return iterators.
- If `yield` returned `false` the iterator must return: otherwise the next call of `yield` causes a panic.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the same logic for different types (`Map`, `Filter`, `Set`) | a generic function or type | copying code |
| a container with type checking | `Set[T]`, `Stack[T]` | `[]any` and assertions |
| different code is needed for each type | an interface or a type `switch` | generics (one implementation for all) |
| a sequence without storing all elements | `iter.Seq` | returning a slice with a million values |
| a small function in one place | an ordinary function | generics "for growth" |

Comparison with analogues: Go generics are simpler than in [C#](../../../csharp/modules/06-collections-and-generics/overview.en.md): there is no variance and no constructor constraints but constraints are interfaces with type unions. `iter.Seq` iterators are similar to generators in [Python](../../../python/modules/07-iterators-and-generators/overview.en.md) and LINQ in [C#](../../../csharp/modules/07-linq/overview.en.md) but are implemented by a function and not by a special type. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does `Add[T any](a, b T) T { return a + b }` not compile and how to fix it?
2. What does `Largest([]float64{})` return and why?
3. What happens if an iterator keeps calling `yield` after it returned `false`?

<details>
<summary>Answers</summary>

1. The constraint `any` does not guarantee the operator `+`: the message is `operator + not defined on a (variable of type T constrained by any)`. A constraint such as `Number` with `~int | ~float64` or `cmp.Ordered` (which also fits strings) is needed.
2. `0 false`: for an empty slice the zero value of the type and the indicator `false` are returned.
3. A run-time panic: the loop has already exited and `yield` must not be called; an iterator must return when `yield` returned `false`.

</details>

## Summary

- Type parameters are written in square brackets; the compiler usually infers them from the arguments.
- A constraint is an interface: `any`, `comparable`, `cmp.Ordered` or your own with a union (`~int | ~float64`); `~` includes types defined on top of the base one.
- Generic types (`Set[T]`) are declared with a type parameter and methods repeat it.
- An iterator `iter.Seq[T]` is a function that calls `yield` for every element; the `for range` loop can walk it.
- Iterators are lazy: after `break` the producer stops and `slices.Collect` gathers the result into a slice.

**Next:** how to run code concurrently — goroutines and channels — in [module 09](../09-goroutines-and-channels/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
