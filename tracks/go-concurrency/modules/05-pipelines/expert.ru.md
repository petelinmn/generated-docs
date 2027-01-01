---
title: "05 · Конвейеры: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 05 · Конвейеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник форм

| Форма | Что делает | Порядок |
|---|---|---|
| этап 1→1 | преобразование, фильтр | сохраняется |
| fan-out | несколько горутин на одном входе | теряется |
| fan-in | слияние выходов | теряется |
| билеты | параллельно, выдача по очереди | сохраняется |
| по ключу | один ключ — одна горутина | внутри ключа |
| пачки | группировка по размеру и времени | сохраняется |
| tee | копия каждому получателю | сохраняется, скорость — по медленному |

## Пропускная способность

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func stage(workers int, d time.Duration, in <-chan int) <-chan int {
	out := make(chan int)
	var wg sync.WaitGroup
	for range workers {
		wg.Go(func() {
			for v := range in {
				time.Sleep(d)
				out <- v
			}
		})
	}
	go func() { wg.Wait(); close(out) }()
	return out
}

func measure(slowWorkers int) time.Duration {
	in := make(chan int)
	go func() {
		defer close(in)
		for i := range 40 {
			in <- i
		}
	}()
	start := time.Now()
	for range stage(1, 2*time.Millisecond, stage(slowWorkers, 20*time.Millisecond, in)) {
	}
	return time.Since(start)
}

func main() {
	one, four := measure(1), measure(4)
	fmt.Println("4 workers at the slow stage: at least 3 times faster:", one > 3*four)
}
```

```text
4 workers at the slow stage: at least 3 times faster: true
```

Этап с `w` горутинами и временем `t` выпускает `w / t` элементов в секунду; скорость линии — минимум по этапам. Расчёт для 20 мс и 2 мс: одна горутина на медленном этапе даёт 50 элементов в секунду, четыре — 200, а десять уравняют его с быстрым. Больше десяти бесполезно.

Буфер между этапами скорость не увеличивает, он сглаживает неравномерность. Задержка одного элемента — сумма времён этапов плюс ожидание в очередях.

## Обобщённый этап

```go
package main

import (
	"context"
	"fmt"
	"sync"
)

// Stage runs fn in the given number of goroutines and closes the output after all of them.
func Stage[In, Out any](ctx context.Context, workers int, in <-chan In, fn func(In) (Out, bool)) <-chan Out {
	out := make(chan Out)
	var wg sync.WaitGroup
	for range workers {
		wg.Go(func() {
			for value := range in {
				result, keep := fn(value)
				if !keep {
					continue
				}
				select {
				case out <- result:
				case <-ctx.Done():
					return
				}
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
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	in := make(chan int, 10)
	for i := range 10 {
		in <- i
	}
	close(in)
	even := Stage(ctx, 2, in, func(n int) (int, bool) { return n, n%2 == 0 })
	price := Stage(ctx, 3, even, func(n int) (int, bool) { return n * 100, true })
	total := 0
	for p := range price {
		total += p
	}
	fmt.Println(total)
}
```

```text
2000
```

Одна проверенная функция вместо десяти похожих. Ограничение: этап с ошибками или с состоянием проще написать отдельно, чем усложнять обобщённый.

## Подвохи

Читатель ушёл, источник остался:

```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func numbers() <-chan int {
	out := make(chan int)
	go func() {
		for i := 0; ; i++ {
			out <- i // nobody reads any more: waits forever
		}
	}()
	return out
}

func main() {
	before := runtime.NumGoroutine()
	for range 10 {
		for n := range numbers() {
			if n == 3 {
				break // the reader left, the stage stayed
			}
		}
	}
	time.Sleep(10 * time.Millisecond)
	fmt.Println("leaked:", runtime.NumGoroutine()-before)
}
```

```text
leaked: 10
```

Переиспользованный буфер:

```go
package main

import "fmt"

func main() {
	out := make(chan []int, 2)
	buffer := make([]int, 0, 2)
	for i := range 4 {
		if buffer = append(buffer, i); len(buffer) == 2 {
			out <- buffer
			buffer = buffer[:0] // the same array is used again
		}
	}
	fmt.Println(<-out, <-out)
}
```

```text
[2 3] [2 3]
```

Оба получателя видят одни и те же последние данные: срез передаёт ссылку на массив, а не копию.

- Отмена не освобождает элементы в буферах: они теряются. Для важных данных нужна подтверждённая доставка.
- При отмене `select` может ещё несколько раз выбрать отправку: «после отмены ничего не обработано» не гарантируется.
- Горутина с каналом вместо функции на каждом шаге — частая причина медленного кода. Объединяйте быстрые этапы.

## Вопросы с собеседований

<details>
<summary>Кто закрывает канал между этапами?</summary>


Этап, который в него пишет; при нескольких пишущих — горутина после `Wait`.


</details>

<details>
<summary>Что произойдёт, если последний читатель остановится?</summary>


Все предыдущие этапы встанут на отправке. Нужна отмена.


</details>

<details>
<summary>Как найти самый медленный этап?</summary>


Перед ним очередь полна, после него — пуста: измеряют `len(ch)` или время ожидания.


</details>

<details>
<summary>Помогут ли буферы?</summary>


От всплесков — да, от постоянной нехватки скорости — нет.


</details>

<details>
<summary>Как сохранить порядок при параллельной обработке?</summary>


Очередь билетов, номера с пересборкой или разделение по ключу.


</details>

<details>
<summary>Можно ли закрыть вход, чтобы остановить конвейер?</summary>


Да, это мягкая остановка: всё принятое будет обработано. Контекст — немедленная.


</details>

<details>
<summary>Чем fan-out отличается от рассылки всем?</summary>


Каждое значение получает один читатель, а не все.


</details>

<details>
<summary>Когда конвейер медленнее цикла?</summary>


Когда работа этапа короче передачи по каналу.


</details>

<details>
<summary>Что делать с плохим элементом?</summary>


Передать ошибку вместе со значением, отправить в отдельный канал или остановиться — решает задача.


</details>

<details>
<summary>Как проверить отсутствие утечек?</summary>


Тестом с `synctest` или профилем горутин.


</details>

## Чек-лист code review

- Каждый этап закрывает свой выход ровно один раз.
- Все отправки прерываются контекстом.
- Потеря порядка допустима или предотвращена.
- Число горутин обосновано измерением этапа.
- Переданные срезы не изменяются отправителем.
- Ошибки не теряются, частичный результат не выдаётся за полный.

## Связанные материалы

- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [Go Concurrency Patterns: Pipelines and cancellation](https://go.dev/blog/pipelines)
- [Advanced Go Concurrency Patterns](https://go.dev/blog/io2013-talk-concurrency)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
