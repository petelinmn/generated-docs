---
title: "Exercises: 02 · Channel patterns"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Channel patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A countdown

**Task:** `countdown(n)` returns a channel of numbers from n to 1 and closes it.

<details>
<summary>Hint</summary>


Return `<-chan int`, close through `defer`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import "fmt"

func countdown(from int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for ; from > 0; from-- {
			out <- from
		}
	}()
	return out
}

func main() {
	for n := range countdown(3) {
		fmt.Print(n, " ")
	}
	fmt.Println("go")
}
```

```text
3 2 1 go
```


</details>

## 2. The fastest shop

**Task:** ask all shops at the same time and return the name of the first to answer; if nobody answered within 100 ms, "no answer". There must be no leaks.

<details>
<summary>Hint</summary>


A buffer by the number of shops and a `select` with `time.After`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"time"
)

func fastest(shops map[string]time.Duration) string {
	answers := make(chan string, len(shops))
	for name, delay := range shops {
		go func() {
			time.Sleep(delay)
			answers <- name
		}()
	}
	select {
	case name := <-answers:
		return name
	case <-time.After(100 * time.Millisecond):
		return "no answer"
	}
}

func main() {
	fmt.Println(fastest(map[string]time.Duration{"near": 5 * time.Millisecond, "far": 50 * time.Millisecond}))
	fmt.Println(fastest(map[string]time.Duration{"closed": time.Second}))
}
```

```text
near
no answer
```


</details>

## 3. Merging any number of channels

**Task:** a generic `mergeAll(inputs...)` joins channels into one and closes it when all are over.

<details>
<summary>Hint</summary>


A goroutine per input, a `WaitGroup` and a separate goroutine for `close`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"slices"
	"sync"
)

func mergeAll[T any](inputs ...<-chan T) <-chan T {
	out := make(chan T)
	var wg sync.WaitGroup
	for _, input := range inputs {
		wg.Go(func() {
			for value := range input {
				out <- value
			}
		})
	}
	go func() { wg.Wait(); close(out) }()
	return out
}

func from(values ...string) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for _, value := range values {
			out <- value
		}
	}()
	return out
}

func main() {
	all := []string{}
	for value := range mergeAll(from("tea", "cup"), from("pot"), from()) {
		all = append(all, value)
	}
	slices.Sort(all)
	fmt.Println(all)
}
```

```text
[cup pot tea]
```


</details>

## 4. A pause before a search

**Task:** `debounce(in, quiet)` passes the last value only when the input has become quiet.

<details>
<summary>Hint</summary>


The timer is `nil` while there is nothing to send; a new value replaces the timer.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"time"
)

// debounce passes the last value when the input has been quiet for a while.
func debounce[T any](in <-chan T, quiet time.Duration) <-chan T {
	out := make(chan T)
	go func() {
		defer close(out)
		var last T
		var timer <-chan time.Time
		for {
			select {
			case value, ok := <-in:
				if !ok {
					if timer != nil {
						out <- last
					}
					return
				}
				last, timer = value, time.After(quiet)
			case <-timer:
				out <- last
				timer = nil
			}
		}
	}()
	return out
}

func main() {
	typed := make(chan string)
	go func() {
		defer close(typed)
		for _, text := range []string{"t", "te", "tea"} {
			typed <- text
		}
		time.Sleep(50 * time.Millisecond)
		typed <- "cup"
	}()
	for query := range debounce(typed, 20*time.Millisecond) {
		fmt.Println("search:", query)
	}
}
```

```text
search: tea
search: cup
```


</details>
