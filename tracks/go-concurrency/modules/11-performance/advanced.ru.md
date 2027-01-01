---
title: "11 · Производительность: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 11-performance
part: 3
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Разделить данные на части

Чай и чашки не связаны, но одна блокировка ставит их в общую очередь. **Разделение на части** (sharding) даёт каждой группе ключей свою.

```go
package shop

import (
	"hash/maphash"
	"sync"
)

const shards = 64

type shard struct {
	mu   sync.Mutex
	left map[string]int
	_    [48]byte // the neighbor does not share the cache line
}

// Stock locks only the part where the product lives.
type Stock struct {
	seed  maphash.Seed
	parts [shards]shard
}

func NewStock() *Stock {
	s := &Stock{seed: maphash.MakeSeed()}
	for i := range s.parts {
		s.parts[i].left = map[string]int{}
	}
	return s
}

func (s *Stock) Add(product string, n int) {
	part := &s.parts[maphash.String(s.seed, product)%shards]
	part.mu.Lock()
	part.left[product] += n
	part.mu.Unlock()
}

// Total walks over the parts in turn: the sum is not a snapshot of one moment.
func (s *Stock) Total() int {
	total := 0
	for i := range s.parts {
		part := &s.parts[i]
		part.mu.Lock()
		for _, n := range part.left {
			total += n
		}
		part.mu.Unlock()
	}
	return total
}

// OneLock is the simple variant for comparison.
type OneLock struct {
	mu   sync.Mutex
	left map[string]int
}

func (s *OneLock) Add(product string, n int) {
	s.mu.Lock()
	s.left[product] += n
	s.mu.Unlock()
}
```

```go
package shop

import (
	"math/rand/v2"
	"strconv"
	"testing"
)

func run(b *testing.B, add func(string, int)) {
	products := make([]string, 1024)
	for i := range products {
		products[i] = "product-" + strconv.Itoa(i)
	}
	b.ResetTimer()
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			add(products[rand.IntN(len(products))], 1)
		}
	})
}

func BenchmarkOneLock(b *testing.B) { run(b, (&OneLock{left: map[string]int{}}).Add) }
func BenchmarkSharded(b *testing.B) { run(b, NewStock().Add) }

func TestTotal(t *testing.T) {
	s := NewStock()
	for i := range 1000 {
		s.Add(strconv.Itoa(i), 2)
	}
	if s.Total() != 2000 {
		t.Error(s.Total())
	}
}
```

```bash
go test -bench . -cpu 1,8 | grep "Benchmark\|ok"
```

```text
BenchmarkOneLock     	19408618	        71.32 ns/op
BenchmarkOneLock-8   	 4442196	       234.3 ns/op
BenchmarkSharded     	15445784	        78.46 ns/op
BenchmarkSharded-8   	23366396	        54.40 ns/op
ok  	demo/gcc11c	5s
```

- На одном ядре разница невелика: выбор части стоит вычисления хеша. На восьми разделённый вариант в несколько раз быстрее.
- Операция над всеми частями (`Total`) дороже и не даёт снимка на один момент.
- Операция над двумя ключами требует двух блокировок в едином порядке.
- Если весь спрос приходится на один товар, разделение не поможет.

## Чтение без записи

```go
package shop

import (
	"sync"
	"sync/atomic"
	"testing"
)

func BenchmarkMutex(b *testing.B) {
	var mu sync.Mutex
	prices := map[string]int{"tea": 250}
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			mu.Lock()
			_ = prices["tea"]
			mu.Unlock()
		}
	})
}

func BenchmarkRWMutex(b *testing.B) {
	var mu sync.RWMutex
	prices := map[string]int{"tea": 250}
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			mu.RLock() // writes to the common counter of readers
			_ = prices["tea"]
			mu.RUnlock()
		}
	})
}

func BenchmarkSnapshot(b *testing.B) {
	var prices atomic.Pointer[map[string]int]
	prices.Store(&map[string]int{"tea": 250})
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			_ = (*prices.Load())["tea"] // only reads
		}
	})
}
```

