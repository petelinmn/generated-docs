---
title: "03 · Отмена и сроки: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Отмена и сроки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [паттерны каналов](../02-channel-patterns/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель открыл страницу заказа и закрыл её через секунду. Сервис продолжает спрашивать склад, считать рекомендации, держать соединение с базой — для никого. Под нагрузкой такая работа вытесняет полезную. После модуля читатель умеет:

- задать срок целой цепочке вызовов;
- отменить работу вручную;
- написать функцию, которая реагирует на отмену.

## Модель: заказ с припиской

К поручению прикладывают записку: «нужно до 15:00; если позвоню — бросай». Исполнитель делает копию записки каждому помощнику. Помощник может сократить срок («мне к 14:30»), но не продлить. Звонок отменяет работу у всех, кому досталась копия.

**Контекст** — такая записка: срок, сигнал отмены и немного сведений о запросе.

```mermaid
flowchart TB
  B["Background"] --> R["запрос: срок 2 с"]
  R --> A["склад: срок 500 мс"]
  R --> P["оплата"]
  P --> D["запрос к базе"]
  R -. "отмена идёт вниз" .-> D
```

Корень дерева — `context.Background()`. Каждая функция `With…` создаёт потомка.

## Отмена вручную

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"time"
)

// watch checks the stock until it is asked to stop.
func watch(ctx context.Context, shop string) {
	ticker := time.NewTicker(10 * time.Millisecond)
	defer ticker.Stop()
	for {
		select {
		case <-ctx.Done():
			fmt.Println(shop, "stopped:", ctx.Err())
			return
		case <-ticker.C:
			// ask the warehouse
		}
	}
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	var wg sync.WaitGroup
	wg.Go(func() { watch(ctx, "Riga") })
	time.Sleep(25 * time.Millisecond)
	cancel() // everyone who got ctx is notified
	wg.Wait()
}
```

```text
Riga stopped: context canceled
```

- `ctx.Done()` — канал, который закроется при отмене. Поэтому он стоит в `select` рядом с работой.
- `cancel()` не ждёт: он только подаёт сигнал. Дождаться выхода — дело `WaitGroup`.
- `ctx.Err()` говорит о причине: `context canceled`.

## Срок для цепочки

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func query(ctx context.Context, name string, takes time.Duration) (string, error) {
	select {
	case <-time.After(takes): // the work itself
		return name, nil
	case <-ctx.Done():
		return "", fmt.Errorf("%s: %w", name, ctx.Err())
	}
}

func orderPage(ctx context.Context) error {
	if _, err := query(ctx, "client", 10*time.Millisecond); err != nil {
		return err
	}
	_, err := query(ctx, "recommendations", time.Second)
	return err
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond)
	defer cancel()
	err := orderPage(ctx)
	fmt.Println(err)
	fmt.Println("timed out:", errors.Is(err, context.DeadlineExceeded))
}
```

```text
recommendations: context deadline exceeded
timed out: true
```

- Срок 50 мс задан один раз наверху и действует на обе операции вместе.
- Каждая функция принимает `ctx` **первым параметром** и передаёт дальше. Это соглашение всей экосистемы.
- Ошибка обёрнута через `%w`: видно, на чём остановились, и `errors.Is` по-прежнему узнаёт истёкший срок.

## Настоящий сетевой вызов

Стандартная библиотека уже умеет останавливаться: HTTP-клиент, `database/sql`, `exec.CommandContext`.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	left := make(chan string, 1)
	warehouse := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(time.Second):
			fmt.Fprint(w, "5 pieces")
		case <-r.Context().Done(): // the client has gone
			left <- "the server stopped working too"
		}
	}))
	defer warehouse.Close()

	ctx, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond)
	defer cancel()
	request, _ := http.NewRequestWithContext(ctx, http.MethodGet, warehouse.URL, nil)
	_, err := http.DefaultClient.Do(request)
	fmt.Println("timed out:", errors.Is(err, context.DeadlineExceeded))
	fmt.Println(<-left)
}
```

```text
timed out: true
the server stopped working too
```

Клиент перестал ждать и закрыл соединение. Сервер узнал об этом через `r.Context()` и тоже прекратил работу. Контекст прошёл сквозь сеть без дополнительного кода.

## Вычисление

Цикл без ожиданий сам отмены не заметит. Ему нужна проверка:

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func sumPrices(ctx context.Context, prices []int) (int, error) {
	total := 0
	for i, price := range prices {
		if i%1000 == 0 { // a check on every step would cost more
			if err := ctx.Err(); err != nil {
				return 0, fmt.Errorf("stopped at %d: %w", i, err)
			}
		}
		total += price
	}
	return total, nil
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), time.Minute)
	fmt.Println(sumPrices(ctx, make([]int, 5000)))
	cancel()
	fmt.Println(sumPrices(ctx, make([]int, 5000)))
}
```

```text
0 <nil>
0 stopped at 0: context canceled
```

## Когда использовать

**Подходит:** всё, что ждёт сеть, диск, блокировку, очередь; фоновые горутины; долгие расчёты.

**Не подходит, лучше взять другое:**

- хранить контекст в поле структуры → передавать параметром: у каждого вызова свой;
- передавать через контекст настройки и зависимости → явные параметры;
- остановить сервис целиком → контекст от `signal.NotifyContext` плюс ожидание.

| | Контекст | Канал `stop` | Таймаут клиента |
|---|---|---|---|
| Срок | есть | отдельно | есть |
| Цепочка вызовов | да | передавать вручную | только один вызов |
| Причина | `Err`, `Cause` | нет | ошибка таймаута |
| Аналог | [CancellationToken в C#](../../../csharp/modules/10-async-await/overview.ru.md) | — | — |

## Попробуйте сами

<details>
<summary>Уменьшите срок в `chain` до 5 мс. Где остановится работа?</summary>


На первом шаге: `client: context deadline exceeded`.


</details>

<details>
<summary>Что выведет `errors.Is(err, context.Canceled)` в том же примере?</summary>


`false`: истёкший срок — это `DeadlineExceeded`.


</details>

<details>
<summary>Уберите `defer cancel()` и запустите `go vet`. Что он скажет?</summary>


`the cancel function is not used on all paths (possible context leak)`. Таймер и связь с родителем жили бы до истечения срока.


</details>

## Ошибки новичка

- ❌ `cancel()` не вызван → ✅ `defer cancel()` сразу после создания.
- ❌ `context.Background()` внутри обработчика → ✅ передать пришедший `ctx`, иначе цепочка рвётся.
- ❌ Ждать, что отмена убьёт горутину → ✅ код сам проверяет `Done`.
- ❌ `nil` вместо контекста → ✅ `context.TODO()`, если пока неясно.

## Итоги

- Контекст — срок и сигнал отмены для дерева вызовов.
- Первый параметр, передаётся дальше, `cancel` всегда вызывается.
- Ожидание и долгий цикл проверяют отмену сами.

**Дальше:** задач тысячи, а база выдержит двадцать соединений — [модуль 04](../04-worker-pools/overview.ru.md).

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [context](https://pkg.go.dev/context)
- [Go Concurrency Patterns: Context](https://go.dev/blog/context)
- [Canceling in-progress operations](https://go.dev/doc/database/cancel-operations)
