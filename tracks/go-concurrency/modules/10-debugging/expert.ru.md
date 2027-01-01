---
title: "10 · Отладка: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Отладка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Состояния в стеках

| Состояние | Что значит | Где искать причину |
|---|---|---|
| `running`, `runnable` | работает или готова | профиль CPU |
| `chan send`, `chan receive` | ждёт другую сторону | кто должен читать или писать |
| `… (nil chan)` | канал `nil`: навсегда | инициализация |
| `select` | ни одна ветка не готова | есть ли `ctx.Done()` |
| `select (no cases)` | `select {}` | намеренно |
| `sync.Mutex.Lock`, `sync.RWMutex.RLock` | ждёт блокировку | кто её держит |
| `sync.WaitGroup.Wait` | ждёт группу | кто не вызвал `Done` |
| `IO wait` | сеть | срок соединения |
| `syscall` | системный вызов, cgo | диск, библиотека C |
| `sleep` | таймер | повторы |
| `… (leaked)` | обнаружена утечка | профиль `goroutineleak` |

При долгом ожидании рядом пишут минуты: `[chan receive, 25 minutes]`. Такие строки — первые подозреваемые.

## Профили

| Имя | Содержимое | Включение |
|---|---|---|
| `goroutine` | все стеки | всегда |
| `goroutineleak` | недостижимые ждущие | с Go 1.27, по запросу |
| `mutex` | кто держал блокировку | `SetMutexProfileFraction` |
| `block` | кто ждал | `SetBlockProfileRate` |
| `profile` | процессор | по запросу, 100 раз в секунду |
| `heap`, `allocs` | память | всегда |
| `trace` | последовательность событий | по запросу |

## Порядок поиска

1. Процессор занят? Да — профиль CPU, нет — дальше.
2. Число горутин растёт? Да — `goroutineleak`, затем группировка `goroutine?debug=1`.
3. Два снимка стеков с интервалом 10 с: кто не сдвинулся.
4. Для мьютекса — чей стек проходит через код под этой блокировкой.
5. Никто не стоит, но медленно — `mutex`, `block`, трассировка.

## Границы профиля утечек

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/pprof"
	"time"
)

var global = make(chan int) // reachable: somebody may still read it

func main() {
	local := make(chan int)
	go func() { local <- 1 }()
	go func() { global <- 1 }()
	local = nil
	time.Sleep(10 * time.Millisecond)
	leaks := pprof.Lookup("goroutineleak")
	leaks.WriteTo(nothing{}, 0) // the search runs when the profile is written
	fmt.Println("found", leaks.Count(), "of", runtime.NumGoroutine()-1)
}

type nothing struct{}

func (nothing) Write(p []byte) (int, error) { return len(p), nil }
```

```text
found 1 of 2
```

Канал в глобальной переменной достижим: формально его ещё могут прочитать, и утечка не найдена. То же с горутинами в `time.Sleep`, сети и бесконечных циклах. Отсутствие находок — не доказательство, но каждая находка верна.

## Подвохи

- Стек говорит, где горутина **ждёт**, но не кто держит мьютекс: владелец не записывается.
- `recover` не спасает от `fatal error`: взаимной блокировки, одновременной записи в `map`.
- Снятие всех стеков ненадолго останавливает программу; при сотнях тысяч горутин это заметно.
- Печать адресов и номеров строк зависит от встраивания функций: вызов с `(...)` был встроен.
- `GOTRACEBACK=all` печатает при панике стеки всех горутин, а не одной.

## Вопросы с собеседований

<details>
<summary>Сервис завис. Первые действия?</summary>


Снять стеки всех горутин и профили, сохранить, затем перезапустить.


</details>

<details>
<summary>Почему Go не сообщил о взаимной блокировке?</summary>


Он замечает только случай, когда ждут все горутины.


</details>

<details>
<summary>Чем `mutex` отличается от `block`?</summary>


Первый указывает на державшего блокировку, второй — на место ожидания, включая каналы.


</details>

<details>
<summary>Как найти утечку горутин?</summary>


`goroutineleak`, рост `NumGoroutine`, сравнение двух профилей `goroutine`.


</details>

<details>
<summary>Когда нужна трассировка, а не профиль?</summary>


Когда важен порядок событий: задержки, простои ядер, кто кого разбудил.


</details>

<details>
<summary>Процессор 10 %, ответ 3 секунды. Где искать?</summary>


В ожидании: сеть, блокировки, пул соединений.


</details>

<details>
<summary>Почему опасно открывать `/debug/pprof`?</summary>


Раскрывает код и параметры, а сбор профилей нагружает сервис.


</details>

<details>
<summary>Что такое бортовой самописец?</summary>


Кольцевой буфер трассировки, который сохраняют после события.


</details>

<details>
<summary>Что значит `[select, 40 minutes]`?</summary>


Горутина сорок минут ждёт ни одной готовой ветки; возможно, нет отмены.


</details>

<details>
<summary>Как связать горутину с запросом?</summary>


Метки `pprof.Do`; потомки их наследуют.


</details>

## Чек-лист code review

- У сервиса есть отладочный адрес, закрытый снаружи.
- Число горутин — в метриках.
- Ожидания имеют срок или отмену.
- Длинные операции помечены метками или областями трассировки.
- Сбор `block` и `mutex` включается с разумной частотой.

## Связанные материалы

- [01 · Жизнь горутины](../01-goroutine-lifecycle/overview.ru.md)
- [08 · Тестирование конкурентного кода](../08-testing-concurrency/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Go: веб-разработка — наблюдаемость](../../../go-web/modules/12-observability/overview.ru.md)

## Источники

- [Diagnostics](https://go.dev/doc/diagnostics)
- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [Go 1.27 Release Notes](https://go.dev/doc/go1.27)
