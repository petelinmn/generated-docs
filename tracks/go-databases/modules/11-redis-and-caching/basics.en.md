---
title: "11 · Redis and caching: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis and caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pgx/basics.en.md), [Redis basics](../../../redis/modules/01-redis-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

The card of sencha is opened a thousand times a minute and changed once a month. The database finds one and the same row a thousand times. By the end of the module the reader can:

- work with Redis from Go;
- read through a cache and reset it on a change;
- choose a lifetime.

## Model: a price tag in the window

A seller does not run to the warehouse for the price for every customer: they write it on a price tag. The tag is a **cache**. It has a lifetime: in a day it is rewritten just in case. When a price changes, first the book in the warehouse is corrected, then the tag is taken off. If the tag is lost, the stall does not close: the seller simply goes to the warehouse.

```mermaid
flowchart LR
  R[request] --> C{in the cache?}
  C -->|hit| A[answer]
  C -->|miss| D[(PostgreSQL)]
  D --> W[save with a lifetime]
  W --> A
```

Finding the key is a **hit**, not finding it a **miss**. This order is called **cache-aside**: the program keeps the cache next to the database itself.

## Setup

```bash
docker run --name learn-redis -p 127.0.0.1:6379:6379 -d redis:8
go get github.com/redis/go-redis/v9
```

The examples empty the Redis database (`FLUSHDB`): do not connect them to a production one.

## Commands from Go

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

Walkthrough:

- `redis.Client` is a pool of connections: one per program, safe for goroutines.
- Every command returns an object with a result: `Result()`, `Err()`, `Int()`, `Bytes()`.
- `redis.Nil` means the absence of a key. It is an ordinary case, separated from network errors.
- The third argument of `Set` is the lifetime (**TTL**). Zero means "forever": for a cache it is almost always a mistake.
- Key names are built by the scheme `kind:number:field`.

## Reading through a cache

```go
package main

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"log"
	"log/slog"
	"math/rand/v2"
	"time"

	"github.com/redis/go-redis/v9"
)

type Tea struct {
	ID    int    `json:"id"`
	Name  string `json:"name"`
	Price int    `json:"price"`
}

// Database stands for PostgreSQL: it counts how often it is asked.
type Database struct {
	teas    map[int]Tea
	queries int
}

func (d *Database) Tea(_ context.Context, id int) (Tea, error) {
	d.queries++
	return d.teas[id], nil
}

type Catalogue struct {
	db    *Database
	cache *redis.Client
}

func key(id int) string { return fmt.Sprintf("tea:v1:%d", id) }

func (c *Catalogue) Tea(ctx context.Context, id int) (Tea, error) {
	var tea Tea
	data, err := c.cache.Get(ctx, key(id)).Bytes()
	switch {
	case err == nil:
		if json.Unmarshal(data, &tea) == nil {
			return tea, nil
		}
	case !errors.Is(err, redis.Nil):
		slog.Warn("cache is unavailable", "err", err) // slower, but it works
	}

	tea, err = c.db.Tea(ctx, id)
	if err != nil {
		return Tea{}, err
	}
	if data, err := json.Marshal(tea); err == nil {
		life := 5*time.Minute + rand.N(time.Minute) // keys do not expire all at once
		c.cache.Set(ctx, key(id), data, life)
	}
	return tea, nil
}

func (c *Catalogue) SetPrice(ctx context.Context, id, price int) error {
	tea := c.db.teas[id]
	tea.Price = price
	c.db.teas[id] = tea // first the database
	return c.cache.Del(ctx, key(id)).Err()
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	catalogue := &Catalogue{db: &Database{teas: map[int]Tea{7: {7, "Sencha", 450}}}, cache: client}

	for range 100 {
		catalogue.Tea(ctx, 7)
	}
	fmt.Println("100 reads, queries:", catalogue.db.queries)
	if err := catalogue.SetPrice(ctx, 7, 480); err != nil {
		log.Fatal(err)
	}
	tea, _ := catalogue.Tea(ctx, 7)
	fmt.Println(tea, "queries:", catalogue.db.queries)
}
```

```text
100 reads, queries: 1
{7 Sencha 480} queries: 2
```

Walkthrough:

- A hundred reads are one query to the database.
- `SetPrice` changes the database and **deletes** the key. The next read takes the new price.
- A random addition to the lifetime does not let a thousand keys expire in one second.
- An error of Redis is written to the log, and the answer is taken from the database.
- `v1` in the key is the version of the format: if the structure changes, the version changes, and nobody reads the old records.

Why delete rather than write the new value? Two simultaneous changes may write into the cache in reverse order, and the old price stays there. Deletion does not allow this.

## When to use

| Criterion | Redis | The memory of the program | An HTTP cache and a CDN |
|---|---|---|---|
| common for copies | yes | no | yes |
| latency | fractions of a millisecond | nanoseconds | closer to the client |
| resetting a key | easy | in every copy | harder |
| survives a restart | usually | no | yes |

## Try it yourself

<details>
<summary>Stop Redis and run the second example without `FlushDB`.</summary>


All hundred reads go to the database, there are warnings in the log, the prices are right. Check whether the database withstands such a load.


</details>

<details>
<summary>Remove `Del` from `SetPrice`.</summary>


Customers see 450 for up to six minutes more, until the lifetime is over.


</details>

## Beginner mistakes

- ❌ Considering `redis.Nil` a failure → ✅ a miss.
- ❌ A key without a lifetime → ✅ a TTL even with an explicit reset.
- ❌ Caching stock for a purchase → ✅ the database decides.
- ❌ `KEYS tea:*` in production → ✅ `SCAN`: `KEYS` stops the whole server.

## Summary

- A cache is an accelerator, the truth is in the database.
- The order of a change: the database, then deleting the key.
- A lifetime limits the price of any error.

**Next:** a stampede, locks and deadlines are in [advanced](advanced.en.md). This module completes the track; it continues in [the Redis track](../../../redis/overview.en.md) and [web applications in Go](../../../go-web/overview.en.md).

## Related materials

- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Redis and caching in Rust](../../../rust-databases/modules/10-redis-and-caching/overview.en.md)
- [Reliability of web applications](../../../go-web/modules/11-reliability/overview.en.md)

## Sources

- [go-redis](https://redis.io/docs/latest/develop/clients/go/)
- [Redis: SET](https://redis.io/docs/latest/commands/set/)
