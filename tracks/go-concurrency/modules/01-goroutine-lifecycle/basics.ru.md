---
title: "01 · Жизненный цикл горутин: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Жизненный цикл горутин: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Магазин принимает заказы: каждый нужно сохранить, проверить на складе, отправить письмо. Эти дела в основном ждут сеть, и их удобно вести одновременно. Ключевое слово `go` запускает работу за один шаг, но оставляет вопросы: кто дождётся результата, кто остановит работу при выключении сервиса? После модуля читатель умеет:

- дождаться группы горутин и собрать результаты;
- остановить фоновую горутину;
- назвать владельца каждой горутины в программе.

## Модель: поручение сотруднику

Запуск горутины — поручение: «упакуй заказ, а я займусь другим». У хорошего руководителя по каждому поручению есть три ответа:

1. **Когда оно закончится** — само или по сигналу?
2. **Как его остановить**, если магазин закрывается?
3. **Кто ждёт результата** и узнает об ошибке?

Если ответа нет, сотрудник может вечно стоять у закрытой двери, получая зарплату. Это и есть **утечка горутины**.

```mermaid
stateDiagram-v2
  [*] --> Running: go f()
  Running --> Waiting: канал, мьютекс, сеть
  Waiting --> Running: дождалась
  Running --> [*]: функция вернулась
  Waiting --> Leaked: ждать больше некого
```

## `main` никого не ждёт

```go
package main

import (
	"fmt"
	"time"
)

func save(order int) {
	time.Sleep(50 * time.Millisecond) // a slow database
	fmt.Println("saved order", order)
}

func main() {
	go save(1)
	fmt.Println("main is over")
}
```

```text
main is over
```

Заказ не сохранён: когда `main` возвращается, программа заканчивается вместе со всеми горутинами. Никакой ошибки при этом нет.

## Дождаться группы

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func save(order int) string {
	time.Sleep(50 * time.Millisecond)
	return fmt.Sprintf("saved order %d", order)
}

func main() {
	orders := []int{101, 102, 103}
	results := make([]string, len(orders))

	start := time.Now()
	var wg sync.WaitGroup
	for i, order := range orders {
		wg.Go(func() { results[i] = save(order) }) // each goroutine writes to its own cell
	}
	wg.Wait()

	for _, result := range results {
		fmt.Println(result)
	}
	fmt.Println("one by one it would take 150 ms:", time.Since(start) < 120*time.Millisecond)
}
```

```text
saved order 101
saved order 102
saved order 103
one by one it would take 150 ms: true
```

- **`sync.WaitGroup`** — счётчик незаконченных дел. `wg.Go(f)` увеличивает его, запускает `f` в новой горутине и уменьшает при завершении. `wg.Wait()` ждёт нуля.
- Каждая горутина пишет в свою ячейку среза, поэтому они не мешают друг другу, а порядок результатов совпадает с порядком заказов.
- Три сохранения по 50 мс прошли одновременно.

В старом коде то же пишут тремя строками: `wg.Add(1)` до `go`, `defer wg.Done()` внутри. Метод `Go` появился в Go 1.25.

## Остановить фоновую работу

Некоторые горутины живут долго: очистка брошенных корзин, отправка метрик. Снаружи горутину не прервать — можно только попросить.

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

// Cleaner removes abandoned carts in the background.
type Cleaner struct {
	stop chan struct{}
	wg   sync.WaitGroup
	runs int
}

func NewCleaner(period time.Duration) *Cleaner {
	c := &Cleaner{stop: make(chan struct{})}
	c.wg.Go(func() { c.loop(period) })
	return c
}

func (c *Cleaner) loop(period time.Duration) {
	ticker := time.NewTicker(period)
	defer ticker.Stop()
	for {
		select {
		case <-ticker.C:
			c.runs++
		case <-c.stop:
			fmt.Println("the goroutine is leaving")
			return
		}
	}
}

// Close asks the goroutine to stop and waits for it.
func (c *Cleaner) Close() {
	close(c.stop)
	c.wg.Wait()
}

func main() {
	cleaner := NewCleaner(10 * time.Millisecond)
	time.Sleep(55 * time.Millisecond)
	cleaner.Close()
	fmt.Println("worked several times:", cleaner.runs >= 2)
}
```

```text
the goroutine is leaving
worked several times: true
```

- `select` ждёт того, что случится раньше: тика или закрытия канала `stop`.
- Закрытие канала видят все, кто из него читает. Передавать значение не нужно.
- `Close` не только просит, но и **ждёт**. После него `runs` можно читать: горутины уже нет.
- Тип `Cleaner` — владелец: он запустил горутину, он её и остановит.

В реальном коде вместо канала `stop` чаще передают `context.Context` — это [модуль 03](../03-cancellation/overview.ru.md).

## Когда использовать

**Подходит:** одновременные запросы к нескольким сервисам, фоновые задачи, обработка соединений.

**Не подходит, лучше взять другое:**

- вычисление на микросекунды → прямой вызов: запуск и ожидание дороже;
- нужен результат сразу → прямой вызов, вызывающий сам решит, запускать ли его в горутине;
- неизвестное число задач → пул с пределом, [модуль 04](../04-worker-pools/overview.ru.md).

| | Горутина | Поток ОС | [Задача asyncio](../../../python/modules/14-asyncio/overview.ru.md) | [Task в C#](../../../csharp/modules/10-async-await/overview.ru.md) |
|---|---|---|---|---|
| Начальный размер | ~2 КБ стека | мегабайты адресов | объект | объект |
| Ядра | все | все | одно | все |
| Ожидание сети | обычный вызов | блокирует поток | `await` | `await` |
| Остановка снаружи | нет, сигнал | опасна | `cancel()` | `CancellationToken` |

## Попробуйте сами

<details>
<summary>Уберите `wg.Wait()` из второго примера. Что напечатает программа?</summary>


Три пустые строки: результаты ещё не записаны. Чтение среза одновременно с записью — ещё и гонка данных.


</details>

<details>
<summary>Вызовите `cleaner.Close()` дважды. Что произойдёт?</summary>


Паника `close of closed channel`. Закрытие оборачивают в `sync.Once` — см. [упражнение 2](exercises.ru.md).


</details>

<details>
<summary>Уберите `c.wg.Wait()` из `Close`. Чем это плохо?</summary>


Метод вернётся раньше, чем горутина закончит работу. Чтение `runs` станет гонкой, а при выключении сервиса последний проход оборвётся на полуслове.


</details>

## Ошибки новичка

- ❌ `time.Sleep(time.Second)`, чтобы «подождать горутины» → ✅ `WaitGroup`.
- ❌ `wg.Add(1)` внутри горутины → ✅ до её запуска или `wg.Go`.
- ❌ Функция библиотеки молча запускает горутину → ✅ дать способ остановки или оставить запуск вызывающему.
- ❌ Складывать результаты в один срез через `append` → ✅ своя ячейка для каждой горутины.

## Итоги

- Горутина завершается, когда возвращается её функция, или вместе с программой.
- `wg.Go` и `wg.Wait` — ожидание группы.
- Остановка — это сигнал и ожидание.
- У каждой горутины есть владелец.

**Дальше:** горутинам нужно обмениваться данными — [модуль 02](../02-channel-patterns/overview.ru.md).

## Связанные материалы

- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)

## Источники

- [sync.WaitGroup](https://pkg.go.dev/sync#WaitGroup)
- [Effective Go: Goroutines](https://go.dev/doc/effective_go#goroutines)
- [Go Code Review Comments: Goroutine Lifetimes](https://go.dev/wiki/CodeReviewComments#goroutine-lifetimes)
