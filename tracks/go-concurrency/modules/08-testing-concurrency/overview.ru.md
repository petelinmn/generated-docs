---
title: "08 · Тестирование конкурентного кода"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 08-testing-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование конкурентного кода

🌐 **Русский** · [English](overview.en.md)

> Тест с горутинами и временем бывает медленным и случайным. `testing/synctest` даёт ложные часы и точку «все замерли», детектор гонок находит незащищённый доступ.

## Коротко

Модуль о быстрых и повторяемых тестах для кода с горутинами, таймерами и отменой.

## Ключевые идеи

- Внутри `synctest.Test` время идёт, только когда все горутины ждут: сутки проходят мгновенно.
- `synctest.Wait` — дождаться, пока остальные горутины остановятся.
- Оставшаяся горутина делает тест неудачным: утечки видны сразу.
- `-race` находит гонки только в том, что выполнялось.
- `time.Sleep` ради ожидания горутины — источник случайных падений.

## Минимальный пример

```go
package shop

import "time"

// Remind calls send if the order has not been paid in a day.
func Remind(paid <-chan struct{}, send func()) {
	select {
	case <-paid:
	case <-time.After(24 * time.Hour):
		send()
	}
}
```

```go
package shop

import (
	"testing"
	"testing/synctest"
	"time"
)

func TestRemindAfterDay(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start, sent := time.Now(), false
		Remind(make(chan struct{}), func() { sent = true })
		if !sent || time.Since(start) != 24*time.Hour {
			t.Fatal("sent:", sent, "after", time.Since(start))
		}
	})
}
```

```bash
go test -v .
```

```text
=== RUN   TestRemindAfterDay
--- PASS: TestRemindAfterDay (0.00s)
PASS
ok  	demo/gcc08a	0.3s
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| таймеры, отмена, фоновые горутины | `synctest` |
| незащищённый доступ к памяти | `go test -race` |
| настоящая сеть, процессы, база | обычный тест с ожиданием условия |
| последовательный код | обычный тест |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `testing/synctest`, детектор гонок |
| [2. Продвинутая теория](advanced.ru.md) | поиск утечек, управляемый порядок, нагрузочный тест, HTTP |
| [3. Экспертная теория](expert.ru.md) | устройство пузыря, что ждёт надёжно, границы детектора, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 08-testing-concurrency level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 08-testing-concurrency level 6` |

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: тестирование](../../../golang/modules/07-testing/overview.ru.md)
- [Go: веб-разработка — тестирование](../../../go-web/modules/09-testing/overview.ru.md)
