---
title: "04 · Интерфейсы"
lang: ru
track: golang
kind: module
doc: overview
slug: 04-interfaces
part: 1
levels: [1, 2, 3, 4]
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 04 · Интерфейсы

🌐 **Русский** · [English](overview.en.md)

> Интерфейс в Go — набор методов. Тип реализует его неявно, просто имея эти методы, поэтому интерфейсы объявляет тот, кто ими пользуется, и делает их маленькими.

## Коротко

Неявная реализация, type switch, ловушка `nil` в интерфейсе и наборы методов проверены запуском и компиляцией на Go 1.27.

## Ключевые идеи

- Реализация неявная: слова `implements` нет.
- Чем меньше интерфейс, тем полезнее.
- «Принимайте интерфейсы, возвращайте структуры».
- Интерфейс с `nil`-указателем внутри не равен `nil`.
- `any` — это `interface{}`, а не отключение типов.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Интерфейс нужен? |
|---|---|
| Несколько реализаций сейчас | да |
| Подмена внешней системы в тестах | да, маленький |
| Одна реализация «на будущее» | нет |
| Обобщить алгоритм по типу данных | скорее [дженерики](https://go.dev/doc/tutorial/generics) |
| Значение любого типа (JSON) | `any` с разбором |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | неявная реализация, стандартные интерфейсы, type switch |
| [2. Продвинутая теория](advanced.ru.md) | nil в интерфейсе, встраивание, дизайн |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 04-interfaces level 5` |
| 6. Тесты | пока не создан — `/learn golang 04-interfaces level 6` |

## Связанные материалы

- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Интерфейсы в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [ООП в Python](../../../python/modules/05-oop/overview.ru.md)
- [SOLID](../../../software-design/modules/01-solid/overview.ru.md)
- [Ошибки в Go](../05-errors/overview.ru.md)
- [Тестирование в Go](../07-testing/overview.ru.md)
- [Дженерики и итераторы Go](../08-generics-and-iterators/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../11-io-and-encoding/overview.ru.md)
- [Reflect, unsafe и генерация кода в Go](../18-reflection-unsafe-and-codegen/overview.ru.md)
- [Проектирование и идиомы Go](../19-design-and-idioms/overview.ru.md)
- [Трейты и дженерики в Rust](../../../rust/modules/08-traits-and-generics/overview.ru.md)
