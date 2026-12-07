---
title: "01 · Basics and tooling"
lang: en
track: golang
kind: module
doc: overview
slug: 01-basics-and-toolchain
part: 1
levels: [1, 2, 3, 4]
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 01 · Basics and tooling

🌐 [Русский](overview.ru.md) · **English**

> Go is a small compiled language: variables are declared concisely, unused code does not compile, and building, formatting and testing are all done with one `go` command.

## In short

All examples are complete programs run on Go 1.27; the compiler messages are real too.

## Key ideas

- `:=` declares a variable, `=` assigns.
- Every type has a zero value: there are no "uninitialized" variables.
- There are no implicit type conversions.
- There is one loop — `for`.
- Unused variables and imports are compile errors.

## Minimal example

```go
package main

import "fmt"

func main() {
	name := "gopher"
	fmt.Println("hello,", name)
}
```

```text
hello, gopher
```

## When to use and when not

| Go fits | Something else may be better |
|---|---|
| network services and APIs | rich domain models needing an expressive type system |
| command-line tools | quick scripts and data analysis (Python) |
| infrastructure software | desktop user interfaces |
| a single file with no runtime to install | hard real time without a garbage collector |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a first program, variables, types, loops |
| [2. Advanced theory](advanced.en.md) | zero values, constants, scope, tooling |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 01-basics-and-toolchain level 5` |
| 6. Tests | not created yet — `/learn golang 01-basics-and-toolchain level 6` |

## Related materials

- [C# types and variables](../../../csharp/modules/02-types-and-variables/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Python environment](../../../python/modules/01-environment/overview.en.md)
- [Go slices, maps and strings](../02-slices-maps-strings/overview.en.md)
- [Go packages and modules](../06-packages-and-modules/overview.en.md)
- [Rust basics and Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md)
