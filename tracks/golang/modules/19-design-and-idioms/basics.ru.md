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
updated: 2026-12-24
---

# 19 · Проектирование и идиомы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули показывали отдельные средства языка. Для настоящего сервиса нужно ещё решить, как разложить код по пакетам, как связать части и как подменить зависимость в тесте. Модуль соединяет [пакеты](../06-packages-and-modules/basics.ru.md), [интерфейсы](../04-interfaces/basics.ru.md), [ошибки](../05-errors/basics.ru.md) и [тесты](../07-testing/basics.ru.md) в одну схему проекта. К концу модуля читатель умеет:

- раскладывать сервис по папкам: `cmd`, `internal/<домен>`;
- объявлять интерфейс у потребителя и подставлять реализации в `main`;
- писать тестовые заглушки без библиотек;
- распознавать циклический импорт и исправлять границу пакетов.

## Модель: розетки на стороне прибора

**Зависимость (dependency)** — то, что нужно коду для работы: хранилище, отправитель сообщений. Если сервис напрямую создаёт `PostgresStore`, подменить его нечем, и проверить логику можно только с настоящей базой. Идиома Go: **интерфейс объявляет потребитель**, и только с теми методами, которые ему нужны; реализация приходит снаружи, а собирает всё в одном месте `main` (**корень композиции, composition root**). Аналогия: розетка стандартной формы на стороне прибора: прибору всё равно, чей кабель в неё воткнут. Границы пакетов проходят по предметной области (`orders`, `billing`), а не по виду объектов (`models`, `utils`): иначе все пакеты зависят друг от друга по кругу.

```mermaid
flowchart LR
  M["cmd/shop/main.go: wiring"] --> S["internal/orders: Service + interface Store"]
  M --> MEM["internal/memory: Store"]
  MEM -.->|"implements implicitly"| S
  T["service_test.go: fake Notifier"] -.-> S
```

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

## Сценарий: функциональные опции и полезное нулевое значение

Конструктор с десятком параметров неудобен, а структура, которую нельзя использовать без инициализации, легко ломается. Два приёма стандартной библиотеки и сторонних пакетов решают это.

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

### Разбор

- `NewServer` задаёт значения по умолчанию, а необязательные настройки принимает вариативным списком опций `...Option`. Каждая опция — функция, которая меняет сервер: вызывающий пишет только то, что хочет изменить, а новые опции добавляются без поломки существующих вызовов.
- Метод `String()` реализует `fmt.Stringer` ([модуль 04](../04-interfaces/basics.ru.md)): `Println` использует его сам.
- `bytes.Buffer` работает сразу после объявления `var buf bytes.Buffer`: нулевое значение типа полезно. Такой тип не требует конструктора и безопасен в составе других структур; к этому и стоит стремиться при проектировании.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| подменить зависимость в тесте | маленький интерфейс у потребителя и заглушка в несколько строк | библиотека для мок-объектов |
| собрать приложение | явная сборка в `main` | контейнер внедрения зависимостей |
| много необязательных настроек | функциональные опции | конструктор с десятком параметров |
| код нужен только в проекте | `internal/` | публичный пакет |
| пакеты зависят друг от друга по кругу | объединить, вынести общее вниз или интерфейс у потребителя | `utils` для всего |

Сравнение с аналогами: В [C#](../../../csharp/modules/21-architecture/overview.ru.md) зависимости обычно внедряет контейнер, а интерфейс объявляют рядом с реализацией; в Go принято собирать вручную в `main` и объявлять интерфейс там, где он используется. Принципы — в [внедрении зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md) и [проектировании для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему интерфейс `Store` объявлен в пакете `orders`, а не в `memory`?
2. Что делать, если пакет `a` импортирует `b`, а `b` нужен `a`?
3. Что даст `NewServer(":8000", WithRetries(0))`: значение 3 или 0?

<details>
<summary>Ответы</summary>

1. Интерфейс принадлежит потребителю: `orders` перечисляет только нужные ему методы и не зависит от реализаций; `memory` реализует его неявно, не импортируя интерфейс.
2. Цикл показывает неверную границу: объединить пакеты, вынести общую часть в третий пакет ниже обоих или объявить интерфейс у потребителя и убрать импорт.
3. `0`: опции применяются после значений по умолчанию и перезаписывают их (в сценарии `retries=0`).

</details>

## Итоги

- Сервис раскладывают по `cmd/<приложение>` и `internal/<домен>`; пакеты делят по предметной области, а не по виду (`models`, `utils`).
- Интерфейс объявляет потребитель и только с нужными методами; реализация подставляется в `main`.
- Заглушка для теста — тип-функция или маленькая структура в несколько строк, мок-библиотека не нужна.
- Циклический импорт указывает на неверную границу пакетов и исправляется перераспределением кода.
- Хороший тип полезен с нулевым значением; необязательные настройки передают функциональными опциями.

**Дальше:** после основ полезно углубиться: [продвинутая теория](advanced.ru.md) этого модуля и общий план трека — в [обзоре Go](../../overview.ru.md).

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
