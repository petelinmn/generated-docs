---
title: "03 · Функции, структуры, методы: продвинутая теория"
lang: ru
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

# 03 · Функции, структуры, методы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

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

Отложенные вызовы выполняются в обратном порядке, при любом выходе из функции, включая панику. Они привязаны к функции, а не к блоку: `defer` внутри цикла накапливается до конца функции.

## Замыкания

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

Замыкание захватывает переменную, а не её значение. До Go 1.22 переменная цикла была одна на все итерации, и последний пример напечатал бы `3 3 3`.

Переменная `v` в `range` — копия элемента:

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

## Встраивание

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

Внешний тип «перекрывает» метод встроенного, но встроенный тип ничего об этом не знает: виртуальных методов нет.

## Функциональные опции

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

Приём удобен для публичных API с множеством необязательных настроек. Для внутреннего кода обычно достаточно структуры `Config`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Управление потоком и методы в C#](../../../csharp/modules/03-control-flow-and-methods/overview.ru.md)
- [Интерфейсы, структуры, records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)

## Источники

- [Function types](https://go.dev/ref/spec#Function_types)
- [Method sets](https://go.dev/ref/spec#Method_sets)
- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Effective Go: embedding](https://go.dev/doc/effective_go#embedding)
- [Loop variables in Go 1.22](https://go.dev/blog/loopvar-preview)
