---
title: "19 · Design and idioms: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 19 · Design and idioms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules showed separate language tools. For a real service one must also decide how to lay out code into packages, how to link the parts and how to replace a dependency in a test. The module joins [packages](../06-packages-and-modules/basics.en.md), [interfaces](../04-interfaces/basics.en.md), [errors](../05-errors/basics.en.md) and [tests](../07-testing/basics.en.md) into one project scheme. By the end of the module the reader can:

- lay out a service in folders: `cmd`, `internal/<domain>`;
- declare an interface on the consumer side and substitute implementations in `main`;
- write test doubles without libraries;
- recognize an import cycle and fix a package boundary.

## The model: sockets on the side of the appliance

A **dependency** is what code needs to work: a store, a message sender. If a service creates `PostgresStore` directly there is nothing to replace it with and the logic can be checked only with a real database. The Go idiom: **the consumer declares the interface**, and only with the methods it needs; the implementation comes from outside and everything is assembled in one place, `main` (the **composition root**). An analogy: a standard socket on the side of the appliance: the appliance does not care whose cable is plugged in. Package boundaries follow the domain (`orders`, `billing`) and not the kind of object (`models`, `utils`): otherwise all packages depend on each other in a circle.

```mermaid
flowchart LR
  M["cmd/shop/main.go: wiring"] --> S["internal/orders: Service + interface Store"]
  M --> MEM["internal/memory: Store"]
  MEM -.->|"implements implicitly"| S
  T["service_test.go: fake Notifier"] -.-> S
```

## A service layout

`internal/orders/service.go`:

```go
package orders

import (
	"errors"
	"fmt"
)

var ErrEmpty = errors.New("orders: empty order")

type Order struct {
	ID    string
	Total int
}

// Store is declared by the consumer and lists only what the service needs.
type Store interface {
	Save(Order) error
}

type Service struct{ store Store }

func NewService(store Store) *Service { return &Service{store: store} }

func (s *Service) Place(o Order) error {
	if o.Total <= 0 {
		return ErrEmpty
	}
	if err := s.store.Save(o); err != nil {
		return fmt.Errorf("save order %s: %w", o.ID, err)
	}
	return nil
}
```

`internal/memory/store.go`:

```go
package memory

import "learn/internal/orders"

type Store struct{ Saved []orders.Order }

func (s *Store) Save(o orders.Order) error {
	s.Saved = append(s.Saved, o)
	return nil
}
```

`cmd/shop/main.go`:

```go
package main

import (
	"fmt"

	"learn/internal/memory"
	"learn/internal/orders"
)

func main() {
	store := &memory.Store{} // the only place that knows concrete types
	service := orders.NewService(store)

	fmt.Println(service.Place(orders.Order{ID: "A1", Total: 100}))
	fmt.Println(service.Place(orders.Order{ID: "A2"}))
	fmt.Println(len(store.Saved))
}
```

```console
$ go run ./cmd/shop
<nil>
orders: empty order
1
```

The compiler forbids importing `internal` from outside the module (more precisely, outside its parent directory), so the internals can change freely. Split packages by domain (`orders`, `billing`), not by kind (`models`, `services`, `utils`).

## Test doubles

`service.go`:

```go
package orders

import "fmt"

type Notifier interface{ Notify(msg string) error }

func Ship(n Notifier, id string) error {
	if err := n.Notify("shipped " + id); err != nil {
		return fmt.Errorf("ship %s: %w", id, err)
	}
	return nil
}
```

`service_test.go`:

```go
package orders

import (
	"errors"
	"testing"
)

// notifyFunc turns a function into a Notifier: no mocking library needed.
type notifyFunc func(string) error

func (f notifyFunc) Notify(m string) error { return f(m) }

func TestShip(t *testing.T) {
	var got string
	err := Ship(notifyFunc(func(m string) error { got = m; return nil }), "A1")
	if err != nil || got != "shipped A1" {
		t.Fatalf("got %q, %v", got, err)
	}

	down := errors.New("down")
	if err := Ship(notifyFunc(func(string) error { return down }), "A2"); !errors.Is(err, down) {
		t.Fatalf("unexpected error: %v", err)
	}
}
```

```console
$ go test -v
=== RUN   TestShip
--- PASS: TestShip (0.00s)
PASS
```

A small interface is faked in a couple of lines. A dependency injection container is usually unnecessary: the wiring in `main` is visible in full.

## Import cycles

`a/a.go`:

```go
package a

import "learn/b"

func A() { b.B() }
```

