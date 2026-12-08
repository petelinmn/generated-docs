---
title: "02 · Slices, maps and strings: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 02 · Slices, maps and strings: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Internals, cost and traps.

## Capacity growth

```go
package main

import "fmt"

func main() {
	var s []int
	last := -1
	var caps []int
	for i := range 2000 {
		s = append(s, i)
		if cap(s) != last {
			last = cap(s)
			caps = append(caps, last)
		}
	}
	fmt.Println(caps)

	sized := make([]int, 0, 2000)
	fmt.Println(len(sized), cap(sized))
}
```

```text
[4 8 16 32 64 128 256 512 848 1280 1792 2560]
0 2000
```

Small slices double, large ones grow more slowly; the exact numbers are an implementation detail that depends on the version and element size. If the size is known, pass a capacity to `make`: fewer allocations and copies.

## Layout and complexity

| Type | Header | Notes |
|---|---|---|
| array | the elements themselves | copying costs O(n) |
| slice | pointer, length, capacity | `append` is amortized O(1) |
| string | pointer, length | immutable; a substring does not copy |
| map | a pointer to a hash table | O(1) average lookup |

Since Go 1.24 maps are based on Swiss Tables. A map does not give back memory after keys are deleted: if it was huge, recreate it. Concurrent writes and reads of a `map` without synchronization are a fatal error that `recover` cannot catch (more in the goroutines module).

> ⚠️ Check: The statements about Swiss Tables, maps not returning memory, and concurrent access being fatal were not verified by running in this module.

## Leaks through subslices

A small slice or substring keeps the whole original array alive: the garbage collector cannot free part of it.

```go
header := slices.Clone(bigFile[:16])   // keeps 16 bytes, not the whole file
name := strings.Clone(hugeLine[10:20]) // the same for strings
```

When removing from a slice of pointers, `slices.Delete` zeroes the freed tail, while a hand-written `append(s[:i], s[i+1:]...)` does not.

## Interview questions

<details><summary>1. Array versus slice?</summary>

An array's length is part of its type and it is copied whole; a slice refers to an array.

→ [basics](basics.en.md#arrays-and-slices)

</details>

<details><summary>2. How to tell a missing key from a zero value?</summary>

`v, ok := m[k]`.

→ [basics](basics.en.md#maps)

</details>

<details><summary>3. What does `len` return for a string?</summary>

The number of bytes.

→ [basics](basics.en.md#strings)

</details>

<details><summary>4. Why can `append` change another slice?</summary>

They share an array while capacity lasts.

→ [advanced](advanced.en.md#shared-memory)

</details>

<details><summary>5. Why must a function that appends return the slice?</summary>

The header is passed by value.

→ [advanced](advanced.en.md#passing-to-functions)

</details>

<details><summary>6. What happens on a write to a `nil` map?</summary>

A panic.

→ [advanced](advanced.en.md#map-order-and-nil-maps)

</details>

<details><summary>7. Is map iteration order defined?</summary>

No.

→ [advanced](advanced.en.md#map-order-and-nil-maps)

</details>

<details><summary>8. Why pass a capacity to `make`?</summary>

Fewer allocations and copies.

→ [expert](expert.en.md#capacity-growth)

</details>

<details><summary>9. Does a substring copy bytes?</summary>

No, it refers to the same ones.

→ [expert](expert.en.md#layout-and-complexity)

</details>

<details><summary>10. How does a subslice leak memory?</summary>

It keeps the whole array alive.

→ [expert](expert.en.md#leaks-through-subslices)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
