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
updated: 2026-12-08
---

# 03 · Функции, структуры, методы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Функции, структуры и указатели.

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
