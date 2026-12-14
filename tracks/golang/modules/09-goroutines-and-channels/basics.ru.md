---
title: "09 · Горутины и каналы: базовая теория"
lang: ru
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

# 09 · Горутины и каналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Запуск горутин и каналы.

## Горутины и ожидание

`go f()` запускает функцию конкурентно. Когда `main` возвращается, программа завершается вместе со всеми горутинами.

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

## Каналы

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

## Буфер

Буферизованный канал принимает `cap` значений без получателя.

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

## Взаимная блокировка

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

Runtime замечает это только когда заблокированы **все** горутины. Если хоть одна жива (например, HTTP-сервер), зависшие останутся незамеченными.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [Go statements](https://go.dev/ref/spec#Go_statements)
- [Channel types](https://go.dev/ref/spec#Channel_types)
- [Select statements](https://go.dev/ref/spec#Select_statements)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Share memory by communicating](https://go.dev/blog/codelab-share)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
