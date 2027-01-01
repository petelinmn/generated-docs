---
title: "05 · Конвейеры: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Конвейеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [пулы](../04-worker-pools/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Файл с миллионом заказов нужно прочитать, разобрать, дополнить сведениями со склада и записать в базу. Прочитать всё в память нельзя, а склад отвечает медленнее диска. После модуля читатель умеет:

- разбить обработку на этапы;
- ускорить медленный этап, не трогая остальные;
- остановить цепочку без утечки горутин.

## Модель: сборочная линия

Заказ едет по ленте: один упаковывает, другой клеит адрес, третий грузит. Все трое заняты одновременно разными заказами. Если наклейка адреса медленнее, туда ставят ещё людей. Когда первый закончил, он говорит «больше не будет», и эта весть проходит по ленте.

```mermaid
flowchart LR
  R["чтение"] -->|строки| P["разбор"]
  P -->|заказы| E1["склад 1"]
  P --> E2["склад 2"]
  E1 --> M["слияние"]
  E2 --> M
  M --> S["запись"]
```

## Этапы и остановка

```go
package main

import (
	"context"
	"fmt"
	"strconv"
	"strings"
)

type Order struct {
	Product string
	Price   int
}

func send[T any](ctx context.Context, out chan<- T, value T) bool {
	select {
	case out <- value:
		return true
	case <-ctx.Done():
		return false
	}
}

func read(ctx context.Context, lines []string) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for _, line := range lines {
			if !send(ctx, out, line) {
				return
			}
		}
	}()
	return out
}

func parse(ctx context.Context, in <-chan string) <-chan Order {
	out := make(chan Order)
	go func() {
		defer close(out)
		for line := range in {
			name, price, _ := strings.Cut(line, ";")
			value, err := strconv.Atoi(price)
			if err != nil {
				continue // a bad line is skipped here
			}
			if !send(ctx, out, Order{name, value}) {
				return
			}
		}
	}()
	return out
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel() // stops all stages if main leaves early
	total := 0
	for order := range parse(ctx, read(ctx, []string{"tea;250", "broken", "cup;700"})) {
		fmt.Println(order.Product, order.Price)
		total += order.Price
	}
	fmt.Println("total:", total)
}
```

```text
tea 250
cup 700
total: 950
```

- Каждый этап создаёт свой выходной канал, запускает горутину и **сам** закрывает выход.
- `read` закончил → закрыл канал → `range` в `parse` завершился → он закрыл свой → вышел цикл в `main`.
- `send` пишет или уходит по отмене. Без этого этап, у которого пропал читатель, ждал бы вечно.
- В памяти одновременно лишь несколько заказов, сколько бы строк ни было.

## Разветвление и слияние

Медленный этап запускают несколько раз над **одним** входным каналом: каждое значение достанется одному из них. Это **разветвление** (fan-out). Выходы собирают в один — **слияние** (fan-in).

```go
package main

import (
	"fmt"
	"slices"
	"sync"
	"time"
)

func enrich(in <-chan int) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for id := range in {
			time.Sleep(10 * time.Millisecond) // the slow stage
			out <- fmt.Sprintf("order-%d", id)
		}
	}()
	return out
}

func merge[T any](inputs ...<-chan T) <-chan T {
	out := make(chan T)
	var wg sync.WaitGroup
	for _, in := range inputs {
		wg.Go(func() {
			for value := range in {
				out <- value
			}
		})
	}
	go func() {
		wg.Wait()
		close(out)
	}()
	return out
}

func main() {
	ids := make(chan int)
	go func() {
		defer close(ids)
		for id := range 8 {
			ids <- id
		}
	}()
	start := time.Now()
	var got []string
	for name := range merge(enrich(ids), enrich(ids), enrich(ids), enrich(ids)) {
		got = append(got, name)
	}
	fmt.Println(len(got), "orders, faster than 80 ms:", time.Since(start) < 60*time.Millisecond)
	slices.Sort(got) // the order of arrival is random
	fmt.Println(got)
}
```

```text
8 orders, faster than 80 ms: true
[order-0 order-1 order-2 order-3 order-4 order-5 order-6 order-7]
```

- Восемь заказов по 10 мс в четыре потока заняли около 20 мс.
- `merge` закрывает общий выход после того, как исчерпаны все входы.
- Порядок потерян: кто успел, тот и первый. Как его сохранить — в [продвинутой теории](advanced.ru.md).

## Когда использовать

**Подходит:** потоки и большие файлы, этапы с разными ресурсами (диск, сеть, процессор), непрерывная обработка событий.

**Не подходит, лучше взять другое:**

- каждый элемент обрабатывается одной функцией → пул;
- этапы занимают микросекунды → обычный цикл или [итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md): передача по каналу дороже работы;
- этапы должны переживать перезапуск → [брокер сообщений](../../../kafka/overview.ru.md) между ними.

| | Конвейер на каналах | Цикл | Итераторы `iter.Seq` |
|---|---|---|---|
| Этапы одновременно | да | нет | нет |
| Цена шага | сотни наносекунд | почти ноль | почти ноль |
| Остановка | контекст | `break` | `break` |
| Память | буферы | по потребности | по потребности |

## Попробуйте сами

<details>
<summary>В `stages` прервите цикл в `main` после первого заказа и уберите `cancel`. Что останется?</summary>


Горутины `read` и `parse`, ждущие отправки: утечка.


</details>

<details>
<summary>В `fan` оставьте один `enrich(ids)`. Сколько займёт обработка?</summary>


Около 80 мс: весь поток проходит через одну горутину.


</details>

<details>
<summary>Увеличьте число горутин у `read`. Станет ли быстрее?</summary>


Нет: скорость определяет самый медленный этап.


</details>

## Ошибки новичка

- ❌ Этап не закрывает выход → ✅ `defer close(out)`.
- ❌ Отправка без `select` с отменой → ✅ функция вроде `send`.
- ❌ Все этапы с одинаковым числом горутин → ✅ добавлять только медленному.
- ❌ Расчёт на порядок после слияния → ✅ номер в данных или очередь билетов.

## Итоги

- Этап читает, делает одно дело, пишет и закрывает свой выход.
- Закрытие идёт вперёд, отмена — всем через контекст.
- Ускоряют самый медленный этап.

**Дальше:** заказы приходят быстрее, чем их обрабатывают, — [модуль 06](../06-backpressure/overview.ru.md).

## Связанные материалы

- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [errgroup: пример конвейера](https://pkg.go.dev/golang.org/x/sync/errgroup#example-Group-Pipeline)
