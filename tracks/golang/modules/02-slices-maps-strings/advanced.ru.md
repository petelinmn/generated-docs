---
title: "02 · Срезы, словари, строки: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 02 · Срезы, словари, строки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Общая память

```go
package main

import (
	"fmt"
	"slices"
)

func main() {
	base := []int{1, 2, 3, 4, 5}
	window := base[1:3]
	fmt.Println("len:", len(window), "cap:", cap(window))

	window = append(window, 99) // there is room: base[3] is overwritten
	fmt.Println(base, window)

	safe := base[1:3:3] // the third index limits the capacity
	safe = append(safe, 7)
	fmt.Println(base, safe)

	independent := slices.Clone(base[:2])
	independent[0] = -1
	fmt.Println(base, independent)
}
```

```text
len: 2 cap: 4
[1 2 3 99 5] [2 3 99]
[1 2 3 99 5] [2 3 7]
[1 2 3 99 5] [-1 2]
```

`append` пишет в существующий массив, пока хватает ёмкости, и только потом выделяет новый. Если срез отдаётся наружу и должен быть независимым, копируйте его.

## Передача в функции

```go
package main

import "fmt"

func modify(s []int) {
	s[0] = 100       // visible to the caller
	s = append(s, 4) // not visible: the caller keeps its own length
}

func add(s []int, v int) []int { return append(s, v) }

func main() {
	s := []int{1, 2, 3}
	modify(s)
	fmt.Println(s)
	s = add(s, 4)
	fmt.Println(s)
}
```

```text
[100 2 3]
[100 2 3 4]
```

В функцию копируется заголовок среза (указатель, длина, ёмкость), а не элементы. Поэтому функция, меняющая длину, должна вернуть новый срез.

## Пакеты slices и maps

```go
package main

import (
	"fmt"
	"slices"
)

func main() {
	s := []int{3, 1, 4, 1, 5, 9, 2, 6}
	sorted := slices.Sorted(slices.Values(s))
	fmt.Println(sorted)
	fmt.Println(slices.Compact(slices.Clone(sorted)))
	i, found := slices.BinarySearch(sorted, 4)
	fmt.Println(i, found, slices.Index(s, 9), slices.Contains(s, 7))
	fmt.Println(slices.Delete(slices.Clone(s), 1, 3))
	fmt.Println(slices.Insert([]int{1, 4}, 1, 2, 3))
	for chunk := range slices.Chunk(s, 3) {
		fmt.Print(chunk)
	}
	fmt.Println()
}
```

```text
[1 1 2 3 4 5 6 9]
[1 2 3 4 5 6 9]
4 true 5 false
[3 1 5 9 2 6]
[1 2 3 4]
[3 1 4][1 5 9][2 6]
```

`slices.Delete`, `Insert` и `Compact` могут менять исходный массив: пользуйтесь возвращённым значением.

## Порядок и nil у map

```go
package main

import "fmt"

func main() {
	m := map[int]bool{}
	for i := range 20 {
		m[i] = true
	}
	first := func() (order string) {
		for k := range m {
			order += fmt.Sprint(k, " ")
		}
		return
	}
	seen := map[string]bool{}
	for range 100 {
		seen[first()] = true
	}
	fmt.Println("different iteration orders seen:", len(seen) > 1)
	fmt.Println(m) // fmt prints maps with sorted keys
}
```

```text
different iteration orders seen: true
map[0:true 1:true 2:true 3:true 4:true 5:true 6:true 7:true 8:true 9:true 10:true 11:true 12:true 13:true 14:true 15:true 16:true 17:true 18:true 19:true]
```

Порядок обхода намеренно случаен. Запись в `nil`-словарь паникует:

```go
package main

import "fmt"

func main() {
	var m map[string]int
	fmt.Println(m["x"], len(m)) // reading a nil map is fine
	defer func() { fmt.Println("recovered:", recover()) }()
	m["x"] = 1
}
```

```text
0 0
recovered: assignment to entry in nil map
```

Значение в словаре не адресуемо, поэтому поле структуры внутри него изменить напрямую нельзя:

```go
package main

type point struct{ x int }

func main() {
	m := map[string]point{"a": {1}}
	m["a"].x = 2
}
```

```text
.\main.go:7:2: cannot assign to struct field m["a"].x in map
```

Достаньте значение, измените и положите обратно — или храните указатели.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [01 · Основы и инструменты](../../modules/01-basics-and-toolchain/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Структуры данных в Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Span и Memory в C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md)

## Источники

- [Go slices: usage and internals](https://go.dev/blog/slices-intro)
- [Slice types](https://go.dev/ref/spec#Slice_types)
- [Map types](https://go.dev/ref/spec#Map_types)
- [Strings, bytes, runes](https://go.dev/blog/strings)
- [slices package](https://pkg.go.dev/slices)
- [maps package](https://pkg.go.dev/maps)
- [Swiss Tables](https://go.dev/blog/swisstable)
