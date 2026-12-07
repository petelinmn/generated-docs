---
title: "04 · Interfaces"
lang: en
track: golang
kind: module
doc: overview
slug: 04-interfaces
part: 1
levels: [1, 2, 3, 4]
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 04 · Interfaces

🌐 [Русский](overview.ru.md) · **English**

> An interface in Go is a set of methods. A type satisfies it implicitly, just by having those methods, so interfaces are declared by whoever consumes them and are kept small.

## In short

Implicit satisfaction, type switches, the nil-interface trap and method sets were checked by running and compiling on Go 1.27.

## Key ideas

- Satisfaction is implicit: there is no `implements`.
- The smaller the interface, the more useful.
- "Accept interfaces, return structs".
- An interface holding a `nil` pointer is not `nil`.
- `any` is `interface{}`, not a way to switch types off.

## Minimal example

```go
package main

import (
	"fmt"
	"math"
)

type Shape interface {
	Area() float64
}

type Rect struct{ W, H float64 }
type Circle struct{ R float64 }

func (r Rect) Area() float64   { return r.W * r.H }
func (c Circle) Area() float64 { return math.Pi * c.R * c.R }

// Nothing declares "Rect implements Shape": having the method is enough.
func total(shapes ...Shape) (sum float64) {
	for _, s := range shapes {
		sum += s.Area()
	}
	return
}

func main() {
	fmt.Printf("%.2f\n", total(Rect{2, 3}, Circle{1}))
}
```

```text
9.14
```

## When to use and when not

| Situation | Is an interface needed? |
|---|---|
| Several implementations now | yes |
| Replacing an external system in tests | yes, a small one |
| One implementation "for the future" | no |
| Generalizing an algorithm over a data type | rather [generics](https://go.dev/doc/tutorial/generics) |
| A value of any type (JSON) | `any` plus inspection |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | implicit satisfaction, standard interfaces, type switches |
| [2. Advanced theory](advanced.en.md) | nil in interfaces, embedding, design |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 04-interfaces level 5` |
| 6. Tests | not created yet — `/learn golang 04-interfaces level 6` |

## Related materials

- [03 · Functions, structs and methods](../../modules/03-functions-structs-methods/overview.en.md)
- [C# interfaces](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python OOP](../../../python/modules/05-oop/overview.en.md)
- [SOLID](../../../software-design/modules/01-solid/overview.en.md)
- [Go errors](../05-errors/overview.en.md)
- [Testing in Go](../07-testing/overview.en.md)
- [Go generics and iterators](../08-generics-and-iterators/overview.en.md)
- [Go I/O and encoding](../11-io-and-encoding/overview.en.md)
- [Go reflection, unsafe and code generation](../18-reflection-unsafe-and-codegen/overview.en.md)
- [Go design and idioms](../19-design-and-idioms/overview.en.md)
- [Rust traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)
