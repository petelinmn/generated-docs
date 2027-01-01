---
title: "Упражнения: 04 · Пулы и ограничение параллелизма"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Пулы и ограничение параллелизма

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Параллельный Map

**Задача:** `Map(items, limit, fn)` применяет функцию к каждому элементу не более чем в `limit` горутинах и сохраняет порядок.

<details>
<summary>Подсказка</summary>


Семафор и запись по индексу.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"strings"
	"sync"
)

func Map[T, R any](items []T, limit int, fn func(T) R) []R {
	out := make([]R, len(items))
	slots := make(chan struct{}, limit)
	var wg sync.WaitGroup
	for i, item := range items {
		slots <- struct{}{}
		wg.Go(func() {
			defer func() { <-slots }()
			out[i] = fn(item)
		})
	}
	wg.Wait()
	return out
}

func main() {
	fmt.Println(Map([]string{"tea", "cup", "jam"}, 2, strings.ToUpper))
}
```

```text
[TEA CUP JAM]
```


</details>

## 2. Сумма без блокировок

**Задача:** четыре работника суммируют числа из канала. Обойдитесь без мьютекса и атомарных операций.

<details>
<summary>Подсказка</summary>


Своя сумма у каждого работника, сложение — после `Wait`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	tasks := make(chan int)
	parts := make([]int, 4)
	var wg sync.WaitGroup
	for w := range parts {
		wg.Go(func() {
			sum := 0 // no locks: every worker has its own sum
			for n := range tasks {
				sum += n
			}
			parts[w] = sum
		})
	}
	for n := range 1001 {
		tasks <- n
	}
	close(tasks)
	wg.Wait()
	total := 0
	for _, part := range parts {
		total += part
	}
	fmt.Println(total)
}
```

```text
500500
```


</details>

## 3. Паника как ошибка

**Задача:** оболочка для задач `errgroup`, которая превращает панику в обычную ошибку.

<details>
<summary>Подсказка</summary>


Именованный результат и `recover` в `defer`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
	"runtime/debug"

	"golang.org/x/sync/errgroup"
)

func safe(fn func() error) func() error {
	return func() (err error) {
		defer func() {
			if r := recover(); r != nil {
				err = fmt.Errorf("panic: %v (stack of %t)", r, len(debug.Stack()) > 0)
			}
		}()
		return fn()
	}
}

func main() {
	g, _ := errgroup.WithContext(context.Background())
	g.Go(safe(func() error {
		var order map[string]int
		order["tea"] = 1
		return nil
	}))
	fmt.Println(g.Wait())
}
```

```text
panic: assignment to entry in nil map (stack of true)
```


</details>

## 4. Предел на каждый магазин

**Задача:** не больше N одновременных запросов к каждому магазину; магазины не мешают друг другу.

<details>
<summary>Подсказка</summary>


Свой канал-семафор на ключ. Ждать места под мьютексом нельзя.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
	"time"
)

// Limiter keeps a separate limit for every shop.
type Limiter struct {
	mu    sync.Mutex
	slots map[string]chan struct{}
	limit int
}

func (l *Limiter) Do(shop string, fn func()) {
	l.mu.Lock()
	slots, ok := l.slots[shop]
	if !ok {
		slots = make(chan struct{}, l.limit)
		l.slots[shop] = slots
	}
	l.mu.Unlock()
	slots <- struct{}{} // wait outside the mutex
	defer func() { <-slots }()
	fn()
}

func main() {
	limiter := &Limiter{slots: map[string]chan struct{}{}, limit: 1}
	var wg sync.WaitGroup
	var riga, oslo atomic.Int64
	start := time.Now()
	for range 3 {
		wg.Go(func() { limiter.Do("Riga", func() { time.Sleep(20 * time.Millisecond); riga.Add(1) }) })
		wg.Go(func() { limiter.Do("Oslo", func() { time.Sleep(20 * time.Millisecond); oslo.Add(1) }) })
	}
	wg.Wait()
	fmt.Println(riga.Load(), oslo.Load(), "the shops do not wait for each other:", time.Since(start) < 110*time.Millisecond)
}
```

```text
3 3 the shops do not wait for each other: true
```


</details>
