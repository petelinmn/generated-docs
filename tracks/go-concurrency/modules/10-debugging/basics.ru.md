---
title: "10 · Отладка: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Отладка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модель памяти](../09-memory-model-and-atomics/overview.ru.md), [жизнь горутины](../01-goroutine-lifecycle/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Ночью сервис заказов перестал отвечать. Процесс жив, процессор простаивает, журнал пуст. Перезапуск помогает на день. После модуля читатель умеет:

- получить стеки всех горутин работающего сервиса;
- прочитать их и найти круг ожидания;
- найти утечку по профилю.

## Модель: обход офиса

Работа встала. Вместо догадок проходят по кабинетам и спрашивают каждого: «чего ждёшь?» Анна ждёт печать у Бориса, Борис — подпись у Анны. Причина найдена за минуту. Стеки горутин — ответы всех сотрудников сразу.

```mermaid
flowchart LR
  S["sell держит orders"] -->|ждёт| ST["stock"]
  R["report держит stock"] -->|ждёт| O["orders"]
  ST -. "занят" .-> R
  O -. "занят" .-> S
```

## Частичная блокировка

```go
package main

import (
	"os"
	"runtime/pprof"
	"sync"
	"time"
)

var orders, stock sync.Mutex

func sell() {
	orders.Lock()
	defer orders.Unlock()
	time.Sleep(10 * time.Millisecond) // makes the coincidence certain
	stock.Lock()
	defer stock.Unlock()
}

func report() {
	stock.Lock()
	defer stock.Unlock()
	time.Sleep(10 * time.Millisecond)
	orders.Lock()
	defer orders.Unlock()
}

func main() {
	done := make(chan struct{})
	var wg sync.WaitGroup
	wg.Go(sell)
	wg.Go(report)
	go func() { wg.Wait(); close(done) }()
	select {
	case <-done:
	case <-time.After(200 * time.Millisecond): // the service looks alive
		pprof.Lookup("goroutine").WriteTo(os.Stdout, 2)
	}
}
```

```bash
go run . | grep "^goroutine\|main\."
```

```text
goroutine 1 [running]:
main.main()
	/app/main.go:37 +0x...
goroutine 20 [sync.Mutex.Lock]:
main.sell()
	/app/main.go:16 +0x...
goroutine 21 [sync.Mutex.Lock]:
main.report()
	/app/main.go:24 +0x...
goroutine 22 [sync.WaitGroup.Wait]:
main.main.func1()
	/app/main.go:33 +0x...
created by main.main in goroutine 1
	/app/main.go:33 +0x...
```

Как читать:

- `grep` оставил заголовки и строки своего кода; полный стек содержит ещё вызовы `sync` и среды выполнения.
- В скобках — **состояние**: две горутины ждут мьютекс.
- Ниже — стек, сверху последний вызов. Первая строка своего кода говорит, где стоим.
- `sell` держит `orders` и ждёт `stock`, `report` — наоборот. Круг.

Сообщения `all goroutines are asleep` не было: остальные горутины работали. В сервисе так бывает почти всегда.

## Как получить стеки у сервиса

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	_ "net/http/pprof" // registers /debug/pprof/ in http.DefaultServeMux
	"strings"
	"time"
)

func main() {
	lost := make(chan int)
	go func() { lost <- 1 }()
	lost = nil
	time.Sleep(10 * time.Millisecond)

	// in a service: go http.ListenAndServe("127.0.0.1:6060", nil)
	debug := httptest.NewServer(http.DefaultServeMux)
	defer debug.Close()
	for _, page := range []string{"goroutine?debug=1", "goroutineleak?debug=1"} {
		response, err := http.Get(debug.URL + "/debug/pprof/" + page)
		if err != nil {
			fmt.Println(err)
			return
		}
		text, _ := io.ReadAll(response.Body)
		response.Body.Close()
		first, _, _ := strings.Cut(string(text), "\n")
		fmt.Println(response.StatusCode, first)
	}
}
```

```text
200 goroutine profile: total 7
200 goroutineleak profile: total 1
```

Пакет `net/http/pprof` добавляет отладочные страницы. Их слушают **только на локальном адресе или во внутренней сети**: стеки и профили раскрывают устройство сервиса.

```bash
curl 'http://127.0.0.1:6060/debug/pprof/goroutine?debug=2'      # the full stacks
curl 'http://127.0.0.1:6060/debug/pprof/goroutineleak?debug=1'  # leaked ones only
```

Если страниц нет, в Linux сигнал `SIGQUIT` (`kill -QUIT <pid>`) печатает все стеки в поток ошибок и завершает процесс.

## Утечка

Пример из обзора: три магазина отвечают в канал без буфера, читается один ответ. Профиль показал две горутины в `askShop` на строке отправки. Исправление — буфер на все ответы ([модуль 02](../02-channel-patterns/overview.ru.md)).

`goroutineleak` запускает сборку мусора и ищет горутины, ждущие канал или мьютекс, до которого больше никто не может добраться. Такую горутину не разбудит никто.

## Когда использовать

**Подходит:** зависания, медленные ответы при свободном процессоре, рост памяти без видимой причины.

**Не подходит, лучше взять другое:**

- неверные данные → детектор гонок и тесты ([модуль 08](../08-testing-concurrency/overview.ru.md));
- ошибка повторяется на столе разработчика → отладчик Delve.

| | Стеки | `goroutineleak` | Трассировка |
|---|---|---|---|
| Отвечает на | где стоят сейчас | кто не проснётся никогда | что было за отрезок времени |
| Цена | короткая остановка | сборка мусора | 1–2 % при работе |
| Объём | текст | текст | мегабайты в секунду |

## Попробуйте сами

<details>
<summary>В `basic` дайте каналу буфер 3. Что покажет профиль?</summary>


`goroutineleak profile: total 0`: все отправили и вышли.


</details>

<details>
<summary>В `stuck` захватывайте в `report` сначала `orders`. Что выведет программа?</summary>


Ничего: обе функции завершатся.


</details>

<details>
<summary>Уберите строку `prices = nil` и прочитайте `prices` в конце `main`. Изменится ли ответ?</summary>


Может: пока канал достижим из `main`, горутины не считаются утёкшими.


</details>

## Ошибки новичка

- ❌ Сразу перезапустить → ✅ сначала снять стеки: после перезапуска причины не узнать.
- ❌ Открыть `/debug/pprof` наружу → ✅ локальный адрес.
- ❌ Читать только верхнюю строку стека → ✅ искать первую строку своего кода.
- ❌ Один снимок → ✅ два с интервалом: кто стоит на том же месте.

## Итоги

- Стеки — первое, что снимают с зависшего сервиса.
- Круг ожидания виден по состояниям и строкам.
- Утечки находит отдельный профиль.

**Дальше:** ничего не зависло, но восемь ядер работают не быстрее одного — [модуль 11](../11-performance/overview.ru.md).

## Связанные материалы

- [01 · Жизнь горутины](../01-goroutine-lifecycle/overview.ru.md)
- [08 · Тестирование конкурентного кода](../08-testing-concurrency/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Go: веб-разработка — наблюдаемость](../../../go-web/modules/12-observability/overview.ru.md)

## Источники

- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
