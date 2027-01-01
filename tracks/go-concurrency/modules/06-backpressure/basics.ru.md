---
title: "06 · Обратное давление: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 06-backpressure
part: 2
tags: [go, backpressure, rate-limiting, load-shedding]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2027-01-01
---

# 06 · Обратное давление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейеры](../05-pipelines/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Распродажа: заказов 500 в секунду, сервис справляется с 300. Каждую секунду 200 заказов остаются в памяти. Через минуту их 12 000, клиенты давно ушли, а сервис всё ещё обрабатывает их запросы. Ещё через несколько минут кончается память, и падает всё. После модуля читатель умеет:

- ограничить очередь;
- выбрать, что делать при переполнении;
- ответить клиенту честным отказом.

## Модель: кафе в час пик

В зал помещается тридцать гостей. Когда мест нет, есть три пути:

- **ждать у двери** — повар не перегружен, но очередь на улице растёт;
- **повесить «мест нет»** — гость сразу идёт в соседнее кафе;
- **не принимать мелочи** — кофе навынос сегодня не делаем.

Худший вариант — пускать всех: гости сидят по три часа и уходят голодными.

```mermaid
flowchart LR
  C["источник"] --> Q{"очередь полна?"}
  Q -->|нет| W["обработка"]
  Q -->|ждать| C
  Q -->|отказать| E["503 или 429"]
  Q -->|отбросить| D["счётчик потерь"]
```

## Ждать

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	queue := make(chan int, 2)
	done := make(chan struct{})
	go func() {
		defer close(done)
		for range queue {
			time.Sleep(10 * time.Millisecond) // the slow consumer
		}
	}()
	start := time.Now()
	for order := range 8 {
		queue <- order // waits when the queue is full
	}
	fmt.Println("the producer was slowed down:", time.Since(start) > 40*time.Millisecond)
	close(queue)
	<-done
}
```

```text
the producer was slowed down: true
```

Канал с буфером уже даёт обратное давление: отправка останавливает источник, когда потребитель не успевает. Ничего не потеряно, память ограничена двумя элементами. Подходит, когда источник **можно** остановить: чтение файла, выборка из базы, соседний этап конвейера.

Остановить покупателя нельзя: он продолжит нажимать «обновить».

## Отказать

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"
)

// limit answers 503 at once instead of collecting a queue of requests.
func limit(n int, next http.Handler) http.Handler {
	slots := make(chan struct{}, n)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "the shop is overloaded", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		time.Sleep(50 * time.Millisecond)
	})
	handler := limit(3, slow)
	var mu sync.Mutex
	codes := map[int]int{}
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(func() {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", "/orders", nil))
			mu.Lock()
			codes[w.Code]++
			mu.Unlock()
		})
	}
	wg.Wait()
	fmt.Println(codes)
}
```

```text
map[200:3 503:7]
```

- Три запроса обработаны, остальные семь получили 503 мгновенно.
- Заголовок `Retry-After` говорит, когда вернуться.
- Принятые запросы обслужены с обычной скоростью: перегрузка не испортила жизнь всем.

Такой приём называют **сбросом нагрузки** (load shedding). 503 — «сервис перегружен», 429 — «вы лично превысили предел».

## Отбросить

```go
package main

import "fmt"

// pushLatest keeps the newest values. One goroutine writes.
func pushLatest(queue chan int, value int) {
	for {
		select {
		case queue <- value:
			return
		default:
		}
		select {
		case <-queue: // throw away the oldest one
		default:
		}
	}
}

func main() {
	courier := make(chan int, 2) // positions of a courier on the map
	for position := range 10 {
		pushLatest(courier, position)
	}
	fmt.Println(<-courier, <-courier)
}
```

```text
8 9
```

Для положения курьера важна последняя точка, старые не нужны. При полной очереди удаляется старейшее значение. Потерю считают: метрика «отброшено» покажет, что пора добавлять мощность.

## Когда использовать

**Подходит:** любое место, где источник и потребитель работают с разной скоростью: HTTP-сервер, чтение из брокера, отправка писем, сбор логов.

**Не подходит, лучше взять другое:**

- перегрузка постоянная → больше экземпляров или быстрее код: давление лишь защищает;
- задание важное, но может подождать → сохранить и обработать позже.

| | Ждать | Отказать | Отбросить |
|---|---|---|---|
| Данные | целы | решает клиент | часть потеряна |
| Источник | замедляется | узнаёт сразу | не замечает |
| Задержка | растёт до предела очереди | мала | мала |
| Пример | конвейер | API заказов | просмотры страниц |

## Попробуйте сами

<details>
<summary>В `wait` замените буфер на 100. Замедлится ли источник?</summary>


Нет, все 8 заказов поместятся. Потребитель отстаёт так же, но источник об этом не знает.


</details>

<details>
<summary>В `refuse` поставьте предел 10. Какими будут ответы?</summary>


`map[200:10]`: места хватает всем.


</details>

<details>
<summary>В `drop` поменяйте буфер на 1. Что выведет один `<-courier`?</summary>


`9` — только последнее положение.


</details>

## Ошибки новичка

- ❌ Срез вместо очереди растёт без предела → ✅ канал с буфером или проверка длины.
- ❌ Огромный буфер «на всякий случай» → ✅ буфер на несколько секунд работы.
- ❌ Отбрасывать молча → ✅ считать и показывать.
- ❌ Повторять отказ немедленно → ✅ пауза с разбросом, `Retry-After`.

## Итоги

- Очередь ограничивают заранее.
- Ждать, отказать, отбросить — решение зависит от источника и ценности данных.
- Быстрый отказ сохраняет сервис для остальных.

**Дальше:** несколько горутин меняют одни и те же остатки на складе — [модуль 07](../07-shared-state/overview.ru.md).

## Связанные материалы

- [05 · Конвейеры](../05-pipelines/overview.ru.md)
- [04 · Пулы и ограничение параллелизма](../04-worker-pools/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Effective Go: Channels](https://go.dev/doc/effective_go#channels)
- [RFC 9110: 503 Service Unavailable](https://www.rfc-editor.org/rfc/rfc9110.html#name-503-service-unavailable)
- [Google SRE: Handling Overload](https://sre.google/sre-book/handling-overload/)
