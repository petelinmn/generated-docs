---
title: "12 · Проектирование асинхронных программ: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Проектирование асинхронных программ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Нужен ли async вообще

| Задача | Лучший выбор |
|---|---|
| тысячи соединений, почти всё время ожидание | Tokio |
| вычисления на всех ядрах | `rayon` |
| утилита с десятком файлов | потоки или последовательный код |
| и то и другое | Tokio для ввода-вывода, `rayon` с `oneshot` для вычислений |

## Структурная параллельность

Правило: задача не живёт дольше того, кто её создал. `JoinSet` и `join!` его соблюдают, одинокий `tokio::spawn` — нет: его результат и паника теряются. Поэтому `JoinHandle` не выбрасывают молча. Полноценной области видимости для `spawn` с заимствованием (как `std::thread::scope`) в Tokio нет: будущее могут забыть через `mem::forget`, и ссылки стали бы недействительны.

## Библиотека и исполнитель

Библиотека, вызывающая `tokio::spawn`, привязывает пользователя к Tokio. Мягче: возвращать будущее, а запуск оставить вызывающему, или принимать `AsyncRead + AsyncWrite`. Скрывать `block_on` внутри синхронного API опасно: из асинхронного кода он паникует.

## Пример code review

Изменение: «обновлять остатки по всем магазинам».

```rust
async fn refresh(state: Arc<Mutex<HashMap<u32, u32>>>, shops: Vec<u32>) {
    let mut stock = state.lock().unwrap();
    for shop in shops {
        let left = fetch(shop).await;
        stock.insert(shop, left);
    }
}
```

Замечания ревьюера:

1. **Важно.** Замок держится через `await`: будущее не `Send`, а если его запустить на одном потоке, читатели встанут на всё время обхода.
2. **Важно.** `fetch` без предела времени: один молчащий магазин остановит обновление навсегда.
3. **Средне.** Запросы идут по одному, хотя независимы.

Исправление:

```rust
async fn refresh(state: Arc<Mutex<HashMap<u32, u32>>>, shops: Vec<u32>) {
    let fresh: HashMap<u32, u32> = stream::iter(shops)
        .map(|shop| async move {
            let left = timeout(Duration::from_secs(2), fetch(shop)).await;
            left.inspect_err(|_| tracing::warn!(shop, "no answer")).ok().map(|left| (shop, left))
        })
        .buffer_unordered(8)
        .filter_map(std::future::ready)
        .collect()
        .await;
    state.lock().unwrap().extend(fresh);
}
```

Замок берётся на мгновение, запросы параллельны и ограничены, молчащий магазин оставляет прежнее значение.

## Подвохи

- Два актора, спрашивающие друг друга с ожиданием ответа, блокируются, как два замка. Связи должны идти в одну сторону.
- Предел очереди без таймаута у отправителя переносит зависание на уровень выше.
- Повторы на каждом уровне перемножаются: три на трёх уровнях — 27 запросов. Повторяет один уровень.
- Сообщения в очереди актора теряются при панике.
- `select!` с обработкой внутри ветви актора не читает очередь, пока обрабатывает: долгую работу запускают отдельно, а результат присылают сообщением.

## Вопросы с собеседований

<details>
<summary>Чем актор лучше мьютекса?</summary>


Операции с ожиданием не держат замок, есть очередь и обратное давление.


</details>

<details>
<summary>Когда актор не нужен?</summary>


Для коротких изменений и состояния, живущего в базе.


</details>

<details>
<summary>Как актор узнаёт, что пора остановиться?</summary>


Канал закрылся: дескрипторов не осталось.


</details>

<details>
<summary>Почему быстрый отказ лучше длинной очереди?</summary>


Иначе система тратит время на работу, которую уже никто не ждёт.


</details>

<details>
<summary>Что такое структурная параллельность?</summary>


Время жизни дочерних задач ограничено временем жизни создателя.


</details>

<details>
<summary>Что происходит с паникой в `spawn`?</summary>


Попадает в `JoinHandle`; если его выбросить, теряется.


</details>

<details>
<summary>Как не сделать сто одинаковых запросов?</summary>


Объединить через `OnceCell` или кэш с этой возможностью.


</details>

<details>
<summary>Почему ядро делают синхронным?</summary>


Его проще проверять и вызывать откуда угодно.


</details>

<details>
<summary>Как совместить Tokio и вычисления?</summary>


Считать в `rayon` или `spawn_blocking`, результат вернуть через `oneshot`.


</details>

<details>
<summary>Чем опасны повторы на нескольких уровнях?</summary>


Их число перемножается.


</details>

## Чек-лист code review

- У каждой задачи есть владелец, ожидающий её конца.
- У очередей и групп задач есть предел.
- Замок не живёт через `await`.
- Правила отделены от ввода-вывода.
- Остановка проверена тестом.

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Проектирование и идиомы (Rust)](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Rust: веб-сервисы](../../../rust-web/overview.ru.md)

## Источники

- [Alice Ryhl: actors with Tokio](https://ryhl.io/blog/actors-with-tokio/)
- [Notes on structured concurrency](https://vorpus.org/blog/notes-on-structured-concurrency-or-go-statement-considered-harmful/)
- [AWS: using load shedding to avoid overload](https://aws.amazon.com/builders-library/using-load-shedding-to-avoid-overload/)
