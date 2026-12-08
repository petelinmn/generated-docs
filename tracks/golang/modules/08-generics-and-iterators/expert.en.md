---
title: "08 · Generics and iterators: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 08 · Generics and iterators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The limits of generics and iterators.

## Breaking the yield contract

```go
package main

import "fmt"

func broken(yield func(int) bool) {
	yield(1)
	yield(2) // ignores the result of the first call
}

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()
	for v := range broken {
		fmt.Println(v)
		break
	}
}
```

```text
1
recovered: runtime error: range function continued iteration after function for loop body returned false
```

Calling `yield` after it returned `false` is a bug, and the runtime detects it.

## The type inside a generic function

```go
package main

import (
	"fmt"
	"strconv"
)

func Describe[T any](v T) string {
	switch x := any(v).(type) { // a type parameter must be boxed first
	case int:
		return "int " + strconv.Itoa(x)
	case string:
		return "string " + x
	default:
		return fmt.Sprintf("other %T", x)
	}
}

func Zero[T any]() T {
	var zero T
	return zero
}

func main() {
	fmt.Println(Describe(1), "|", Describe("x"), "|", Describe(1.5))
	fmt.Printf("%d %q %v\n", Zero[int](), Zero[string](), Zero[error]())
}
```

```text
int 1 | string x | other float64
0 "" <nil>
```

If a generic needs a type switch on its parameter, perhaps it is not a generic but several functions or an interface.

## Self-referential constraints

```go
package main

import "fmt"

// The constraint refers to the type being constrained.
type Ordered[T Ordered[T]] interface {
	Less(T) bool
}

type Age int

func (a Age) Less(b Age) bool { return a < b }

func Min[T Ordered[T]](values ...T) (best T) {
	for i, v := range values {
		if i == 0 || v.Less(best) {
			best = v
		}
	}
	return
}

func main() {
	fmt.Println(Min(Age(30), Age(7), Age(12)))
}
```

```text
7
```

Since Go 1.26 a generic type may refer to itself in its type parameter list.

## Reference and performance

| Constraint element | Meaning |
|---|---|
| `int` | exactly this type |
| `~int` | any type whose underlying type is `int` |
| `int \| string` | a union |
| a method | the type must have it |
| `comparable` | supports `==` |

- There is no specialization for a concrete type and no value parameters (as in C++).
- The compiler shares one body between types of the same shape ("GC shape stenciling"), so a method call through a type parameter may be no faster than through an interface. Measure rather than assume.
- Start with concrete code and generalize once repetition appears.

> ⚠️ Check: The compiler's implementation of generics was not measured here.

## Interview questions

<details><summary>1. What does `~int` mean?</summary>

Any type with underlying `int`.

→ [basics](basics.en.md#type-parameters)

</details>

<details><summary>2. Why does `a + b` not compile with `T any`?</summary>

`any` grants no operation.

→ [basics](basics.en.md#constraints)

</details>

<details><summary>3. What does `comparable` give?</summary>

`==`, `!=`, use as a key.

→ [basics](basics.en.md#constraints)

</details>

<details><summary>4. Can an interface method be generic?</summary>

No.

→ [advanced](advanced.en.md#generic-methods)

</details>

<details><summary>5. What is `iter.Seq`?</summary>

A function taking `yield`.

→ [advanced](advanced.en.md#iterators)

</details>

<details><summary>6. What happens to an iterator on `break`?</summary>

`yield` returns `false`.

→ [advanced](advanced.en.md#iterators)

</details>

<details><summary>7. Why `iter.Pull`?</summary>

To read values on demand.

→ [advanced](advanced.en.md#iterpull)

</details>

<details><summary>8. What if `yield` is called after returning `false`?</summary>

A panic.

→ [expert](expert.en.md#breaking-the-yield-contract)

</details>

<details><summary>9. How to get the zero value of `T`?</summary>

`var zero T`.

→ [expert](expert.en.md#the-type-inside-a-generic-function)

</details>

<details><summary>10. Is a generic always faster than an interface?</summary>

No.

→ [expert](expert.en.md#reference-and-performance)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
