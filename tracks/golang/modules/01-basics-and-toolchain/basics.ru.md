---
title: "01 · Основы и инструменты: базовая теория"
lang: ru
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

# 01 · Основы и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первая программа и базовые конструкции.

## Первая программа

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

Исполняемая программа — это пакет `main` с функцией `main`. Запуск: `go mod init learn`, затем `go run .`; `go build` создаёт исполняемый файл.

## Переменные и типы

Основные типы: `bool`, `string`, целые (`int`, `int8`…`int64`, `uint`…), `float32`, `float64`, `byte` (= `uint8`), `rune` (= `int32`).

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

Нулевые значения: `0`, `false`, `""`, `nil` для срезов, словарей, указателей, функций, каналов и интерфейсов.

## Строгий компилятор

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

Две ошибки: смешение `int` и `float64` и объявленная, но не использованная переменная. Намеренно игнорируемое значение присваивают `_`.

## Условия и циклы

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

Скобок вокруг условия нет, фигурные обязательны. `if` и `switch` допускают короткое объявление перед условием.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
