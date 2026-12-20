---
title: "02 · Срезы, словари, строки"
lang: ru
track: golang
kind: module
doc: overview
slug: 02-slices-maps-strings
part: 1
levels: [1, 2, 3, 4]
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 02 · Срезы, словари, строки

🌐 **Русский** · [English](overview.en.md)

> Срез — это окно в массив: указатель, длина и ёмкость. Отсюда и удобство, и главные сюрпризы. Словарь не хранит порядок, а строка — это байты, а не символы.

## Коротко

Поведение `append`, общей памяти, словарей и строк показано запущенными программами на Go 1.27.

## Ключевые идеи

- Массив копируется целиком, срез ссылается на массив.
- Результат `append` нужно присваивать.
- Два среза могут делить память.
- Порядок обхода `map` не определён.
- `len(string)` считает байты.

## Минимальный пример

```go
package main

import (
	"fmt"
	"maps"
	"slices"
)

func main() {
	stock := map[string]int{"apple": 3, "pear": 0}
	stock["plum"] = 7
	delete(stock, "apple")

	for _, name := range []string{"pear", "kiwi"} {
		n, ok := stock[name]
		fmt.Printf("%s: %d, present: %t\n", name, n, ok)
	}
	fmt.Println(len(stock), slices.Sorted(maps.Keys(stock)))
}
```

```text
pear: 0, present: true
kiwi: 0, present: false
2 [pear plum]
```

## Когда использовать и когда нет

| Задача | Что взять |
|---|---|
| Последовательность | срез `[]T` |
| Фиксированный размер как значение | массив `[N]T` |
| Поиск по ключу | `map[K]V` |
| Множество | `map[T]struct{}` |
| Сборка строки в цикле | `strings.Builder` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | массивы, срезы, map, строки |
| [2. Продвинутая теория](advanced.ru.md) | общая память, ёмкость, порядок map, руны |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 02-slices-maps-strings level 5` |
| 6. Тесты | пока не создан — `/learn golang 02-slices-maps-strings level 6` |

## Связанные материалы

- [01 · Основы и инструменты](../../modules/01-basics-and-toolchain/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Структуры данных в Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Span и Memory в C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Функции, структуры, методы в Go](../03-functions-structs-methods/overview.ru.md)
- [Дженерики и итераторы Go](../08-generics-and-iterators/overview.ru.md)
- [Горутины и каналы Go](../09-goroutines-and-channels/overview.ru.md)
- [Память и сборщик мусора в Go](../15-memory-and-gc/overview.ru.md)
- [Владение и заимствование в Rust](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md)
- [Коллекции и строки в Rust](../../../rust/modules/04-collections-and-strings/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)
