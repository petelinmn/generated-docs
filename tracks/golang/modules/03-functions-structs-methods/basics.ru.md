---
title: "03 · Функции, структуры, методы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 03 · Функции, структуры, методы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Срезы и карты из [модуля 02](../02-slices-maps-strings/basics.ru.md) хранят данные, но программа ещё не умеет структурировать поведение. Модуль показывает, как выделять повторяющееся действие в функцию, группировать данные в структуру и привязывать к ней методы, и объясняет, почему в Go нужны указатели. К концу модуля читатель умеет:

- писать функции с несколькими результатами и переменным числом аргументов;
- описывать структуры и методы со значением и с указателем в получателе;
- объяснять разницу между передачей по значению и по указателю;
- использовать `defer` и замыкания.

## Модель: данные отдельно, поведение отдельно

В Go нет классов. **Структура (struct)** — набор именованных полей; **метод (method)** — функция с **получателем (receiver)**, записанным перед именем: `func (a *Account) Deposit(v int)`. Аналогия: личное дело (структура) и список операций, которые разрешено делать с делом (методы). Любая передача в функцию копирует значение: функция получает копию числа или структуры. Чтобы функция изменила оригинал, ей передают **указатель (pointer)** — адрес значения (`&x`), а читают и пишут по нему через `*p`. **Замыкание (closure)** — функция вместе с переменными, которые она захватила.

```mermaid
flowchart LR
  subgraph VR["value receiver"]
    V1["a Account (copy)"] -.->|"changes are lost"| X1[original]
  end
  subgraph PR["pointer receiver"]
    P1["a *Account (address)"] -->|"changes are visible"| X2[original]
  end
```

## Функции

```go
package main

import (
	"errors"
	"fmt"
)

func divide(a, b int) (int, int, error) {
	if b == 0 {
		return 0, 0, errors.New("division by zero")
	}
	return a / b, a % b, nil
}

func sum(values ...int) (total int) {
	for _, v := range values {
		total += v
	}
	return
}

func apply(f func(int) int, v int) int { return f(v) }

func main() {
	q, r, err := divide(17, 5)
	fmt.Println(q, r, err)
	_, _, err = divide(1, 0)
	fmt.Println(err)

	fmt.Println(sum(), sum(1, 2, 3), sum([]int{4, 5}...))
	fmt.Println(apply(func(x int) int { return x * x }, 7))
}
```

```text
3 2 <nil>
division by zero
0 6 9
49
```

Функция — обычное значение: её можно передать и вернуть. Перегрузки и значений параметров по умолчанию нет.

## Структуры и методы

```go
package main

import "fmt"

type Account struct {
	Owner   string
	balance int
}

// A value receiver gets a copy.
func (a Account) Balance() int { return a.balance }

// A pointer receiver can change the original.
func (a *Account) Deposit(v int) { a.balance += v }

func NewAccount(owner string) *Account { return &Account{Owner: owner} }

func main() {
	a := NewAccount("Ann")
	a.Deposit(100)
	fmt.Println(a.Balance())

	copied := *a // a struct is copied by assignment
	copied.Deposit(1)
	fmt.Println(a.Balance(), copied.Balance())
	fmt.Printf("%+v\n", copied)
}
```

```text
100
100 101
{Owner:Ann balance:101}
```

Конструкторов нет: по соглашению пишут функцию `NewТип`. Хорошо, когда нулевое значение структуры уже пригодно к использованию.

## Указатели

```go
package main

import "fmt"

func byValue(n int)    { n++ }
func byPointer(n *int) { *n++ }

func main() {
	x := 1
	byValue(x)
	fmt.Println(x)
	byPointer(&x)
	fmt.Println(x)

	var p *int
	fmt.Println(p == nil)

	age := new(30) // since Go 1.26 new accepts a value
	fmt.Println(*age)
}
```

```text
1
2
true
30
```

Арифметики указателей нет. Можно безопасно вернуть адрес локальной переменной: компилятор разместит её в куче.

## Сценарий: замыкания и `defer`

Функция в Go — значение, которое запоминает окружение, а `defer` откладывает вызов до выхода из функции. Программа показывает независимые счётчики, порядок отложенных вызовов и переменную цикла.

