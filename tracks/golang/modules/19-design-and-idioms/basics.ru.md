---
title: "19 · Проектирование и идиомы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 19 · Проектирование и идиомы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Структура проекта и зависимости.

## Структура сервиса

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

Компилятор запрещает импортировать `internal` извне модуля (точнее, извне родительского каталога), поэтому внутренности можно свободно менять. Пакеты делят по предметной области (`orders`, `billing`), а не по видам (`models`, `services`, `utils`).

## Подмены в тестах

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

Маленький интерфейс подменяется парой строк. Контейнер внедрения зависимостей обычно не нужен: сборка объектов в `main` видна целиком.

## Циклы импорта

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

Цикл — признак неверной границы: объедините пакеты, вынесите общее вниз или объявите интерфейс у потребителя.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)

## Источники

- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [Effective Go](https://go.dev/doc/effective_go)
- [Go Code Review Comments](https://go.dev/wiki/CodeReviewComments)
- [Package names](https://go.dev/blog/package-names)
- [Go doc comments](https://go.dev/doc/comment)
- [Frequently asked questions: nil error](https://go.dev/doc/faq#nil_error)
