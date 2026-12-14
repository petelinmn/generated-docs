---
title: "15 · Память и сборщик мусора: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 15 · Память и сборщик мусора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Где живут значения и откуда берутся выделения памяти.

## Стек и куча

У каждой горутины свой стек: память на нём освобождается при возврате из функции и не нагружает сборщик. Значение попадает в кучу, если компилятор не может доказать, что оно не переживёт функцию. `new` и `&` сами по себе кучу не означают.

`main.go`:

```go
package main

import "fmt"

type Point struct{ X, Y int }

func byValue() Point { return Point{1, 2} }

func byPointer() *Point { return &Point{3, 4} }

func local() int {
	p := &Point{5, 6} // a pointer that never leaves the function
	return p.X
}

func main() {
	v := byValue()
	p := byPointer()
	fmt.Println(v.X, p.X, local())
}
```

```console
$ go build "-gcflags=-m -l" .
./main.go:9:34: &Point{...} escapes to heap
./main.go:12:7: &Point{...} does not escape
./main.go:19:13: ... argument does not escape
./main.go:19:15: v.X escapes to heap
./main.go:19:20: p.X escapes to heap
./main.go:19:29: local() escapes to heap
```

Флаг `-l` отключает встраивание функций, чтобы вывод был короче. `byPointer` убегает в кучу, `local` — нет. Аргументы `fmt.Println` тоже убегают: функция принимает `any`.

## Подсчёт аллокаций

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"testing"
)

var (
	sinkSlice []int
	sinkText  string
	sinkAny   any
)

func grow(n int, prealloc bool) {
	var s []int
	if prealloc {
		s = make([]int, 0, n)
	}
	for i := range n {
		s = append(s, i)
	}
	sinkSlice = s
}

func main() {
	allocs := func(name string, f func()) { fmt.Printf("%-16s %v\n", name, testing.AllocsPerRun(100, f)) }
	words := slices.Repeat([]string{"go"}, 100)
	n := 1000

	allocs("append", func() { grow(1000, false) })
	allocs("preallocated", func() { grow(1000, true) })
	allocs("s += w", func() {
		s := ""
		for _, w := range words {
			s += w
		}
		sinkText = s
	})
	allocs("strings.Builder", func() {
		var b strings.Builder
		b.Grow(200)
		for _, w := range words {
			b.WriteString(w)
		}
		sinkText = b.String()
	})
	allocs("int to any", func() { n++; sinkAny = n })
}
```

```text
append           12
preallocated     1
s += w           99
strings.Builder  1
int to any       1
```

Главные приёмы: заранее задавать ёмкость, собирать строки через `strings.Builder`, не плодить интерфейсные значения в горячих циклах. Оптимизируют то, что показал профиль, а не всё подряд.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Срезы, отображения, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Ресурсы и пробы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [A Guide to the Go Garbage Collector](https://go.dev/doc/gc-guide)
- [Green Tea GC](https://go.dev/blog/greenteagc)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [runtime/debug](https://pkg.go.dev/runtime/debug#SetMemoryLimit)
- [weak](https://pkg.go.dev/weak)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
