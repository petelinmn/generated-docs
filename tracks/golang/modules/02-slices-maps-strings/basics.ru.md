---
title: "02 · Срезы, словари, строки: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 02 · Срезы, словари, строки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Основные операции.

## Массивы и срезы

```go
package main

import "fmt"

func main() {
	array := [3]int{1, 2, 3} // the length is part of the type
	copied := array
	copied[0] = 100
	fmt.Println(array, copied)

	s := []int{10, 20, 30, 40, 50}
	s = append(s, 60)
	fmt.Println(len(s), s[1:3], s[:2], s[4:])
	for i, v := range s[:2] {
		fmt.Println(i, v)
	}
}
```

```text
[1 2 3] [100 2 3]
6 [20 30] [10 20] [50 60]
0 10
1 20
```

Выражение `s[low:high]` берёт элементы от `low` до `high`, не включая `high`.

## Словари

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

Отсутствующий ключ даёт нулевое значение, поэтому наличие проверяют формой `v, ok := m[k]`. Ключом может быть любой сравнимый тип; срезы, словари и функции — нет.

## Строки

Строка — неизменяемая последовательность байтов, обычно в UTF-8. **Руна** (`rune`) — один код Unicode.

```go
package main

import (
	"fmt"
	"strconv"
	"strings"
	"unicode/utf8"
)

func main() {
	s := "héllo, 世界"
	fmt.Println("bytes:", len(s), "runes:", utf8.RuneCountInString(s))
	fmt.Println(s[1], string([]rune(s)[1])) // a byte, then a character

	for i, r := range "hé!" {
		fmt.Printf("%d:%c ", i, r)
	}
	fmt.Println()

	fmt.Println(strings.Fields("  a  b c "), strings.Split("a,b,", ","))
	before, after, found := strings.Cut("key=value=x", "=")
	fmt.Println(before, after, found)

	var b strings.Builder
	for i := range 3 {
		b.WriteString(strconv.Itoa(i))
	}
	fmt.Println(b.String())
}
```

```text
bytes: 14 runes: 9
195 é
0:h 1:é 3:! 
[a b c] [a b ]
key value=x true
012
```

`range` по строке декодирует руны, а индекс — это позиция байта.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
