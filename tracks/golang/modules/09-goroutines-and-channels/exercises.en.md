---
title: "Exercises: 09 · Goroutines and channels"
lang: en
track: golang
kind: module
doc: exercises
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 09 · Goroutines and channels

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Summing in parts

**Task:** split 1…1000 into 4 parts and sum them in parallel.

**Expected result:** `500500`.

<details><summary>Hint</summary>

`slices.Chunk`, one result slot per goroutine.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
	"sync"
)

func main() {
	data := make([]int, 1000)
	for i := range data {
		data[i] = i + 1
	}
	chunks := slices.Collect(slices.Chunk(data, 250))
	sums := make([]int, len(chunks))
	var wg sync.WaitGroup
	for i, chunk := range chunks {
		wg.Go(func() {
			for _, v := range chunk {
				sums[i] += v
			}
		})
	}
	wg.Wait()
	total := 0
	for _, s := range sums {
		total += s
	}
	fmt.Println(total)
}
```

```text
500500
```

</details>

## 2. First answer without a leak

**Task:** query three "mirrors" with different delays and return the first answer so that nobody hangs.

**Expected result:** `b`, then `goroutines: 1`.

<details><summary>Hint</summary>

A channel buffered for all answers.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func fastest(mirrors map[string]time.Duration) string {
	results := make(chan string, len(mirrors)) // no sender ever blocks
	for name, delay := range mirrors {
		go func() {
			time.Sleep(delay)
			results <- name
		}()
	}
	return <-results
}

func main() {
	fmt.Println(fastest(map[string]time.Duration{
		"a": 60 * time.Millisecond, "b": 10 * time.Millisecond, "c": 40 * time.Millisecond,
	}))
	time.Sleep(100 * time.Millisecond)
	fmt.Println("goroutines:", runtime.NumGoroutine())
}
```

```text
b
goroutines: 1
```

</details>

## 3. Fan-in

**Task:** merge several channels into one and close it when all are done.

**Expected result:** `[1 2 3 4]`.

<details><summary>Hint</summary>

A `WaitGroup` and a separate goroutine that calls `close`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"slices"
	"sync"
)

func merge(inputs ...<-chan int) <-chan int {
	out := make(chan int)
	var wg sync.WaitGroup
	for _, in := range inputs {
		wg.Go(func() {
			for v := range in {
				out <- v
			}
		})
	}
	go func() {
		wg.Wait()
		close(out)
	}()
	return out
}

func source(values ...int) <-chan int {
	ch := make(chan int, len(values))
	for _, v := range values {
		ch <- v
	}
	close(ch)
	return ch
}

func main() {
	var all []int
	for v := range merge(source(3, 1), source(4, 2)) {
		all = append(all, v)
	}
	slices.Sort(all)
	fmt.Println(all)
}
```

```text
[1 2 3 4]
```

</details>
