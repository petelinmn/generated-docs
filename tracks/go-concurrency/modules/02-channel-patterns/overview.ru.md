---
title: "02 · Паттерны каналов"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 02-channel-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Паттерны каналов

🌐 **Русский** · [English](overview.en.md)

> Канал передаёт значение и вместе с ним право на него. Закрытие канала — сообщение «больше не будет», и отправляет его тот, кто пишет.

## Коротко

Модуль о приёмах работы с каналами: кто закрывает, как ждать сразу нескольких событий, зачем нужен буфер и чем полезен `nil`-канал.

## Ключевые идеи

- Небуферизованный канал — встреча: отправитель ждёт читателя.
- Закрывает канал отправитель, и только один раз.
- `for range` читает до закрытия.
- `select` ждёт первое готовое событие; с `default` не ждёт вовсе.
- Направление в типе (`<-chan`, `chan<-`) защищает от ошибок.

## Минимальный пример

```go
package main

import "fmt"

func main() {
	orders := make(chan string)
	go func() {
		defer close(orders) // "there will be no more"
		orders <- "tea"
		orders <- "cup"
	}()
	for order := range orders {
		fmt.Println("packing", order)
	}
}
```

```text
packing tea
packing cup
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| передать значение другой горутине | канал |
| сигнал «стоп» для многих | закрытие канала, `context` |
| счётчик или общая карта | мьютекс, атомик |
| ждать группу без результата | `sync.WaitGroup` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | направления, закрытие, `select`, буфер |
| [2. Продвинутая теория](advanced.ru.md) | `nil`-канал, несколько отправителей, приоритет, слияние |
| [3. Экспертная теория](expert.ru.md) | таблица поведения, устройство канала, приёмы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 02-channel-patterns level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 02-channel-patterns level 6` |

## Связанные материалы

- [01 · Жизненный цикл горутин](../01-goroutine-lifecycle/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
