---
title: "01 · Жизненный цикл горутин: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Жизненный цикл горутин: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Сколько стоит горутина

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	const count = 100_000
	stop := make(chan struct{})
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)

	var wg sync.WaitGroup
	for range count {
		wg.Go(func() { <-stop })
	}
	runtime.ReadMemStats(&after)
	each := (after.StackInuse - before.StackInuse) / count
	fmt.Println("goroutines:", runtime.NumGoroutine() > count)
	fmt.Println("stack of each, bytes: about", each/1024*1024)
	close(stop)
	wg.Wait()
}
```

```text
goroutines: true
stack of each, bytes: about 8192
```

Вывод получен в Windows: там стек начинается с 8 КБ, в Linux и macOS — с 2 КБ. Сто тысяч ждущих горутин занимают сотни мегабайт, а не сотни гигабайт. Стек растёт копированием в новый, вдвое больший; предел на 64-битной системе — 1 ГБ. Сборщик мусора может уменьшить стек. Копирование означает, что адрес локальной переменной может измениться, поэтому указатели на стек исправляет среда.

| Состояние в дампе | Что значит |
|---|---|
| `running`, `runnable` | выполняется; ждёт процессора |
| `chan send`, `chan receive`, `select` | ждёт канал |
| `sync.Mutex.Lock`, `sync.WaitGroup.Wait` | ждёт блокировку, группу |
| `IO wait` | ждёт сеть |
| `syscall` | в системном вызове |
| `sleep` | `time.Sleep` |
| `… (nil chan)` | навсегда |

Если ожидание дольше минуты, в дампе есть его длительность: `[chan receive, 12 minutes]`. Планировщик разобран в [модуле 16 трека Go](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md).

## `runtime.Goexit`

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	wg.Go(func() {
		defer fmt.Println("deferred calls run")
		defer func() { fmt.Println("recover sees:", recover()) }()
		runtime.Goexit()
		fmt.Println("never")
	})
	wg.Wait()
	fmt.Println("main continues")
}
```

```text
recover sees: <nil>
deferred calls run
main continues
```

`Goexit` завершает горутину с выполнением `defer` и без паники. Так работает `t.FailNow()`: поэтому вызывать его из горутины, запущенной тестом, нельзя — завершится она, а не тест. `Goexit` в главной горутине оставляет программу жить без `main` до взаимной блокировки.

## Структурная конкурентность

Правило: горутины не переживают функцию, которая их запустила. Тогда вызов снаружи выглядит обычным — вернулся, значит, фоновой работы не осталось.

```text
func loadPage()            func startCache() *Cache
  ├─ go prices               └─ go refresh   lives longer than the call
  ├─ go reviews                 owner: Cache, the end: Cache.Close
  └─ Wait  <- all are done
```

Горутины, которые живут дольше вызова, принадлежат объекту с `Close`. Третий вариант — «запустил и забыл» — оставляют только для того, что не жалко потерять при выключении.

Отдельная горутина не имеет имени и номера в языке: `runtime` намеренно не даёт номера. Для отладки есть метки `pprof.Do`; с Go 1.27 они видны и в заголовках стеков при панике.

## Подвохи

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func main() {
	// 1. Add inside the goroutine: Wait may not notice it.
	var wg sync.WaitGroup
	done := false
	go func() {
		time.Sleep(10 * time.Millisecond)
		wg.Add(1)
		defer wg.Done()
		done = true
	}()
	wg.Wait()
	fmt.Println("waited for the goroutine:", done)

	// 2. The arguments of go are computed at once, the body runs later.
	order := "first"
	results := make(chan string, 2)
	go func(value string) { results <- "argument: " + value }(order)
	first := <-results
	order = "second"
	go func() { results <- "closure: " + order }()
	fmt.Println(first, "|", <-results)

	// 3. Since Go 1.22 each iteration has its own variable.
	var mu sync.Mutex
	sum := 0
	for i := range 4 {
		wg.Go(func() { mu.Lock(); sum += i; mu.Unlock() })
	}
	wg.Wait()
	fmt.Println("sum:", sum)
}
```

```text
waited for the goroutine: false
argument: first | closure: second
sum: 6
```

- `Add` внутри горутины: `Wait` увидел ноль и вернулся.
- Аргументы `go f(x)` вычисляются сразу, переменная в замыкании — в момент выполнения.
- До Go 1.22 переменная цикла была общей; версия в `go.mod` определяет поведение.
- `WaitGroup` нельзя копировать: передают указатель. Это ловит `go vet`.
- Функция, переданная в `wg.Go`, не должна паниковать.

## Вопросы с собеседований

<details>
<summary>Чем горутина отличается от потока?</summary>


Управляется средой Go: маленький растущий стек, дешёвое переключение, множество горутин на нескольких потоках.


</details>

<details>
<summary>Как остановить горутину?</summary>


Только попросить: закрыть канал, отменить контекст. Сама функция должна проверять сигнал и вернуться.


</details>

<details>
<summary>Что произойдёт при панике в горутине?</summary>


Без `recover` в этой же горутине завершится весь процесс.


</details>

<details>
<summary>Как найти утечку?</summary>


Рост `NumGoroutine`, профили `goroutine` и `goroutineleak`, в тестах — `synctest` или `goleak`.


</details>

<details>
<summary>Почему буфер на одно место спасает от утечки при таймауте?</summary>


Опоздавший отправитель кладёт значение в буфер и завершается, даже если читать некому.


</details>

<details>
<summary>Кто должен запускать горутину: функция или вызывающий?</summary>


Лучше вызывающий: синхронная функция проще в тестах и даёт выбор.


</details>

<details>
<summary>Что делает `wg.Wait()` при отрицательном счётчике?</summary>


Паникует `Done`, сделавший счётчик отрицательным: `sync: negative WaitGroup counter`.


</details>

<details>
<summary>Можно ли повторно использовать `WaitGroup`?</summary>


Да, когда прошлый `Wait` вернулся. Новые `Add` не должны идти одновременно с ожиданием нуля.


</details>

<details>
<summary>Выполнятся ли `defer` при `os.Exit`?</summary>


Нет, ни в одной горутине. При панике выполняются только отложенные вызовы паникующей горутины.


</details>

<details>
<summary>Сколько горутин можно запустить?</summary>


Ограничение — память: тысячи и сотни тысяч реальны. Но работу, а не горутины, ограничивают пределами базы и сети.


</details>

## Чек-лист code review

- Для каждого `go` понятно, когда горутина закончится.
- Есть владелец с ожиданием, а не только сигналом.
- Паника фоновой работы перехвачена на границе и записана.
- Ошибки доходят до владельца.
- Отправка в канал не зависает, если читатель ушёл.
- В тестах нет `time.Sleep` для ожидания горутин.
- Функции библиотеки синхронны или документируют свои горутины.

## Связанные материалы

- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)

## Источники

- [runtime.Goexit](https://pkg.go.dev/runtime#Goexit)
- [The Go Memory Model: Goroutine creation](https://go.dev/ref/mem)
- [Fixing for loops in Go 1.22](https://go.dev/blog/loopvar-preview)
- [Diagnostics](https://go.dev/doc/diagnostics)
