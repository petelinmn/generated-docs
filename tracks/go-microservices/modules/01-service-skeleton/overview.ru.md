---
title: "01 · Каркас сервиса"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 01-service-skeleton
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Каркас сервиса

🌐 **Русский** · [English](overview.en.md)

> Каркас — часть сервиса, которую пишут один раз: прочитать настройки, запуститься, отвечать «жив» и «готов», закончить начатое и выйти.

## Коротко

Модуль собирает каркас сервиса заказов: настройки из окружения, две проверки здоровья, мягкая остановка.

## Ключевые идеи

- Настройки — из переменных окружения; все ошибки сообщаются сразу, при запуске.
- `main` — одна строка: вся работа в `run(ctx, …)`, которую можно проверить тестом.
- «Жив» и «готов» — разные вопросы.
- По сигналу SIGTERM сервис перестаёт быть готовым, доделывает запросы и выходит.

## Минимальный пример

Настройки:

`config.go`:

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
	"time"
)

type Config struct {
	Port        int
	StockURL    string
	StopTimeout time.Duration
}

func LoadConfig(getenv func(string) string) (Config, error) {
	cfg := Config{Port: 8080, StopTimeout: 10 * time.Second}
	var problems []error

	if text := getenv("PORT"); text != "" {
		port, err := strconv.Atoi(text)
		if err != nil || port < 1 || port > 65535 {
			problems = append(problems, fmt.Errorf("PORT: %q is not a port", text))
		}
		cfg.Port = port
	}
	if cfg.StockURL = getenv("STOCK_URL"); cfg.StockURL == "" {
		problems = append(problems, errors.New("STOCK_URL: is required"))
	}
	if text := getenv("STOP_TIMEOUT"); text != "" {
		timeout, err := time.ParseDuration(text)
		if err != nil {
			problems = append(problems, fmt.Errorf("STOP_TIMEOUT: %q is not a duration", text))
		}
		cfg.StopTimeout = timeout
	}
	return cfg, errors.Join(problems...)
}
```

Полная программа — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| сервис в контейнере | этот каркас |
| утилита, которая отработала и вышла | `main` и коды выхода |
| десятки одинаковых сервисов | общий внутренний пакет, но маленький |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | конфигурация, проверки здоровья, мягкая остановка |
| [2. Продвинутая теория](advanced.ru.md) | несколько компонентов, версия, структура папок |
| [3. Экспертная теория](expert.ru.md) | долгие запросы при остановке, порядок завершения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 01-service-skeleton level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 01-service-skeleton level 6` |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Надёжность веб-сервиса на Go](../../../go-web/modules/11-reliability/overview.ru.md)
- [Развёртывание микросервисов](../../../microservices/modules/12-deployment/overview.ru.md)
