---
title: "10 · Синхронизация и context: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 10 · Синхронизация и context: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## RWMutex

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var mu sync.RWMutex
	mu.RLock()
	fmt.Println("second reader:", mu.TryRLock())
	fmt.Println("writer while reading:", mu.TryLock())
	mu.RUnlock()
	mu.RUnlock()
	fmt.Println("writer now:", mu.TryLock())
	fmt.Println("reader while writing:", mu.TryRLock())
}
```

```text
second reader: true
writer while reading: false
writer now: true
reader while writing: false
```

`RWMutex` выгоден при долгих и частых чтениях; при коротких обычный мьютекс часто быстрее. Ожидающий писатель не пускает новых читателей, поэтому рекурсивный `RLock` может привести к взаимной блокировке. Повысить блокировку чтения до записи нельзя.

## Копирование

`main.go`:

```go
package main

import "sync"

type Counter struct {
	mu sync.Mutex
	n  int
}

func (c Counter) Value() int { // value receiver copies the mutex
	c.mu.Lock()
	defer c.mu.Unlock()
	return c.n
}

func main() {
	var c Counter
	println(c.Value())
}
```

```console
$ go vet ./...
main.go:10:9: Value passes lock by value: learn.Counter contains sync.Mutex
```

То же относится к `WaitGroup`, `Once`, `Cond` и атомикам: после первого использования их не копируют. Поэтому получатели таких типов — указатели.

## Остальные средства

| Тип | Для чего | Подвох |
|---|---|---|
| `sync.Map` | ключи пишутся один раз и много читаются, либо горутины работают с разными ключами | в общем случае хуже `map` с мьютексом |
| `sync.Pool` | переиспользование временных объектов | содержимое может исчезнуть в любой GC |
| `sync.Cond` | ждать условие, `Wait` в цикле | часто проще канал |
| `atomic.Value` | значение произвольного типа | тип нельзя менять |
| `context.WithDeadline` | абсолютный срок | дочерний не может продлить родительский |

- Не передавайте `nil` вместо контекста: есть `context.Background()` и `context.TODO()`.
- Отмена кооперативна: код, не проверяющий `ctx`, продолжит работу.
- Взаимные блокировки предотвращают единым порядком захвата.

## Вопросы с собеседований

<details><summary>1. Что такое гонка данных?</summary>

Неупорядоченный доступ, где есть запись.

→ [основы](basics.ru.md#гонка-данных)

</details>

<details><summary>2. Реентерабелен ли `sync.Mutex`?</summary>

Нет.

→ [основы](basics.ru.md#мьютекс-рядом-с-данными)

</details>

<details><summary>3. Зачем `defer cancel()`?</summary>

Освобождает ресурсы контекста.

→ [основы](basics.ru.md#context-отмена-и-сроки)

</details>

<details><summary>4. Отменяет ли отмена дочернего родительский?</summary>

Нет.

→ [продвинутая](advanced.ru.md#дерево-контекстов)

</details>

<details><summary>5. Что класть в значения контекста?</summary>

Данные запроса.

→ [продвинутая](advanced.ru.md#причины-значения-и-afterfunc)

</details>

<details><summary>6. Когда мало атомика?</summary>

Когда инвариант связывает несколько значений.

→ [продвинутая](advanced.ru.md#атомики)

</details>

<details><summary>7. Что делает `errgroup.WithContext`?</summary>

Отменяет контекст при первой ошибке.

→ [продвинутая](advanced.ru.md#errgroup)

</details>

<details><summary>8. Можно ли повысить `RLock` до `Lock`?</summary>

Нет.

→ [эксперт](expert.ru.md#rwmutex)

</details>

<details><summary>9. Почему структуру с мьютексом не копируют?</summary>

Копия имеет отдельный мьютекс и состояние.

→ [эксперт](expert.ru.md#копирование)

</details>

<details><summary>10. Для чего `sync.Pool`?</summary>

Переиспользование временных объектов.

→ [эксперт](expert.ru.md#остальные-средства)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Примитивы синхронизации в C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [sync package](https://pkg.go.dev/sync)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [context package](https://pkg.go.dev/context)
- [Context blog](https://go.dev/blog/context)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Race detector](https://go.dev/doc/articles/race_detector)
