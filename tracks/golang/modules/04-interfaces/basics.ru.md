---
title: "04 · Интерфейсы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 04 · Интерфейсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Что такое интерфейс и как им пользоваться.

## Неявная реализация

```go
package main

import (
	"fmt"
	"math"
)

type Shape interface {
	Area() float64
}

type Rect struct{ W, H float64 }
type Circle struct{ R float64 }

func (r Rect) Area() float64   { return r.W * r.H }
func (c Circle) Area() float64 { return math.Pi * c.R * c.R }

// Nothing declares "Rect implements Shape": having the method is enough.
func total(shapes ...Shape) (sum float64) {
	for _, s := range shapes {
		sum += s.Area()
	}
	return
}

func main() {
	fmt.Printf("%.2f\n", total(Rect{2, 3}, Circle{1}))
}
```

```text
9.14
```

## Стандартные интерфейсы

| Интерфейс | Метод | Кто использует |
|---|---|---|
| `error` | `Error() string` | обработка ошибок |
| `fmt.Stringer` | `String() string` | печать |
| `io.Reader` | `Read([]byte) (int, error)` | всё, что читает |
| `io.Writer` | `Write([]byte) (int, error)` | всё, что пишет |

```go
package main

import (
	"bytes"
	"fmt"
	"io"
	"os"
)

type Temperature float64

// fmt uses this method automatically.
func (t Temperature) String() string { return fmt.Sprintf("%.1f°C", float64(t)) }

type upper struct{ w io.Writer }

// upper is an io.Writer that decorates another one.
func (u upper) Write(p []byte) (int, error) {
	if _, err := u.w.Write(bytes.ToUpper(p)); err != nil {
		return 0, err
	}
	return len(p), nil
}

func main() {
	fmt.Println(Temperature(21.456))
	fmt.Fprintf(upper{os.Stdout}, "copied from %s\n", "a reader")
}
```

```text
21.5°C
COPIED FROM A READER
```

## Проверка типа

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
	"time"
)

func describe(v any) string {
	switch x := v.(type) {
	case nil:
		return "nil"
	case int:
		return fmt.Sprintf("int %d", x*2)
	case string:
		return "string of length " + strconv.Itoa(len(x))
	case fmt.Stringer:
		return "stringer " + x.String()
	case error:
		return "error " + x.Error()
	default:
		return fmt.Sprintf("other %T", x)
	}
}

func main() {
	for _, v := range []any{nil, 21, "go", 3 * time.Second, errors.New("boom"), 2.5} {
		fmt.Println(describe(v))
	}

	var v any = "text"
	n, ok := v.(int) // checked assertion
	fmt.Println(n, ok)
}
```

```text
nil
int 42
string of length 2
stringer 3s
error boom
other float64
0 false
```

Утверждение типа без `ok` — `v.(int)` — паникует при несовпадении. Порядок веток type switch важен: берётся первая подходящая.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Интерфейсы в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [ООП в Python](../../../python/modules/05-oop/overview.ru.md)
- [SOLID](../../../software-design/modules/01-solid/overview.ru.md)

## Источники

- [Interface types](https://go.dev/ref/spec#Interface_types)
- [Effective Go: interfaces](https://go.dev/doc/effective_go#interfaces)
- [Why is my nil error value not equal to nil](https://go.dev/doc/faq#nil_error)
- [Type assertions](https://go.dev/ref/spec#Type_assertions)
- [Go code review comments: interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
