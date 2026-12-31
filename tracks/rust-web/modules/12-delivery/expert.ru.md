---
title: "12 · Производительность и поставка: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Производительность и поставка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Честное измерение

Генератор из базовой теории **закрытый**: клиент ждёт ответа, прежде чем спросить снова. Когда сервис замирает на секунду, замирают и клиенты, и в статистику попадают 32 медленных запроса вместо тысяч. Это «согласованное упущение» (coordinated omission). **Открытый** генератор шлёт запросы с заданной частотой независимо от ответов: `oha -q 5000 --latency-correction`, `wrk2`, сценарий `constant-arrival-rate` в k6.

Порядок: прогрев, несколько минут на постоянной частоте, затем повышение частоты до излома задержки. Рабочая нагрузка — не больше 60–70% от излома.

## Статическая сборка

Цель `x86_64-unknown-linux-musl` даёт файл без зависимости от glibc: он работает в пустом образе `scratch`. Цена — медленный распределитель памяти musl при многих потоках: подключают `mimalloc` или `jemalloc`. TLS берут на `rustls`, чтобы не зависеть от OpenSSL.

## Что ускоряет по-настоящему

| Приём | Когда помогает |
|---|---|
| меньше запросов к базе | почти всегда |
| другой распределитель памяти | много мелких выделений |
| `target-cpu` под свои серверы | вычисления |
| PGO (`cargo pgo`) | процессор — узкое место, 5–15% |
| `simd-json`, `sonic-rs` | большие JSON |

## Подвохи

- Предел открытых файлов (`ulimit -n`) ограничивает соединения; ошибка — «Too many open files».
- В контейнере Tokio берёт число потоков из доступных ядер. На Linux учитывается квота cgroup, но дробные ядра округляются: при `cpu: 500m` потоков всё равно не меньше одного, и он будет приостанавливаться.
- `panic = "abort"` отключает перехват паники: одна ошибка в обработчике завершит весь сервис. Для серверов обычно не подходит, а `CatchPanicLayer` бесполезен.
- `strip = true` убирает имена из трассы паники. Компромисс — `debug = "line-tables-only"` и отдельный файл символов.
- `target-cpu=native` в CI соберёт код под процессор сборщика: на другом сервере — «illegal instruction».
- `cargo install` без `--locked` берёт новые версии зависимостей.

## Вопросы с собеседований

<details>
<summary>Чем `release` отличается от `dev`?</summary>


Оптимизации включены, проверки переполнения и отладочные данные выключены.


</details>

<details>
<summary>Что делает LTO?</summary>


Оптимизирует через границы крейтов при компоновке; сборка дольше.


</details>

<details>
<summary>Почему p99 важнее среднего?</summary>


Показывает медленный хвост, который видят реальные люди.


</details>

<details>
<summary>Что такое согласованное упущение?</summary>


Закрытый генератор перестаёт слать запросы, пока сервис стоит, и занижает задержку.


</details>

<details>
<summary>Зачем многоэтапная сборка?</summary>


В образе остаётся только программа, без компилятора и исходников.


</details>

<details>
<summary>Когда нужен musl?</summary>


Для полностью статического файла и образа `scratch`.


</details>

<details>
<summary>Чем опасен `panic = "abort"` в сервере?</summary>


Одна паника завершает процесс.


</details>

<details>
<summary>Как сократить время сборки в CI?</summary>


Кэш зависимостей, меньше возможностей крейтов, быстрый компоновщик, `cargo check` вместо сборки там, где хватает.


</details>

<details>
<summary>Зачем `--locked`?</summary>


Чтобы собрались ровно те версии, что записаны в `Cargo.lock`.


</details>

<details>
<summary>С чего начать ускорение?</summary>


С измерения и профиля, обычно — с запросов к базе.


</details>

## Чек-лист code review

- `Cargo.lock` в репозитории, сборка с `--locked`.
- Образ без компилятора и не от root.
- SIGTERM обработан.
- Изменение ради скорости подтверждено числами.
- Паника не завершает сервис.

## Связанные материалы

- [Надёжность](../10-reliability/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Оптимизация и безопасность образов](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)
- [Развёртывание ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.ru.md)

## Источники

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [Coordinated omission: wrk2](https://github.com/giltene/wrk2#acknowledgements)
- [cargo-pgo](https://github.com/Kobzol/cargo-pgo)
