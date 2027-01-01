---
title: "04 · Пулы и ограничение параллелизма: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Пулы и ограничение параллелизма: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник

| Средство | Поведение |
|---|---|
| `errgroup.Group{}` | без отмены: `Wait` вернёт первую ошибку после завершения всех |
| `errgroup.WithContext` | отмена при первой ошибке и по возврату `Wait` |
| `g.SetLimit(n)` | `Go` ждёт места; отрицательное — без предела; менять при работающих задачах нельзя |
| `g.TryGo(fn)` | `false`, если места нет |
| `semaphore.NewWeighted(n)` | `Acquire(ctx, w)`, `TryAcquire(w)`, `Release(w)` |
| канал `chan struct{}` с буфером | простой семафор |

## Пул или горутина на задачу

В языках с дорогими потоками пул экономит их создание. В Go горутина стоит меньше микросекунды и несколько килобайт, поэтому пул ради повторного использования горутин почти никогда не нужен. Его смысл — **предел** и состояние работника.

Ещё одно отличие: канал задач — общая точка. При очень коротких задачах все работники соперничают за внутреннюю блокировку канала. Помогают пачки или разделение диапазона: каждой горутине — свой кусок среза.

## Подвохи

```go
package main

import (
	"errors"
	"fmt"
	"sync/atomic"
	"time"

	"golang.org/x/sync/errgroup"
)

func main() {
	var g errgroup.Group
	var finished atomic.Int64
	for i := range 3 {
		g.Go(func() error {
			if i == 0 {
				return errors.New("first")
			}
			time.Sleep(10 * time.Millisecond)
			finished.Add(1)
			return errors.New("later")
		})
	}
	fmt.Println(g.Wait(), "| finished anyway:", finished.Load())

	var limited errgroup.Group
	limited.SetLimit(1)
	fmt.Println(limited.TryGo(func() error { time.Sleep(10 * time.Millisecond); return nil }))
	fmt.Println(limited.TryGo(func() error { return nil }))
	limited.Wait()
}
```

```text
first | finished anyway: 2
true
false
```

- Без `WithContext` группа не останавливает остальных; возвращается только первая ошибка.
- `TryGo` не ждёт.
- Паника в задаче `errgroup` завершает весь процесс: `recover` у того, кто вызвал `Wait`, её не поймает. Перехват нужен внутри самой задачи (упражнение 3).
- Контекст группы отменён после `Wait` даже при успехе: для дальнейшей работы он не годится.
- Вложенный `g.Go` внутри задачи той же группы с пределом может заблокировать сам себя.

## Пример ревью: загрузка цен

В PR предложена функция:

```go
func LoadPrices(ids []int) map[int]int {
	prices := map[int]int{}
	for _, id := range ids {
		go func() {
			price, err := fetch(id)
			if err != nil {
				log.Println(err)
			}
			prices[id] = price
		}()
	}
	time.Sleep(time.Second)
	return prices
}
```

Замечания:

1. **Критично.** Запись в `map` из нескольких горутин — гонка; среда выполнения может остановить процесс с `concurrent map writes`.
2. **Критично.** `time.Sleep` вместо ожидания: медленные ответы потеряются молча, а быстрые всё равно займут секунду.
3. **Важно.** Ошибка только в журнале, а в результат пишется цена 0: товар продадут бесплатно.
4. **Важно.** Число запросов не ограничено, и нет отмены.

Исправление:

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"golang.org/x/sync/errgroup"
)

func fetch(ctx context.Context, id int) (int, error) {
	if id < 0 {
		return 0, errors.New("bad id")
	}
	return id * 100, ctx.Err()
}

func LoadPrices(ctx context.Context, ids []int) (map[int]int, error) {
	g, ctx := errgroup.WithContext(ctx)
	g.SetLimit(8)
	found := make([]int, len(ids)) // every goroutine writes only its own element
	for i, id := range ids {
		g.Go(func() error {
			price, err := fetch(ctx, id)
			if err != nil {
				return fmt.Errorf("price of %d: %w", id, err)
			}
			found[i] = price
			return nil
		})
	}
	if err := g.Wait(); err != nil {
		return nil, err
	}
	prices := make(map[int]int, len(ids))
	for i, id := range ids {
		prices[id] = found[i]
	}
	return prices, nil
}

func main() {
	fmt.Println(LoadPrices(context.Background(), []int{1, 2, 3}))
	fmt.Println(LoadPrices(context.Background(), []int{1, -5}))
}
```

```text
map[1:100 2:200 3:300] <nil>
map[] price of -5: bad id
```

Запись в свой элемент среза вместо блокировки — верное решение, а не недосмотр: горутины не делят память.

## Вопросы с собеседований

<details>
<summary>Зачем пул, если горутины дешёвые?</summary>


Ограничить нагрузку на дорогой ресурс, а не сэкономить горутины.


</details>

<details>
<summary>Кто закрывает канал результатов?</summary>


Отдельная горутина после `Wait` всех работников.


</details>

<details>
<summary>Как выбрать размер пула?</summary>


По узкому ресурсу и закону Литтла для ожидания, по числу ядер для вычислений; затем измерить.


</details>

<details>
<summary>Как собрать все ошибки, а не первую?</summary>


Хранить их рядом с результатами и соединить через `errors.Join`.


</details>

<details>
<summary>Как сохранить порядок результатов?</summary>


Писать по индексу в заранее созданный срез.


</details>

<details>
<summary>Что будет, если `SetLimit(0)`?</summary>


Ни одна задача не запустится: `Go` заблокируется навсегда.


</details>

<details>
<summary>Чем семафор отличается от мьютекса?</summary>


Пускает N участников, и освободить его может другая горутина.


</details>

<details>
<summary>Как остановить пул без потерь?</summary>


Запретить приём, дождаться отправителей, закрыть канал задач, дождаться работников.


</details>

<details>
<summary>Почему две службы с пулами по 10 перегрузили базу на 15 соединений?</summary>


Пределы локальные. Нужен учёт всех экземпляров: сумма пулов не больше возможностей базы.


</details>

<details>
<summary>Когда работнику полезно своё состояние?</summary>


Буфер, соединение, частичная сумма: меньше выделений памяти и блокировок.


</details>

## Чек-лист code review

- Число одновременных задач ограничено и обосновано.
- Ошибка каждой задачи возвращается или учитывается.
- Место в семафоре освобождается через `defer`.
- Каналы закрываются отправителем или после ожидания всех.
- Нет записи в общую `map` без защиты.
- Задачи не ждут места в собственном пуле.
- Используется контекст группы, а не внешний.

## Связанные материалы

- [03 · Отмена и сроки](../03-cancellation/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
- [runtime.GOMAXPROCS](https://pkg.go.dev/runtime#GOMAXPROCS)
