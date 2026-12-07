---
title: "Упражнения: 09 · Горутины и каналы"
lang: ru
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

# Упражнения: 09 · Горутины и каналы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сумма по частям

**Задача:** разделите срез 1…1000 на 4 части и посчитайте сумму параллельно.

**Ожидаемый результат:** `500500`.

<details><summary>Подсказка</summary>

`slices.Chunk`, отдельный элемент результата на горутину.

</details>

<details><summary>Решение</summary>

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

## 2. Первый ответ без утечки

**Задача:** опросите три «зеркала» с разной задержкой и верните первый ответ так, чтобы никто не завис.

**Ожидаемый результат:** `b`, затем `goroutines: 1`.

<details><summary>Подсказка</summary>

Канал с буфером на все ответы.

</details>

<details><summary>Решение</summary>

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

## 3. Слияние каналов

**Задача:** объедините несколько каналов в один и закройте его, когда все закончатся.

**Ожидаемый результат:** `[1 2 3 4]`.

<details><summary>Подсказка</summary>

`WaitGroup` и отдельная горутина с `close`.

</details>

<details><summary>Решение</summary>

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