```go
package main

import "fmt"

// counter returns a closure that keeps its own n.
func counter() func() int {
	n := 0
	return func() int {
		n++
		return n
	}
}

func work() (result string) {
	defer fmt.Println("deferred 1")
	defer func() { result += " (cleaned up)" }() // may change the named result
	x := 10
	defer fmt.Println("x at defer time:", x) // arguments are evaluated now
	x = 20
	return fmt.Sprint("x=", x)
}

func main() {
	a, b := counter(), counter()
	fmt.Println(a(), a(), b())

	fmt.Println(work())

	var funcs []func() int
	for i := range 3 {
		funcs = append(funcs, func() int { return i })
	}
	for _, f := range funcs {
		fmt.Print(f(), " ")
	}
	fmt.Println()
}
```

```text
1 2 1
x at defer time: 10
deferred 1
x=20 (cleaned up)
0 1 2
```

### Разбор

- У `a` и `b` свои `n`: каждый вызов `counter` создаёт новое окружение, замыкание держит его живым. Поэтому `1 2` и затем `1`.
- Отложенные вызовы выполняются в обратном порядке (LIFO) при выходе из `work`. Аргументы `defer fmt.Println("x at defer time:", x)` вычислены сразу, в момент `defer`, поэтому напечатано `10`, а не `20`.
- Отложенная функция-замыкание видит именованный результат `result` и меняет его: возврат `x=20` стал `x=20 (cleaned up)`. Это основа шаблона «закрыть ресурс и дополнить ошибку».
- Начиная с Go 1.22 у каждой итерации цикла своя переменная `i`: замыкания вернули `0 1 2`, а не `3 3 3`, как было в более ранних версиях.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| метод читает данные и не меняет | получатель-значение `(a Account)` | указатель (лишняя косвенность, если структура маленькая) |
| метод меняет состояние или структура большая | получатель-указатель `(a *Account)` | значение (изменения потеряются) |
| функция возвращает результат и признак ошибки | несколько результатов `(T, error)` | исключения (в Go их нет) |
| завершить работу с ресурсом при любом выходе | `defer file.Close()` | вызов в конце функции (пропустится при раннем `return`) |
| обязательная инициализация | функция `NewType` | конструктор (нет в языке) |

Сравнение с аналогами: В [C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md) структуры и классы — разные типы, а поведение привязано к типу; в Go любой именованный тип может иметь методы, а копирование всегда явное. Замыкания близки к [Python](../../../python/modules/10-decorators-and-closures/overview.ru.md), но `defer` заменяет `try/finally`. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет программа: метод `func (a Account) Deposit(v int) { a.balance += v }`, затем `a.Deposit(100); fmt.Println(a.Balance())`?
2. В каком порядке выполнятся `defer fmt.Println(1); defer fmt.Println(2); defer fmt.Println(3)`?
3. Что вернёт `sum()` для функции `func sum(values ...int) (total int)` без аргументов?

<details>
<summary>Ответы</summary>

1. `0`: получатель-значение получает копию структуры, и прибавление теряется; метод нужно объявить с получателем `*Account`.
2. `3`, `2`, `1`: отложенные вызовы выполняются в обратном порядке (LIFO) при выходе из функции.
3. `0`: переменное число аргументов превращается в пустой срез (`nil`), цикл не выполняется, а именованный результат `total` остаётся нулевым значением.

</details>

## Итоги

- Функция — значение: её передают, возвращают и сохраняют; перегрузки и значений по умолчанию нет.
- Несколько результатов `(T, error)` — основа обработки ошибок; `...T` принимает переменное число аргументов.
- Метод с получателем-указателем меняет оригинал, с получателем-значением работает с копией; поля с маленькой буквы видны только в своём пакете.
- Указатель — адрес значения без арифметики; адрес локальной переменной возвращать безопасно.
- `defer` выполняется при выходе из функции в порядке LIFO, аргументы вычисляются сразу; замыкание захватывает переменные, а в цикле у каждой итерации своя переменная.

**Дальше:** как описать поведение независимо от типа — интерфейсы и неявная реализация — в [модуле 04](../04-interfaces/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
