---
title: "18 · Reflection, unsafe and code generation: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 18 · Reflection, unsafe and code generation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The laws of reflection and a reference.

## The three laws of reflection

1. Reflection goes from an interface value to a reflection object (`TypeOf`, `ValueOf`).
2. Reflection goes from a reflection object back to an interface value (`Interface`).
3. To modify a value through reflection, it must be settable (`CanSet`).

`ValueOf` receives a copy of its argument, so to modify you pass a pointer and take `Elem()`.

| Means | Purpose |
|---|---|
| `Kind`, `Elem`, `Key`, `Len` | taking a type apart |
| `NumField`, `Field`, `Fields` | struct fields |
| `NumMethod`, `MethodByName`, `Methods` | methods |
| `Implements`, `AssignableTo` | compatibility checks |
| `reflect.New`, `MakeSlice`, `MakeMap` | creating values |
| `TypeFor[T]` | a `Type` from a type parameter |
| `TypeAssert[T]` | extract a value without `Interface()` (Go 1.25) |
| `DeepEqual` | deep comparison: a `nil` slice differs from an empty one |

## unsafe reference

| Means | Purpose |
|---|---|
| `Sizeof`, `Alignof`, `Offsetof` | layout; computed at compile time |
| `Pointer` | conversion between any pointers |
| `Add` | pointer arithmetic |
| `Slice`, `SliceData` | a slice from a pointer and back |
| `String`, `StringData` | the same for strings |

The main trap: `uintptr` is a number, not a reference. Keeping an address in a `uintptr` does not keep the object alive, and the runtime may move a stack.

## Directives and code analysis

| Directive | Effect |
|---|---|
| `//go:build` | a file inclusion condition |
| `//go:generate` | a command for `go generate` |
| `//go:embed` | embed files into the program |
| `//go:noinline` | do not inline the function |
| `//go:linkname` | bind to a foreign symbol; a last resort |

Generators that read source code use `go/parser`, `go/ast`, `go/types` and `golang.org/x/tools/go/packages`; the same base serves custom checks through `golang.org/x/tools/go/analysis`.

> ⚠️ Check: Of the directives, `build` and `generate` were run here (`embed` in module 11).

## Interview questions

<details><summary>1. How does `Kind` differ from `Type`?</summary>

`Kind` is the underlying category, `Type` the concrete type.

→ [basics](basics.en.md#type-and-kind)

</details>

<details><summary>2. What reads struct tags?</summary>

Code using `reflect`.

→ [basics](basics.en.md#fields-and-struct-tags)

</details>

<details><summary>3. When can a value be set?</summary>

Exported and reached through a pointer.

→ [basics](basics.en.md#setting-values)

</details>

<details><summary>4. Why is reflection costly?</summary>

Run-time checks and lookups.

→ [basics](basics.en.md#calls-and-cost)

</details>

<details><summary>5. Does `go build` run generators?</summary>

No.

→ [advanced](advanced.en.md#go-generate)

</details>

<details><summary>6. What is risky about `unsafe.String`?</summary>

Changing the bytes changes an "immutable" string.

→ [advanced](advanced.en.md#unsafe)

</details>

<details><summary>7. How to include a file only with a tag?</summary>

`//go:build tag`.

→ [advanced](advanced.en.md#build-tags)

</details>

<details><summary>8. What does cgo require?</summary>

A C compiler and `CGO_ENABLED=1`.

→ [advanced](advanced.en.md#cgo)

</details>

<details><summary>9. The third law of reflection?</summary>

Only a settable value can be modified.

→ [expert](expert.en.md#the-three-laws-of-reflection)

</details>

<details><summary>10. Why is `uintptr` not a pointer?</summary>

The GC does not see it.

→ [expert](expert.en.md#unsafe-reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [08 · Generics and iterators](../../modules/08-generics-and-iterators/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [Reflection and source generators in C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [reflect](https://pkg.go.dev/reflect)
- [The Laws of Reflection](https://go.dev/blog/laws-of-reflection)
- [unsafe](https://pkg.go.dev/unsafe)
- [Generating code](https://go.dev/blog/generate)
- [Build constraints](https://pkg.go.dev/cmd/go#hdr-Build_constraints)
- [Command cgo](https://pkg.go.dev/cmd/cgo)
