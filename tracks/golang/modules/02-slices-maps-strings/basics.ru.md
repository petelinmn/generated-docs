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
updated: 2026-12-24
---

# 02 · Срезы, словари, строки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 01](../01-basics-and-toolchain/basics.ru.md) были скалярные типы: числа, строки, булевы значения. Реальные программы работают с наборами: список заказов, остатки по товарам, текст. Модуль объясняет три встроенные коллекции и строки и показывает главную особенность срезов — общую память. К концу модуля читатель умеет:

- отличать массив от среза и читать срез `s[low:high]`;
- использовать карты и проверять наличие ключа через `v, ok := m[k]`;
- объяснять, чем байт отличается от руны, и обходить строку `range`;
- предсказывать, когда изменение среза затронет другой срез.

## Модель: массив, окно на него и таблица

**Массив (array)** — фиксированное число элементов, длина входит в тип (`[3]int` и `[4]int` — разные типы), и при присваивании он копируется целиком. **Срез (slice)** — окно на массив из трёх чисел: указатель на первый элемент, длина (`len`) и ёмкость (`cap`, сколько элементов доступно до конца массива). Аналогия: рамка, которую накладывают на длинную ленту; несколько рамок могут смотреть на одну ленту. **Карта (map)** — таблица «ключ → значение» с поиском за примерно постоянное время. **Строка (string)** — неизменяемая последовательность байтов, обычно в UTF-8; **руна (rune)** — один символ Юникода.

```mermaid
flowchart LR
  subgraph backing["backing array [1 99 3 4 5]"]
    E0["1"] --- E1["99"] --- E2["3"] --- E3["4"] --- E4["5"]
  end
  A["a: ptr, len 5, cap 5"] --> E0
  B["b = a[1:3]: ptr, len 2, cap 4"] --> E1
```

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

## Сценарий: срез делит память с исходным массивом

Срез не хранит данные сам: это окно (указатель, длина и ёмкость) на массив. Программа показывает, как это влияет на код.

```go
package main

import "fmt"

func main() {
	a := []int{1, 2, 3, 4, 5}
	b := a[1:3] // a view of the same array
	b[0] = 99
	fmt.Println(a, b, len(b), cap(b))

	b = append(b, 100) // fits into the capacity: overwrites a[3]
	fmt.Println(a, b)

	c := append([]int(nil), a...) // an independent copy
	c[0] = -1
	fmt.Println(a[0], c[0])

	var m map[string]int // nil map: reading is safe
	fmt.Println(m["x"], len(m))
	defer func() { fmt.Println("recovered:", recover()) }()
	m["x"] = 1 // writing panics
}
```

```text
[1 99 3 4 5] [99 3] 2 4
[1 99 3 100 5] [99 3 100]
1 -1
0 0
recovered: assignment to entry in nil map
```

### Разбор

- `b := a[1:3]` не копирует элементы: `b[0] = 99` изменило и `a`. У `b` длина 2, а ёмкость 4 (до конца массива).
- `append` внутри ёмкости пишет в тот же массив: значение `100` перезаписало `a[3]`. Когда ёмкости не хватает, `append` выделяет новый массив, и связь с `a` пропадает: результат нельзя предсказать по коду без `cap`, поэтому `append` всегда присваивают обратно.
- Независимая копия делается через `append([]int(nil), a...)` (или `slices.Clone`): `c[0] = -1` не тронуло `a[0]`.
- `nil`-карта читается безопасно (нулевое значение и длина 0), а запись в неё вызывает панику `assignment to entry in nil map`; карту создают через `make` или литерал.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| упорядоченный список переменной длины | срез | массив (длина фиксирована в типе) |
| поиск по ключу | карта | перебор среза |
| порядок обхода важен | срез или `slices.Sorted(maps.Keys(m))` | `range` по карте (порядок случайный) |
| сборка строки в цикле | `strings.Builder` | конкатенация `+=` (копирует каждый раз) |
| работа с символами, а не байтами | `[]rune` или `range` по строке | индексирование `s[i]` (байт) |

Сравнение с аналогами: В [C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md) `List<T>` скрывает массив и не даёт «окон» без `Span<T>`, а в [Python](../../../python/modules/02-types-and-data-structures/overview.ru.md) срез списка всегда копирует. Срез Go дешёв, но разделяет память, и это нужно держать в голове. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `a := []int{1, 2, 3}; b := a[:2]; b = append(b, 9); fmt.Println(a)`?
2. Что даст `len("世界")` и `utf8.RuneCountInString("世界")`?
3. Можно ли использовать срез как ключ карты? Что сообщит компилятор?

<details>
<summary>Ответы</summary>

1. `[1 2 9]`: у `b` ёмкость 3, поэтому `append` записал `9` в общий массив поверх `a[2]`.
2. `6` и `2`: каждый из двух иероглифов занимает три байта в UTF-8, а `len` считает байты.
3. Нет: ключом может быть только сравниваемый тип; компилятор сообщит `invalid map key type []int`. Срезы, карты и функции сравнивать нельзя.

</details>

## Итоги

- Массив фиксированной длины копируется при присваивании; срез — окно (указатель, длина, ёмкость) на массив.
- Срезы, полученные из одного массива, делят память: изменение через один видно через другой; независимую копию делают `append([]T(nil), s...)` или `slices.Clone`.
- Результат `append` всегда присваивают обратно; внутри ёмкости он пишет в тот же массив.
- Отсутствующий ключ карты даёт нулевое значение: наличие проверяют через `v, ok := m[k]`; запись в `nil`-карту вызывает панику.
- Строка — неизменяемые байты UTF-8; `len` считает байты, `range` отдаёт руны с байтовым индексом.

**Дальше:** как оформлять поведение: функции с несколькими результатами, `defer`, замыкания, структуры и методы — в [модуле 03](../03-functions-structs-methods/basics.ru.md).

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
