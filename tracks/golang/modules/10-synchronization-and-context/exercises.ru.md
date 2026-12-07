---
title: "Упражнения: 10 · Синхронизация и context"
lang: ru
track: golang
kind: module
doc: exercises
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 10 · Синхронизация и context

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Потокобезопасный кэш

**Задача:** сделайте кэш с `Get` и `Set`, проверьте 100 одновременных записей.

**Ожидаемый результат:** `100`.

<details><summary>Подсказка</summary>

`sync.RWMutex` и `map`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"sync"
)

type Cache struct {
	mu   sync.RWMutex
	data map[int]int
}

func (c *Cache) Set(k, v int) {
	c.mu.Lock()
	defer c.mu.Unlock()
	if c.data == nil {
		c.data = map[int]int{}
	}
	c.data[k] = v
}

func (c *Cache) Len() int {
	c.mu.RLock()
	defer c.mu.RUnlock()
	return len(c.data)
}

func main() {
	var c Cache
	var wg sync.WaitGroup
	for i := range 100 {
		wg.Go(func() { c.Set(i, i) })
	}
	wg.Wait()
	fmt.Println(c.Len())
}
```

```text
100
```

</details>

## 2. Таймаут на операцию

**Задача:** оберните медленную функцию, не принимающую контекст, так, чтобы вызывающий не ждал дольше срока.

**Ожидаемый результат:** `context deadline exceeded`.

<details><summary>Подсказка</summary>

Горутина с буферизованным каналом и `select`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func call(ctx context.Context, slow func() string) (string, error) {
	result := make(chan string, 1) // buffered: the goroutine can always finish
	go func() { result <- slow() }()
	select {
	case v := <-result:
		return v, nil
	case <-ctx.Done():
		return "", ctx.Err()
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Millisecond)
	defer cancel()
	_, err := call(ctx, func() string {
		time.Sleep(time.Second)
		return "late"
	})
	fmt.Println(err)
}
```

```text
context deadline exceeded
```

</details>

## 3. Перевод без взаимной блокировки

**Задача:** переводите деньги между двумя счетами в обе стороны одновременно.

**Ожидаемый результат:** `100 100`.

<details><summary>Подсказка</summary>

Захватывайте мьютексы всегда в порядке идентификаторов.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"sync"
)

type Account struct {
	id      int
	mu      sync.Mutex
	balance int
}

func transfer(from, to *Account, amount int) {
	first, second := from, to
	if second.id < first.id {
		first, second = second, first
	}
	first.mu.Lock()
	defer first.mu.Unlock()
	second.mu.Lock()
	defer second.mu.Unlock()
	from.balance -= amount
	to.balance += amount
}

func main() {
	a, b := &Account{id: 1, balance: 100}, &Account{id: 2, balance: 100}
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { transfer(a, b, 1) })
		wg.Go(func() { transfer(b, a, 1) })
	}
	wg.Wait()
	fmt.Println(a.balance, b.balance)
}
```

```text
100 100
```

</details>
