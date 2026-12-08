---
title: "03 · Functions, structs and methods: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 03 · Functions, structs and methods: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). defer, closures and composition.

## defer

```go
package main

import "fmt"

func work() (result string) {
	defer fmt.Println("third: runs last")
	defer func() {
		result += " (changed by defer)"
	}()
	x := 1
	defer fmt.Println("second: x was", x) // arguments are evaluated now
	x = 2
	fmt.Println("first: x is", x)
	return "done"
}

func main() {
	fmt.Println(work())
}
```

```text
first: x is 2
second: x was 1
third: runs last
done (changed by defer)
```

Deferred calls run in reverse order on any exit from the function, panics included. They are tied to the function, not the block: a `defer` inside a loop accumulates until the function ends.

## Closures

```go
package main

import "fmt"

func counter() func() int {
	n := 0
	return func() int {
		n++
		return n
	}
}

func main() {
	a, b := counter(), counter()
	fmt.Println(a(), a(), a(), b())

	var funcs []func() int
	for i := range 3 {
		funcs = append(funcs, func() int { return i })
	}
	for _, f := range funcs {
		fmt.Print(f(), " ") // each iteration has its own i
	}
	fmt.Println()
}
```

```text
1 2 3 1
0 1 2 
```

A closure captures the variable, not its value. Before Go 1.22 there was one loop variable for all iterations and the last example would have printed `3 3 3`.

The `v` variable of `range` is a copy of the element:

```go
package main

import "fmt"

type item struct{ price int }

func main() {
	items := []item{{10}, {20}}
	for _, it := range items {
		it.price *= 2 // changes a copy
	}
	fmt.Println(items)
	for i := range items {
		items[i].price *= 2
	}
	fmt.Println(items)
}
```

```text
[{10} {20}]
[{20} {40}]
```

## Embedding

```go
package main

import "fmt"

type Logger struct{ prefix string }

func (l Logger) Log(message string) { fmt.Println(l.prefix, message) }
func (l Logger) Name() string       { return "logger" }

type Server struct {
	Logger // embedded: its fields and methods are promoted
	port   int
}

func (s Server) Name() string { return "server" }

func main() {
	s := Server{Logger: Logger{prefix: "[srv]"}, port: 80}
	s.Log("started")
	fmt.Println(s.prefix, s.Name(), s.Logger.Name())
}
```

```text
[srv] started
[srv] server logger
```

The outer type shadows the embedded method, but the embedded type knows nothing about it: there are no virtual methods.

## Functional options

```go
package main

import (
	"fmt"
	"time"
)

type Server struct {
	addr    string
	timeout time.Duration
}

type Option func(*Server)

func WithTimeout(d time.Duration) Option {
	return func(s *Server) { s.timeout = d }
}

func New(addr string, options ...Option) *Server {
	s := &Server{addr: addr, timeout: 30 * time.Second}
	for _, apply := range options {
		apply(s)
	}
	return s
}

func main() {
	fmt.Println(*New(":80"))
	fmt.Println(*New(":80", WithTimeout(time.Second)))
}
```

```text
{:80 30000000000}
{:80 1000000000}
```

The pattern suits public APIs with many optional settings. For internal code a `Config` struct is usually enough.

## Related materials

- [Expert theory](expert.en.md)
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
