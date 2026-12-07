---
title: "Упражнения: 02 · Срезы, словари, строки"
lang: ru
track: golang
kind: module
doc: exercises
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 02 · Срезы, словари, строки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Подсчёт слов

**Задача:** посчитайте слова без учёта регистра и выведите в алфавитном порядке.

**Ожидаемый результат:** `be=2 not=1 or=1 to=2`.

<details><summary>Подсказка</summary>

`strings.Fields`, `map[string]int`, `slices.Sorted(maps.Keys(m))`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"maps"
	"slices"
	"strings"
)

func main() {
	counts := map[string]int{}
	for _, w := range strings.Fields("To be or not to BE") {
		counts[strings.ToLower(w)]++
	}
	var parts []string
	for _, w := range slices.Sorted(maps.Keys(counts)) {
		parts = append(parts, fmt.Sprintf("%s=%d", w, counts[w]))
	}
	fmt.Println(strings.Join(parts, " "))
}
```

```text
be=2 not=1 or=1 to=2
```

</details>

## 2. Разворот строки

**Задача:** разверните строку по рунам.

**Ожидаемый результат:** `界世 ,olléh`.

<details><summary>Подсказка</summary>

`[]rune` и `slices.Reverse`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"slices"
)

func reverse(s string) string {
	r := []rune(s)
	slices.Reverse(r)
	return string(r)
}

func main() {
	fmt.Println(reverse("héllo, 世界"))
}
```

```text
界世 ,olléh
```

</details>

## 3. Уникальные без изменения входа

**Задача:** верните уникальные элементы в порядке появления, не меняя исходный срез.

**Ожидаемый результат:** `[3 1 2] [3 1 3 2 1]`.

<details><summary>Подсказка</summary>

Множество `map[int]struct{}` и новый срез.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func unique(in []int) []int {
	seen := make(map[int]struct{}, len(in))
	out := make([]int, 0, len(in))
	for _, v := range in {
		if _, ok := seen[v]; !ok {
			seen[v] = struct{}{}
			out = append(out, v)
		}
	}
	return out
}

func main() {
	in := []int{3, 1, 3, 2, 1}
	fmt.Println(unique(in), in)
}
```

```text
[3 1 2] [3 1 3 2 1]
```

</details>
