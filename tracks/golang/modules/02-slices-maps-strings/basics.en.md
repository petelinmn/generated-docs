---
title: "02 · Slices, maps and strings: basics"
lang: en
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

# 02 · Slices, maps and strings: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

[Module 01](../01-basics-and-toolchain/basics.en.md) had scalar types: numbers, strings, booleans. Real programs work with collections: a list of orders, stock per product, text. The module explains the three built-in collections and strings and shows the main feature of slices — shared memory. By the end of the module the reader can:

- tell an array from a slice and read a slice `s[low:high]`;
- use maps and check key presence with `v, ok := m[k]`;
- explain how a byte differs from a rune and iterate a string with `range`;
- predict when changing a slice affects another slice.

## The model: an array, a window onto it and a table

An **array** is a fixed number of elements, the length is part of the type (`[3]int` and `[4]int` are different types) and it is copied entirely on assignment. A **slice** is a window onto an array made of three numbers: a pointer to the first element, a length (`len`) and a capacity (`cap`, how many elements are available up to the end of the array). An analogy: a frame laid over a long tape; several frames can look at one tape. A **map** is a "key → value" table with lookup in roughly constant time. A **string** is an immutable sequence of bytes, usually UTF-8; a **rune** is one Unicode character.

```mermaid
flowchart LR
  subgraph backing["backing array [1 99 3 4 5]"]
    E0["1"] --- E1["99"] --- E2["3"] --- E3["4"] --- E4["5"]
  end
  A["a: ptr, len 5, cap 5"] --> E0
  B["b = a[1:3]: ptr, len 2, cap 4"] --> E1
```

## Arrays and slices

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

The expression `s[low:high]` takes elements from `low` up to but not including `high`.

## Maps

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

A missing key yields the zero value, so presence is checked with `v, ok := m[k]`. Any comparable type can be a key; slices, maps and functions cannot.

## Strings

A string is an immutable sequence of bytes, usually UTF-8. A **rune** is one Unicode code point.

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

`range` over a string decodes runes, and the index is the byte position.

## A scenario: a slice shares memory with its array

A slice does not hold data itself: it is a window (a pointer, a length and a capacity) onto an array. The program shows how this affects code.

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

### Walkthrough

- `b := a[1:3]` does not copy elements: `b[0] = 99` changed `a` too. `b` has length 2 and capacity 4 (up to the end of the array).
- `append` within the capacity writes into the same array: the value `100` overwrote `a[3]`. When the capacity is not enough `append` allocates a new array and the link with `a` is lost: the result cannot be predicted from the code without `cap` so the result of `append` is always assigned back.
- An independent copy is made with `append([]int(nil), a...)` (or `slices.Clone`): `c[0] = -1` did not touch `a[0]`.
- A `nil` map is safe to read (the zero value and length 0) but writing to it panics with `assignment to entry in nil map`; a map is created with `make` or a literal.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an ordered list of variable length | a slice | an array (the length is fixed in the type) |
| lookup by key | a map | iterating a slice |
| iteration order matters | a slice or `slices.Sorted(maps.Keys(m))` | `range` over a map (the order is random) |
| building a string in a loop | `strings.Builder` | `+=` concatenation (copies every time) |
| working with characters and not bytes | `[]rune` or `range` over a string | indexing `s[i]` (a byte) |

Comparison with analogues: In [C#](../../../csharp/modules/06-collections-and-generics/overview.en.md) `List<T>` hides the array and gives no "windows" without `Span<T>` while in [Python](../../../python/modules/02-types-and-data-structures/overview.en.md) a list slice always copies. A Go slice is cheap but shares memory and this must be kept in mind. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `a := []int{1, 2, 3}; b := a[:2]; b = append(b, 9); fmt.Println(a)` print?
2. What do `len("世界")` and `utf8.RuneCountInString("世界")` give?
3. Can a slice be used as a map key? What does the compiler report?

<details>
<summary>Answers</summary>

1. `[1 2 9]`: `b` has a capacity of 3 so `append` wrote `9` into the shared array over `a[2]`.
2. `6` and `2`: each of the two characters takes three bytes in UTF-8 and `len` counts bytes.
3. No: only a comparable type can be a key; the compiler reports `invalid map key type []int`. Slices, maps and functions cannot be compared.

</details>

## Summary

- A fixed-length array is copied on assignment; a slice is a window (a pointer, a length, a capacity) onto an array.
- Slices obtained from one array share memory: a change through one is visible through the other; an independent copy is made with `append([]T(nil), s...)` or `slices.Clone`.
- The result of `append` is always assigned back; within the capacity it writes into the same array.
- A missing map key gives the zero value: presence is checked with `v, ok := m[k]`; writing to a `nil` map panics.
- A string is immutable UTF-8 bytes; `len` counts bytes and `range` yields runes with a byte index.

**Next:** how to structure behavior: functions with several results, `defer`, closures, structs and methods — in [module 03](../03-functions-structs-methods/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Basics and tooling](../../modules/01-basics-and-toolchain/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Python data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)

## Sources

- [Go slices: usage and internals](https://go.dev/blog/slices-intro)
- [Slice types](https://go.dev/ref/spec#Slice_types)
- [Map types](https://go.dev/ref/spec#Map_types)
- [Strings, bytes, runes](https://go.dev/blog/strings)
- [slices package](https://pkg.go.dev/slices)
- [maps package](https://pkg.go.dev/maps)
- [Swiss Tables](https://go.dev/blog/swisstable)
