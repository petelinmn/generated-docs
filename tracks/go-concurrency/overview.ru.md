---
title: "Go: конкурентность"
lang: ru
track: go-concurrency
kind: track
doc: overview
slug: go-concurrency
tags: [golang, concurrency, goroutines, channels]
versions: "Go 1.27"
default_level: 4
status: draft
updated: 2026-12-31
---

# Go: конкурентность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о конкурентных программах на [Go](../golang/overview.ru.md): паттерны на горутинах и каналах, отмена, обратное давление, модель памяти и поиск ошибок. Первое знакомство — в модулях 09, 10 и 16 трека Go.

**Пререквизиты:** Go: модули 01–05, 09, 10.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — обработка потока заказов интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Toolchain | Go 1.27 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `go mod init learn`, вставить код в `main.go`, `go run .` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Жизненный цикл горутин](modules/01-goroutine-lifecycle/overview.ru.md) — запуск и завершение, владелец горутины, паника
- [02 · Паттерны каналов](modules/02-channel-patterns/overview.ru.md) — направления, закрытие, `nil`-канал, `select`
- [03 · Отмена и сроки](modules/03-cancellation/overview.ru.md) — `context`, причины отмены, освобождение ресурсов
- [04 · Пулы и ограничение параллелизма](modules/04-worker-pools/overview.ru.md) — worker pool, семафор, `errgroup`

### Часть 2. Продвинутые темы

- [05 · Конвейеры](modules/05-pipelines/overview.ru.md) — стадии, fan-out и fan-in, порядок результатов
- [06 · Обратное давление](modules/06-backpressure/overview.ru.md) — буферы, перегрузка, отбрасывание, лимиты частоты
- [07 · Общее состояние](modules/07-shared-state/overview.ru.md) — мьютексы, `sync.Once`, `sync.Pool`, `singleflight`
- [08 · Тестирование](modules/08-testing-concurrency/overview.ru.md) — `testing/synctest`, детектор гонок, поиск утечек

### Часть 3. Темы для опытных

- [09 · Модель памяти и атомики](modules/09-memory-model-and-atomics/overview.ru.md) — happens-before, `sync/atomic`, lock-free структуры
- [10 · Отладка](modules/10-debugging/overview.ru.md) — взаимные блокировки, `pprof`, execution tracer
- [11 · Производительность](modules/11-performance/overview.ru.md) — конкуренция за блокировки, шардирование, ложное разделение

## Связанные треки

- [Go](../golang/overview.ru.md)
- [Операционные системы](../operating-systems/overview.ru.md)

## Источники

- [The Go Memory Model](https://go.dev/ref/mem)
- [Pipelines and cancellation](https://go.dev/blog/pipelines)
