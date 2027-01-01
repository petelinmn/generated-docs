---
title: "Упражнения: 07 · Общее состояние"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Общее состояние

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Счётчик просмотров

**Задача:** тип `Counter` с методами `Add(page)` и `Get(page)`, готовый к работе без конструктора.

<details>
<summary>Подсказка</summary>


`map` создаётся при первом добавлении.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
)

type Counter struct {
	mu    sync.Mutex
	views map[string]int
}

func (c *Counter) Add(page string) {
	c.mu.Lock()
	defer c.mu.Unlock()
	if c.views == nil { // the zero value is ready for use
		c.views = map[string]int{}
	}
	c.views[page]++
}

func (c *Counter) Get(page string) int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return c.views[page]
}

func main() {
	var counter Counter
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { counter.Add("/tea") })
	}
	wg.Wait()
	fmt.Println(counter.Get("/tea"))
}
```

```text
1000
```


</details>

## 2. Оплата или отмена

**Задача:** заказ можно оплатить или отменить, но не то и другое. Оба запроса приходят одновременно.

<details>
<summary>Подсказка</summary>


Метод «сменить состояние, если оно ещё прежнее».


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
)

type State int

const (
	New State = iota
	Paid
	Cancelled
)

type Order struct {
	mu    sync.Mutex
	state State
}

// change moves the order only if it is still in the expected state.
func (o *Order) change(from, to State) bool {
	o.mu.Lock()
	defer o.mu.Unlock()
	if o.state != from {
		return false
	}
	o.state = to
	return true
}

func main() {
	both := 0
	for range 1000 {
		var order Order
		var paid, cancelled bool
		var wg sync.WaitGroup
		wg.Go(func() { paid = order.change(New, Paid) })
		wg.Go(func() { cancelled = order.change(New, Cancelled) })
		wg.Wait()
		if paid == cancelled {
			both++
		}
	}
	fmt.Println("paid and cancelled together:", both)
}
```

```text
paid and cancelled together: 0
```


</details>

## 3. Кеш со сроком

**Задача:** обобщённый кеш, записи которого живут заданное время. Часы передаются снаружи.

<details>
<summary>Подсказка</summary>


Храните момент истечения и проверяйте его при чтении.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
	"time"
)

type entry[V any] struct {
	value   V
	expires time.Time
}

type Cache[K comparable, V any] struct {
	mu    sync.Mutex
	items map[K]entry[V]
	ttl   time.Duration
	now   func() time.Time
}

func NewCache[K comparable, V any](ttl time.Duration, now func() time.Time) *Cache[K, V] {
	return &Cache[K, V]{items: map[K]entry[V]{}, ttl: ttl, now: now}
}

func (c *Cache[K, V]) Set(key K, value V) {
	c.mu.Lock()
	defer c.mu.Unlock()
	c.items[key] = entry[V]{value, c.now().Add(c.ttl)}
}

func (c *Cache[K, V]) Get(key K) (V, bool) {
	c.mu.Lock()
	defer c.mu.Unlock()
	e, ok := c.items[key]
	if ok && c.now().After(e.expires) {
		delete(c.items, key)
		ok = false
	}
	if !ok {
		var zero V
		return zero, false
	}
	return e.value, true
}

func main() {
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	cache := NewCache[string, int](time.Minute, func() time.Time { return now })
	cache.Set("tea", 250)
	fmt.Println(cache.Get("tea"))
	now = now.Add(2 * time.Minute)
	fmt.Println(cache.Get("tea"))
}
```

```text
250 true
0 false
```

Записи, к которым не обращаются, остаются в памяти: рабочему кешу нужны очистка и предел размера.


</details>

## 4. Владелец вместо мьютекса

**Задача:** остатками владеет одна горутина, остальные шлют ей запросы.

<details>
<summary>Подсказка</summary>


В запросе есть канал для ответа.


</details>

<details>
<summary>Решение</summary>


```go
package main

import "fmt"

type request struct {
	product string
	count   int
	answer  chan bool
}

// stockOwner is the only goroutine that sees the map: no locks are needed.
func stockOwner(items map[string]int, requests <-chan request) {
	for r := range requests {
		ok := items[r.product] >= r.count
		if ok {
			items[r.product] -= r.count
		}
		r.answer <- ok
	}
}

func main() {
	requests := make(chan request)
	go stockOwner(map[string]int{"tea": 3}, requests)
	take := func(count int) bool {
		answer := make(chan bool, 1)
		requests <- request{"tea", count, answer}
		return <-answer
	}
	fmt.Println(take(2), take(2), take(1))
	close(requests)
}
```

```text
true false true
```

Код длиннее варианта с мьютексом. Он оправдан, когда у владельца есть и другая работа: таймеры, события.


</details>
