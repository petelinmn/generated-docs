---
title: "Упражнения: 01 · Основы и инструменты"
lang: ru
track: golang
kind: module
doc: exercises
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 01 · Основы и инструменты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. FizzBuzz

**Задача:** выведите числа от 1 до 15 через пробел, заменяя кратные 3 на `Fizz`, 5 на `Buzz`, обоим — `FizzBuzz`.

**Ожидаемый результат:** Строка из 15 слов.

<details><summary>Подсказка</summary>

`switch` без выражения.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"strconv"
	"strings"
)

func main() {
	var out []string
	for i := 1; i <= 15; i++ {
		switch {
		case i%15 == 0:
			out = append(out, "FizzBuzz")
		case i%3 == 0:
			out = append(out, "Fizz")
		case i%5 == 0:
			out = append(out, "Buzz")
		default:
			out = append(out, strconv.Itoa(i))
		}
	}
	fmt.Println(strings.Join(out, " "))
}
```

```text
1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz
```

</details>

## 2. Размеры через iota

**Задача:** объявите константы `KB`, `MB`, `GB` через `iota` и сдвиг и выведите их.

**Ожидаемый результат:** `1024 1048576 1073741824`.

<details><summary>Подсказка</summary>

`1 << (10 * iota)`, первую строку пропустите `_`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

const (
	_  = iota
	KB = 1 << (10 * iota)
	MB
	GB
)

func main() {
	fmt.Println(KB, MB, GB)
}
```

```text
1024 1048576 1073741824
```

</details>

## 3. Минимум и максимум

**Задача:** найдите минимум, максимум и среднее для набора целых без сортировки.

**Ожидаемый результат:** `min=-2 max=9 avg=3.50`.

<details><summary>Подсказка</summary>

Встроенные `min` и `max`; сумму преобразуйте в `float64`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func main() {
	data := []int{4, -2, 9, 3}
	lo, hi, sum := data[0], data[0], 0
	for _, v := range data {
		lo, hi = min(lo, v), max(hi, v)
		sum += v
	}
	fmt.Printf("min=%d max=%d avg=%.2f\n", lo, hi, float64(sum)/float64(len(data)))
}
```

```text
min=-2 max=9 avg=3.50
```

</details>
