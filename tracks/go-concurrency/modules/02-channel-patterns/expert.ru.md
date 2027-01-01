---
title: "02 · Паттерны каналов: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 02-channel-patterns
part: 1
tags: [go, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · Паттерны каналов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Таблица поведения

| Операция | `nil` | открыт, пуст | открыт, полон | закрыт |
|---|---|---|---|---|
| чтение | вечно | ждёт | значение | остаток, затем ноль и `false` |
| запись | вечно | пишет или ждёт читателя | ждёт | паника |
| `close` | паника | закрывает | закрывает, остаток доступен | паника |
| `len`, `cap` | 0 | 0, ёмкость | ёмкость | остаток, ёмкость |

```go
package main

import "fmt"

func try(name string, action func()) {
	defer func() { fmt.Printf("%-18s %v\n", name, recover()) }()
	action()
}

func main() {
	closed := make(chan int)
	close(closed)
	var empty chan int
	try("send to closed", func() { closed <- 1 })
	try("close twice", func() { close(closed) })
	try("close nil", func() { close(empty) })
	try("read closed", func() { fmt.Print(<-closed, " ") })
	try("nil in select", func() {
		select {
		case <-empty:
		default:
			fmt.Print("skipped ")
		}
	})
}
```

```text
send to closed     send on closed channel
close twice        close of closed channel
close nil          close of nil channel
0 read closed        <nil>
skipped nil in select      <nil>
```

## Как устроен канал

Канал — указатель на структуру `hchan` в куче: кольцевой буфер, внутренняя блокировка, две очереди ждущих — отправителей и получателей. Если получатель уже ждёт, отправитель копирует значение **прямо в его стек**, минуя буфер, и будит его. Очереди справедливы: первым обслужен пришедший первым.

Отсюда следствия: значения копируются, большие структуры дешевле передавать указателем; каждая операция берёт блокировку, поэтому миллионы мелких сообщений лучше передавать пачками. `chan struct{}` для сигналов не занимает памяти под значения.

`select` с несколькими ветками блокирует все каналы в порядке адресов, проверяет готовность в случайном порядке и, если готовых нет, становится в очередь каждого. Одна ветка с `default` компилируется в простую неблокирующую попытку.

## Только свежее значение

```go
package main

import "fmt"

// publish keeps only the last value: a slow reader sees the fresh price.
func publish(prices chan int, value int) {
	for {
		select {
		case prices <- value:
			return
		default:
		}
		select {
		case <-prices: // throw the old one away
		default:
		}
	}
}

func main() {
	prices := make(chan int, 1)
	for _, price := range []int{100, 120, 90} {
		publish(prices, price)
	}
	fmt.Println(<-prices, len(prices))
}
```

```text
90 0
```

Для цены или состояния важно последнее, а не все промежуточные. Буфер на одно место с заменой не задерживает издателя. Корректно для одного издателя; читатель может пропускать значения.

## Каналы и итераторы

Генератор на канале требует горутины и отмены. Если производитель и потребитель не работают одновременно, проще итератор `iter.Seq` (Go 1.23+): без горутины, и `break` в `range` корректно его завершает.

## Подвохи

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	// break leaves select, not for
	ticks := make(chan int, 3)
	ticks <- 1
	ticks <- 2
	close(ticks)
	rounds := 0
loop:
	for {
		select {
		case _, ok := <-ticks:
			if !ok {
				break loop
			}
			rounds++
		}
	}
	fmt.Println("rounds:", rounds)

	// the value is computed even if the case is not chosen
	price := func() int { fmt.Println("price is computed"); return 1 }
	full := make(chan int)
	select {
	case full <- price():
	default:
		fmt.Println("not sent")
	}

	// a slice in a channel is shared, not copied
	batches := make(chan []string, 1)
	batch := []string{"tea"}
	batches <- batch
	batch[0] = "spoiled"
	fmt.Println(<-batches)

	timer := time.NewTimer(time.Millisecond)
	time.Sleep(5 * time.Millisecond)
	fmt.Println("stopped before reading:", timer.Stop(), len(timer.C))
}
```

```text
rounds: 2
price is computed
not sent
[spoiled]
stopped before reading: true 0
```

- `break` внутри `select` выходит из `select`; для цикла нужна метка или `return`.
- Выражения в ветках вычисляются до выбора, даже если ветка не сработает.
- Срез передаётся как ссылка: массив общий.
- С Go 1.23 `Stop` и `Reset` таймера гарантируют, что старое значение не придёт; очищать канал вручную больше не нужно.

## Вопросы с собеседований

<details>
<summary>Чем буферизованный канал отличается от небуферизованного?</summary>


Без буфера отправка завершается вместе с приёмом: это точка встречи. С буфером отправитель ждёт, только когда буфер полон.


</details>

<details>
<summary>Кто закрывает канал?</summary>


Отправитель. При нескольких — координатор, дождавшийся всех.


</details>

<details>
<summary>Что даёт чтение из закрытого канала?</summary>


Остаток буфера, затем нулевые значения с `ok == false` без ожидания.


</details>

<details>
<summary>Зачем `nil`-канал?</summary>


Отключать ветки `select` во время работы.


</details>

<details>
<summary>Какая ветка `select` выполнится, если готовы две?</summary>


Случайная.


</details>

<details>
<summary>Как уведомить сразу всех получателей?</summary>


Закрыть канал: отправка значения дошла бы только до одного.


</details>

<details>
<summary>Нужно ли всегда закрывать каналы?</summary>


Нет, неиспользуемый канал соберёт сборщик мусора. Закрытие — сообщение, а не освобождение.


</details>

<details>
<summary>Как проверить, закрыт ли канал, не читая?</summary>


Никак, и проверка бесполезна: состояние изменится сразу после неё. Нужен понятный владелец.


</details>

<details>
<summary>Канал или мьютекс?</summary>


Передача владения и события — канал; защита состояния — мьютекс.


</details>

<details>
<summary>Почему `for { select { … default: } }` плох?</summary>


Активное ожидание: цикл занимает ядро. Без `default` горутина спит до события.


</details>

## Чек-лист code review

- Понятно, кто закрывает канал, и это происходит один раз.
- В сигнатурах указаны направления.
- Размер буфера объяснён.
- У каждой отправки есть выход: читатель, буфер или отмена.
- Нет `select` с `default` в пустом цикле.
- Отправленные срезы и указатели больше не меняются.
- Канал не использован там, где хватило бы мьютекса.

## Связанные материалы

- [01 · Жизненный цикл горутин](../01-goroutine-lifecycle/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Spec: Channel types](https://go.dev/ref/spec#Channel_types)
- [runtime/chan.go](https://go.dev/src/runtime/chan.go)
- [time.Timer: изменения Go 1.23](https://pkg.go.dev/time#NewTimer)
