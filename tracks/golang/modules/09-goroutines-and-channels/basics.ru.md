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
updated: 2026-12-24
---

# 09 · Горутины и каналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

До сих пор программа выполняла шаги по очереди. Если нужно одновременно обслуживать много клиентов или ждать несколько внешних ответов, шаги должны идти параллельно. В [модуле 08](../08-generics-and-iterators/basics.ru.md) итераторы были ленивыми и однопоточными; здесь код запускается в нескольких потоках исполнения. К концу модуля читатель умеет:

- запускать горутины (`go f()`) и дожидаться их через `sync.WaitGroup`;
- передавать данные через каналы, закрывать их и читать `for range`;
- отличать небуферизованный канал от буферизованного и применять `select`;
- распознавать взаимную блокировку и правило «закрывает отправитель».

## Модель: цех с конвейерной лентой

**Горутина (goroutine)** — функция, которая выполняется независимо; её запуск стоит дёшево (тысячи горутин — обычное дело), а планирует их среда выполнения Go на небольшом числе потоков операционной системы. **Канал (channel)** — типизированная труба, через которую горутины передают значения. Аналогия: цех, в котором работники не берут инструменты друг у друга, а передают заготовки по конвейерной ленте. **Небуферизованный** канал — лента без запаса: передатчик ждёт, пока приёмник заберёт значение. **Буферизованный** канал вмещает `cap` значений без ожидания. Девиз: «не делите память через общие переменные, делитесь ею через передачу по каналам».

```mermaid
flowchart LR
  P["producer"] -->|"jobs"| W1["worker 1"]
  P -->|"jobs"| W2["worker 2"]
  P -->|"jobs"| W3["worker 3"]
  W1 -->|"results"| C["collector"]
  W2 -->|"results"| C
  W3 -->|"results"| C
```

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
delivered a
processed a
delivered b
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

## Сценарий: пул работников и тайм-аут

Типичная схема: один производитель раздаёт задания, несколько работников обрабатывают их параллельно, результаты собираются в одном месте. В конце `select` ждёт ответа не дольше 50 мс.

```go
package main

import (
	"fmt"
	"slices"
	"sync"
	"time"
)

type result struct{ job, square int }

func main() {
	jobs := make(chan int)
	results := make(chan result)

	var wg sync.WaitGroup
	for range 3 { // three workers read from one channel
		wg.Go(func() {
			for j := range jobs {
				results <- result{j, j * j}
			}
		})
	}

	go func() { // the producer owns and closes jobs
		for j := 1; j <= 6; j++ {
			jobs <- j
		}
		close(jobs)
	}()

	go func() { // close results once every worker is done
		wg.Wait()
		close(results)
	}()

	var all []result
	for r := range results {
		all = append(all, r)
	}
	slices.SortFunc(all, func(a, b result) int { return a.job - b.job })
	fmt.Println(all)

	slow := make(chan int)
	select {
	case v := <-slow:
		fmt.Println("got", v)
	case <-time.After(50 * time.Millisecond):
		fmt.Println("timeout")
	}
}
```

```text
[{1 1} {2 4} {3 9} {4 16} {5 25} {6 36}]
timeout
```

### Разбор

- Три работника читают из одного канала `jobs`: каждое задание достаётся ровно одному. Какой работник возьмёт какое, заранее неизвестно, поэтому результаты перед выводом сортируются: порядок их поступления не определён.
- Канал закрывает тот, кто в него пишет: производитель закрывает `jobs`, и циклы `for j := range jobs` у работников завершаются. Канал `results` закрывается отдельной горутиной после `wg.Wait()`, когда все работники закончили; иначе главный цикл ждал бы вечно (взаимная блокировка).
- `select` выбирает готовую ветку: в `slow` никто не пишет, поэтому через 50 мс срабатывает `time.After` и печатается `timeout`.
- Каналы передают данные и одновременно синхронизируют горутины: общих переменных без блокировок нет.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| много независимых задач (запросы, файлы) | горутины и `WaitGroup` | последовательный цикл |
| передача результатов между этапами | канал | общая переменная без защиты |
| ограничить число параллельных работ | пул из N работников | горутина на каждое задание без лимита |
| ждать первое из нескольких событий | `select` с `time.After` или контекстом | блокирующее чтение одного канала |
| защита общего состояния без передачи данных | `sync.Mutex` ([модуль 10](../10-synchronization-and-context/basics.ru.md)) | канал (избыточно) |

Сравнение с аналогами: Горутины легче потоков [C#](../../../csharp/modules/18-concurrency/overview.ru.md), а код без `async/await` выглядит как обычный последовательный ([C# async/await](../../../csharp/modules/10-async-await/overview.ru.md)). В отличие от [asyncio](../../../python/modules/14-asyncio/overview.ru.md), горутины используют все ядра. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если запустить `ch := make(chan int); ch <- 1` в `main` без приёмника?
2. Что выведет чтение из закрытого канала `v, ok := <-ch` для `chan string`?
3. Что печатает `len(ch), cap(ch)` для `make(chan int, 2)` после одной отправки?

<details>
<summary>Ответы</summary>

1. Программа завершится с `fatal error: all goroutines are asleep - deadlock!`: отправка в небуферизованный канал ждёт приёмника, а других горутин нет (вывод в разделе про взаимную блокировку).
2. `"" false`: закрытый канал сразу отдаёт нулевое значение, а `ok` равно `false`.
3. `1 2`: в буфере одно значение при ёмкости 2; отправка не блокируется.

</details>

## Итоги

- `go f()` запускает горутину; когда `main` возвращается, программа завершается вместе со всеми горутинами.
- `sync.WaitGroup` (в Go 1.25+ `wg.Go`) дожидается завершения набора горутин.
- Канал передаёт значения и синхронизирует: отправка в небуферизованный канал ждёт приёмника, буферизованный вмещает `cap` значений.
- Канал закрывает отправитель; `for range` по каналу завершается после закрытия, чтение из закрытого даёт нулевое значение и `false`.
- `select` выбирает готовую операцию, с `default` не блокируется, а с `time.After` задаёт тайм-аут; если все горутины заблокированы, среда сообщает о взаимной блокировке.

**Дальше:** как защищать общие данные и отменять работу — `Mutex`, `Once`, атомарные операции и `context` — в [модуле 10](../10-synchronization-and-context/basics.ru.md).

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
