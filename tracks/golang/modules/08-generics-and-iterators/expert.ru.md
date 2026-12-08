---
title: "08 · Дженерики и итераторы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 08 · Дженерики и итераторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Нарушение контракта yield

```go
package main

import "fmt"

func broken(yield func(int) bool) {
	yield(1)
	yield(2) // ignores the result of the first call
}

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()
	for v := range broken {
		fmt.Println(v)
		break
	}
}
```

```text
1
recovered: runtime error: range function continued iteration after function for loop body returned false
```

Вызывать `yield` после того, как он вернул `false`, — ошибка, и runtime это обнаруживает.

## Тип внутри обобщённой функции

```go
package main

import (
	"fmt"
	"strconv"
)

func Describe[T any](v T) string {
	switch x := any(v).(type) { // a type parameter must be boxed first
	case int:
		return "int " + strconv.Itoa(x)
	case string:
		return "string " + x
	default:
		return fmt.Sprintf("other %T", x)
	}
}

func Zero[T any]() T {
	var zero T
	return zero
}

func main() {
	fmt.Println(Describe(1), "|", Describe("x"), "|", Describe(1.5))
	fmt.Printf("%d %q %v\n", Zero[int](), Zero[string](), Zero[error]())
}
```

```text
int 1 | string x | other float64
0 "" <nil>
```

Если внутри дженерика понадобился type switch по параметру, возможно, это не дженерик, а набор разных функций или интерфейс.

## Самоссылающиеся ограничения

```go
package main

import "fmt"

// The constraint refers to the type being constrained.
type Ordered[T Ordered[T]] interface {
	Less(T) bool
}

type Age int

func (a Age) Less(b Age) bool { return a < b }

func Min[T Ordered[T]](values ...T) (best T) {
	for i, v := range values {
		if i == 0 || v.Less(best) {
			best = v
		}
	}
	return
}

func main() {
	fmt.Println(Min(Age(30), Age(7), Age(12)))
}
```

```text
7
```

С Go 1.26 обобщённый тип может ссылаться на себя в списке своих параметров.

## Справочник и производительность

| Элемент ограничения | Значение |
|---|---|
| `int` | ровно этот тип |
| `~int` | любой тип с базовым `int` |
| `int \| string` | объединение |
| метод | тип обязан его иметь |
| `comparable` | поддерживает `==` |

- Нет специализации под конкретный тип и параметров-значений (как в C++).
- Компилятор переиспользует один код для типов с одинаковым устройством («GC shape stenciling»), поэтому вызов метода через параметр типа может быть не быстрее вызова через интерфейс. Измеряйте, а не предполагайте.
- Начинайте с конкретного кода и обобщайте, когда появилось повторение.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что означает `~int`?</summary>

Любой тип с базовым `int`.

→ [основы](basics.ru.md#параметры-типа)

</details>

<details><summary>2. Почему `a + b` не компилируется при `T any`?</summary>

`any` не даёт операции.

→ [основы](basics.ru.md#ограничения)

</details>

<details><summary>3. Что даёт `comparable`?</summary>

`==` и `!=`, использование ключом.

→ [основы](basics.ru.md#ограничения)

</details>

<details><summary>4. Может ли метод интерфейса быть обобщённым?</summary>

Нет.

→ [продвинутая](advanced.ru.md#обобщённые-методы)

</details>

<details><summary>5. Что такое `iter.Seq`?</summary>

Функция, принимающая `yield`.

→ [продвинутая](advanced.ru.md#итераторы)

</details>

<details><summary>6. Что происходит с итератором при `break`?</summary>

`yield` возвращает `false`.

→ [продвинутая](advanced.ru.md#итераторы)

</details>

<details><summary>7. Зачем `iter.Pull`?</summary>

Читать значения по запросу.

→ [продвинутая](advanced.ru.md#iterpull)

</details>

<details><summary>8. Что будет при вызове `yield` после `false`?</summary>

Паника.

→ [эксперт](expert.ru.md#нарушение-контракта-yield)

</details>

<details><summary>9. Как получить нулевое значение `T`?</summary>

`var zero T`.

→ [эксперт](expert.ru.md#тип-внутри-обобщённой-функции)

</details>

<details><summary>10. Всегда ли дженерик быстрее интерфейса?</summary>

Нет.

→ [эксперт](expert.ru.md#справочник-и-производительность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [Type parameters](https://go.dev/ref/spec#Type_parameter_declarations)
- [Generics tutorial](https://go.dev/doc/tutorial/generics)
- [When to use generics](https://go.dev/blog/when-generics)
- [iter package](https://pkg.go.dev/iter)
- [Range over function types](https://go.dev/blog/range-functions)
- [cmp package](https://pkg.go.dev/cmp)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
