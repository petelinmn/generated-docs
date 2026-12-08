---
title: "04 · Интерфейсы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 04 · Интерфейсы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Представление и стоимость

```go
package main

import (
	"fmt"
	"testing"
	"unsafe"
)

func main() {
	var empty any
	var named fmt.Stringer
	fmt.Println(unsafe.Sizeof(empty), unsafe.Sizeof(named)) // two machine words each

	constant := testing.AllocsPerRun(1000, func() { sink = 42 })
	variable := testing.AllocsPerRun(1000, func() { sink = counter() })
	fmt.Println("allocations:", constant, variable)
}

var sink any
var n = 100000

func counter() int { n++; return n }
```

```text
16 16
allocations: 0 1
```

Интерфейс занимает два слова: указатель на сведения о типе (и таблицу методов) и указатель на данные. Помещение значения в интерфейс может потребовать выделения в куче; для некоторых значений (например, констант и маленьких чисел) runtime его избегает. Вызов через интерфейс — косвенный и обычно не встраивается, хотя компилятор умеет девиртуализировать, в том числе по профилю (PGO).

> ⚠️ Проверить: 

## Сравнение интерфейсов

```go
package main

import "fmt"

func main() {
	var a, b any = 1, 1
	fmt.Println(a == b)

	var c any = int64(1)
	fmt.Println(a == c) // different dynamic types

	defer func() { fmt.Println("recovered:", recover()) }()
	var x, y any = []int{1}, []int{1}
	fmt.Println(x == y)
}
```

```text
true
false
recovered: runtime error: comparing uncomparable type []int
```

Сравнение интерфейсов компилируется всегда, но паникует, если динамический тип несравним. То же — при использовании такого значения как ключа `map[any]T`.

## Ограничения и интерфейсы-ограничения

- Метод интерфейса не может иметь собственных параметров типа, и обобщённый метод (Go 1.27) не реализует метод интерфейса.
- Интерфейс с перечислением типов (`~int | ~float64`) годится только как ограничение дженерика, не как тип переменной.
- Добавить метод в публичный интерфейс — несовместимое изменение: все чужие реализации сломаются. Новую возможность вводят отдельным необязательным интерфейсом и проверяют утверждением типа (как `io.WriterTo`).
- Неэкспортируемый метод в интерфейсе («запечатывание») не даёт реализовать его вне пакета напрямую.

## Вопросы с собеседований

<details><summary>1. Как тип объявляет, что реализует интерфейс?</summary>

Никак: достаточно иметь методы.

→ [основы](basics.ru.md#неявная-реализация)

</details>

<details><summary>2. Какой метод у `io.Writer`?</summary>

`Write([]byte) (int, error)`.

→ [основы](basics.ru.md#стандартные-интерфейсы)

</details>

<details><summary>3. Что делает `v.(int)` без `ok` при другом типе?</summary>

Паникует.

→ [основы](basics.ru.md#проверка-типа)

</details>

<details><summary>4. Когда интерфейс равен `nil`?</summary>

Когда нет ни типа, ни значения.

→ [продвинутая](advanced.ru.md#nil-в-интерфейсе)

</details>

<details><summary>5. Почему `Doc{}` не реализует интерфейс с методом на `*Doc`?</summary>

Метода нет в наборе значения.

→ [продвинутая](advanced.ru.md#получатели-и-наборы-методов)

</details>

<details><summary>6. Где объявлять интерфейс?</summary>

У потребителя.

→ [продвинутая](advanced.ru.md#интерфейс-на-стороне-потребителя)

</details>

<details><summary>7. Из чего состоит значение интерфейса?</summary>

Из сведений о типе и данных.

→ [эксперт](expert.ru.md#представление-и-стоимость)

</details>

<details><summary>8. Может ли `==` интерфейсов паниковать?</summary>

Да, при несравнимом динамическом типе.

→ [эксперт](expert.ru.md#сравнение-интерфейсов)

</details>

<details><summary>9. Почему нельзя просто добавить метод в публичный интерфейс?</summary>

Сломает реализации.

→ [эксперт](expert.ru.md#ограничения-и-интерфейсы-ограничения)

</details>

<details><summary>10. Что означает «accept interfaces, return structs»?</summary>

Гибкий вход и конкретный выход.

→ [эксперт](expert.ru.md#ограничения-и-интерфейсы-ограничения)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
