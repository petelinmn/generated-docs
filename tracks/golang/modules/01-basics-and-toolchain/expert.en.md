---
title: "01 · Basics and tooling: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 01 · Basics and tooling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Specification and build subtleties.

## Declaration reference

| Form | Allowed | Note |
|---|---|---|
| `var x T` | everywhere | zero value |
| `var x = v` | everywhere | type inferred |
| `x := v` | inside functions only | at least one name on the left must be new |
| `const c = v` | everywhere | evaluated at compile time |
| `type N T` | everywhere | a new type |
| `type A = T` | everywhere | an alias of the same type |

The size of `int` and `uint` depends on the platform (32 or 64 bits). Package-level variables are initialized in dependency order rather than line order; then `init()` functions run.

Built-in functions: `append`, `cap`, `clear`, `close`, `complex`, `copy`, `delete`, `imag`, `len`, `make`, `max`, `min`, `new`, `panic`, `print`, `println`, `real`, `recover`. Since Go 1.26 `new` also accepts an expression: `new(42)` yields a `*int` holding 42.

## Language and toolchain versions

The `go 1.27` line in `go.mod` sets the language version: new features are available only with it, and an older toolchain will not build such a module (or, with `GOTOOLCHAIN=auto`, downloads the right one). Since Go 1.26 `go mod init` writes the previous language version. The two latest Go releases are supported.

Go promises backwards compatibility for version 1 programs; behaviour changes are controlled by `GODEBUG` settings and the version in `go.mod`.

## Cross-compilation

```bash
GOOS=linux GOARCH=arm64 go build -o app .
CGO_ENABLED=0 go build -trimpath -ldflags="-s -w" -o app .
go tool dist list        # all supported platform pairs
```

Cross-compiling pure Go needs no extra tools. `CGO_ENABLED=0` gives a static file with no C library dependency, `-trimpath` removes local paths, and `-ldflags="-s -w"` shrinks the binary by dropping debug information.

> ⚠️ Check: The cross-compilation commands in this section were not run.

## Interview questions

<details><summary>1. What is a zero value?</summary>

The value of a variable without an initializer: `0`, `false`, `""`, `nil`.

→ [basics](basics.en.md#variables-and-types)

</details>

<details><summary>2. What happens with an unused import?</summary>

A compile error.

→ [basics](basics.en.md#a-strict-compiler)

</details>

<details><summary>3. Which loops does Go have?</summary>

Only `for`, in several forms.

→ [basics](basics.en.md#conditions-and-loops)

</details>

<details><summary>4. Is `break` needed in `switch`?</summary>

No, there is no fall-through without `fallthrough`.

→ [basics](basics.en.md#conditions-and-loops)

</details>

<details><summary>5. How does an untyped constant differ from a variable?</summary>

Arbitrary precision, typed where used.

→ [advanced](advanced.en.md#constants-and-iota)

</details>

<details><summary>6. What happens when an `int8` overflows at run time?</summary>

It wraps without a panic.

→ [advanced](advanced.en.md#constants-and-iota)

</details>

<details><summary>7. Why is `:=` inside a block risky?</summary>

It can shadow an outer variable.

→ [advanced](advanced.en.md#variable-shadowing)

</details>

<details><summary>8. How is a name exported?</summary>

By starting it with an upper-case letter.

→ [advanced](advanced.en.md#module-and-packages)

</details>

<details><summary>9. `type N T` versus `type A = T`?</summary>

A new type versus an alias.

→ [expert](expert.en.md#declaration-reference)

</details>

<details><summary>10. What does the `go` line set?</summary>

The language version and minimum toolchain.

→ [expert](expert.en.md#language-and-toolchain-versions)

</details>

<details><summary>11. How to build for Linux on Windows?</summary>

Set `GOOS` and `GOARCH`.

→ [expert](expert.en.md#cross-compilation)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [C# types and variables](../../../csharp/modules/02-types-and-variables/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Python environment](../../../python/modules/01-environment/overview.en.md)

## Sources

- [Specification](https://go.dev/ref/spec)
- [Constants](https://go.dev/blog/constants)
- [Modules reference](https://go.dev/ref/mod)
- [Compile and install](https://pkg.go.dev/cmd/go)
- [Toolchains](https://go.dev/doc/toolchain)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
