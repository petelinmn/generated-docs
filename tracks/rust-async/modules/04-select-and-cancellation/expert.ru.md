---
title: "04 · select! и отмена: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! и отмена: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Что можно бросать

Свойство указано в документации каждого метода, в разделе «Cancel safety».

| Операция | Безопасна | Что теряется |
|---|---|---|
| `mpsc::Receiver::recv` | да | ничего |
| `mpsc::Sender::send` | нет | сообщение; замена — `reserve` |
| `TcpListener::accept` | да | ничего |
| `AsyncReadExt::read` | да | ничего |
| `AsyncReadExt::read_exact`, `read_to_end` | нет | прочитанная часть |
| `AsyncWriteExt::write_all` | нет | неизвестно, сколько записано |
| `Mutex::lock`, `Semaphore::acquire` | нет | место в очереди |
| `sleep`, `interval.tick` | да | ничего |

Для `lock` и `acquire` данные не пропадают, но ожидание начинается заново.

## Способы защитить работу

1. Вынести работу в `tokio::spawn` и ждать `JoinHandle`: бросается ожидание, а не работа.
2. Хранить состояние в структуре, а не в локальных переменных будущего.
3. Разделить операцию на безопасное ожидание и короткий синхронный шаг: `reserve().await`, затем `send`.
4. Сделать операцию повторяемой: запись по ключу идемпотентности.

## Как устроена отмена

Компилятор превращает `async fn` в конечный автомат, а локальные переменные, живущие через `await`, становятся его полями. Уничтожение автомата вызывает `Drop` для полей текущего состояния. Отсюда ограничения:

- `Drop` синхронный: `await` в нём невозможен, поэтому асинхронная очистка (отправить `ROLLBACK`, закрыть соединение вежливо) требует отдельной задачи;
- задача, которая не доходит до `await`, не отменяется;
- закрытие `spawn_blocking` невозможно: синхронная функция доработает до конца.

## Подвохи

- Отменить будущее могут и без `select!`: `timeout`, `JoinHandle::abort`, разрыв соединения клиентом в hyper, `try_join!` при первой ошибке.
- Паника в теле ветви происходит уже после уничтожения остальных ветвей.
- `interval` в ветви создают до цикла. Созданный внутри цикла, он сразу срабатывает на каждом шаге.
- `sleep` в ветви цикла отсчитывается заново на каждом шаге: это таймер простоя, а не общий срок.

## Вопросы с собеседований

<details>
<summary>Что происходит с невыбранными ветвями?</summary>


Их будущие уничтожаются, выполнение останавливается на последнем `await`.


</details>

<details>
<summary>Чем `select!` отличается от `join!`?</summary>


Первый берёт один результат и бросает остальные, второй ждёт все.


</details>

<details>
<summary>Выполняются ли ветви параллельно на разных ядрах?</summary>


Нет, в одной задаче по очереди.


</details>

<details>
<summary>Что такое безопасность отмены?</summary>


Возможность бросить операцию на `await` без потери данных.


</details>

<details>
<summary>Безопасен ли `read_exact`?</summary>


Нет: прочитанная часть пропадёт.


</details>

<details>
<summary>Как не потерять сообщение в `send` внутри `select!`?</summary>


Ждать `reserve`, а отправлять через полученное разрешение.


</details>

<details>
<summary>Зачем `biased`?</summary>


Задать приоритет ветвей.


</details>

<details>
<summary>Почему нужен `tokio::pin!`?</summary>


Чтобы опрашивать одно и то же будущее по ссылке на разных шагах цикла.


</details>

<details>
<summary>Можно ли выполнить `await` в `Drop`?</summary>


Нет. Очистку передают отдельной задаче.


</details>

<details>
<summary>Останавливает ли уничтожение `JoinHandle` задачу?</summary>


Нет, для этого есть `abort`.


</details>

## Чек-лист code review

- В ветвях цикла только операции, безопасные для отмены.
- Накопленные данные хранятся вне ветвей.
- Таймеры созданы до цикла.
- При `biased` частый источник стоит последним.
- Обработано закрытие каждого канала.

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [select!: cancellation safety](https://docs.rs/tokio/1/tokio/macro.select.html#cancellation-safety)
- [mpsc::Sender::reserve](https://docs.rs/tokio/1/tokio/sync/mpsc/struct.Sender.html#method.reserve)
- [JoinHandle](https://docs.rs/tokio/1/tokio/task/struct.JoinHandle.html)
