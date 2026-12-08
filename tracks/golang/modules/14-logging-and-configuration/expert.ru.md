---
title: "14 · Логи и конфигурация: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-08
---

# 14 · Логи и конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник по slog

| Средство | Назначение |
|---|---|
| `slog.SetDefault` | логгер по умолчанию; в него идёт и пакет `log` |
| `LogAttrs` | запись только с `Attr`, меньше выделений памяти |
| `Enabled` | не вычислять дорогие аргументы |
| `HandlerOptions.AddSource` | файл и строка |
| `LogValuer` | своё представление и отложенное вычисление |
| `slog.NewMultiHandler` | несколько получателей (Go 1.26) |
| `slog.DiscardHandler` | логгер, отбрасывающий всё |

Уровни: `Debug` (-4), `Info` (0), `Warn` (4), `Error` (8).

> ⚠️ Проверить: 

## Что логировать

- Событие и идентификаторы, а не склеенное предложение: `"order failed", "orderId", id`.
- Ошибку — один раз, на границе, где её обрабатывают.
- Не писать пароли, токены, персональные данные и тела запросов целиком.
- Идентификатор запроса или трассы — в каждой записи.
- В контейнере писать в stdout: сбор и ротация — дело платформы.
- Значения от пользователя передавать атрибутами, а не в сообщении: обработчики экранируют их.

## Параметры сборки

| Параметр | Действие |
|---|---|
| `-ldflags "-X pkg.var=v"` | задать строковую переменную |
| `-ldflags "-s -w"` | без таблицы символов и отладочных данных |
| `-trimpath` | убрать локальные пути из файла |
| `-tags` | включить файлы с тегами сборки |
| `-pgo` | оптимизация по профилю |
| `-race`, `-cover` | инструментированные сборки |
| `go version -m app` | модули и настройки сборки внутри файла |

`debug.ReadBuildInfo` отдаёт те же сведения изнутри программы, включая ревизию VCS, если сборка шла из репозитория.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем `slog` лучше `log`?</summary>

Уровни и структурные поля.

→ [основы](basics.ru.md#структурные-логи)

</details>

<details><summary>2. Кто ловит ключ без значения?</summary>

`go vet`.

→ [основы](basics.ru.md#пары-ключ-значение)

</details>

<details><summary>3. Где кончается разбор флагов?</summary>

На первом обычном аргументе или `--`.

→ [основы](basics.ru.md#флаги)

</details>

<details><summary>4. Чем `LookupEnv` отличается?</summary>

Различает пустую и отсутствующую.

→ [основы](basics.ru.md#переменные-окружения)

</details>

<details><summary>5. Когда проверять конфигурацию?</summary>

При старте, все ошибки сразу.

→ [продвинутая](advanced.ru.md#загрузка-конфигурации)

</details>

<details><summary>6. Как скрыть секрет?</summary>

Тип с `LogValue`.

→ [продвинутая](advanced.ru.md#уровни-и-секреты)

</details>

<details><summary>7. Что переопределить в обёртке обработчика?</summary>

`Handle`, `WithAttrs`, `WithGroup`.

→ [продвинутая](advanced.ru.md#свой-обработчик)

</details>

<details><summary>8. Как собрать под Linux arm64?</summary>

`GOOS=linux GOARCH=arm64 go build`.

→ [продвинутая](advanced.ru.md#сборка-и-поставка)

</details>

<details><summary>9. Где логировать ошибку?</summary>

Там, где её обрабатывают, один раз.

→ [эксперт](expert.ru.md#что-логировать)

</details>

<details><summary>10. Зачем `-trimpath`?</summary>

Убрать локальные пути.

→ [эксперт](expert.ru.md#параметры-сборки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Конфигурация и логи в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [log/slog](https://pkg.go.dev/log/slog)
- [Structured logging with slog](https://go.dev/blog/slog)
- [flag](https://pkg.go.dev/flag)
- [os](https://pkg.go.dev/os#LookupEnv)
- [Command go: build flags](https://pkg.go.dev/cmd/go#hdr-Compile_packages_and_dependencies)
- [Command link](https://pkg.go.dev/cmd/link)
