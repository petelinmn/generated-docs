---
title: "Exercises: 01 · Basics and tooling"
lang: en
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

# Exercises: 01 · Basics and tooling

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. FizzBuzz

**Task:** print 1 to 15 separated by spaces, replacing multiples of 3 with `Fizz`, of 5 with `Buzz`, of both with `FizzBuzz`.

**Expected result:** A line of 15 words.

<details><summary>Hint</summary>

A `switch` with no expression.

</details>

<details><summary>Solution</summary>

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

## 2. Sizes with iota

**Task:** declare `KB`, `MB`, `GB` using `iota` and shifts and print them.

**Expected result:** `1024 1048576 1073741824`.

<details><summary>Hint</summary>

`1 << (10 * iota)`, skipping the first line with `_`.

</details>

<details><summary>Solution</summary>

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

## 3. Minimum and maximum

**Task:** find the minimum, maximum and average of some integers without sorting.

**Expected result:** `min=-2 max=9 avg=3.50`.

<details><summary>Hint</summary>

The built-in `min` and `max`; convert the sum to `float64`.

</details>

<details><summary>Solution</summary>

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
