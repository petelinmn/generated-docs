---
title: "11 · Redis and caching"
lang: en
track: go-databases
kind: module
doc: overview
slug: 11-redis-and-caching
part: 3
levels: [1, 2, 3, 4]
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis and caching

🌐 [Русский](overview.ru.md) · **English**

> A cache is a copy of an answer at hand. It speeds up reading and in return sometimes shows yesterday.

## In short

The module connects Redis to the stall's catalogue: the go-redis client, reading through a cache, a stampede when a key expires and work with an unavailable Redis.

## Key ideas

- `redis.Nil` means "there is no key" and not a failure.
- First the cache, then the database, then a write into the cache with a lifetime.
- On a change: first the database, then delete the key.
- `singleflight` does not let a hundred requests compute one and the same thing.
- The program must work without the cache too.

## Minimal example

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil { // the example starts from an empty base
		log.Fatal(err)
	}

	if err := client.Set(ctx, "tea:7:name", "Sencha", 10*time.Minute).Err(); err != nil {
		log.Fatal(err)
	}
	name, err := client.Get(ctx, "tea:7:name").Result()
	fmt.Println(name, err)

	_, err = client.Get(ctx, "tea:8:name").Result()
	fmt.Println("no key:", errors.Is(err, redis.Nil))

	left, _ := client.TTL(ctx, "tea:7:name").Result()
	fmt.Println("expires within 10 minutes:", left > 9*time.Minute)

	visits, _ := client.Incr(ctx, "visits:2026-03-01").Result()
	fmt.Println("visits:", visits)

	client.HSet(ctx, "cart:anna", "Sencha", 2, "Assam", 1)
	cart, _ := client.HGetAll(ctx, "cart:anna").Result()
	fmt.Println("cart:", cart)
}
```

```text
Sencha <nil>
no key: true
expires within 10 minutes: true
visits: 1
cart: map[Assam:1 Sencha:2]
```

## When to use it and when not

| Data | Cache |
|---|---|
| a catalogue, reports, someone's slow API | yes |
| stock during a purchase, a balance | no, only the database |
| different for every user, rarely read | almost useless |
| a small constant reference | the memory of the program |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | go-redis, reading through a cache, a reset |
| [2. Advanced](advanced.en.md) | a stampede, an unavailable Redis, a pipeline |
| [3. Expert](expert.en.md) | locks, races, strategies, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 11-redis-and-caching level 5` |
| 6. Tests | not created yet — `/learn go-databases 11-redis-and-caching level 6` |

## Related materials

- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Redis and caching in Rust](../../../rust-databases/modules/10-redis-and-caching/overview.en.md)
- [Reliability of web applications](../../../go-web/modules/11-reliability/overview.en.md)
