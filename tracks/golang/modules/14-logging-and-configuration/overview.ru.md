---
title: "14 · Логи и конфигурация"
lang: ru
track: golang
kind: module
doc: overview
slug: 14-logging-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-07
---

# 14 · Логи и конфигурация

🌐 **Русский** · [English](overview.en.md)

> Структурные логи (`log/slog`), конфигурация из флагов и окружения и сборка в один статический файл — всё из стандартной поставки Go.

## Коротко

Обработчики `slog`, флаги, загрузка конфигурации и подстановка версии при сборке проверены запуском на Go 1.27.

## Ключевые идеи

- Запись лога — сообщение плюс пары «ключ — значение».
- Формат выбирает обработчик: текст или JSON.
- Конфигурацию читают и проверяют один раз при старте.
- Секреты не логируют.
- Результат сборки — один исполняемый файл.

## Минимальный пример

```go
package main

import (
	"errors"
	"log/slog"
	"os"
	"time"
)

func main() {
	opts := &slog.HandlerOptions{ReplaceAttr: noTime}
	text := slog.New(slog.NewTextHandler(os.Stdout, opts))
	text.Info("user created", "id", 42, "name", "Ann Lee")
	text.Debug("not printed: the default level is Info")

	jsonLog := slog.New(slog.NewJSONHandler(os.Stdout, opts))
	jsonLog.Error("payment failed", "order", 7, "error", errors.New("card declined"))

	request := jsonLog.With("requestId", "abc") // attributes added to every record
	request.Warn("slow", slog.Group("db", slog.String("table", "users"), slog.Duration("took", 2*time.Second)))
}

// noTime drops the timestamp to keep the example output stable.
func noTime(groups []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey && len(groups) == 0 {
		return slog.Attr{}
	}
	return a
}
```

```text
level=INFO msg="user created" id=42 name="Ann Lee"
{"level":"ERROR","msg":"payment failed","order":7,"error":"card declined"}
{"level":"WARN","msg":"slow","requestId":"abc","db":{"table":"users","took":2000000000}}
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Логи сервиса | `slog` с JSON-обработчиком в stdout |
| Простая утилита | `flag`, `fmt` в stderr |
| Подкоманды и сложный CLI | `cobra` |
| Метрики и трассировка | OpenTelemetry, Prometheus |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | slog, флаги, переменные окружения |
| [2. Продвинутая теория](advanced.ru.md) | свои обработчики, секреты, сборка и поставка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 14-logging-and-configuration level 5` |
| 6. Тесты | пока не создан — `/learn golang 14-logging-and-configuration level 6` |

## Связанные материалы

- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Конфигурация и логи в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)