```bash
go test -bench . -cpu 1,8 | grep Benchmark
```

```text
BenchmarkMutex        	21140270	        50.10 ns/op
BenchmarkMutex-8      	 8178190	       127.6 ns/op
BenchmarkRWMutex      	43186905	        48.35 ns/op
BenchmarkRWMutex-8    	18716923	        69.56 ns/op
BenchmarkSnapshot     	49629433	        21.48 ns/op
BenchmarkSnapshot-8   	594590121	         2.101 ns/op
```

`RLock` не ждёт других читателей, но увеличивает общий счётчик читателей — ту же строку кеша. Поэтому при коротких чтениях `RWMutex` не масштабируется. Снимок за `atomic.Pointer` только читают, и строка спокойно лежит в кеше каждого ядра.

## Пачки

```go
package shop

import "testing"

func BenchmarkOneByOne(b *testing.B) {
	orders := make(chan int, 128)
	go func() {
		defer close(orders)
		for i := range b.N {
			orders <- i
		}
	}()
	total := 0
	for order := range orders {
		total += order
	}
}

func BenchmarkBatches(b *testing.B) {
	orders := make(chan []int, 128)
	go func() {
		defer close(orders)
		for left := b.N; left > 0; left -= 100 {
			orders <- make([]int, min(left, 100))
		}
	}()
	total := 0
	for batch := range orders {
		for _, order := range batch {
			total += order
		}
	}
}
```

```bash
go test -bench . -cpu 8 | grep Benchmark
```

```text
BenchmarkOneByOne-8   	 7488103	       162.5 ns/op
BenchmarkBatches-8    	165667780	         6.308 ns/op
```

Канал внутри защищён блокировкой. Передавая по сто заказов, её берут в сто раз реже. Тот же приём работает для записи в журнал, базу и сеть. Цена — задержка до заполнения пачки.

## Делить работу крупно

```go
package main

import (
	"fmt"
	"runtime"
	"slices"
	"sync"
	"time"
)

func sum(prices []int) (total int) {
	for _, p := range prices {
		total += p
	}
	return total
}

func parallel(prices []int, workers int) int {
	size := (len(prices) + workers - 1) / workers
	var wg sync.WaitGroup
	var mu sync.Mutex
	total := 0
	for part := range slices.Chunk(prices, size) {
		wg.Go(func() {
			s := sum(part) // the whole part without locks
			mu.Lock()
			total += s
			mu.Unlock()
		})
	}
	wg.Wait()
	return total
}

func main() {
	workers := runtime.GOMAXPROCS(0)
	for _, n := range []int{100, 100_000_000} {
		prices := slices.Repeat([]int{1}, n)
		start := time.Now()
		for range 10 {
			sum(prices)
		}
		one := time.Since(start)
		start = time.Now()
		for range 10 {
			if parallel(prices, workers) != n {
				panic("wrong sum")
			}
		}
		fmt.Println(n, "elements, parallel is faster:", time.Since(start) < one)
	}
}
```

```text
100 elements, parallel is faster: false
100000000 elements, parallel is faster: true
```

Запуск и ожидание горутины стоят сотни наносекунд. Для ста элементов это дороже суммы, для ста миллионов — незаметно. Каждой горутине — непрерывный кусок, результат записывается один раз.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| частей столько же, сколько ядер | частые совпадения | в несколько раз больше, степень двойки |
| `RWMutex` «потому что читаем» | чтения всё равно не масштабируются | измерить; снимок |
| число горутин больше ядер для вычислений | переключения | `GOMAXPROCS(0)` |
| усложнение без измерения | ошибки без выигрыша | сравнить до и после |

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [10 · Отладка](../10-debugging/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [hash/maphash](https://pkg.go.dev/hash/maphash)
- [sync.RWMutex](https://pkg.go.dev/sync#RWMutex)
- [benchstat](https://pkg.go.dev/golang.org/x/perf/cmd/benchstat)
