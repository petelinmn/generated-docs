---
title: "02 · Паттерны каналов: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Паттерны каналов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [жизненный цикл горутин](../01-goroutine-lifecycle/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Один сотрудник принимает заказы, другой упаковывает, третий ждёт оплату или отмену — что придёт раньше. Передавать заказы через общую переменную опасно: нужны блокировки и проверки «появилось ли новое». Канал делает это одной операцией. После модуля читатель умеет:

- построить пару «отправитель — получатель» с правильным закрытием;
- ждать несколько событий через `select`;
- решить, нужен ли буфер.

## Модель: окно выдачи

**Канал** — окно между двумя комнатами. Без полки оба должны подойти к окну одновременно: один держит коробку, другой берёт. Это **небуферизованный** канал. С полкой на N коробок отправитель может уйти, пока на полке есть место: это **буфер**. Табличка «закрыто» на окне — `close`: она говорит, что новых коробок не будет, но оставшиеся на полке забрать можно.

```mermaid
flowchart LR
  P["отправитель"] -->|"ch <- заказ"| C[["канал"]]
  C -->|"<-ch"| R["получатель"]
  P -. "close: больше не будет" .-> C
```

## Отправитель закрывает

```go
package main

import "fmt"

// produce returns a channel that can only be read from.
func produce(orders ...string) <-chan string {
	out := make(chan string)
	go func() {
		defer close(out)
		for _, order := range orders {
			out <- order
		}
	}()
	return out
}

// pack reads orders and sends the number of packed ones.
func pack(orders <-chan string, done chan<- int) {
	count := 0
	for order := range orders {
		fmt.Println("packed", order)
		count++
	}
	done <- count
}

func main() {
	done := make(chan int)
	go pack(produce("tea", "cup", "teapot"), done)
	fmt.Println("total:", <-done)
}
```

```text
packed tea
packed cup
packed teapot
total: 3
```

- `produce` создаёт канал, запускает отправителя и возвращает только чтение: `<-chan string`. Снаружи в него нельзя писать и нельзя закрыть — это проверит компилятор.
- `defer close(out)` стоит у отправителя: только он знает, что заказы кончились.
- `for range` завершается сам, когда канал закрыт и пуст.
- Если забыть `close`, `pack` ждал бы вечно.

## Чтение из закрытого канала

```go
package main

import "fmt"

func main() {
	stock := make(chan int, 2)
	stock <- 7
	stock <- 0
	close(stock)
	for range 3 {
		value, ok := <-stock
		fmt.Println(value, ok)
	}
}
```

```text
7 true
0 true
0 false
```

Сначала отданы оба оставшихся значения, затем — нулевые. Второе значение `ok` отличает настоящий ноль от «канал закрыт».

Поэтому закрытие подходит как сигнал для многих: все, кто читает, сразу получают ответ.

## Ждать нескольких событий

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	payments := make(chan string)
	cancels := make(chan string)
	go func() {
		time.Sleep(20 * time.Millisecond)
		payments <- "order 1 is paid"
	}()

	for range 2 {
		select {
		case text := <-payments:
			fmt.Println(text)
		case text := <-cancels:
			fmt.Println(text)
		case <-time.After(50 * time.Millisecond):
			fmt.Println("nothing for 50 ms")
		}
	}
}
```

```text
order 1 is paid
nothing for 50 ms
```

`select` похож на `switch`, но ветки — операции с каналами. Выполняется та, что готова первой. `time.After` возвращает канал, в который значение придёт через заданное время: так получается таймаут.

## Буфер и отказ

```go
package main

import "fmt"

func main() {
	queue := make(chan string, 2)
	for _, order := range []string{"tea", "cup", "teapot"} {
		select {
		case queue <- order:
			fmt.Println("accepted", order)
		default:
			fmt.Println("the queue is full, rejected", order)
		}
	}
	fmt.Println(len(queue), "of", cap(queue))
}
```

```text
accepted tea
accepted cup
the queue is full, rejected teapot
2 of 2
```

`default` выполняется, если ни одна ветка не готова прямо сейчас. Очередь на два заказа приняла два, третий отклонён сразу, а не заставил ждать.

Буфер сглаживает короткие всплески. Он не ускоряет медленного получателя: через минуту полка всё равно заполнится. Размер выбирают из смысла — «сколько ответов будет», «сколько заказов не жалко держать в памяти», — а не «побольше».

## Взаимная блокировка

```go
package main

func main() {
	orders := make(chan string)
	orders <- "tea" // nobody reads
}
```

```bash
go run . 2>&1 | head -4
```

```text
fatal error: all goroutines are asleep - deadlock!

goroutine 1 [chan send]:
main.main()
```

Все горутины спят, и разбудить их некому: среда останавливает программу. Это помогает в маленьких примерах, но в сервисе всегда есть другие живые горутины, и застрявшая останется незамеченной.

## Когда использовать

**Подходит:** передача владения данными, очередь задач, сигналы, ожидание нескольких событий.

**Не подходит, лучше взять другое:**

- увеличить счётчик, прочитать настройку → мьютекс или атомик;
- дождаться группы → `WaitGroup`;
- вернуть один результат → обычный возврат из функции.

| | Канал | Мьютекс |
|---|---|---|
| Мысль | передать данные | защитить данные |
| Кто владеет | в каждый момент одна горутина | все по очереди |
| Ожидание с таймаутом | `select` | нет |
| Цена операции | выше | ниже |

## Попробуйте сами

<details>
<summary>Замените в `buffer` ёмкость на 0. Что будет принято?</summary>


Ничего: читателя нет, ни одна отправка не готова.


</details>

<details>
<summary>Уберите `defer close(out)` в `produce`. Что произойдёт?</summary>


`fatal error: all goroutines are asleep - deadlock!`: упаковщик ждёт следующий заказ, `main` — упаковщика.


</details>

<details>
<summary>Попробуйте записать в канал, который вернула `produce`.</summary>


Ошибка компиляции: `invalid operation: cannot send to receive-only channel`.


</details>

## Ошибки новичка

- ❌ Закрывать канал на стороне читателя → ✅ закрывает отправитель.
- ❌ Закрывать каждый канал «для порядка» → ✅ только если читателю нужно узнать о конце.
- ❌ `default` в цикле без паузы → ✅ цикл займёт целое ядро; ждите событие.
- ❌ Буфер на 1000, чтобы «не зависало» → ✅ найти, почему никто не читает.

## Итоги

- Канал передаёт данные и согласует горутины.
- `close` — от отправителя, `range` — до закрытия.
- `select` выбирает готовое, `default` не ждёт.
- Буфер сглаживает всплески и не лечит медленность.

**Дальше:** клиент закрыл страницу, а работа продолжается — как её отменить, в [модуле 03](../03-cancellation/overview.ru.md).

## Связанные материалы

- [01 · Жизненный цикл горутин](../01-goroutine-lifecycle/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
- [Go Concurrency Patterns](https://go.dev/blog/pipelines)
- [Spec: Select statements](https://go.dev/ref/spec#Select_statements)
