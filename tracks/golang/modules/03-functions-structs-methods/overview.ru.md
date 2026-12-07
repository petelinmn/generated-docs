---
title: "03 · Функции, структуры, методы"
lang: ru
track: golang
kind: module
doc: overview
slug: 03-functions-structs-methods
part: 1
levels: [1, 2, 3, 4]
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 03 · Функции, структуры, методы

🌐 **Русский** · [English](overview.en.md)

> Функции возвращают несколько значений, структуры объединяют данные, а методы — это функции с получателем. Классов и наследования нет: есть композиция.

## Коротко

Передача по значению, `defer`, замыкания и получатели методов показаны запущенными программами на Go 1.27.

## Ключевые идеи

- Всё передаётся по значению, включая структуры.
- Ошибка — обычное возвращаемое значение, по соглашению последнее.
- `defer` откладывает вызов до выхода из функции.
- Получатель-указатель нужен, чтобы менять объект.
- Встраивание продвигает методы, но это не наследование.

## Минимальный пример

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

## Когда использовать и когда нет

| Вопрос | Ответ |
|---|---|
| Метод меняет структуру | получатель-указатель |
| Структура содержит `sync.Mutex` | получатель-указатель |
| Маленькое неизменяемое значение | получатель-значение |
| Много необязательных настроек | структура конфигурации или функциональные опции |
| Освободить ресурс | `defer` сразу после получения |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | функции, структуры, указатели, методы |
| [2. Продвинутая теория](advanced.ru.md) | defer, замыкания, получатели, встраивание |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 03-functions-structs-methods level 5` |
| 6. Тесты | пока не создан — `/learn golang 03-functions-structs-methods level 6` |

## Связанные материалы

- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Управление потоком и методы в C#](../../../csharp/modules/03-control-flow-and-methods/overview.ru.md)
- [Интерфейсы, структуры, records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Интерфейсы в Go](../04-interfaces/overview.ru.md)
- [Ошибки в Go](../05-errors/overview.ru.md)
- [Структуры, перечисления и шаблоны в Rust](../../../rust/modules/03-structs-enums-and-patterns/overview.ru.md)
