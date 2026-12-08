---
title: "04 · Interfaces: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 04 · Interfaces: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Internals, cost and limits.

## Representation and cost

```go
package main

import (
	"fmt"
	"testing"
	"unsafe"
)

func main() {
	var empty any
	var named fmt.Stringer
	fmt.Println(unsafe.Sizeof(empty), unsafe.Sizeof(named)) // two machine words each

	constant := testing.AllocsPerRun(1000, func() { sink = 42 })
	variable := testing.AllocsPerRun(1000, func() { sink = counter() })
	fmt.Println("allocations:", constant, variable)
}

var sink any
var n = 100000

func counter() int { n++; return n }
```

```text
16 16
allocations: 0 1
```

An interface takes two words: a pointer to type information (and the method table) and a pointer to the data. Boxing a value may require a heap allocation; for some values (constants and small numbers, for instance) the runtime avoids it. A call through an interface is indirect and usually not inlined, although the compiler can devirtualize, including from a profile (PGO).

> ⚠️ Check: Devirtualization and PGO were not checked here. Allocation counts depend on the compiler version.

## Comparing interfaces

```go
package main

import "fmt"

func main() {
	var a, b any = 1, 1
	fmt.Println(a == b)

	var c any = int64(1)
	fmt.Println(a == c) // different dynamic types

	defer func() { fmt.Println("recovered:", recover()) }()
	var x, y any = []int{1}, []int{1}
	fmt.Println(x == y)
}
```

```text
true
false
recovered: runtime error: comparing uncomparable type []int
```

Comparing interfaces always compiles but panics if the dynamic type is not comparable. The same happens when using such a value as a key of `map[any]T`.

## Limits and constraint interfaces

- An interface method cannot have its own type parameters, and a generic method (Go 1.27) does not implement an interface method.
- An interface listing types (`~int | ~float64`) works only as a generic constraint, not as a variable type.
- Adding a method to a public interface is a breaking change: every third-party implementation breaks. Introduce new capability as a separate optional interface checked by type assertion (like `io.WriterTo`).
- An unexported method in an interface ("sealing") prevents implementing it directly outside the package.

## Interview questions

<details><summary>1. How does a type declare it implements an interface?</summary>

It does not: having the methods suffices.

→ [basics](basics.en.md#implicit-satisfaction)

</details>

<details><summary>2. What method does `io.Writer` have?</summary>

`Write([]byte) (int, error)`.

→ [basics](basics.en.md#standard-interfaces)

</details>

<details><summary>3. What does `v.(int)` without `ok` do on a mismatch?</summary>

Panics.

→ [basics](basics.en.md#inspecting-the-type)

</details>

<details><summary>4. When is an interface `nil`?</summary>

When it has neither type nor value.

→ [advanced](advanced.en.md#nil-inside-an-interface)

</details>

<details><summary>5. Why does `Doc{}` not satisfy it when the method is on `*Doc`?</summary>

The method is not in the value's set.

→ [advanced](advanced.en.md#receivers-and-method-sets)

</details>

<details><summary>6. Where to declare an interface?</summary>

At the consumer.

→ [advanced](advanced.en.md#consumer-side-interfaces)

</details>

<details><summary>7. What is an interface value made of?</summary>

Type information and data.

→ [expert](expert.en.md#representation-and-cost)

</details>

<details><summary>8. Can `==` on interfaces panic?</summary>

Yes, for a non-comparable dynamic type.

→ [expert](expert.en.md#comparing-interfaces)

</details>

<details><summary>9. Why not just add a method to a public interface?</summary>

It breaks implementations.

→ [expert](expert.en.md#limits-and-constraint-interfaces)

</details>

<details><summary>10. What does "accept interfaces, return structs" mean?</summary>

Flexible input, concrete output.

→ [expert](expert.en.md#limits-and-constraint-interfaces)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Functions, structs and methods](../../modules/03-functions-structs-methods/overview.en.md)
- [C# interfaces](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python OOP](../../../python/modules/05-oop/overview.en.md)
- [SOLID](../../../software-design/modules/01-solid/overview.en.md)

## Sources

- [Interface types](https://go.dev/ref/spec#Interface_types)
- [Effective Go: interfaces](https://go.dev/doc/effective_go#interfaces)
- [Why is my nil error value not equal to nil](https://go.dev/doc/faq#nil_error)
- [Type assertions](https://go.dev/ref/spec#Type_assertions)
- [Go code review comments: interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
