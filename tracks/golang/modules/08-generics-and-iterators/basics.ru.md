---
title: "08 · Дженерики и итераторы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 08 · Дженерики и итераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Обобщённые функции и типы.

## Параметры типа

Параметры типа пишут в квадратных скобках.

```go
package main

import (
	"fmt"
	"strconv"
)

func Map[T, U any](in []T, f func(T) U) []U {
	out := make([]U, 0, len(in))
	for _, v := range in {
		out = append(out, f(v))
	}
	return out
}

type Number interface {
	~int | ~int64 | ~float64 // ~ includes types defined on top of these
}

func Sum[T Number](values ...T) (total T) {
	for _, v := range values {
		total += v
	}
	return
}

type Cents int

func main() {
	fmt.Println(Map([]int{1, 2, 3}, strconv.Itoa))
	fmt.Println(Sum(1, 2, 3), Sum(1.5, 2), Sum[Cents](10, 20))
}
```

```text
[1 2 3]
6 3.5 30
```

## Ограничения

Ограничение — это интерфейс. `any` разрешает только то, что можно делать с любым значением; `comparable` добавляет `==`, `cmp.Ordered` — `<`.

```go
package main

import (
	"cmp"
	"fmt"
)

func Index[T comparable](s []T, target T) int { // comparable allows ==
	for i, v := range s {
		if v == target {
			return i
		}
	}
	return -1
}

func Largest[T cmp.Ordered](s []T) (best T, ok bool) { // Ordered allows <
	for i, v := range s {
		if i == 0 || v > best {
			best = v
		}
	}
	return best, len(s) > 0
}

func main() {
	fmt.Println(Index([]string{"a", "b"}, "b"))
	fmt.Println(Largest([]string{"pear", "apple"}))
	fmt.Println(Largest([]float64{}))
}
```

```text
1
pear true
0 false
```

```go
package main

import "fmt"

func Add[T any](a, b T) T { return a + b }

func main() {
	fmt.Println(Add(1, 2))
}
```

```text
.\main.go:5:36: invalid operation: operator + not defined on a (variable of type T constrained by any)
```

## Обобщённые типы

```go
package main

import "fmt"

type Set[T comparable] struct{ items map[T]struct{} }

func NewSet[T comparable](values ...T) *Set[T] {
	s := &Set[T]{items: map[T]struct{}{}}
	for _, v := range values {
		s.Add(v)
	}
	return s
}

func (s *Set[T]) Add(v T)           { s.items[v] = struct{}{} }
func (s *Set[T]) Contains(v T) bool { _, ok := s.items[v]; return ok }
func (s *Set[T]) Len() int          { return len(s.items) }

func main() {
	s := NewSet("a", "b", "a")
	fmt.Println(s.Len(), s.Contains("a"), s.Contains("z"))
}
```

```text
2 true false
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [Type parameters](https://go.dev/ref/spec#Type_parameter_declarations)
- [Generics tutorial](https://go.dev/doc/tutorial/generics)
- [When to use generics](https://go.dev/blog/when-generics)
- [iter package](https://pkg.go.dev/iter)
- [Range over function types](https://go.dev/blog/range-functions)
- [cmp package](https://pkg.go.dev/cmp)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
