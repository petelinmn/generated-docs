---
title: "19 · Design and idioms"
lang: en
track: golang
kind: module
doc: overview
slug: 19-design-and-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 19 · Design and idioms

🌐 [Русский](overview.ru.md) · **English**

> Idiomatic Go is straightforward: small, well-named packages, interfaces on the consumer side, explicit dependencies and errors.

## In short

The project layout example, a test without a mocking library, functional options and common mistakes were checked by running Go 1.27.

## Key ideas

- Start simple: one package until it hurts.
- Name a package after what it provides.
- Pass dependencies to the constructor.
- The user of an interface declares it.
- Add an abstraction when a real need appears.

## Minimal example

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

## When to use and when not

| Size | Layout |
|---|---|
| A tool | `main.go` and a few files |
| A library | the package at the module root |
| A service | `cmd/<name>`, `internal/<domain>` |
| Several programs | several directories under `cmd` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | project layout, dependencies |
| [2. Advanced theory](advanced.en.md) | package APIs, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 19-design-and-idioms level 5` |
| 6. Tests | not created yet — `/learn golang 19-design-and-idioms level 6` |

## Related materials

- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [Architecture in C#](../../../csharp/modules/21-architecture/overview.en.md)
- [Rust design and idioms](../../../rust/modules/20-design-and-idioms/overview.en.md)
