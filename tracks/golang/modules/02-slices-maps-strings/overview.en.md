---
title: "02 · Slices, maps and strings"
lang: en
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

# 02 · Slices, maps and strings

🌐 [Русский](overview.ru.md) · **English**

> A slice is a window onto an array: a pointer, a length and a capacity. That is where both the convenience and the main surprises come from. A map keeps no order, and a string is bytes, not characters.

## In short

The behaviour of `append`, shared memory, maps and strings is shown with programs run on Go 1.27.

## Key ideas

- An array is copied whole; a slice refers to an array.
- The result of `append` must be assigned.
- Two slices may share memory.
- `map` iteration order is unspecified.
- `len(string)` counts bytes.

## Minimal example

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

## When to use and when not

| Task | Use |
|---|---|
| A sequence | a slice `[]T` |
| A fixed size as a value | an array `[N]T` |
| Lookup by key | `map[K]V` |
| A set | `map[T]struct{}` |
| Building a string in a loop | `strings.Builder` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | arrays, slices, maps, strings |
| [2. Advanced theory](advanced.en.md) | shared memory, capacity, map order, runes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 02-slices-maps-strings level 5` |
| 6. Tests | not created yet — `/learn golang 02-slices-maps-strings level 6` |

## Related materials

- [01 · Basics and tooling](../../modules/01-basics-and-toolchain/overview.en.md)
- [C# collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [Python data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Go functions, structs and methods](../03-functions-structs-methods/overview.en.md)
- [Go generics and iterators](../08-generics-and-iterators/overview.en.md)
- [Go goroutines and channels](../09-goroutines-and-channels/overview.en.md)
- [Go memory and garbage collector](../15-memory-and-gc/overview.en.md)
- [Rust ownership and borrowing](../../../rust/modules/02-ownership-and-borrowing/overview.en.md)
- [Rust collections and strings](../../../rust/modules/04-collections-and-strings/overview.en.md)
- C#: [strings and text in .NET](../../../csharp/modules/02a-strings-and-text/overview.en.md)
