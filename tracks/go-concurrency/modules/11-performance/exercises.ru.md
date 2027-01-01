---
title: "Упражнения: 11 · Производительность"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 11-performance
part: 3
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Счётчик из ячеек

**Задача:** счётчик, который быстро увеличивается с многих ядер; чтение может быть дороже.

<details>
<summary>Подсказка</summary>


Массив ячеек с заполнителем, случайный выбор ячейки, сумма при чтении.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"math/rand/v2"
	"sync"
	"sync/atomic"
	"testing"
)

type cell struct {
	n atomic.Int64
	_ [120]byte
}

// Counter is cheap to increase and more expensive to read.
type Counter struct{ cells [64]cell }

func (c *Counter) Add(n int64) { c.cells[rand.IntN(len(c.cells))].n.Add(n) }

func (c *Counter) Load() (total int64) {
	for i := range c.cells {
		total += c.cells[i].n.Load()
	}
	return total
}

func TestCounter(t *testing.T) {
	var c Counter
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { c.Add(2) })
	}
	wg.Wait()
	if c.Load() != 2000 {
		t.Error(c.Load())
	}
}

func BenchmarkSharded(b *testing.B) {
	var c Counter
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			c.Add(1)
		}
	})
}

func BenchmarkAtomic(b *testing.B) {
	var n atomic.Int64
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			n.Add(1)
		}
	})
}
```

```bash
go test -bench . -cpu 8 | grep "Benchmark\|PASS"
```

```text
BenchmarkSharded-8   	163958594	         7.741 ns/op
BenchmarkAtomic-8    	47637194	        28.23 ns/op
PASS
```


</details>

## 2. Короче под блокировкой

**Задача:** журнал форматирует строку под мьютексом. Измерьте и исправьте.

<details>
<summary>Подсказка</summary>


Под блокировкой достаточно добавить готовую строку.


</details>

<details>
<summary>Решение</summary>


```go
package shop

import (
	"fmt"
	"strings"
	"sync"
	"testing"
)

type Log struct {
	mu    sync.Mutex
	lines []string
}

func (l *Log) put(line string) {
	if len(l.lines) == 1000 {
		l.lines = l.lines[:0]
	}
	l.lines = append(l.lines, line)
}

func (l *Log) Inside(id int) {
	l.mu.Lock()
	defer l.mu.Unlock()
	l.put(strings.ToUpper(fmt.Sprintf("order %d accepted", id))) // formatting under the lock
}

func (l *Log) Outside(id int) {
	line := strings.ToUpper(fmt.Sprintf("order %d accepted", id))
	l.mu.Lock()
	l.put(line)
	l.mu.Unlock()
}

func run(b *testing.B, add func(int)) {
	b.RunParallel(func(pb *testing.PB) {
		for id := 0; pb.Next(); id++ {
			add(id)
		}
	})
}

func BenchmarkInside(b *testing.B)  { run(b, new(Log).Inside) }
func BenchmarkOutside(b *testing.B) { run(b, new(Log).Outside) }
```

```bash
go test -bench . -cpu 8 | grep Benchmark
```

```text
BenchmarkInside-8    	 3466555	       329.1 ns/op
BenchmarkOutside-8   	 3673646	       352.7 ns/op
```


</details>

## 3. Доля последовательной работы

**Задача:** на восьми ядрах программа ускорилась в четыре раза. Какова последовательная доля и предел ускорения?

<details>
<summary>Подсказка</summary>


Выразите s из закона Амдала.


</details>

<details>
<summary>Решение</summary>


```go
package main

import "fmt"

// speedup solves Amdahl's law for the serial part.
func serialPart(cores, speedup float64) float64 {
	return (1/speedup - 1/cores) / (1 - 1/cores)
}

func main() {
	part := serialPart(8, 4)
	fmt.Printf("serial part: %.1f%%, the limit: x%.1f\n", part*100, 1/part)
}
```

```text
serial part: 14.3%, the limit: x7.0
```


</details>

## 4. Параллельная свёртка

**Задача:** обобщённая `Reduce` делит срез на куски по числу ядер, а короткий обрабатывает на месте.

<details>
<summary>Подсказка</summary>


`slices.Chunk` и запись результата по индексу куска.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"runtime"
	"slices"
	"sync"
)

func Reduce[T, R any](items []T, one func([]T) R, join func(R, R) R) R {
	workers := runtime.GOMAXPROCS(0)
	var zero R
	if len(items) < 10_000 || workers == 1 { // not worth starting goroutines
		return join(zero, one(items))
	}
	parts := slices.Collect(slices.Chunk(items, (len(items)+workers-1)/workers))
	results := make([]R, len(parts))
	var wg sync.WaitGroup
	for i, part := range parts {
		wg.Go(func() { results[i] = one(part) }) // one write per goroutine
	}
	wg.Wait()
	total := zero
	for _, r := range results {
		total = join(total, r)
	}
	return total
}

func main() {
	prices := make([]int, 1_000_000)
	for i := range prices {
		prices[i] = i % 10
	}
	sum := func(part []int) (s int) {
		for _, p := range part {
			s += p
		}
		return s
	}
	add := func(a, b int) int { return a + b }
	fmt.Println(Reduce(prices, sum, add), Reduce(prices[:10], sum, add))
}
```

```text
4500000 45
```

Функция объединения должна быть ассоциативной, а нулевое значение — нейтральным.


</details>
