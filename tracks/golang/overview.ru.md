---
title: "Go"
lang: ru
track: golang
kind: track
doc: overview
slug: golang
tags: [golang, concurrency, goroutines, backend]
versions: "Go 1.27"
default_level: 4
status: draft
updated: 2026-12-28
---

# Go

🌐 **Русский** · [English](overview.en.md)

## Коротко

Go (golang) — статически типизированный компилируемый язык со сборщиком мусора, созданный в Google. Он намеренно невелик: мало конструкций, один стиль форматирования, инструменты для сборки, тестов и профилирования входят в поставку. Конкурентность встроена в язык: горутины (goroutines) и каналы (channels). Программа собирается в один исполняемый файл, что удобно для сервисов, контейнеров и консольных утилит.

**Пререквизиты:** любой язык программирования и командная строка. Полезно сравнивать с [C#](../csharp/overview.ru.md) и [Python](../python/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | Go 1.27 (`go version`) |
| Редактор | VS Code с расширением Go (сервер `gopls`) |
| Форматирование и проверки | `gofmt`, `go vet`, `go fix` |
| Код модуля | уровни 1–4 без `code/`: примеры внутри документов |
| Тесты уровня 6 | стандартный пакет `testing`, `go test ./...` в `code/` |
| Запустить пример | сохранить в `main.go`, затем `go mod init learn` и `go run .` |

> Примеры в документах — законченные программы: их можно скопировать в `main.go` и запустить. Вывод в тексте получен запуском на Go 1.27 под Windows.

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы и инструменты](modules/01-basics-and-toolchain/overview.ru.md) — `go` и `go.mod`, переменные, типы, константы, управление потоком
- [02 · Срезы, словари, строки](modules/02-slices-maps-strings/overview.ru.md) — массивы, `append`, общая память, `map`, руны и UTF-8
- [03 · Функции, структуры, методы](modules/03-functions-structs-methods/overview.ru.md) — несколько результатов, `defer`, замыкания, указатели, получатели
- [04 · Интерфейсы](modules/04-interfaces/overview.ru.md) — неявная реализация, встраивание, type switch, nil в интерфейсе
- [05 · Ошибки](modules/05-errors/overview.ru.md) — значения ошибок, обёртывание, `errors.Is` и `AsType`, `panic` и `recover`
- [06 · Пакеты и модули](modules/06-packages-and-modules/overview.ru.md) — экспорт, `internal`, версии, `go.sum`, workspaces
- [07 · Тестирование](modules/07-testing/overview.ru.md) — табличные тесты, бенчмарки, fuzzing, покрытие, `synctest`

### Часть 2. Продвинутые темы

- [08 · Дженерики и итераторы](modules/08-generics-and-iterators/overview.ru.md) — параметры типов, ограничения, обобщённые методы, range по функциям
- [09 · Горутины и каналы](modules/09-goroutines-and-channels/overview.ru.md) — запуск, каналы, `select`, конвейеры, утечки
- [10 · Синхронизация и context](modules/10-synchronization-and-context/overview.ru.md) — `Mutex`, `WaitGroup`, `Once`, атомики, отмена и таймауты
- [11 · Ввод-вывод и кодирование](modules/11-io-and-encoding/overview.ru.md) — `io.Reader` и `Writer`, файлы, JSON, время
- [12 · HTTP-сервисы](modules/12-http-services/overview.ru.md) — `net/http`, маршруты, middleware, клиент, таймауты, остановка
- [13 · Базы данных](modules/13-databases/overview.ru.md) — `database/sql`, пул, транзакции, `NULL`, инъекции
- [14 · Логи и конфигурация](modules/14-logging-and-configuration/overview.ru.md) — `log/slog`, флаги, окружение, сборка и поставка

### Часть 3. Темы для опытных

- [15 · Память и сборщик мусора](modules/15-memory-and-gc/overview.ru.md) — стек и куча, escape analysis, `GOGC`, `GOMEMLIMIT`
- [16 · Планировщик и модель памяти](modules/16-scheduler-and-memory-model/overview.ru.md) — G, M, P, вытеснение, happens-before, детектор гонок
- [17 · Производительность и профилирование](modules/17-performance-and-profiling/overview.ru.md) — бенчмарки, `pprof`, трассировка, PGO
- [18 · Reflect, unsafe и генерация кода](modules/18-reflection-unsafe-and-codegen/overview.ru.md) — `reflect`, теги, `unsafe`, `go generate`, build tags, cgo
- [19 · Проектирование и идиомы](modules/19-design-and-idioms/overview.ru.md) — структура проекта, зависимости, API пакетов, типичные ошибки

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [Go: веб-сервисы](../go-web/overview.ru.md) — дочерний трек
- [Go: базы данных](../go-databases/overview.ru.md) — дочерний трек
- [Операторы Kubernetes на Go](../kubernetes-operators/overview.ru.md) — дочерний трек
- [C#](../csharp/overview.ru.md) и [Python](../python/overview.ru.md) — другой подход к ошибкам, типам и конкурентности
- [Docker](../docker/overview.ru.md) и [Kubernetes](../kubernetes/overview.ru.md) — оба написаны на Go; контейнеризация Go-сервисов
- [System Design](../system-design/overview.ru.md) — сервисы, которые на Go часто пишут
- [PostgreSQL](../postgresql/overview.ru.md) — база данных для сервисов
- [Go: конкурентность](../go-concurrency/overview.ru.md) — дочерний трек
- [Go: микросервисы](../go-microservices/overview.ru.md) — дочерний трек

## Источники

- [The Go Programming Language Specification](https://go.dev/ref/spec)
- [Effective Go](https://go.dev/doc/effective_go)
- [Standard library](https://pkg.go.dev/std)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
