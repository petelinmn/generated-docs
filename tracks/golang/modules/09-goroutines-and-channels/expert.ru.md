---
title: "09 · Горутины и каналы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 09-goroutines-and-channels
part: 2
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 09 · Горутины и каналы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Таблица поведения

| Операция | `nil` канал | Открытый | Закрытый |
|---|---|---|---|
| отправка | блокирует навсегда | ждёт получателя или места | паника |
| получение | блокирует навсегда | ждёт значения | остаток буфера, затем нулевое значение |
| `close` | паника | закрывает | паника |

```go
package main

import "fmt"

func try(name string, f func()) {
	defer func() { fmt.Println(name+":", recover()) }()
	f()
}

func main() {
	ch := make(chan int)
	close(ch)
	try("send", func() { ch <- 1 })
	try("close again", func() { close(ch) })
	try("close nil", func() { var n chan int; close(n) })
}
```

```text
send: send on closed channel
close again: close of closed channel
close nil: close of nil channel
```

Закрытие — сигнал «значений больше не будет», а не освобождение ресурса: незакрытый канал соберёт GC. Когда отправителей несколько, закрывает тот, кто дождался их всех, или не закрывает никто.

## Случайный выбор в select

```go
package main

import "fmt"

func main() {
	a, b := make(chan int, 1000), make(chan int, 1000)
	for range 1000 {
		a <- 1
		b <- 1
	}
	countA, countB := 0, 0
	for range 1000 {
		select {
		case <-a:
			countA++
		case <-b:
			countB++
		}
	}
	// Both were always ready: select picks one at random.
	fmt.Println("both chosen:", countA > 300 && countB > 300)
}
```

```text
both chosen: true
```

Приоритета веток нет. Если он нужен, сначала проверяют важный канал отдельным `select` с `default`.

## Гонка на map

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()
	m := map[int]int{}
	for range 4 {
		go func() {
			for i := 0; ; i++ {
				m[i%100] = i
			}
		}()
	}
	time.Sleep(time.Second)
}
```

```text
fatal error: concurrent map writes
```

Это не паника: `recover` не помогает, процесс завершается. Защищайте `map` мьютексом или используйте `sync.Map` там, где это оправдано.

## Каналы или мьютексы

«Не общайтесь через общую память, а делите память общением» — ориентир, а не закон. Каналы хороши для передачи владения и координации этапов; мьютекс проще и быстрее для защиты поля или кэша. Таймеры и тикеры с Go 1.23 собираются сборщиком мусора без вызова `Stop`, а каналы `time` с Go 1.27 всегда небуферизованные.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что происходит с горутинами при выходе из `main`?</summary>

Программа завершается вместе с ними.

→ [основы](basics.ru.md#горутины-и-ожидание)

</details>

<details><summary>2. Что даёт чтение из закрытого канала?</summary>

Нулевое значение и `ok == false`.

→ [основы](basics.ru.md#каналы)

</details>

<details><summary>3. Когда блокируется отправка в буферизованный канал?</summary>

Когда буфер полон.

→ [основы](basics.ru.md#буфер)

</details>

<details><summary>4. Что делает `nil`-канал в `select`?</summary>

Ветка никогда не выбирается.

→ [продвинутая](advanced.ru.md#select)

</details>

<details><summary>5. Кто закрывает канал?</summary>

Отправитель.

→ [продвинутая](advanced.ru.md#пул-воркеров)

</details>

<details><summary>6. Что такое утечка горутины?</summary>

Горутина, которая никогда не завершится.

→ [продвинутая](advanced.ru.md#утечки-горутин)

</details>

<details><summary>7. Отправка в закрытый канал?</summary>

Паника.

→ [эксперт](expert.ru.md#таблица-поведения)

</details>

<details><summary>8. Какая ветка `select` выбирается из готовых?</summary>

Случайная.

→ [эксперт](expert.ru.md#случайный-выбор-в-select)

</details>

<details><summary>9. Поможет ли `recover` при конкурентной записи в `map`?</summary>

Нет.

→ [эксперт](expert.ru.md#гонка-на-map)

</details>

<details><summary>10. Когда мьютекс лучше канала?</summary>

Для защиты состояния.

→ [эксперт](expert.ru.md#каналы-или-мьютексы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
