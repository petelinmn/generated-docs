---
title: "03 · Отмена и сроки: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Отмена и сроки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник

| Функция | Назначение |
|---|---|
| `Background`, `TODO` | корень; «ещё не решено» |
| `WithCancel`, `WithCancelCause` | ручная отмена, с причиной |
| `WithTimeout`, `WithDeadline`, `…Cause` | срок; длительность или момент |
| `WithValue` | значение запроса |
| `WithoutCancel` | значения без отмены и срока |
| `AfterFunc` | действие при отмене |
| `Cause` | причина |
| `signal.NotifyContext` | отмена по сигналу ОС |
| `errgroup.WithContext` | отмена при первой ошибке |
| `t.Context()`, `b.Context()` | контекст теста, отменяется перед `Cleanup` |

## Как устроено дерево

Каждый `With…` создаёт узел со ссылкой на родителя. Отменяемый узел записывает себя в список потомков ближайшего отменяемого предка; `cancel` закрывает канал `Done` у себя и обходит потомков. Поэтому отмена широкого дерева стоит времени, пропорционального числу потомков, а забытый `cancel` оставляет узел в списке долгоживущего родителя — это и есть утечка контекста.

`Value` поднимается по цепочке к корню, сравнивая ключи: поиск линейный, глубокие цепочки в горячем месте заметны. Канал `Done` создаётся при первом обращении; у `Background` он `nil`, и `select` по нему просто ждёт остального.

## Значения

```go
package main

import (
	"context"
	"fmt"
)

type userKey struct{} // a private type: no one else can have the same key

func WithUser(ctx context.Context, name string) context.Context {
	return context.WithValue(ctx, userKey{}, name)
}

func User(ctx context.Context) (string, bool) {
	name, ok := ctx.Value(userKey{}).(string)
	return name, ok
}

func main() {
	ctx := WithUser(context.Background(), "Ann")
	inner := WithUser(ctx, "admin")
	fmt.Println(User(ctx))
	fmt.Println(User(inner))
	fmt.Println(User(context.Background()))
}
```

```text
Ann true
admin true
 false
```

Ключ — свой неэкспортируемый тип, снаружи — функции доступа. В контекст кладут то, что относится к запросу и проходит сквозь слои: номер трассировки, пользователь, язык. Необязательное для работы функции — да; то, без чего она не работает, — параметр.

## Подвохи

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func main() {
	parent, cancelParent := context.WithTimeout(context.Background(), 10*time.Millisecond)
	defer cancelParent()
	child, cancelChild := context.WithTimeout(parent, time.Hour) // cannot outlive the parent
	defer cancelChild()
	deadline, _ := child.Deadline()
	fmt.Println("an hour for the child:", time.Until(deadline) > time.Minute)

	done, cancel := context.WithCancel(context.Background())
	cancel()
	wins := 0
	ready := make(chan int, 1000)
	for range 1000 {
		ready <- 1
	}
	for range 1000 {
		select { // both are ready: cancellation is not preferred
		case <-done.Done():
		case <-ready:
			wins++
		}
	}
	fmt.Println("work after cancellation:", wins > 0)

	fmt.Println(errors.Is(context.DeadlineExceeded, context.Canceled))
	late, stop := context.WithTimeoutCause(context.Background(), 0, errors.New("the bank is slow"))
	defer stop()
	<-late.Done()
	fmt.Println(late.Err(), "|", context.Cause(late))
}
```

```text
an hour for the child: false
work after cancellation: true
false
context deadline exceeded | the bank is slow
```

- Потомок не может продлить срок родителя.
- При одновременной готовности `select` может выбрать работу, а не отмену: перед дорогим шагом проверяйте `ctx.Err()`.
- `DeadlineExceeded` не равен `Canceled`. Ошибки сетевых пакетов проверяют через `errors.Is`.
- `WithTimeout(ctx, 0)` отменён сразу.
- Отмена не откатывает сделанное: записанное в базу до отмены останется, если не было транзакции.

Исход отменённого запроса неизвестен: сервер мог успеть выполнить работу. Повторять можно только [идемпотентные](../../../distributed-systems/overview.ru.md) операции.

## Вопросы с собеседований

<details>
<summary>Почему контекст передают параметром, а не хранят в структуре?</summary>


Он относится к одному вызову; у хранимого неясен срок жизни. Исключение — объекты, которые сами представляют запрос.


</details>

<details>
<summary>Зачем вызывать `cancel`, если срок и так истечёт?</summary>


Чтобы сразу освободить таймер и место в списке родителя.


</details>

<details>
<summary>Как отменить цикл вычислений?</summary>


Периодически проверять `ctx.Err()`.


</details>

<details>
<summary>Что отменяется при отмене потомка?</summary>


Только он и его потомки.


</details>

<details>
<summary>Чем `Err` отличается от `Cause`?</summary>


`Err` — одна из двух стандартных ошибок, `Cause` — причина, переданная при отмене.


</details>

<details>
<summary>Как остановить сервис по SIGTERM?</summary>


`signal.NotifyContext`, дождаться `Done`, вызвать `Shutdown` с новым контекстом и своим сроком: старый уже отменён.


</details>

<details>
<summary>Можно ли передать контекст в фоновую задачу?</summary>


Контекст запроса — нет: он отменится с ответом. `WithoutCancel` и новый срок.


</details>

<details>
<summary>Что класть в `WithValue`?</summary>


Данные запроса для сквозных нужд. Не зависимости и не параметры.


</details>

<details>
<summary>Безопасен ли контекст для нескольких горутин?</summary>


Да, его методы можно вызывать одновременно.


</details>

<details>
<summary>Как отличить отмену клиентом от своего таймаута?</summary>


Через `Cause` или проверив `ctx.Err()` внешнего контекста отдельно от внутреннего.


</details>

## Чек-лист code review

- `ctx` — первый параметр и передаётся во все ожидания.
- После `With…` сразу стоит `defer cancel()`.
- Внутри запроса нет `context.Background()` без объяснения.
- Общий срок задан на входе, вложенные — меньше.
- Отмена клиентом не считается ошибкой сервиса.
- Ключи значений — закрытые типы.
- Фоновая работа имеет свой срок.

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [context](https://pkg.go.dev/context)
- [Contexts and structs](https://go.dev/blog/context-and-structs)
- [os/signal.NotifyContext](https://pkg.go.dev/os/signal#NotifyContext)
