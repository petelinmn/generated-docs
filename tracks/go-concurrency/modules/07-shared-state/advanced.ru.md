---
title: "07 · Общее состояние: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Общее состояние: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## RWMutex: много читателей

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func main() {
	var mu sync.RWMutex
	var wg sync.WaitGroup
	start := time.Now()
	for range 10 {
		wg.Go(func() {
			mu.RLock()
			defer mu.RUnlock()
			time.Sleep(10 * time.Millisecond) // readers do not exclude each other
		})
	}
	wg.Wait()
	fmt.Println("10 readers together:", time.Since(start) < 50*time.Millisecond)
}
```

```text
10 readers together: true
```

`RLock` пускает читателей вместе, `Lock` требует одиночества. Выигрыш есть, когда чтений намного больше **и** они длятся заметное время. Для короткого чтения из `map` учёт читателей сам становится общим счётчиком, и обычный мьютекс может быть быстрее: [модуль 11](../11-performance/overview.ru.md).

Ожидающий писатель не пускает новых читателей, чтобы не ждать вечно. Поэтому повторный `RLock` в той же горутине опасен.

## Один раз

```go
package main

import (
	"fmt"
	"sync"
)

var settings = sync.OnceValues(func() (string, error) {
	fmt.Println("reading the file")
	return "RUB", nil
})

func main() {
	var wg sync.WaitGroup
	for range 3 {
		wg.Go(func() { settings() })
	}
	wg.Wait()
	fmt.Println(settings())
}
```

```text
reading the file
RUB <nil>
```

`OnceFunc`, `OnceValue` и `OnceValues` возвращают функцию, которая вычислит результат при первом вызове; одновременные вызовы ждут. Удобно для дорогой подготовки, которая нужна не всегда.

## Один запрос на всех

Запись в кеше популярного товара устарела, и сто клиентов идут в базу за одним и тем же. Это **давка у кеша** (cache stampede).

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"sync/atomic"
	"time"

	"golang.org/x/sync/singleflight"
)

type Product struct{ Name string }

type Catalog struct {
	group   singleflight.Group
	mu      sync.RWMutex
	cache   map[int]Product
	queries atomic.Int64
}

func (c *Catalog) query(ctx context.Context, id int) (Product, error) {
	c.queries.Add(1)
	time.Sleep(20 * time.Millisecond) // the database
	return Product{fmt.Sprint("product-", id)}, ctx.Err()
}

func (c *Catalog) Get(ctx context.Context, id int) (Product, error) {
	c.mu.RLock()
	product, ok := c.cache[id]
	c.mu.RUnlock()
	if ok {
		return product, nil
	}
	result := c.group.DoChan(fmt.Sprint(id), func() (any, error) {
		// the work is shared: it must not depend on the client that came first
		ctx, cancel := context.WithTimeout(context.WithoutCancel(ctx), time.Second)
		defer cancel()
		product, err := c.query(ctx, id)
		if err == nil {
			c.mu.Lock()
			c.cache[id] = product
			c.mu.Unlock()
		}
		return product, err
	})
	select {
	case r := <-result:
		if r.Err != nil {
			return Product{}, r.Err
		}
		return r.Val.(Product), nil
	case <-ctx.Done():
		return Product{}, ctx.Err()
	}
}

func main() {
	catalog := &Catalog{cache: map[int]Product{}}
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() { catalog.Get(context.Background(), 7) })
	}
	wg.Wait()
	fmt.Println("100 clients, queries:", catalog.queries.Load())
}
```

```text
100 clients, queries: 1
```

- `singleflight` выполняет функцию один раз на ключ, остальные получают её результат.
- Общая работа отвязана от клиента, пришедшего первым: его уход не испортит ответ другим.
- `DoChan` с `select` позволяет каждому уйти по своему сроку.

## Повторное использование памяти

```go
package main

import (
	"bytes"
	"fmt"
	"sync"
)

var buffers = sync.Pool{New: func() any { return new(bytes.Buffer) }}

func render(id int) string {
	b := buffers.Get().(*bytes.Buffer)
	defer buffers.Put(b)
	b.Reset() // what the previous owner left
	fmt.Fprintf(b, `{"order":%d}`, id)
	return b.String() // a copy: the buffer itself must not leave
}

func main() {
	fmt.Println(render(1), render(2))
}
```

```text
{"order":1} {"order":2}
```

`sync.Pool` уменьшает работу сборщика мусора в горячих местах. Содержимое может исчезнуть в любой момент, поэтому соединения в нём не хранят. Без измерения не применять: выигрыш заметен на больших буферах и высокой частоте.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| обратный вызов под блокировкой | он вызовет тот же объект и встанет | собрать данные, отпустить, вызвать |
| один мьютекс на весь сервис | всё по очереди | по мьютексу на объект |
| `sync.Map` по умолчанию | нет типов, нет общей защиты | `map` и мьютекс |
| буфер из `Pool` сохранён снаружи | чужие данные в ответе | вернуть копию |

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [sync.OnceValue](https://pkg.go.dev/sync#OnceValue)
- [sync.Pool](https://pkg.go.dev/sync#Pool)
- [singleflight](https://pkg.go.dev/golang.org/x/sync/singleflight)
