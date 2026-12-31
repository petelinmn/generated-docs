---
title: "03 · Каналы и синхронизация: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 03 · Каналы и синхронизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Свойства каналов

| Канал | Отправители | Получатели | Буфер | Отставший |
|---|---|---|---|---|
| `mpsc` | много | один | ограниченный или нет | отправитель ждёт |
| `oneshot` | один | один | одно значение | — |
| `broadcast` | много | много | кольцевой | теряет старые |
| `watch` | один или несколько | много | последнее значение | пропускает промежуточные |

Прочие средства: `Semaphore`, `Notify`, `RwLock`, `Barrier`, `OnceCell`.

## Подвохи

- Ёмкость `mpsc::channel(0)` вызывает панику.
- Цикл из ограниченных каналов между задачами может взаимно заблокироваться.
- Ожидание ответа при удерживаемом замке, который нужен отвечающему, — тоже взаимная блокировка.
- `watch::Receiver::borrow` удерживает внутренний замок на чтение: не держите ссылку через `await`.
- `Mutex` из стандартной библиотеки «отравляется» после паники держателя; `tokio::sync::Mutex` нет.
- Сообщения в очереди теряются, если уничтожить получателя.

## Вопросы с собеседований

<details>
<summary>Что такое обратное давление?</summary>


Замедление отправителей, когда получатель не успевает.


</details>

<details>
<summary>Когда `recv` вернёт `None`?</summary>


Когда все отправители уничтожены и очередь пуста.


</details>

<details>
<summary>Чем `broadcast` отличается от `watch`?</summary>


Первый доставляет значения по очереди, второй только последнее.


</details>

<details>
<summary>Для чего `oneshot`?</summary>


Один ответ.


</details>

<details>
<summary>Когда нужен асинхронный мьютекс?</summary>


Когда замок держат через `await`.


</details>

<details>
<summary>Что такое актор?</summary>


Задача, единолично владеющая состоянием.


</details>

<details>
<summary>Как завершить актора?</summary>


Уничтожить всех отправителей.


</details>

<details>
<summary>Почему опасен неограниченный канал?</summary>


Память растёт без предела.


</details>

<details>
<summary>Что такое отравление мьютекса?</summary>


Отметка, что держатель запаниковал.


</details>

<details>
<summary>Гарантирован ли порядок сообщений?</summary>


В пределах одного отправителя.


</details>

## Чек-лист code review

- Каналы ограничены, ёмкость обоснована.
- Есть путь завершения получателя.
- Замки не держатся через `await` без нужды.
- Нет циклов ожидания между задачами.
- Обработаны `Lagged` и закрытие.

## Связанные материалы

- [Runtime и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Многопоточность (Rust)](../../../rust/modules/12-concurrency/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)

## Источники

- [tokio::sync](https://docs.rs/tokio/1/tokio/sync/)
- [Shared state](https://tokio.rs/tokio/tutorial/shared-state)
