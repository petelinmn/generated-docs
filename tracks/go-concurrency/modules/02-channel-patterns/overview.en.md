---
title: "02 · Channel patterns"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 02-channel-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Channel patterns

🌐 [Русский](overview.ru.md) · **English**

> A channel passes a value and the right to it. Closing a channel is the message "there will be no more", and it is sent by the one who writes.

## In brief

The module is about techniques of working with channels: who closes, how to wait for several events at once, why a buffer is needed and what a `nil` channel is good for.

## Key ideas

- An unbuffered channel is a meeting: the sender waits for a reader.
- A channel is closed by the sender, and only once.
- `for range` reads until the closing.
- `select` waits for the first ready event; with `default` it does not wait at all.
- A direction in the type (`<-chan`, `chan<-`) protects from mistakes.

## Minimal example

```go
package main

import "fmt"

func main() {
	orders := make(chan string)
	go func() {
		defer close(orders) // "there will be no more"
		orders <- "tea"
		orders <- "cup"
	}()
	for order := range orders {
		fmt.Println("packing", order)
	}
}
```

```text
packing tea
packing cup
```

## When to use it and when not

| Task | Tool |
|---|---|
| pass a value to another goroutine | a channel |
| a "stop" signal for many | closing a channel, `context` |
| a counter or a shared map | a mutex, an atomic |
| wait for a group without a result | `sync.WaitGroup` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | directions, closing, `select`, a buffer |
| [2. Advanced](advanced.en.md) | a `nil` channel, several senders, priority, merging |
| [3. Expert](expert.en.md) | a table of behavior, the structure of a channel, techniques, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 02-channel-patterns level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 02-channel-patterns level 6` |

## Related materials

- [01 · The goroutine lifecycle](../01-goroutine-lifecycle/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)
