---
title: "08 · Дженерики и итераторы"
lang: ru
track: golang
kind: module
doc: overview
slug: 08-generics-and-iterators
part: 2
levels: [1, 2, 3, 4]
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 08 · Дженерики и итераторы

🌐 **Русский** · [English](overview.en.md)

> Дженерики позволяют написать алгоритм один раз для многих типов, сохранив проверку типов. Итераторы — это функции, по которым можно пройти обычным `for range`.

## Коротко

Все конструкции, включая обобщённые методы из Go 1.27 и поведение неправильного итератора, проверены запуском.

## Ключевые идеи

- Ограничение говорит, что можно делать с типом.
- Тип обычно выводится из аргументов.
- С Go 1.27 методы могут иметь свои параметры типа.
- Итератор — функция с параметром `yield`.
- Не нужен дженерик там, где хватает интерфейса.

## Минимальный пример

```go
package main

import (
	"fmt"
	"strconv"
)

func Map[T, U any](in []T, f func(T) U) []U {
	out := make([]U, 0, len(in))
	for _, v := range in {
		out = append(out, f(v))
	}
	return out
}

type Number interface {
	~int | ~int64 | ~float64 // ~ includes types defined on top of these
}

func Sum[T Number](values ...T) (total T) {
	for _, v := range values {
		total += v
	}
	return
}

type Cents int

func main() {
	fmt.Println(Map([]int{1, 2, 3}, strconv.Itoa))
	fmt.Println(Sum(1, 2, 3), Sum(1.5, 2), Sum[Cents](10, 20))
}
```

```text
[1 2 3]
6 3.5 30
```

## Когда использовать и когда нет

| Задача | Что взять |
|---|---|
| Контейнер для любого типа | обобщённый тип |
| Алгоритм над срезами и словарями | обобщённая функция (или `slices`, `maps`) |
| Разное поведение у типов | интерфейс |
| Ленивая последовательность | `iter.Seq` |
| Читать две последовательности сразу | `iter.Pull` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | параметры типов, ограничения, обобщённые типы |
| [2. Продвинутая теория](advanced.ru.md) | обобщённые методы, итераторы, iter.Pull |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 08-generics-and-iterators level 5` |
| 6. Тесты | пока не создан — `/learn golang 08-generics-and-iterators level 6` |

## Связанные материалы

- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Reflect, unsafe и генерация кода в Go](../18-reflection-unsafe-and-codegen/overview.ru.md)
- [Трейты и дженерики в Rust](../../../rust/modules/08-traits-and-generics/overview.ru.md)
