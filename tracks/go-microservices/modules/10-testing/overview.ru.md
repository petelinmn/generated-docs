---
title: "10 · Тестирование"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 10-testing
part: 3
levels: [1, 2, 3, 4]
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> У каждого сервиса тесты зелёные, а вместе они не работают. Проверять надо и код, и договорённости между сервисами.

## Коротко

Модуль о том, как проверить сервис заказов быстро, без запуска всего магазина, и всё-таки быть уверенным.

## Ключевые идеи

- Логику проверяют с подставным соседом — за миллисекунды.
- Договор о запросах и ответах (контракт) проверяют с **обеих** сторон.
- Базу проверяют настоящую.
- Ожидание подделывают: минута проходит мгновенно.

## Минимальный пример

Повторы в течение минуты, проверенные без минуты ожидания:

`retry_test.go`:

```go
package shop

import (
	"context"
	"errors"
	"testing"
	"testing/synctest"
	"time"
)

func Retry(ctx context.Context, call func() error) error {
	pause := time.Second
	for {
		err := call()
		if err == nil {
			return nil
		}
		select {
		case <-time.After(pause):
			pause *= 2
		case <-ctx.Done():
			return errors.Join(ctx.Err(), err)
		}
	}
}

func TestRetryGivesUpAfterMinute(t *testing.T) {
	synctest.Test(t, func(t *testing.T) { // the clock inside is fake
		ctx, cancel := context.WithTimeout(t.Context(), time.Minute)
		defer cancel()
		start, calls := time.Now(), 0
		err := Retry(ctx, func() error { calls++; return errors.New("busy") })
		if !errors.Is(err, context.DeadlineExceeded) || calls != 6 {
			t.Fatal(err, calls)
		}
		t.Log("calls:", calls, "fake time passed:", time.Since(start))
	})
}
```

```bash
go test -v .
```

```text
    retry_test.go:36: calls: 6 fake time passed: 1m0s
--- PASS: TestRetryGivesUpAfterMinute (0.00s)
```

## Когда применять и когда нет

| Что проверить | Чем |
|---|---|
| решения в коде | обычный тест |
| «сосед нас поймёт» | контрактный тест |
| SQL и блокировки | тест с базой |
| «магазин работает» | один-два сквозных сценария |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тесты с подставным соседом, контракт с двух сторон |
| [2. Продвинутая теория](advanced.ru.md) | настоящая база, testcontainers, время без ожидания |
| [3. Экспертная теория](expert.ru.md) | пирамида, нестабильные тесты, тесты в рабочей среде, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 10-testing level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 10-testing level 6` |

## Связанные материалы

- [Контракты](../03-contracts/overview.ru.md)
- [Поставка](../11-delivery/overview.ru.md)
- [Тесты с базой на Go](../../../go-databases/modules/08-testing/overview.ru.md)
- [Тестирование микросервисов](../../../microservices/modules/11-testing/overview.ru.md)
