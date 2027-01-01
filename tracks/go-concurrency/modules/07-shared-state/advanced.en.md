---
title: "07 · Shared state: advanced"
lang: en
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

# 07 · Shared state: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## RWMutex: many readers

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

`RLock` lets readers in together, `Lock` requires solitude. There is a gain when there are many more reads **and** they last a noticeable time. For a short read from a `map` the counting of readers itself becomes a shared counter, and an ordinary mutex may be faster: [module 11](../11-performance/overview.en.md).

A waiting writer does not let new readers in so as not to wait forever. So a repeated `RLock` in the same goroutine is dangerous.

## Once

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

`OnceFunc`, `OnceValue` and `OnceValues` return a function that computes the result at the first call; simultaneous calls wait. It is convenient for an expensive preparation that is not always needed.

## One request for everyone

The cache record of a popular product has expired, and a hundred clients go to the database for the same thing. This is a **cache stampede**.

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

- `singleflight` runs the function once per key, the rest get its result.
- The common work is untied from the client that came first: their leaving does not spoil the answer for others.
- `DoChan` with `select` lets everyone leave at their own deadline.

## Reusing memory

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

`sync.Pool` reduces the work of the garbage collector in hot places. The contents may disappear at any moment, so connections are not kept in it. Do not use it without measuring: the gain is noticeable with large buffers and a high frequency.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a callback under a lock | it calls the same object and stops | collect the data, release, call |
| one mutex for the whole service | everything goes in turn | a mutex per object |
| `sync.Map` by default | no types, no common protection | a `map` and a mutex |
| a buffer from a `Pool` is kept outside | someone else's data in the answer | return a copy |

## Related materials

- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [sync.OnceValue](https://pkg.go.dev/sync#OnceValue)
- [sync.Pool](https://pkg.go.dev/sync#Pool)
- [singleflight](https://pkg.go.dev/golang.org/x/sync/singleflight)
