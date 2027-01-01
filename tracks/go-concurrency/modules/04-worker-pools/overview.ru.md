---
title: "04 · Пулы и ограничение параллелизма"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 04-worker-pools
part: 1
levels: [1, 2, 3, 4]
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Пулы и ограничение параллелизма

🌐 **Русский** · [English](overview.en.md)

> Горутины дёшевы, а соединения с базой, память и чужие сервисы — нет. Параллелизм ограничивают числом работников или мест.

## Коротко

Модуль о том, как выполнить много задач, не запуская все сразу, и не потерять ошибки.

## Ключевые идеи

- Пул — N горутин читают один канал задач.
- Семафор — N мест; горутина запускается, когда место свободно.
- `errgroup` — ожидание, первая ошибка, отмена и предел в одном типе.
- Размер определяет самый узкий ресурс, а не число задач.
- Канал результатов закрывает тот, кто дождался всех работников.

## Минимальный пример

```go
package main

import (
	"fmt"

	"golang.org/x/sync/errgroup"
)

func main() {
	var g errgroup.Group
	g.SetLimit(2) // at most two at the same time
	totals := make([]int, 5)
	for i := range totals {
		g.Go(func() error {
			totals[i] = (i + 1) * 100
			return nil
		})
	}
	fmt.Println(g.Wait(), totals)
}
```

```text
<nil> [100 200 300 400 500]
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| тысячи запросов к сети или базе | `errgroup` с пределом |
| постоянный поток задач в сервисе | долгоживущий пул |
| три независимых вызова | `errgroup` без предела |
| микросекундные задачи | обработать подряд или пачками |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пул работников, семафор из канала, `errgroup` |
| [2. Продвинутая теория](advanced.ru.md) | ошибки задач, размер пула, долгоживущий пул, веса |
| [3. Экспертная теория](expert.ru.md) | справочник, сравнение, подвохи, пример ревью, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 04-worker-pools level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 04-worker-pools level 6` |

## Связанные материалы

- [03 · Отмена и сроки](../03-cancellation/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)
