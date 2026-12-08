---
title: "09 · Goroutines and channels: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 09 · Goroutines and channels: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Channel axioms and limits.

## Behaviour table

| Operation | `nil` channel | Open | Closed |
|---|---|---|---|
| send | blocks forever | waits for a receiver or room | panic |
| receive | blocks forever | waits for a value | buffer remainder, then zero value |
| `close` | panic | closes | panic |

```go
package main

import "fmt"

func try(name string, f func()) {
	defer func() { fmt.Println(name+":", recover()) }()
	f()
}

func main() {
	ch := make(chan int)
	close(ch)
	try("send", func() { ch <- 1 })
	try("close again", func() { close(ch) })
	try("close nil", func() { var n chan int; close(n) })
}
```

```text
send: send on closed channel
close again: close of closed channel
close nil: close of nil channel
```

Closing signals "no more values", it does not free a resource: the GC collects an unclosed channel. With several senders, whoever waited for them all closes it, or nobody does.

## Random choice in select

```go
package main

import "fmt"

func main() {
	a, b := make(chan int, 1000), make(chan int, 1000)
	for range 1000 {
		a <- 1
		b <- 1
	}
	countA, countB := 0, 0
	for range 1000 {
		select {
		case <-a:
			countA++
		case <-b:
			countB++
		}
	}
	// Both were always ready: select picks one at random.
	fmt.Println("both chosen:", countA > 300 && countB > 300)
}
```

```text
both chosen: true
```

Branches have no priority. If one is needed, check the important channel first with a separate `select` with `default`.

## A map race

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()
	m := map[int]int{}
	for range 4 {
		go func() {
			for i := 0; ; i++ {
				m[i%100] = i
			}
		}()
	}
	time.Sleep(time.Second)
}
```

```text
fatal error: concurrent map writes
```

This is not a panic: `recover` does not help and the process ends. Protect a `map` with a mutex, or use `sync.Map` where justified.

## Channels or mutexes

"Do not communicate by sharing memory; share memory by communicating" is a guideline, not a law. Channels are good for transferring ownership and coordinating stages; a mutex is simpler and faster for guarding a field or a cache. Since Go 1.23 timers and tickers are collected without calling `Stop`, and since Go 1.27 `time` channels are always unbuffered.

> ⚠️ Check: Collection of unstopped timers and `time` channel behaviour come from the release notes and were not checked here.

## Interview questions

<details><summary>1. What happens to goroutines when `main` returns?</summary>

The program ends with them.

→ [basics](basics.en.md#goroutines-and-waiting)

</details>

<details><summary>2. What does receiving from a closed channel give?</summary>

The zero value and `ok == false`.

→ [basics](basics.en.md#channels)

</details>

<details><summary>3. When does a send to a buffered channel block?</summary>

When the buffer is full.

→ [basics](basics.en.md#buffering)

</details>

<details><summary>4. What does a `nil` channel do in `select`?</summary>

Its branch is never chosen.

→ [advanced](advanced.en.md#select)

</details>

<details><summary>5. Who closes a channel?</summary>

The sender.

→ [advanced](advanced.en.md#a-worker-pool)

</details>

<details><summary>6. What is a goroutine leak?</summary>

A goroutine that will never finish.

→ [advanced](advanced.en.md#goroutine-leaks)

</details>

<details><summary>7. Sending on a closed channel?</summary>

A panic.

→ [expert](expert.en.md#behaviour-table)

</details>

<details><summary>8. Which ready `select` branch is chosen?</summary>

A random one.

→ [expert](expert.en.md#random-choice-in-select)

</details>

<details><summary>9. Does `recover` help with concurrent map writes?</summary>

No.

→ [expert](expert.en.md#a-map-race)

</details>

<details><summary>10. When is a mutex better than a channel?</summary>

For guarding state.

→ [expert](expert.en.md#channels-or-mutexes)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [Python asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Go statements](https://go.dev/ref/spec#Go_statements)
- [Channel types](https://go.dev/ref/spec#Channel_types)
- [Select statements](https://go.dev/ref/spec#Select_statements)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Share memory by communicating](https://go.dev/blog/codelab-share)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
