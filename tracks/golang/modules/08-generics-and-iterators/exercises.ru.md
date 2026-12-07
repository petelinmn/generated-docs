---
title: "Упражнения: 08 · Дженерики и итераторы"
lang: ru
track: golang
kind: module
doc: exercises
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 08 · Дженерики и итераторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Группировка

**Задача:** напишите `GroupBy` по функции ключа и сгруппируйте слова по длине.

**Ожидаемый результат:** `map[1:[a] 2:[go be] 3:[run]]`.

<details><summary>Подсказка</summary>

`func GroupBy[T any, K comparable]`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func GroupBy[T any, K comparable](in []T, key func(T) K) map[K][]T {
	out := map[K][]T{}
	for _, v := range in {
		k := key(v)
		out[k] = append(out[k], v)
	}
	return out
}

func main() {
	fmt.Println(GroupBy([]string{"go", "a", "run", "be"}, func(s string) int { return len(s) }))
}
```

```text
map[1:[a] 2:[go be] 3:[run]]
```

</details>

## 2. Take

**Задача:** напишите итератор, отдающий не более `n` элементов из другого, и примените к бесконечной последовательности.

**Ожидаемый результат:** `[0 1 2 3]`.

<details><summary>Подсказка</summary>

Счётчик и ранний `return`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"iter"
	"slices"
)

func Take[T any](in iter.Seq[T], n int) iter.Seq[T] {
	return func(yield func(T) bool) {
		if n <= 0 {
			return
		}
		count := 0
		for v := range in {
			if !yield(v) {
				return
			}
			if count++; count == n {
				return
			}
		}
	}
}

func naturals(yield func(int) bool) {
	for i := 0; yield(i); i++ {
	}
}

func main() {
	fmt.Println(slices.Collect(Take(naturals, 4)))
}
```

```text
[0 1 2 3]
```

</details>

## 3. Типобезопасный кэш

**Задача:** сделайте `Cache[K, V]` с методом `GetOrCompute`, вычисляющим значение один раз.

**Ожидаемый результат:** `4 4 computed: 1`.

<details><summary>Подсказка</summary>

`map[K]V` и проверка `ok`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

type Cache[K comparable, V any] struct{ data map[K]V }

func (c *Cache[K, V]) GetOrCompute(key K, compute func(K) V) V {
	if v, ok := c.data[key]; ok {
		return v
	}
	if c.data == nil {
		c.data = map[K]V{}
	}
	v := compute(key)
	c.data[key] = v
	return v
}

func main() {
	var cache Cache[int, int]
	calls := 0
	square := func(n int) int { calls++; return n * n }
	a := cache.GetOrCompute(2, square)
	b := cache.GetOrCompute(2, square)
	fmt.Println(a, b, "computed:", calls)
}
```

```text
4 4 computed: 1
```

</details>
