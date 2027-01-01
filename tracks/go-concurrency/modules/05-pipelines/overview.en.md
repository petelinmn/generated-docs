---
title: "05 · Pipelines"
lang: en
track: go-concurrency
kind: module
doc: overview
slug: 05-pipelines
part: 2
levels: [1, 2, 3, 4]
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Pipelines

🌐 [Русский](overview.ru.md) · **English**

> A pipeline is several stages joined by channels. Every stage reads the input, does one thing, writes to the output and closes it.

## In brief

The module is about processing a stream of data in stages of different speed and stopping the whole chain correctly.

## Key ideas

- A stage is a function "a channel in, a channel out".
- Closing goes along the stream: the input ended, the stage closed its output.
- Cancellation goes against the stream: the context spreads it.
- A slow stage is fanned out to several goroutines, the outputs are merged.
- The speed of a pipeline equals the speed of the slowest stage.

## Minimal example

```go
package main

import "fmt"

func source(n int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for i := range n {
			out <- i + 1
		}
	}()
	return out
}

func double(in <-chan int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for price := range in {
			out <- price * 2
		}
	}()
	return out
}

func main() {
	for price := range double(source(3)) {
		fmt.Println(price)
	}
}
```

```text
2
4
6
```

## When to use it and when not

| Situation | Solution |
|---|---|
| the stream does not fit in memory | a pipeline |
| the stages wait for different resources | a pipeline with different numbers of goroutines |
| one independent operation over a list | [a pool or errgroup](../04-worker-pools/overview.en.md) |
| only computing over a short list | an ordinary loop |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | stages made of channels, fan-out and fan-in |
| [2. Advanced](advanced.en.md) | errors and cancellation, the order of results, batches |
| [3. Expert](expert.en.md) | throughput, generic stages, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-concurrency 05-pipelines level 5` |
| 6. Tests | not created yet — `/learn go-concurrency 05-pipelines level 6` |

## Related materials

- [04 · Worker pools and bounded parallelism](../04-worker-pools/overview.en.md)
- [02 · Channel patterns](../02-channel-patterns/overview.en.md)
- [Go: generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)
