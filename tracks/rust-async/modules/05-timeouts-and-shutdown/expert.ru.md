---
title: "05 · Таймауты и остановка: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Таймауты и остановка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Сигналы операционной системы

`Ctrl+C` приходит от человека, `SIGTERM` — от Docker, Kubernetes и systemd. Слушать нужно оба:

```rust
use tokio::signal;

async fn stop_signal() {
    let ctrl_c = async { signal::ctrl_c().await.expect("cannot listen for Ctrl+C") };

    #[cfg(unix)]
    let terminate = async {
        signal::unix::signal(signal::unix::SignalKind::terminate())
            .expect("cannot listen for SIGTERM")
            .recv()
            .await;
    };
    #[cfg(not(unix))]
    let terminate = std::future::pending::<()>();

    tokio::select! {
        _ = ctrl_c => {}
        _ = terminate => {}
    }
}
```

> ⚠️ Проверить: функция собирается по документации Tokio, но реакция на `SIGTERM` в этом модуле не запускалась: опыты проводились на Windows.

После первого `ctrl_c()` Tokio навсегда заменяет стандартную реакцию на сигнал: второй `Ctrl+C` уже не завершит процесс сам. Повторный сигнал удобно трактовать как «выйти немедленно».

## Порядок остановки

1. Перестать принимать новое: закрыть слушающий сокет, прекратить чтение очереди.
2. Сообщить задачам токеном.
3. Дождаться начатого с пределом времени.
4. Закрыть общее: пул базы, отправку метрик и журнала.
5. Выйти с кодом, который отличает чистую остановку от принудительной.

## Справочник

| Средство | Поведение |
|---|---|
| `timeout(d, f)` | относительный предел; при `Duration::ZERO` операция опрашивается один раз |
| `timeout_at(t, f)` | предел по моменту времени |
| `token.cancelled()` | безопасно для отмены, срабатывает и после уже сделанного `cancel` |
| `token.run_until_cancelled(f)` | `Some(результат)` или `None` |
| `token.drop_guard()` | `cancel` при уничтожении |
| `tracker.close()` и `wait()` | закрытие не мешает добавлять задачи, но разрешает `wait` завершиться |
| `JoinSet` | прерывает задачи при своём уничтожении; `TaskTracker` — нет |

## Подвохи

- Таймер Tokio имеет точность около миллисекунды.
- `timeout` вокруг `write_all` оставляет соединение в неизвестном состоянии: его закрывают, а не используют дальше.
- Вложенные таймауты: внутренний должен быть меньше внешнего, иначе сработает внешний и подробности ошибки пропадут.
- Задачи `spawn_blocking` не прерываются, и уничтожение исполнителя ждёт их. `Runtime::shutdown_timeout` ограничивает это ожидание.
- Токен, созданный внутри цикла переподключения, не связан с остановкой программы. Нужен `child_token`.

## Вопросы с собеседований

<details>
<summary>Что возвращает `timeout`?</summary>


`Result`, где `Err(Elapsed)` означает истёкшее время.


</details>

<details>
<summary>Что происходит с операцией по таймауту?</summary>


Её будущее уничтожается; удалённая сторона об этом может не узнать.


</details>

<details>
<summary>Чем срок лучше таймаута на шаг?</summary>


Ограничивает сумму, а не каждую часть.


</details>

<details>
<summary>Чем токен лучше `abort`?</summary>


Задача сама выбирает место остановки и убирает за собой.


</details>

<details>
<summary>Почему `wait` может не вернуться?</summary>


`TaskTracker` не закрыт или задача не слушает токен.


</details>

<details>
<summary>Зачем предел на остановку?</summary>


Иначе процесс убьют извне без очистки.


</details>

<details>
<summary>Почему `timeout` не прервал синхронную функцию?</summary>


Пока она работает, таймер никто не опрашивает.


</details>

<details>
<summary>Какой сигнал посылает Kubernetes?</summary>


`SIGTERM`, затем `SIGKILL` по истечении отсрочки.


</details>

<details>
<summary>Распространяется ли отмена от дочернего токена к родителю?</summary>


Нет.


</details>

<details>
<summary>Что закрывают последним?</summary>


Общие ресурсы: пул, журнал, метрики.


</details>

## Чек-лист code review

- У каждого внешнего вызова есть предел.
- Долгие циклы слушают токен.
- После `cancel` есть ожидание с пределом.
- Обрабатывается `SIGTERM`.
- Повтор после таймаута идемпотентен.

## Связанные материалы

- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [context и синхронизация (Go)](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [tokio::signal](https://docs.rs/tokio/1/tokio/signal/index.html)
- [CancellationToken](https://docs.rs/tokio-util/0.7/tokio_util/sync/struct.CancellationToken.html)
- [Runtime::shutdown_timeout](https://docs.rs/tokio/1/tokio/runtime/struct.Runtime.html#method.shutdown_timeout)
