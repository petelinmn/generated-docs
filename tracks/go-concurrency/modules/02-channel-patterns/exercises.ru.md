---
title: "Упражнения: 02 · Паттерны каналов"
lang: ru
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

# Упражнения: 02 · Паттерны каналов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Обратный отсчёт

**Задача:** `countdown(n)` возвращает канал чисел от n до 1 и закрывает его.

<details>
<summary>Подсказка</summary>


Возвращайте `<-chan int`, закрывайте через `defer`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Самый быстрый магазин

**Задача:** спросите все магазины одновременно и верните имя ответившего первым; если за 100 мс никто не ответил — «no answer». Утечек быть не должно.

<details>
<summary>Подсказка</summary>


Буфер по числу магазинов и `select` с `time.After`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Слияние любого числа каналов

**Задача:** обобщённая `mergeAll(inputs...)` объединяет каналы в один и закрывает его, когда закончились все.

<details>
<summary>Подсказка</summary>


По горутине на вход, `WaitGroup` и отдельная горутина для `close`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Пауза перед поиском

**Задача:** `debounce(in, quiet)` пропускает последнее значение, только когда ввод затих.

<details>
<summary>Подсказка</summary>


Таймер `nil`, пока нечего отправлять; новое значение заменяет таймер.


</details>

<details>
<summary>Решение</summary>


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
