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
updated: 2026-12-08
---

# 01 · Basics and tooling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A first program and the basic constructs.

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
