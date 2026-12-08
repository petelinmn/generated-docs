---
title: "01 · Основы и инструменты: продвинутая теория"
lang: ru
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

# 01 · Основы и инструменты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Константы и iota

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

Нетипизированная константа получает тип там, где используется. `iota` нумерует строки блока `const`. Переполнение переменной во время выполнения молча «заворачивается», а переполнение константы компилятор отвергает:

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

## Затенение переменных

`:=` в новом блоке создаёт новые переменные, даже если имя уже есть снаружи.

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

Это частая причина «потерянных» значений и ошибок. Внутри блока объявите `var err error` и пользуйтесь `=`, если нужно изменить внешнюю переменную. Переменные цикла `for`, объявленные в заголовке, с Go 1.22 свои на каждой итерации.

## Модуль и пакеты

**Модуль** (`go.mod`) — единица версионирования; **пакет** — папка с файлами `.go`. Импорт — это путь модуля плюс папка. Имя с заглавной буквы экспортируется из пакета, со строчной — видно только внутри.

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

## Команды go

| Команда | Назначение |
|---|---|
| `go run .` | собрать и запустить |
| `go build ./...` | проверить, что всё собирается |
| `go test ./...` | тесты |
| `gofmt -l .` / `go fmt ./...` | найти и отформатировать |
| `go vet ./...` | подозрительные конструкции |
| `go fix ./...` | переписать на современные идиомы |
| `go mod tidy` | привести `go.mod` и `go.sum` в порядок |
| `go doc strings.Cut` | документация в терминале |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Типы и переменные в C#](../../../csharp/modules/02-types-and-variables/overview.ru.md)
- [Типы и структуры данных в Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Окружение Python](../../../python/modules/01-environment/overview.ru.md)

## Источники

- [Specification](https://go.dev/ref/spec)
- [Constants](https://go.dev/blog/constants)
- [Modules reference](https://go.dev/ref/mod)
- [Compile and install](https://pkg.go.dev/cmd/go)
- [Toolchains](https://go.dev/doc/toolchain)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
