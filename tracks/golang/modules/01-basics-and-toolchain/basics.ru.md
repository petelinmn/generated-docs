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
updated: 2026-12-24
---

# 01 · Основы и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Go — компилируемый язык со статической типизацией (тип каждой переменной известен на этапе компиляции) и жёстким компилятором. Модуль открывает трек: он показывает, как запустить программу, какие типы и значения по умолчанию есть в языке и какие ошибки компилятор не пропускает. Знакомство с любым другим языком, например [C#](../../../csharp/overview.ru.md) или [Python](../../../python/overview.ru.md), помогает, но не обязательно. К концу модуля читатель умеет:

- создать модуль (`go mod init`) и запустить программу (`go run`, `go build`);
- объявлять переменные и знать их нулевые значения;
- читать сообщения компилятора об ошибках типов и неиспользуемых переменных;
- писать циклы, условия и `switch` в стиле Go.

## Модель: маленький язык с большим набором инструментов

В Go мало конструкций: один цикл (`for`), нет исключений и наследования, один стиль форматирования. Взамен вместе с языком идут инструменты: команда `go` собирает, запускает, тестирует и форматирует код. Аналогия: набор отвёрток в одном корпусе вместо мастерской с отдельными станками. **Модуль (module)** — единица версионирования: папка с файлом `go.mod`, в котором записано имя модуля и версия Go. **Пакет (package)** — папка с файлами `.go` одного назначения; программа запускается из пакета `main` с функцией `main`. **Нулевое значение (zero value)** — значение, которое получает переменная без явной инициализации: в Go неинициализированных переменных не бывает.

```mermaid
flowchart LR
  SRC["main.go (package main)"] -->|"go build"| BIN[executable]
  SRC -->|"go run ."| OUT[output]
  MOD["go.mod: module learn, go 1.27"] --- SRC
  SRC -->|"go vet / gofmt"| CHK[checks and formatting]
```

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

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сетевые сервисы и API | Go: быстрый старт, один бинарник, горутины | скрипт на [Python](../../../python/overview.ru.md), если сервис одноразовый |
| утилиты командной строки и инфраструктурные инструменты | Go: кросс-компиляция в один файл | интерпретируемый язык с зависимостями на сервере |
| сложная предметная область с богатой системой типов и исключениями | [C#](../../../csharp/overview.ru.md) | Go (минимум конструкций, много однотипного кода) |
| анализ данных, прототипы, ML | [Python](../../../python/overview.ru.md) | Go |
| код, где важны максимальный контроль над памятью и нулевая стоимость абстракций | [Rust](../../../rust/overview.ru.md) | Go (есть сборщик мусора) |

Сравнение с аналогами: Go проще [C#](../../../csharp/overview.ru.md) и [Rust](../../../rust/overview.ru.md): меньше возможностей языка, быстрая компиляция, один способ форматирования. Он быстрее и строже [Python](../../../python/overview.ru.md) (типы проверяются при компиляции), но требует больше кода для простых задач. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Объявите `var s []string` и выведите `s == nil` и `len(s)`. Что напечатается?
2. Добавьте в программу `import "os"`, не используя пакет. Скомпилируется ли она?
3. Что выведет `fmt.Println(7/2, 7.0/2, -7%3)`?

<details>
<summary>Ответы</summary>

1. `true 0`: у среза нулевое значение `nil`, и его длина 0; `nil`-срез безопасно использовать в `len`, `range` и `append`.
2. Нет: компилятор сообщит `"os" imported and not used`. Неиспользуемые импорты и переменные в Go — ошибки, а не предупреждения.
3. `3 3.5 -1`: деление целых отбрасывает дробную часть, у константы `7.0` тип с плавающей точкой, а знак остатка совпадает со знаком делимого.

</details>

## Итоги

- Программа — пакет `main` с функцией `main`; `go run .` запускает, `go build` создаёт исполняемый файл.
- У каждого типа есть нулевое значение: `0`, `false`, `""`, `nil` для срезов, карт, указателей, функций, каналов и интерфейсов.
- Преобразования типов явные; смешение `int` и `float64` и неиспользуемые переменные и импорты — ошибки компиляции.
- Единственный цикл — `for` (в том числе `for i := range 5` и `for cond {}`); `switch` не проваливается в следующий `case`.
- Условия пишутся без скобок, фигурные скобки обязательны, `if` и `switch` принимают короткое объявление.

**Дальше:** как хранить коллекции — массивы, срезы, карты и строки, и почему срезы делят память, — в [модуле 02](../02-slices-maps-strings/basics.ru.md).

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
