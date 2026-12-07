---
title: "08 · Generics and iterators"
lang: en
track: golang
kind: module
doc: overview
slug: 08-generics-and-iterators
part: 2
levels: [1, 2, 3, 4]
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 08 · Generics and iterators

🌐 [Русский](overview.ru.md) · **English**

> Generics let you write an algorithm once for many types while keeping type checking. Iterators are functions you can walk with an ordinary `for range`.

## In short

Every construct, including Go 1.27 generic methods and the behaviour of a faulty iterator, was checked by running.

## Key ideas

- A constraint says what you may do with the type.
- The type is usually inferred from arguments.
- Since Go 1.27 methods may have their own type parameters.
- An iterator is a function taking `yield`.
- No generics where an interface is enough.

## Minimal example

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

## When to use and when not

| Task | Use |
|---|---|
| A container for any type | a generic type |
| An algorithm over slices and maps | a generic function (or `slices`, `maps`) |
| Different behaviour per type | an interface |
| A lazy sequence | `iter.Seq` |
| Reading two sequences at once | `iter.Pull` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | type parameters, constraints, generic types |
| [2. Advanced theory](advanced.en.md) | generic methods, iterators, iter.Pull |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 08-generics-and-iterators level 5` |
| 6. Tests | not created yet — `/learn golang 08-generics-and-iterators level 6` |

## Related materials

- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Python iterators and generators](../../../python/modules/07-iterators-and-generators/overview.en.md)
- [LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [Go reflection, unsafe and code generation](../18-reflection-unsafe-and-codegen/overview.en.md)
- [Rust traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)
