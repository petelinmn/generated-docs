---
title: "Exercises: 16 · Scheduler and memory model"
lang: en
track: golang
kind: module
doc: exercises
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Exercises: 16 · Scheduler and memory model

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Results in order

**Task:** start a goroutine per number and return the squares in the original order without a mutex.

**Expected result:** `[1 4 9 16]`.

<details><summary>Hint</summary>

Each writes to its own element of a preallocated slice.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	in := []int{1, 2, 3, 4}
	out := make([]int, len(in))
	var wg sync.WaitGroup
	for i, v := range in {
		wg.Go(func() { out[i] = v * v })
	}
	wg.Wait()
	fmt.Println(out)
}
```

```text
[1 4 9 16]
```

</details>

## 2. Taking turns

**Task:** two goroutines print `ping` and `pong` strictly alternating, three times each.

**Expected result:** Six lines.

<details><summary>Hint</summary>

Two unbuffered channels.

</details>

<details><summary>Solution</summary>

```go
package main

import "fmt"

func main() {
	ping, pong := make(chan struct{}), make(chan struct{})
	done := make(chan struct{})
	go func() {
		for range 3 {
			<-ping
			fmt.Println("ping")
			pong <- struct{}{}
		}
	}()
	go func() {
		defer close(done)
		for range 3 {
			ping <- struct{}{}
			<-pong
			fmt.Println("pong")
		}
	}()
	<-done
}
```

```text
ping
pong
ping
pong
ping
pong
```

</details>

## 3. A configuration snapshot

**Task:** readers get settings without locks; a writer replaces them whole.

**Expected result:** `v1`, then `v2`.

<details><summary>Hint</summary>

`atomic.Pointer`; never modify a published struct.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"sync/atomic"
)

type Settings struct{ Version string }

func main() {
	var current atomic.Pointer[Settings]
	current.Store(&Settings{Version: "v1"})
	old := current.Load()
	fmt.Println(old.Version)

	current.Store(&Settings{Version: "v2"})
	fmt.Println(current.Load().Version)
}
```

```text
v1
v2
```

</details>
