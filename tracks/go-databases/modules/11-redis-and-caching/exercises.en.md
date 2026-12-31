---
title: "Exercises: 11 · Redis and caching"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Redis and caching

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A common rate limiter

**Task:** no more than three requests per client in a window, the count is common for all copies of the program.

<details>
<summary>Hint</summary>


`INCR` and `PEXPIRE` in one script: otherwise a program that crashed between them leaves an eternal counter.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

var hit = redis.NewScript(`
local count = redis.call("INCR", KEYS[1])
if count == 1 then
	redis.call("PEXPIRE", KEYS[1], ARGV[1])
end
return count`)

func allow(ctx context.Context, client *redis.Client, who string, limit int, window time.Duration) (bool, error) {
	count, err := hit.Run(ctx, client, []string{"limit:" + who}, window.Milliseconds()).Int()
	if err != nil {
		return true, err // the limiter must not stop the shop
	}
	return count <= limit, nil
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	for range 4 {
		ok, err := allow(ctx, client, "anna", 3, 200*time.Millisecond)
		fmt.Print(ok, " ", err, "; ")
	}
	time.Sleep(300 * time.Millisecond)
	fmt.Println(allow(ctx, client, "anna", 3, 200*time.Millisecond))
}
```

```text
true <nil>; true <nil>; true <nil>; false <nil>; true <nil>
```

A double burst is possible at the border of windows; a sliding window on a [sorted set](../../../redis/modules/04-sorted-sets/overview.en.md) is more precise.


</details>

## 2. Remember absence

**Task:** change `Catalogue.Tea` so that a request for a non-existent tea does not reach the database every time.

<details>
<summary>Solution</summary>


On `ErrNoTea` write a special value, for example an empty string, with a lifetime of 30 seconds. On reading an empty value return `ErrNoTea` at once. Creating a tea deletes this key. The lifetime is short: otherwise a search through numbers fills the memory.


</details>

## 3. Reset related keys

**Task:** the price of a tea is visible in its card, in a category list and on the main page. How do you reset everything at once?

<details>
<summary>Solution</summary>


Keep a version number of the catalogue: the key `catalogue:version`, and build all other keys with it: `list:v17:green`. A change does `INCR`, and nobody reads the old keys any more, they expire themselves. The price is one extra read and a reset of the whole catalogue. For rare changes this is simpler than a list of dependencies.


</details>
