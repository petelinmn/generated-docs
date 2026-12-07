---
title: "Упражнения: 17 · Производительность и профилирование"
lang: ru
track: golang
kind: module
doc: exercises
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 17 · Производительность и профилирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Убрать Sprintf

**Задача:** замените `fmt.Sprintf("%d:%d", a, b)` вариантом с меньшим числом аллокаций и покажите разницу.

**Ожидаемый результат:** Результаты равны, аллокаций меньше.

<details><summary>Подсказка</summary>

`strconv.Itoa` или `AppendInt`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"strconv"
	"testing"
)

var sink string

func main() {
	a, b := 100_000, 200_000
	slow := testing.AllocsPerRun(100, func() { a++; sink = fmt.Sprintf("%d:%d", a, b) })
	buf := make([]byte, 0, 32)
	fast := testing.AllocsPerRun(100, func() {
		a++
		buf = strconv.AppendInt(buf[:0], int64(a), 10)
		buf = append(buf, ':')
		buf = strconv.AppendInt(buf, int64(b), 10)
		sink = string(buf)
	})
	fmt.Println(fast < slow, fast)
}
```

```text
true 1
```

</details>

## 2. Алгоритм важнее

**Задача:** найдите дубликаты двумя способами и посчитайте сравнения для 1000 уникальных элементов.

**Ожидаемый результат:** `499500 1000`.

<details><summary>Подсказка</summary>

Вложенный цикл против `map`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func main() {
	items := make([]int, 1000)
	for i := range items {
		items[i] = i
	}
	nested := 0
	for i := range items {
		for j := i + 1; j < len(items); j++ {
			nested++
			if items[i] == items[j] {
				return
			}
		}
	}
	seen := map[int]bool{}
	lookups := 0
	for _, v := range items {
		lookups++
		if seen[v] {
			return
		}
		seen[v] = true
	}
	fmt.Println(nested, lookups)
}
```

```text
499500 1000
```

</details>

## 3. Измерить в программе

**Задача:** запустите бенчмарк функции без `go test` и убедитесь, что он выполнил итерации.

**Ожидаемый результат:** `true 0`.

<details><summary>Подсказка</summary>

`testing.Benchmark`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"strings"
	"testing"
)

func main() {
	result := testing.Benchmark(func(b *testing.B) {
		for b.Loop() {
			strings.Contains("performance", "man")
		}
	})
	fmt.Println(result.N > 0, result.AllocsPerOp())
}
```

```text
true 0
```

</details>
