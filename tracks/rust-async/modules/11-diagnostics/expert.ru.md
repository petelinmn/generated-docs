---
title: "11 · Диагностика и производительность: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Диагностика и производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Бюджет опросов

Задача, у которой в канале всегда есть данные, никогда не получила бы `Pending` и не уступила бы поток. Tokio даёт каждой **бюджет** (cooperative budget): после определённого числа операций ресурсы Tokio сами возвращают `Pending`. Чистым вычислениям бюджет не помогает: там ставят `yield_now().await` или выносят работу.

Ориентир авторов Tokio: между двумя `await` должно проходить не больше 10–100 микросекунд.

## Настройка исполнителя

| Параметр | По умолчанию | Когда менять |
|---|---|---|
| `worker_threads` | число ядер | контейнер с ограничением процессора |
| `max_blocking_threads` | 512 | много `spawn_blocking` |
| `thread_keep_alive` | 10 с | редкие всплески блокирующей работы |
| `global_queue_interval` | подбирается сам | задержка новых задач |

`TOKIO_WORKER_THREADS` меняет число потоков без пересборки.

## Профилирование

- Отладочная сборка медленнее в десятки раз: измеряют только `--release` с `debug = "line-tables-only"`.
- На flamegraph асинхронные функции видны как `{{closure}}` внутри `poll`; глубина стека отражает вложенность `await`.
- Время **ожидания** профилировщик процессора не показывает: для него нужны спаны.
- Частые мелкие `spawn` стоят выделения памяти и пробуждения; объединяйте их `join!` или [`buffer_unordered`](../06-streams/overview.ru.md).

## Подвохи

- `block_on` внутри асинхронного кода паникует: «Cannot start a runtime from within a runtime».
- `block_in_place` работает только на многопоточном исполнителе и останавливает соседние ветви той же задачи.
- DNS в `TcpStream::connect("host:80")` идёт через `getaddrinfo` в блокирующем пуле: медленный DNS занимает его.
- Забытый `await` у `tx.send(…)` — предупреждение компилятора, а не ошибка: включите `#![deny(unused_must_use)]`.
- `RUST_LOG` на уровне `trace` сам по себе может быть узким местом; фильтруйте по целям.

## Вопросы с собеседований

<details>
<summary>Как понять, что исполнитель заблокирован?</summary>


Таймеры опаздывают, а метрика занятости одного потока держится на максимуме.


</details>

<details>
<summary>Сколько можно работать без `await`?</summary>


Ориентир — до 100 микросекунд.


</details>

<details>
<summary>Почему стек потока не помогает найти зависшую задачу?</summary>


Ждущая задача — структура в куче, на стеке её нет.


</details>

<details>
<summary>Что делает кооперативный бюджет?</summary>


Заставляет задачу уступить после множества готовых операций Tokio.


</details>

<details>
<summary>Чем опасен `span.enter()` в `async`?</summary>


Спан остаётся открытым на время ожидания и захватывает чужие записи.


</details>

<details>
<summary>Как избежать взаимной блокировки?</summary>


Единый порядок замков или один владелец.


</details>

<details>
<summary>Что покажет рост числа живых задач?</summary>


Утечку задач или отсутствие предела.


</details>

<details>
<summary>Где брать время ожидания?</summary>


Из спанов, а не из профиля процессора.


</details>

<details>
<summary>Зачем уменьшать `worker_threads` в контейнере?</summary>


Чтобы число потоков соответствовало выделенным ядрам.


</details>

<details>
<summary>Что делать с вычислением на 50 мс?</summary>


`spawn_blocking` или пул вроде `rayon`.


</details>

## Чек-лист code review

- В асинхронном коде нет `std::thread::sleep`, `std::fs` и синхронных клиентов.
- У каждого внешнего ожидания есть предел.
- Секреты исключены из `#[instrument]`.
- Замки берутся в одном порядке.
- Число задач и длина очередей ограничены и измеряются.

## Связанные материалы

- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Alice Ryhl: what is blocking](https://ryhl.io/blog/async-what-is-blocking/)
- [tokio::task::coop](https://docs.rs/tokio/1/tokio/task/coop/index.html)
- [runtime::Builder](https://docs.rs/tokio/1/tokio/runtime/struct.Builder.html)
