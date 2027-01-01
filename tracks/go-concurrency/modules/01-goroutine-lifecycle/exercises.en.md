---
title: "Exercises: 01 · The goroutine lifecycle"
lang: en
track: go-concurrency
kind: module
doc: exercises
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · The goroutine lifecycle

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A simultaneous transformation

**Task:** write `mapAll(items, fn)`, which applies a function to all elements at the same time and keeps the order.

<details>
<summary>Hint</summary>


A generic function, a slice of results of the same length.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"strings"
	"sync"
)

func mapAll[T, R any](items []T, fn func(T) R) []R {
	results := make([]R, len(items))
	var wg sync.WaitGroup
	for i, item := range items {
		wg.Go(func() { results[i] = fn(item) })
	}
	wg.Wait()
	return results
}

func main() {
	fmt.Println(mapAll([]string{"tea", "cup"}, strings.ToUpper))
}
```

```text
[TEA CUP]
```


</details>

## 2. A log in the background

**Task:** a log writes lines in a separate goroutine. `Close` writes everything accumulated, and it can be called twice.

<details>
<summary>Hint</summary>


`for range` over a channel ends after `close` and the last value; `sync.Once`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"sync"
)

type Logger struct {
	lines chan string
	wg    sync.WaitGroup
	once  sync.Once
}

func NewLogger() *Logger {
	l := &Logger{lines: make(chan string, 100)}
	l.wg.Go(func() {
		for line := range l.lines { // ends after close and the last line
			fmt.Println("log:", line)
		}
	})
	return l
}

func (l *Logger) Write(line string) { l.lines <- line }

func (l *Logger) Close() {
	l.once.Do(func() { close(l.lines) })
	l.wg.Wait()
}

func main() {
	logger := NewLogger()
	logger.Write("order 1")
	logger.Write("order 2")
	logger.Close()
	logger.Close() // the second call is harmless
	fmt.Println("nothing is lost")
}
```

```text
log: order 1
log: order 2
nothing is lost
```

`Write` after `Close` panics: this is a mistake of the caller, and it is worth documenting.


</details>

## 3. A time limit

**Task:** `timeout(limit, fn)` returns the result and a success flag and leaves no stuck goroutines.

<details>
<summary>Hint</summary>


A buffer for one value.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func timeout[T any](limit time.Duration, fn func() T) (T, bool) {
	result := make(chan T, 1) // the late answer does not block the goroutine
	go func() { result <- fn() }()
	select {
	case value := <-result:
		return value, true
	case <-time.After(limit):
		var zero T
		return zero, false
	}
}

func main() {
	before := runtime.NumGoroutine()
	slow := func() int { time.Sleep(50 * time.Millisecond); return 1 }
	fmt.Println(timeout(10*time.Millisecond, slow))
	fmt.Println(timeout(time.Second, slow))
	fmt.Println("leaks:", runtime.NumGoroutine()-before)
}
```

```text
0 false
1 true
leaks: 0
```

The function itself still works to the end. To interrupt it too, a context is needed.


</details>

## 4. A group with errors

**Task:** the type `Group` runs functions that return an error, collects all errors and turns a panic into an error.

<details>
<summary>Hint</summary>


A mutex for the slice of errors, `errors.Join`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"errors"
	"fmt"
	"sync"
)

// Group waits for its goroutines and remembers every error.
type Group struct {
	wg   sync.WaitGroup
	mu   sync.Mutex
	errs []error
}

func (g *Group) Go(fn func() error) {
	g.wg.Go(func() {
		defer func() {
			if value := recover(); value != nil {
				g.add(fmt.Errorf("panic: %v", value))
			}
		}()
		g.add(fn())
	})
}

func (g *Group) add(err error) {
	if err == nil {
		return
	}
	g.mu.Lock()
	defer g.mu.Unlock()
	g.errs = append(g.errs, err)
}

func (g *Group) Wait() error {
	g.wg.Wait()
	return errors.Join(g.errs...)
}

func main() {
	var group Group
	group.Go(func() error { return nil })
	group.Go(func() error { panic("bad order") })
	fmt.Println(group.Wait())
}
```

```text
panic: bad order
```


</details>
