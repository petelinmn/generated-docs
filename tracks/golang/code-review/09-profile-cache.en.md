---
title: "09 · A profile cache"
lang: en
track: golang
kind: code-review
doc: task
slug: 09-profile-cache
part: 3
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 09 · A profile cache 🔴

🌐 [Русский](09-profile-cache.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A cache in front of a slow storage. Requirements:

- Safe for concurrent use.
- A key is loaded once, even if requested concurrently.
- A slow load of one key does not delay access to others.
- An error is not cached.
- `Len` returns the number of entries.

## Code

`profilecache.go`:

```go
package profilecache

import "sync"

type Cache struct {
	mu    sync.Mutex
	items map[string]string
	load  func(string) (string, error)
}

func New(load func(string) (string, error)) *Cache {
	return &Cache{items: map[string]string{}, load: load}
}

func (c *Cache) Get(key string) (string, error) {
	c.mu.Lock()
	value, ok := c.items[key]
	c.mu.Unlock()
	if ok {
		return value, nil
	}

	value, err := c.load(key)

	c.mu.Lock()
	c.items[key] = value
	c.mu.Unlock()
	return value, err
}

func (c Cache) Len() int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return len(c.items)
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 1 blocker and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 23 · important · concurrent misses each load**

The lock is released between the check and the store, so all waiters see an empty cache. Holding the shared mutex during the load is not an option: it stops other keys. Use a per-key entry with `sync.Once` (or `singleflight`).

**PR comment:** "A stampede: use a per-key `sync.Once`"

</details>

<details><summary>Problem 2</summary>

**Line 26 · blocker · an error is cached as an empty value**

The value is stored before `err` is checked. Later calls get `""` and `nil`: the profile is "empty" for ever. Store only when `err == nil`.

**PR comment:** "Blocker: a failure becomes an empty profile"

</details>

<details><summary>Problem 3</summary>

**Line 31 · important · a value receiver copies the mutex**

A copy of the mutex is locked, so it gives no protection against concurrent map writes. `go vet` reports it. Use a pointer receiver: `(c *Cache)`.

**PR comment:** "`go vet`: passes lock by value, use `*Cache`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 17.** Reading the map under the mutex and releasing it at once is safe in itself: strings are immutable, so the value obtained cannot change. The problem is what happens afterwards.

</details>

<details><summary>Comments that do not count</summary>

The cache is unlimited in size and time. `load` receives no `context`. A `sync.RWMutex` would allow parallel reads, but only after measuring.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/profilecache/profilecache.go](code/fixed/profilecache/profilecache.go), [code/tests/profilecache/profilecache_test.go](code/tests/profilecache/profilecache_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/profilecache
```

</details>

<details><summary>Related materials</summary>

- [10 · Synchronization and context](../modules/10-synchronization-and-context/overview.en.md)
- [16 · Scheduler and memory model](../modules/16-scheduler-and-memory-model/overview.en.md)

</details>

<details><summary>Sources</summary>

- [sync.Once](https://pkg.go.dev/sync#Once)
- [sync.Mutex](https://pkg.go.dev/sync#Mutex)
- [go vet: copylocks](https://pkg.go.dev/golang.org/x/tools/go/analysis/passes/copylock)

</details>