`b/b.go`:

```go
package b

import "learn/a"

func B() { a.A() }
```

```console
$ go build ./...
package learn/a
    imports learn/b from a.go
    imports learn/a from b.go: import cycle not allowed
```

A cycle signals a wrong boundary: merge the packages, move the shared part down, or declare an interface at the consumer.

## A scenario: functional options and a useful zero value

A constructor with a dozen parameters is inconvenient and a struct that cannot be used without initialization breaks easily. Two techniques from the standard library and third-party packages solve this.

```go
package main

import (
	"bytes"
	"fmt"
	"time"
)

// Server's zero value is not useful, so the constructor sets defaults
// and accepts options for everything that can be changed.
type Server struct {
	addr    string
	timeout time.Duration
	retries int
}

type Option func(*Server)

func WithTimeout(d time.Duration) Option { return func(s *Server) { s.timeout = d } }
func WithRetries(n int) Option           { return func(s *Server) { s.retries = n } }

func NewServer(addr string, opts ...Option) *Server {
	s := &Server{addr: addr, timeout: 5 * time.Second, retries: 3}
	for _, opt := range opts {
		opt(s)
	}
	return s
}

func (s *Server) String() string {
	return fmt.Sprintf("%s timeout=%v retries=%d", s.addr, s.timeout, s.retries)
}

func main() {
	fmt.Println(NewServer(":8000"))
	fmt.Println(NewServer(":8000", WithTimeout(time.Second), WithRetries(0)))

	// A type whose zero value is ready to use: no constructor needed.
	var buf bytes.Buffer
	buf.WriteString("ready")
	fmt.Println(buf.String(), buf.Len())
}
```

```text
:8000 timeout=5s retries=3
:8000 timeout=1s retries=0
ready 5
```

### Walkthrough

- `NewServer` sets the defaults and accepts optional settings as a variadic list of options `...Option`. Each option is a function that changes the server: the caller writes only what they want to change and new options are added without breaking existing calls.
- The method `String()` implements `fmt.Stringer` ([module 04](../04-interfaces/basics.en.md)): `Println` uses it by itself.
- `bytes.Buffer` works right after the declaration `var buf bytes.Buffer`: the zero value of the type is useful. Such a type needs no constructor and is safe inside other structs; this is what to aim for in design.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| substitute a dependency in a test | a small interface on the consumer side and a few-line fake | a mock-object library |
| assemble an application | explicit wiring in `main` | a dependency injection container |
| many optional settings | functional options | a constructor with a dozen parameters |
| code is needed only in the project | `internal/` | a public package |
| packages depend on each other in a circle | merge, move the shared part down or an interface on the consumer side | `utils` for everything |

Comparison with analogues: In [C#](../../../csharp/modules/21-architecture/overview.en.md) dependencies are usually injected by a container and the interface is declared next to the implementation; in Go it is customary to assemble by hand in `main` and to declare the interface where it is used. The principles are in [dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md) and [designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why is the interface `Store` declared in the package `orders` and not in `memory`?
2. What to do if package `a` imports `b` and `b` needs `a`?
3. What does `NewServer(":8000", WithRetries(0))` give: the value 3 or 0?

<details>
<summary>Answers</summary>

1. An interface belongs to the consumer: `orders` lists only the methods it needs and does not depend on implementations; `memory` implements it implicitly without importing the interface.
2. A cycle shows a wrong boundary: merge the packages, move the shared part into a third package below both or declare an interface on the consumer side and remove the import.
3. `0`: options are applied after the defaults and overwrite them (in the scenario `retries=0`).

</details>

## Summary

- A service is laid out as `cmd/<app>` and `internal/<domain>`; packages are split by domain and not by kind (`models`, `utils`).
- The consumer declares an interface with only the needed methods; the implementation is substituted in `main`.
- A test double is a function type or a small struct of a few lines; no mock library is needed.
- An import cycle points to a wrong package boundary and is fixed by redistributing code.
- A good type is useful with its zero value; optional settings are passed as functional options.

**Next:** after the basics it is useful to go deeper: the [advanced theory](advanced.en.md) of this module and the general plan of the track are in the [Go overview](../../overview.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [Architecture in C#](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [Effective Go](https://go.dev/doc/effective_go)
- [Go Code Review Comments](https://go.dev/wiki/CodeReviewComments)
- [Package names](https://go.dev/blog/package-names)
- [Go doc comments](https://go.dev/doc/comment)
- [Frequently asked questions: nil error](https://go.dev/doc/faq#nil_error)
