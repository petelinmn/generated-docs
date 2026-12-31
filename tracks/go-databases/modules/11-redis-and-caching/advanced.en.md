---
title: "11 · Redis and caching: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis and caching: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A stampede

The key of a report expired, and fifty visitors went to compute it again at once. This is a **cache stampede**:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"sync/atomic"
	"time"

	"github.com/redis/go-redis/v9"
	"golang.org/x/sync/singleflight"
)

var client = redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})

var queries atomic.Int64

func report(ctx context.Context) (string, error) { // a heavy query
	queries.Add(1)
	time.Sleep(100 * time.Millisecond)
	return "revenue 4950", nil
}

func naive(ctx context.Context) (string, error) {
	if text, err := client.Get(ctx, "report").Result(); err == nil {
		return text, nil
	}
	text, err := report(ctx)
	if err == nil {
		client.Set(ctx, "report", text, time.Minute)
	}
	return text, err
}

var flights singleflight.Group

func together(ctx context.Context) (string, error) {
	if text, err := client.Get(ctx, "report").Result(); err == nil {
		return text, nil
	}
	result, err, _ := flights.Do("report", func() (any, error) {
		return naive(context.WithoutCancel(ctx)) // the first caller may leave, the others still wait
	})
	if err != nil {
		return "", err
	}
	return result.(string), nil
}

func crowd(read func(context.Context) (string, error)) int64 {
	ctx := context.Background()
	if err := client.Del(ctx, "report").Err(); err != nil {
		log.Fatal(err)
	}
	queries.Store(0)
	var visitors sync.WaitGroup
	for range 50 {
		visitors.Go(func() {
			if _, err := read(ctx); err != nil {
				log.Fatal(err)
			}
		})
	}
	visitors.Wait()
	return queries.Load()
}

func main() {
	defer client.Close()
	fmt.Println("naive: many queries:", crowd(naive) > 10)
	fmt.Println("singleflight:", crowd(together))
}
```

```text
naive: many queries: true
singleflight: 1
```

`singleflight` lets one through, the others wait for its answer. `WithoutCancel` is needed so that the first visitor leaving does not cancel the work for all; a deadline for the database query itself is set separately. The protection works inside one copy: with five copies there are up to five queries. Usually this is enough.

## Redis is silent

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/redis/go-redis/v9"
)

func ask(options *redis.Options) time.Duration {
	client := redis.NewClient(options)
	defer client.Close()
	started := time.Now()
	err := client.Get(context.Background(), "tea:7").Err()
	spent := time.Since(started)
	fmt.Println("error:", err != nil)
	return spent
}

func main() {
	const silent = "192.0.2.1:6379" // an address where nobody answers
	usual := ask(&redis.Options{Addr: silent, MaxRetries: -1})
	strict := ask(&redis.Options{
		Addr:                  silent,
		DialTimeout:           100 * time.Millisecond,
		ReadTimeout:           50 * time.Millisecond,
		WriteTimeout:          50 * time.Millisecond,
		MaxRetries:            -1,
		DialerRetries:         1,
		ContextTimeoutEnabled: true,
	})
	fmt.Println("default settings: more than 4 s:", usual > 4*time.Second)
	fmt.Println("strict settings: less than 300 ms:", strict < 300*time.Millisecond)
}
```

```text
error: true
error: true
default settings: more than 4 s: true
strict settings: less than 300 ms: true
```

A cache that should speed things up delayed every request by five seconds. Deadlines for a cache are set stricter than for a database: an answer within 50 ms or a miss. Without `ContextTimeoutEnabled` the client does not take the context deadline into account when reading and writing.

## Fewer trips

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()

	started := time.Now()
	for i := range 2000 {
		if err := client.Set(ctx, fmt.Sprintf("price:%d", i), i, time.Minute).Err(); err != nil {
			log.Fatal(err)
		}
	}
	oneByOne := time.Since(started)

	started = time.Now()
	_, err := client.Pipelined(ctx, func(p redis.Pipeliner) error {
		for i := range 2000 {
			p.Set(ctx, fmt.Sprintf("price:%d", i), i, time.Minute)
		}
		return nil
	})
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println("pipeline is at least 3 times faster:", oneByOne > 3*time.Since(started))

	values, err := client.MGet(ctx, "price:1", "price:2", "price:none").Result()
	fmt.Println(values, err)
}
```

```text
pipeline is at least 3 times faster: true
[1 2 <nil>] <nil>
```

`Pipelined` sends commands in a row and reads the answers together. This is not a transaction: someone else's commands may wedge in between. `TxPipelined` adds `MULTI/EXEC`. `MGet` returns `nil` in place of missing keys.

## Related materials

- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Redis and caching in Rust](../../../rust-databases/modules/10-redis-and-caching/overview.en.md)
- [Reliability of web applications](../../../go-web/modules/11-reliability/overview.en.md)

## Sources

- [singleflight](https://pkg.go.dev/golang.org/x/sync/singleflight)
- [Redis: pipelining](https://redis.io/docs/latest/develop/using-commands/pipelining/)
