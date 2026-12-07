---
title: "Упражнения: 15 · Память и сборщик мусора"
lang: ru
track: golang
kind: module
doc: exercises
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 15 · Память и сборщик мусора

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Без аллокаций

**Задача:** перепишите форматирование `id=N` так, чтобы в переиспользуемый буфер не было аллокаций.

**Ожидаемый результат:** `id=12345 0`.

<details><summary>Подсказка</summary>

`append` и `strconv.AppendInt`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"strconv"
	"testing"
)

func main() {
	buf := make([]byte, 0, 64)
	format := func() {
		buf = append(buf[:0], "id="...)
		buf = strconv.AppendInt(buf, 12345, 10)
	}
	n := testing.AllocsPerRun(100, format)
	fmt.Println(string(buf), n)
}
```

```text
id=12345 0
```

</details>

## 2. Порядок полей

**Задача:** переставьте поля `bool, int64, bool` так, чтобы структура стала меньше.

**Ожидаемый результат:** `24 16`.

<details><summary>Подсказка</summary>

`unsafe.Sizeof`; крупные поля вперёд.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"unsafe"
)

type Loose struct {
	A bool
	N int64
	B bool
}

type Tight struct {
	N    int64
	A, B bool
}

func main() {
	fmt.Println(unsafe.Sizeof(Loose{}), unsafe.Sizeof(Tight{}))
}
```

```text
24 16
```

</details>

## 3. Ограниченный кэш

**Задача:** кэш хранит не больше двух последних записей и вытесняет самую старую.

**Ожидаемый результат:** `2 false true`.

<details><summary>Подсказка</summary>

`map` и срез порядка ключей.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"slices"
)

type Cache struct {
	limit int
	order []string
	data  map[string]int
}

func (c *Cache) Put(k string, v int) {
	if _, ok := c.data[k]; !ok {
		if len(c.order) == c.limit {
			delete(c.data, c.order[0])
			c.order = slices.Delete(c.order, 0, 1) // also zeroes the freed slot
		}
		c.order = append(c.order, k)
	}
	c.data[k] = v
}

func main() {
	c := &Cache{limit: 2, data: map[string]int{}}
	for i, k := range []string{"a", "b", "c"} {
		c.Put(k, i)
	}
	_, a := c.data["a"]
	_, last := c.data["c"]
	fmt.Println(len(c.data), a, last)
}
```

```text
2 false true
```

</details>
