---
title: "09 · Goroutines and channels: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 09 · Goroutines and channels: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Starting goroutines and channels.

## Goroutines and waiting

`go f()` runs a function concurrently. When `main` returns, the program ends along with every goroutine.

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	results := make([]int, 5) // each goroutine writes its own element

	for i := range 5 {
		wg.Go(func() { // Go 1.25+: Add, go and Done in one call
			results[i] = i * i
		})
	}
	wg.Wait()
	fmt.Println(results)
}
```

```text
[0 1 4 9 16]
```

## Channels

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	messages := make(chan string) // unbuffered: send waits for a receiver
	go func() {
		defer close(messages)
		for _, m := range []string{"a", "b"} {
			messages <- m
			fmt.Println("delivered", m)
		}
	}()
	for m := range messages { // ends when the channel is closed
		time.Sleep(10 * time.Millisecond)
		fmt.Println("processed", m)
	}

	v, ok := <-messages // a closed channel yields the zero value at once
	fmt.Printf("%q %t\n", v, ok)
}
```

```text
processed a
processed b
"" false
```

## Buffering

A buffered channel accepts `cap` values without a receiver.

```go
package main

import "fmt"

func main() {
	ch := make(chan int, 2)
	ch <- 1
	ch <- 2
	fmt.Println(len(ch), cap(ch))

	select {
	case ch <- 3:
		fmt.Println("sent")
	default:
		fmt.Println("buffer full: would block")
	}
	close(ch)
	for v := range ch { // buffered values survive closing
		fmt.Println(v)
	}
}
```

```text
2 2
buffer full: would block
1
2
```

## Deadlock

```go
package main

import "fmt"

func main() {
	ch := make(chan int)
	ch <- 1 // nobody will ever receive
	fmt.Println(<-ch)
}
```

```text
fatal error: all goroutines are asleep - deadlock!
goroutine 1 [chan send]:
exit status 2
```

The runtime notices only when **all** goroutines are blocked. If even one is alive (an HTTP server, say), stuck ones go unnoticed.

## Related materials

- [Advanced theory](advanced.en.md)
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
