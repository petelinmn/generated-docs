---
title: "09 · Тестирование асинхронного кода: экспертная теория"
lang: ru
track: rust-async
kind: module
doc: expert
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование асинхронного кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Опрос по шагам

`tokio_test::task::spawn` позволяет вызывать `poll` вручную и видеть, разбудили ли задачу. Исполнитель не нужен, порядок событий задан полностью:

```rust
use tokio::sync::Semaphore;

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;
    use tokio_test::{assert_pending, assert_ready_ok, task};

    #[test]
    fn a_waiter_wakes_when_a_table_is_free() {
        let tables = Semaphore::new(1);
        let guest = tables.try_acquire().unwrap();

        let mut next = task::spawn(tables.acquire());
        assert_pending!(next.poll());

        drop(guest);
        assert!(next.is_woken());
        let _table = assert_ready_ok!(next.poll());
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Так проверяют собственные `Future` и примитивы синхронизации: потерянное пробуждение видно сразу по `is_woken`.

## Параметры атрибута

| Параметр | Значение |
|---|---|
| `flavor = "current_thread"` | по умолчанию, один поток |
| `flavor = "multi_thread", worker_threads = 4` | настоящая параллельность |
| `start_paused = true` | остановленные часы, только для одного потока |

`time::advance(d)` переводит часы вручную; автоматический прыжок не происходит, пока выполняется `spawn_blocking`.

## Гонки

Тест на нескольких потоках ловит гонку случайно. Крейт `loom` перебирает возможные чередования потоков для кода, написанного на его заменах `std::sync`. Он нужен авторам примитивов; прикладному коду хватает каналов и мьютексов.

> ⚠️ Проверить: `loom` описан по документации, в этом модуле не запускался.

## Подвохи

- На остановленных часах два таймера с одинаковым сроком срабатывают в одном прыжке, порядок задач между ними не обещан.
- `reqwest` и настоящие сокеты с остановленным временем дают ложные таймауты: сеть ещё не ответила, а часы уже прыгнули. Такие тесты запускают на обычных часах.
- `static` и `OnceCell` с клиентом Tokio ломаются: исполнитель первого теста уже уничтожен, а клиент привязан к нему.
- Однопоточный исполнитель скрывает ошибки `Send`, но не гонок в базе: для них берут `multi_thread`.
- `cargo test` запускает тесты параллельно; общие порты, файлы и переменные среды мешают друг другу.

## Вопросы с собеседований

<details>
<summary>Что делает `#[tokio::test]`?</summary>


Создаёт исполнитель и выполняет на нём тело теста.


</details>

<details>
<summary>Как проверить часовой таймаут быстро?</summary>


Остановленным временем: `start_paused = true`.


</details>

<details>
<summary>Почему код должен использовать `tokio::time::Instant`?</summary>


Он следует часам Tokio, стандартный — нет.


</details>

<details>
<summary>Заметит ли тест панику в `spawn`?</summary>


Только если дождаться `JoinHandle`.


</details>

<details>
<summary>Чем плох `sleep` в тестах?</summary>


Медленно и ненадёжно на загруженной машине.


</details>

<details>
<summary>Как проверить сетевой протокол без сети?</summary>


Обобщить код по `AsyncRead + AsyncWrite`, подставить `duplex` или `tokio_test::io`.


</details>

<details>
<summary>Как воспроизвести конкретное чередование?</summary>


Опрашивать будущие вручную через `tokio_test::task`.


</details>

<details>
<summary>Для чего `loom`?</summary>


Перебрать чередования потоков в коде синхронизации.


</details>

<details>
<summary>Почему остановленное время мешает настоящей сети?</summary>


Часы прыгают к таймауту, пока ответ ещё в пути.


</details>

<details>
<summary>Как проверить безопасность отмены?</summary>


Опросить, бросить, убедиться, что данные не потеряны.


</details>

## Чек-лист code review

- Нет `sleep` ради синхронизации.
- Все задачи теста завершены или прерваны.
- Время измеряется часами Tokio.
- Порты и файлы у каждого теста свои.
- Проверены и ошибка, и таймаут, и остановка.

## Связанные материалы

- [Async в трейтах и замыканиях](../08-async-traits-and-closures/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)

## Источники

- [tokio::test](https://docs.rs/tokio/1/tokio/attr.test.html)
- [tokio_test::task](https://docs.rs/tokio-test/0.4/tokio_test/task/index.html)
- [loom](https://docs.rs/loom/latest/loom/)
