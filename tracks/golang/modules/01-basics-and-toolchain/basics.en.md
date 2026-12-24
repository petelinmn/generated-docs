---
title: "01 · Basics and tooling: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 01 · Basics and tooling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Go is a compiled statically typed language (the type of each variable is known at compile time) with a strict compiler. The module opens the track: it shows how to run a program, which types and default values the language has and which errors the compiler does not let through. Familiarity with any other language such as [C#](../../../csharp/overview.en.md) or [Python](../../../python/overview.en.md) helps but is not required. By the end of the module the reader can:

- create a module (`go mod init`) and run a program (`go run`, `go build`);
- declare variables and know their zero values;
- read compiler messages about type errors and unused variables;
- write loops, conditions and `switch` in the Go style.

## The model: a small language with a large toolset

Go has few constructs: one loop (`for`), no exceptions and no inheritance, one formatting style. In exchange tools come with the language: the `go` command builds, runs, tests and formats code. An analogy: a set of screwdrivers in one body instead of a workshop with separate machines. A **module** is a unit of versioning: a folder with a `go.mod` file that records the module name and the Go version. A **package** is a folder of `.go` files with one purpose; a program starts from the package `main` with the function `main`. A **zero value** is the value a variable gets without explicit initialization: in Go there are no uninitialized variables.

```mermaid
flowchart LR
  SRC["main.go (package main)"] -->|"go build"| BIN[executable]
  SRC -->|"go run ."| OUT[output]
  MOD["go.mod: module learn, go 1.27"] --- SRC
  SRC -->|"go vet / gofmt"| CHK[checks and formatting]
```

## A first program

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

An executable program is package `main` with a function `main`. To run: `go mod init learn`, then `go run .`; `go build` produces an executable.

## Variables and types

The basic types: `bool`, `string`, integers (`int`, `int8`…`int64`, `uint`…), `float32`, `float64`, `byte` (= `uint8`), `rune` (= `int32`).

```go
package main

import "fmt"

func main() {
	var (
		count  int
		price  float64
		active bool
		title  string
		items  []string
		ptr    *int
	)
	fmt.Printf("int=%v float=%v bool=%v string=%q slice=%v nil=%t pointer=%v\n",
		count, price, active, title, items, items == nil, ptr)

	x := 7                      // type inferred: int
	var y float64 = 2           // explicit type
	fmt.Println(float64(x) / y) // conversions are always explicit
	fmt.Println(x/2, x%2)
}
```

```text
int=0 float=0 bool=false string="" slice=[] nil=true pointer=<nil>
3.5
3 1
```

Zero values: `0`, `false`, `""`, and `nil` for slices, maps, pointers, functions, channels and interfaces.

## A strict compiler

```go
package main

import "fmt"

func main() {
	x := 7
	y := 2.5
	unused := 1
	fmt.Println(x * y)
}
```

```text
.\main.go:8:2: declared and not used: unused
.\main.go:9:14: invalid operation: x * y (mismatched types int and float64)
```

Two errors: mixing `int` and `float64`, and a declared but unused variable. A value you deliberately ignore is assigned to `_`.

## Conditions and loops

```go
package main

import "fmt"

func main() {
	sum := 0
	for i := range 5 { // 0,1,2,3,4
		sum += i
	}
	for sum < 100 { // "while"
		sum *= 2
	}
	fmt.Println("sum:", sum)

	if rest := sum % 7; rest == 0 { // rest lives only inside the if
		fmt.Println("divisible by 7")
	} else {
		fmt.Println("remainder:", rest)
	}

	switch day := "sat"; day {
	case "sat", "sun":
		fmt.Println("weekend") // no fallthrough, no break needed
	default:
		fmt.Println("weekday")
	}
}
```

```text
sum: 160
remainder: 6
weekend
```

There are no parentheses around conditions, and braces are mandatory. `if` and `switch` accept a short declaration before the condition.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| network services and APIs | Go: fast start, one binary, goroutines | a [Python](../../../python/overview.en.md) script if the service is one-off |
| command-line utilities and infrastructure tools | Go: cross-compilation into one file | an interpreted language with dependencies on the server |
| a complex domain with a rich type system and exceptions | [C#](../../../csharp/overview.en.md) | Go (a minimum of constructs, a lot of repetitive code) |
| data analysis, prototypes, ML | [Python](../../../python/overview.en.md) | Go |
| code where maximal control of memory and zero-cost abstractions matter | [Rust](../../../rust/overview.en.md) | Go (there is a garbage collector) |

Comparison with analogues: Go is simpler than [C#](../../../csharp/overview.en.md) and [Rust](../../../rust/overview.en.md): fewer language features, fast compilation, one formatting style. It is faster and stricter than [Python](../../../python/overview.en.md) (types are checked at compile time) but needs more code for simple tasks. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Declare `var s []string` and print `s == nil` and `len(s)`. What is printed?
2. Add `import "os"` to the program without using the package. Will it compile?
3. What does `fmt.Println(7/2, 7.0/2, -7%3)` print?

<details>
<summary>Answers</summary>

1. `true 0`: the zero value of a slice is `nil` and its length is 0; a `nil` slice is safe to use in `len`, `range` and `append`.
2. No: the compiler reports `"os" imported and not used`. Unused imports and variables in Go are errors and not warnings.
3. `3 3.5 -1`: integer division drops the fraction, the constant `7.0` has a floating-point type and the sign of the remainder follows the dividend.

</details>

## Summary

- A program is a package `main` with a function `main`; `go run .` runs it and `go build` creates an executable.
- Every type has a zero value: `0`, `false`, `""`, `nil` for slices, maps, pointers, functions, channels and interfaces.
- Type conversions are explicit; mixing `int` and `float64` and unused variables and imports are compile errors.
- The only loop is `for` (including `for i := range 5` and `for cond {}`); `switch` does not fall through to the next `case`.
- Conditions have no parentheses, braces are mandatory and `if` and `switch` accept a short declaration.

**Next:** how to store collections — arrays, slices, maps and strings, and why slices share memory — in [module 02](../02-slices-maps-strings/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
