---
title: "Упражнения: 01 · Жизненный цикл горутин"
lang: ru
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

# Упражнения: 01 · Жизненный цикл горутин

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Одновременное преобразование

**Задача:** напишите `mapAll(items, fn)`, которая применяет функцию ко всем элементам одновременно и сохраняет порядок.

<details>
<summary>Подсказка</summary>


Обобщённая функция, срез результатов той же длины.


</details>

<details>
<summary>Решение</summary>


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

## 2. Журнал в фоне

**Задача:** журнал пишет строки в отдельной горутине. `Close` дописывает всё накопленное, и его можно вызвать дважды.

<details>
<summary>Подсказка</summary>


`for range` по каналу заканчивается после `close` и последнего значения; `sync.Once`.


</details>

<details>
<summary>Решение</summary>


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

`Write` после `Close` вызовет панику: это ошибка вызывающего, её стоит описать в документации.


</details>

## 3. Ограничение по времени

**Задача:** `timeout(limit, fn)` возвращает результат и признак успеха и не оставляет застрявших горутин.

<details>
<summary>Подсказка</summary>


Буфер на одно значение.


</details>

<details>
<summary>Решение</summary>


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

Сама функция всё равно дорабатывает до конца. Чтобы прервать и её, нужен контекст.


</details>

## 4. Группа с ошибками

**Задача:** тип `Group` запускает функции, возвращающие ошибку, собирает все ошибки и превращает панику в ошибку.

<details>
<summary>Подсказка</summary>


Мьютекс на срез ошибок, `errors.Join`.


</details>

<details>
<summary>Решение</summary>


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
