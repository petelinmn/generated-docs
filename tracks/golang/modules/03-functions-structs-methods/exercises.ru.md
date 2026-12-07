---
title: "Упражнения: 03 · Функции, структуры, методы"
lang: ru
track: golang
kind: module
doc: exercises
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 03 · Функции, структуры, методы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Стек

**Задача:** сделайте стек целых с `Push` и `Pop() (int, bool)`, пригодный с нулевым значением.

**Ожидаемый результат:** `2 true`, `1 true`, `0 false`.

<details><summary>Подсказка</summary>

Получатель-указатель и срез.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

type Stack struct{ items []int }

func (s *Stack) Push(v int) { s.items = append(s.items, v) }

func (s *Stack) Pop() (int, bool) {
	if len(s.items) == 0 {
		return 0, false
	}
	last := s.items[len(s.items)-1]
	s.items = s.items[:len(s.items)-1]
	return last, true
}

func main() {
	var s Stack
	s.Push(1)
	s.Push(2)
	for range 3 {
		fmt.Println(s.Pop())
	}
}
```

```text
2 true
1 true
0 false
```

</details>

## 2. Измеритель

**Задача:** напишите `trace(name)`, возвращающую функцию для `defer`, печатающую вход и выход.

**Ожидаемый результат:** `enter load`, `working`, `exit load`.

<details><summary>Подсказка</summary>

`defer trace("load")()` — обратите внимание на двойные скобки.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func trace(name string) func() {
	fmt.Println("enter", name)
	return func() { fmt.Println("exit", name) }
}

func load() {
	defer trace("load")()
	fmt.Println("working")
}

func main() {
	load()
}
```

```text
enter load
working
exit load
```

</details>

## 3. Композиция фильтров

**Задача:** напишите `all(...func(int) bool) func(int) bool` и отберите чётные положительные числа.

**Ожидаемый результат:** `[2 8]`.

<details><summary>Подсказка</summary>

Замыкание над срезом предикатов.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func all(predicates ...func(int) bool) func(int) bool {
	return func(v int) bool {
		for _, p := range predicates {
			if !p(v) {
				return false
			}
		}
		return true
	}
}

func main() {
	keep := all(
		func(v int) bool { return v > 0 },
		func(v int) bool { return v%2 == 0 },
	)
	var out []int
	for _, v := range []int{-2, 2, 3, 8} {
		if keep(v) {
			out = append(out, v)
		}
	}
	fmt.Println(out)
}
```

```text
[2 8]
```

</details>
