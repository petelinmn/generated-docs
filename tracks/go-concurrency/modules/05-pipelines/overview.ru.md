---
title: "05 · Конвейеры"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 05-pipelines
part: 2
levels: [1, 2, 3, 4]
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Конвейеры

🌐 **Русский** · [English](overview.en.md)

> Конвейер — несколько этапов, соединённых каналами. Каждый этап читает вход, делает одно дело, пишет в выход и закрывает его.

## Коротко

Модуль о том, как обработать поток данных по этапам с разной скоростью и корректно остановить всю цепочку.

## Ключевые идеи

- Этап — функция «канал на входе, канал на выходе».
- Закрытие идёт вдоль потока: вход кончился — этап закрыл свой выход.
- Отмена идёт против потока: её разносит контекст.
- Медленный этап разветвляют на несколько горутин, выходы сливают.
- Скорость конвейера равна скорости самого медленного этапа.

## Минимальный пример

```go
package main

import "fmt"

func source(n int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for i := range n {
			out <- i + 1
		}
	}()
	return out
}

func double(in <-chan int) <-chan int {
	out := make(chan int)
	go func() {
		defer close(out)
		for price := range in {
			out <- price * 2
		}
	}()
	return out
}

func main() {
	for price := range double(source(3)) {
		fmt.Println(price)
	}
}
```

```text
2
4
6
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| поток не помещается в память | конвейер |
| этапы ждут разные ресурсы | конвейер с разным числом горутин |
| одна независимая операция над списком | [пул или errgroup](../04-worker-pools/overview.ru.md) |
| только вычисления над коротким списком | обычный цикл |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | этапы из каналов, разветвление и слияние |
| [2. Продвинутая теория](advanced.ru.md) | ошибки и отмена, порядок результатов, пачки |
| [3. Экспертная теория](expert.ru.md) | пропускная способность, обобщённые этапы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 05-pipelines level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 05-pipelines level 6` |

## Связанные материалы

- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
