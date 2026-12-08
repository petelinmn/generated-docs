---
title: "03 · Functions, structs and methods: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 03 · Functions, structs and methods: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Method sets, comparison and cost.

## Method sets

| Value type | Methods in the set |
|---|---|
| `T` | those with receiver `T` |
| `*T` | those with receivers `T` and `*T` |

This decides which types satisfy an interface (more in the interfaces module). For an addressable variable the compiler turns `v.Deposit()` into `(&v).Deposit()`, but that is impossible for a value in a `map`. Do not mix receiver kinds on one type without a reason.

## Method values

```go
package main

import "fmt"

type greeter struct{ name string }

func (g greeter) hello()  { fmt.Println("value:", g.name) }
func (g *greeter) shout() { fmt.Println("pointer:", g.name) }

func main() {
	g := greeter{"first"}
	hello := g.hello // the receiver is copied now
	shout := g.shout // the pointer &g is taken now
	g.name = "second"
	hello()
	shout()
}
```

```text
value: first
pointer: second
```

With a value receiver `g.hello` copies the struct when the expression is evaluated; `g.shout` remembers the address.

## Comparison, alignment and passing

- Structs are comparable with `==` if all fields are; not with a slice or map inside.
- Field order affects size because of alignment: `struct{bool; int64; bool}` takes 24 bytes on a 64-bit platform, `struct{int64; bool; bool}` takes 16.
- Passing a large struct by value copies it. A pointer is cheaper than copying but may move the object to the heap and load the GC: measure.
- `defer` is cheap in modern versions; avoiding it for speed is almost never needed.
- An unexported field is invisible to other packages, JSON serialization included.

> ⚠️ Check: The struct sizes, the cost of `defer` and heap placement of a returned address were not verified by running here.

## Interview questions

<details><summary>1. Is there function overloading?</summary>

No.

→ [basics](basics.en.md#functions)

</details>

<details><summary>2. When is a pointer receiver needed?</summary>

To modify the object or avoid copying it.

→ [basics](basics.en.md#structs-and-methods)

</details>

<details><summary>3. Is returning the address of a local safe?</summary>

Yes.

→ [basics](basics.en.md#pointers)

</details>

<details><summary>4. When are `defer` arguments evaluated?</summary>

When the `defer` statement runs.

→ [advanced](advanced.en.md#defer)

</details>

<details><summary>5. In what order do deferred calls run?</summary>

Reverse.

→ [advanced](advanced.en.md#defer)

</details>

<details><summary>6. What does a closure capture?</summary>

The variable.

→ [advanced](advanced.en.md#closures)

</details>

<details><summary>7. Why does changing `v` in `range` not change the slice?</summary>

It is a copy.

→ [advanced](advanced.en.md#closures)

</details>

<details><summary>8. Embedding versus inheritance?</summary>

No subtyping and no virtual calls.

→ [advanced](advanced.en.md#embedding)

</details>

<details><summary>9. Which methods are in the set of a `T` value?</summary>

Only those with receiver `T`.

→ [expert](expert.en.md#method-sets)

</details>

<details><summary>10. Is a pointer always faster than a value?</summary>

No, it can add GC load.

→ [expert](expert.en.md#comparison-alignment-and-passing)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# control flow and methods](../../../csharp/modules/03-control-flow-and-methods/overview.en.md)
- [C# interfaces, structs, records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)

## Sources

- [Function types](https://go.dev/ref/spec#Function_types)
- [Method sets](https://go.dev/ref/spec#Method_sets)
- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Effective Go: embedding](https://go.dev/doc/effective_go#embedding)
- [Loop variables in Go 1.22](https://go.dev/blog/loopvar-preview)
