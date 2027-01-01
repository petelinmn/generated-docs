---
title: "08 · Наблюдаемость"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 08-observability
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Наблюдаемость

🌐 **Русский** · [English](overview.en.md)

> Один клик покупателя проходит через три сервиса. Трасса связывает их в одну историю, метрики говорят «сколько и как быстро», журнал — «что именно».

## Коротко

Модуль подключает сервисы заказов и склада к OpenTelemetry и Prometheus так, чтобы по номеру заказа найти, где он задержался.

## Ключевые идеи

- Номер трассы передаётся в заголовке от сервиса к сервису.
- Тот же номер стоит в каждой строке журнала.
- Метки метрик — с малым числом значений: маршрут, код, но не номер заказа.
- Оповещают о беде покупателя, а не о загрузке процессора.

## Минимальный пример

Строка журнала, по которой можно искать, — запись о покупателе без его почты:

```go
package main

import (
	"fmt"
	"log/slog"
	"os"
)

type Customer struct {
	ID    int
	Email string
}

// LogValue decides what gets into the log wherever the customer is written.
func (c Customer) LogValue() slog.Value { return slog.GroupValue(slog.Int("id", c.ID)) }

func main() {
	var level slog.LevelVar // can be changed while the service works
	log := slog.New(slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{Level: &level, ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
		if a.Key == slog.TimeKey {
			return slog.Attr{}
		}
		return a
	}}))
	anna := Customer{7, "anna@example.com"}
	log.Debug("not visible yet")
	log.Info("order created", "customer", anna)
	level.Set(slog.LevelDebug)
	log.Debug("details are on", "customer", anna)
	fmt.Println(level.Level())
}
```

```text
{"level":"INFO","msg":"order created","customer":{"id":7}}
{"level":"DEBUG","msg":"details are on","customer":{"id":7}}
DEBUG
```

Трасса через два сервиса — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Вопрос | Средство |
|---|---|
| хорошо ли сейчас | метрики |
| где задержался этот заказ | трасса |
| почему именно | журнал |
| какая строка кода греет процессор | [профиль](../../../golang/modules/17-performance-and-profiling/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | одна трасса через два сервиса, журнал с номером трассы |
| [2. Продвинутая теория](advanced.ru.md) | метрики Prometheus, ошибки в спанах, трасса через брокер |
| [3. Экспертная теория](expert.ru.md) | выборка, число рядов, бюджет ошибок, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 08-observability level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 08-observability level 6` |

## Связанные материалы

- [Устойчивость](../07-resilience/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость веб-сервиса на Go](../../../go-web/modules/12-observability/overview.ru.md)
- [Наблюдаемость микросервисов](../../../microservices/modules/09-observability/overview.ru.md)
