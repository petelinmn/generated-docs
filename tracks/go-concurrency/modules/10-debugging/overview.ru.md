---
title: "10 · Отладка"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 10-debugging
part: 3
levels: [1, 2, 3, 4]
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Отладка

🌐 **Русский** · [English](overview.en.md)

> Зависший сервис не оставляет ошибок в журнале. О том, где стоят горутины, рассказывают их стеки, профили и трассировка выполнения.

## Коротко

Модуль о поиске утечек, взаимных блокировок и мест ожидания.

## Ключевые идеи

- Стек горутины показывает, чего она ждёт и кто её запустил.
- Среда выполнения сама замечает только полную блокировку; частичную ищут по стекам.
- Профиль `goroutineleak` находит горутины, которые уже никто не разбудит.
- Профили `mutex` и `block` показывают, где теряется время ожидания.
- Трассировка отвечает на вопрос «что происходило в этот момент».

## Минимальный пример

```go
package main

import (
	"os"
	"runtime/pprof"
	"time"
)

func askShop(prices chan<- int) { prices <- 100 }

func main() {
	prices := make(chan int)
	for range 3 {
		go askShop(prices)
	}
	<-prices // only one answer is read
	time.Sleep(10 * time.Millisecond)
	prices = nil
	pprof.Lookup("goroutineleak").WriteTo(os.Stdout, 1)
}
```

```bash
go run .
```

```text
goroutineleak profile: total 2
2 @ ...
#	...main.askShop+0x1d	/app/main.go:9
```

## Когда использовать и когда нет

| Признак | Инструмент |
|---|---|
| растёт число горутин и память | `goroutineleak`, `goroutine` |
| запросы не заканчиваются | стеки всех горутин |
| процессор свободен, а ответ медленный | `block`, `mutex`, трассировка |
| процессор занят | профиль CPU: [производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стеки горутин, взаимные блокировки, профиль утечек |
| [2. Продвинутая теория](advanced.ru.md) | профили блокировок, метки, трассировка выполнения, бортовой самописец |
| [3. Экспертная теория](expert.ru.md) | справочник состояний и профилей, порядок поиска, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 10-debugging level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 10-debugging level 6` |

## Связанные материалы

- [01 · Жизнь горутины](../01-goroutine-lifecycle/overview.ru.md)
- [08 · Тестирование конкурентного кода](../08-testing-concurrency/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Go: веб-разработка — наблюдаемость](../../../go-web/modules/12-observability/overview.ru.md)
