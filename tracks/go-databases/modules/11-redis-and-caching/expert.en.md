---
title: "11 · Redis and caching: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis and caching: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A lock

One copy of the program must compute the nightly report:

```go
package main

import (
	"context"
	"crypto/rand"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

var ErrBusy = errors.New("another copy is working")

var release = redis.NewScript(`
if redis.call("GET", KEYS[1]) == ARGV[1] then
	return redis.call("DEL", KEYS[1])
end
return 0`)

func withLock(ctx context.Context, client *redis.Client, name string, life time.Duration, work func()) error {
	token := rand.Text() // proves that the lock is still ours
	taken, err := client.SetNX(ctx, "lock:"+name, token, life).Result()
	if err != nil {
		return err
	}
	if !taken {
		return ErrBusy
	}
	work()
	deleted, err := release.Run(ctx, client, []string{"lock:" + name}, token).Int()
	if err != nil {
		return err
	}
	if deleted == 0 {
		return errors.New("the lock expired during the work")
	}
	return nil
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	fmt.Println(withLock(ctx, client, "report", time.Second, func() {
		fmt.Println("second copy:", withLock(ctx, client, "report", time.Second, func() {}))
	}))
	fmt.Println(withLock(ctx, client, "report", 50*time.Millisecond, func() { time.Sleep(200 * time.Millisecond) }))
}
```

```text
second copy: another copy is working
<nil>
the lock expired during the work
```

- `SetNX` sets a key only if it is absent, and at once with a lifetime: a crashed copy does not lock the work forever.
- A Lua script removes the lock: comparing and deleting is one action. Without the check someone else's lock could be deleted.
- In the second case the work took longer than the lifetime: the lock expired, and another copy could have started.

Such a lock saves work but does not guarantee uniqueness: a pause of the process or a change of the Redis master gives two owners. Where a double run spoils data, constraints in the database are needed or a number growing with every acquisition (a fencing token). PostgreSQL has `pg_advisory_lock`.

## A race between reading and changing

1. A reader missed and read the old price from the database.
2. Another request changed the database and deleted the key.
3. The reader wrote the old price into the cache.

The window is small but it exists; the lifetime limits the error. If it matters, keep the row version in the value and write with a script only if it is newer.

## Strategies

| Strategy | How | When |
|---|---|---|
| cache-aside | the program reads and resets itself | by default |
| write-through | writing into the database and the cache at once | it is read right after a write |
| write-behind | first the cache, the database later | counters, a loss is acceptable |
| refresh ahead | recomputing before expiry | expensive popular keys |

## Client settings

| A `redis.Options` field | Default |
|---|---|
| `PoolSize` | 10 per available processor |
| `DialTimeout` | 5 s |
| `ReadTimeout`, `WriteTimeout` | 3 s |
| `MaxRetries` | 3 |

`redis.NewUniversalClient` chooses an ordinary server, Sentinel or Cluster by the settings. In a cluster commands with several keys need a common tag: `cart:{anna}:items`.

## Gotchas

- "There is no such tea" is cached too, for a short time: otherwise requests with made-up numbers hit the database.
- A large value (megabytes) delays everybody: Redis runs commands one by one.
- Without `maxmemory` and an eviction rule Redis takes all the memory; for a cache use `allkeys-lru` or `allkeys-lfu`.
- A cache and a task queue in one Redis disturb each other: eviction deletes tasks.
- A stranger sees personal data in a common key: put the user number into the key.
- The hit ratio is the main metric: below a half a cache is hardly needed.

## Interview questions

<details>
<summary>What is cache-aside?</summary>


The program reads the cache, on a miss the database, and writes the answer itself.


</details>

<details>
<summary>Why is a key deleted and not updated?</summary>


Parallel writes may arrive in reverse order.


</details>

<details>
<summary>What comes first: the database or the cache?</summary>


The database. Otherwise on a database error the cache is already changed or filled with the old value again.


</details>

<details>
<summary>How do you fight a stampede?</summary>


`singleflight`, a random lifetime, refresh ahead, a lock.


</details>

<details>
<summary>What if Redis is down?</summary>


Short deadlines, a circuit breaker, reading from the database with a load limit.


</details>

<details>
<summary>Is a `SET NX` lock reliable?</summary>


For saving work, yes; for the correctness of data, no.


</details>

<details>
<summary>How does a pipeline differ from a transaction?</summary>


It saves trips but does not protect from someone else's commands between yours.


</details>

<details>
<summary>What is a Lua script for?</summary>


Several actions are performed indivisibly.


</details>

<details>
<summary>How do you choose a lifetime?</summary>


By how long an outdated value is tolerable for a user.


</details>

<details>
<summary>What must not be cached?</summary>


What irreversible decisions are based on: stock, a balance, rights.


</details>

## Code review checklist

- A key has a lifetime and a format version.
- The program works without Redis, the deadlines are short.
- A change resets all related keys.
- Personal data does not get into a common key.
- The hit ratio is known.

## Related materials

- [Caching in Redis](../../../redis/modules/05-caching/overview.en.md)
- [Redis and caching in Rust](../../../rust-databases/modules/10-redis-and-caching/overview.en.md)
- [Reliability of web applications](../../../go-web/modules/11-reliability/overview.en.md)

## Sources

- [Redis: distributed locks](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
- [go-redis: Options](https://pkg.go.dev/github.com/redis/go-redis/v9#Options)
- [How to do distributed locking](https://martin.kleppmann.com/2016/02/08/how-to-do-distributed-locking.html)
