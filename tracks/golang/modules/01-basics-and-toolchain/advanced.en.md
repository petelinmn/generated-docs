---
title: "01 · Basics and tooling: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 01 · Basics and tooling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Constants, scope and project structure.

## Constants and iota

```go
package main

import (
	"fmt"
	"math"
)

const big = 1 << 100 // an untyped constant has arbitrary precision

type Weekday int

const (
	Sunday Weekday = iota
	Monday
	Tuesday
)

func main() {
	fmt.Println(big >> 98) // computed at compile time

	const half = 0.5
	var f32 float32 = half // the same constant fits both types
	var f64 float64 = half
	fmt.Println(f32, f64)
	fmt.Println(Sunday, Monday, Tuesday)

	var small int8 = 127
	small++
	fmt.Println(small, math.MaxInt8)
}
```

```text
4
0.5 0.5
0 1 2
-128 127
```

An untyped constant takes a type where it is used. `iota` numbers the lines of a `const` block. A variable that overflows at run time silently wraps around, while an overflowing constant is rejected by the compiler:

```go
package main

import "fmt"

func main() {
	var small int8 = 128
	fmt.Println(small)
}
```

```text
.\main.go:6:19: cannot use 128 (untyped int constant) as int8 value in variable declaration (overflows)
```

## Variable shadowing

`:=` in a new block creates new variables even if the name already exists outside.

```go
package main

import (
	"errors"
	"fmt"
)

func load(ok bool) (string, error) {
	if !ok {
		return "", errors.New("not found")
	}
	return "data", nil
}

func main() {
	value := "default"
	if true {
		value, err := load(true) // := declares a NEW value here
		fmt.Println("inside:", value, err)
	}
	fmt.Println("outside:", value)
}
```

```text
inside: data <nil>
outside: default
```

This is a common cause of "lost" values and errors. If you need to change the outer variable, declare `var err error` and use `=`. Loop variables declared in a `for` header have been per-iteration since Go 1.22.

## Module and packages

A **module** (`go.mod`) is the unit of versioning; a **package** is a folder of `.go` files. An import path is the module path plus the folder. A name starting with an upper-case letter is exported from its package; a lower-case one is visible only inside.

`go.mod`:

```text
module example.com/shop

go 1.27
```

`main.go`:

```go
package main

import (
	"fmt"

	"example.com/shop/price"
)

func main() {
	fmt.Println(price.WithTax(100))
}
```

`price/price.go`:

```go
// Package price calculates prices.
package price

// WithTax adds 20% tax to an amount in cents.
func WithTax(cents int) int { return cents * 120 / 100 }
```

```console
$ go run .
120
```

## The go commands

| Command | Purpose |
|---|---|
| `go run .` | build and run |
| `go build ./...` | check that everything builds |
| `go test ./...` | tests |
| `gofmt -l .` / `go fmt ./...` | find and format |
| `go vet ./...` | suspicious constructs |
| `go fix ./...` | rewrite to modern idioms |
| `go mod tidy` | tidy `go.mod` and `go.sum` |
| `go doc strings.Cut` | documentation in the terminal |

## Related materials

- [Expert theory](expert.en.md)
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
