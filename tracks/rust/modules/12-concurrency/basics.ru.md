---
title: "12 · Многопоточность: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 12 · Многопоточность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Умные указатели из [модуля 11](../11-smart-pointers/basics.ru.md) работали в одном потоке. Параллельный код выполняется одновременно в нескольких потоках (threads) и обычно делит данные. Типичные ошибки такого кода — гонки данных (data races): два потока меняют одно значение без согласования. В Rust такие ошибки отсеивает компилятор. К концу модуля читатель умеет:

- запускать потоки и получать результат через `join`;
- безопасно брать локальные данные через `thread::scope`;
- передавать значения каналами (`mpsc`);
- делить изменяемое состояние через `Arc<Mutex<T>>`.

## Модель: общая кухня

Потоки — повара на общей кухне. **Передача сообщений** (канал, `mpsc`) — повара передают блюда по ленте и ничего не делят. **Общее состояние** (`Mutex`) — одна разделочная доска с замком: берёшь — работаешь — замок снимается, когда `guard` исчезает. `Arc` — несколько ключей от кухни, безопасных для разных поваров. Правила безопасности записаны в типах: маркерный трейт `Send` означает «значение можно передать в другой поток», `Sync` — «на значение можно ссылаться из нескольких потоков». Компилятор сам проверяет их у каждого типа.

```mermaid
flowchart LR
  M["main"] -->|"spawn(move ..)"| T1["thread 1"]
  M -->|"spawn(move ..)"| T2["thread 2"]
  T1 -->|"tx.send"| CH[("channel")]
  T2 -->|"tx.send"| CH
  CH -->|"rx.iter()"| M
  T1 -.->|"lock()"| MX["Arc&lt;Mutex&lt;T&gt;&gt;"]
  T2 -.->|"lock()"| MX
```

## Запуск потока

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3, 4];
    let handle = thread::spawn(move || numbers.iter().sum::<i32>());
    println!("{}", handle.join().unwrap()); // join returns the closure's value
}
```

```text
10
```

Поток может пережить вызвавшую функцию, поэтому заимствовать локальные переменные нельзя:

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3];
    let handle = thread::spawn(|| println!("{numbers:?}"));
    handle.join().unwrap();
}
```

```text
error[E0373]: closure may outlive the current function, but it borrows `numbers`, which is owned by the current function
 --> main.rs:5:32
  |
5 |     let handle = thread::spawn(|| println!("{numbers:?}"));
  |                                ^^            ------- `numbers` is borrowed here
  |                                |
  |                                may outlive borrowed value `numbers`
  |
note: function requires argument type to outlive `'static`
 --> main.rs:5:18
  |
5 |     let handle = thread::spawn(|| println!("{numbers:?}"));
  |                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
help: to force the closure to take ownership of `numbers` (and any other referenced variables), use the `move` keyword
  |
5 |     let handle = thread::spawn(move || println!("{numbers:?}"));
  |                                ++++
```

## Потоки в области видимости

```rust
use std::thread;

fn main() {
    let numbers = vec![1, 2, 3, 4, 5, 6];
    let mut total = 0;
    thread::scope(|s| {
        let (left, right) = numbers.split_at(3); // borrowing locals is fine here
        let a = s.spawn(move || left.iter().sum::<i32>());
        let b = s.spawn(move || right.iter().sum::<i32>());
        total = a.join().unwrap() + b.join().unwrap();
    }); // every thread has finished at this point
    println!("{total} {numbers:?}");
}
```

```text
21 [1, 2, 3, 4, 5, 6]
```

## Каналы

```rust
use std::sync::mpsc;
use std::thread;

fn main() {
    let (tx, rx) = mpsc::channel();
    for worker in 1..=3 {
        let tx = tx.clone();
        thread::spawn(move || tx.send(worker * 10).unwrap());
    }
    drop(tx); // otherwise the loop below would never end

    let mut results: Vec<i32> = rx.iter().collect();
    results.sort(); // arrival order is not defined
    println!("{results:?}");
}
```

```text
[10, 20, 30]
```

`send` перемещает значение: отправитель больше не может им пользоваться. Приёмник завершает обход, когда уничтожены все отправители.

## Mutex

```rust
use std::sync::Mutex;
use std::thread;

fn main() {
    let counter = Mutex::new(0);
    thread::scope(|s| {
        for _ in 0..8 {
            s.spawn(|| {
                for _ in 0..1000 {
                    *counter.lock().unwrap() += 1; // unlocked when the guard drops
                }
            });
        }
    });
    println!("{}", counter.into_inner().unwrap());
}
```

```text
8000
```

`lock` возвращает `LockResult` с охранником (guard). До данных не добраться, не взяв блокировку, а снимается она сама.

## Сценарий: общий склад из нескольких потоков

Четыре покупателя-потока уменьшают общий остаток. Данные делят через `Arc` (потокобезопасный счётчик владельцев), доступ к ним — через `Mutex`.

```rust
use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use std::thread;

fn main() {
    // Shared inventory: Arc gives several owners, Mutex gives exclusive access.
    let stock = Arc::new(Mutex::new(HashMap::from([("apple", 10), ("pear", 5)])));

    let mut handles = Vec::new();
    for buyer in 0..4 {
        let stock = Arc::clone(&stock);
        handles.push(thread::spawn(move || {
            let mut guard = stock.lock().unwrap();
            let apples = guard.get_mut("apple").unwrap();
            if *apples > 0 {
                *apples -= 1;
                true
            } else {
                println!("buyer {buyer}: sold out");
                false
            }
        }));
    }
    let sold = handles.into_iter().map(|h| h.join().unwrap()).filter(|ok| *ok).count();

    let guard = stock.lock().unwrap();
    println!("sold {sold}, apples left {}, pears {}", guard["apple"], guard["pear"]);
    println!("owners: {}", Arc::strong_count(&stock));
}
```

```text
sold 4, apples left 6, pears 5
owners: 1
```

`Rc` вместо `Arc` не компилируется: компилятор не пускает его в другой поток.

```rust
use std::rc::Rc;
use std::thread;

fn main() {
    let shared = Rc::new(5);
    let handle = thread::spawn(move || println!("{shared}"));
    handle.join().unwrap();
}
```

```text
error[E0277]: `Rc<i32>` cannot be sent between threads safely
   --> main.rs:6:32
    |
  6 |     let handle = thread::spawn(move || println!("{shared}"));
    |                  ------------- -------^^^^^^^^^^^^^^^^^^^^^
    |                  |             |
    |                  |             `Rc<i32>` cannot be sent between threads safely
    |                  |             within this `{closure@main.rs:6:32: 6:39}`
    |                  required by a bound introduced by this call
    |
    = help: within `{closure@main.rs:6:32: 6:39}`, the trait `Send` is not implemented for `Rc<i32>`
note: required because it's used within this closure
   --> main.rs:6:32
    |
  6 |     let handle = thread::spawn(move || println!("{shared}"));
    |                                ^^^^^^^
note: required by a bound in `spawn`
   --> library/std/src/thread/functions.rs:128:8
    |
125 | pub fn spawn<F, T>(f: F) -> JoinHandle<T>
    |        ----- required by a bound in this function
...
128 |     F: Send + 'static,
    |        ^^^^ required by this bound in `spawn`

For more information about this error, try `rustc --explain E0277`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Разбор

- Каждому потоку достаётся свой клон `Arc`, все клоны указывают на один `Mutex`. `lock()` ждёт, пока другой поток не отпустит замок; замок снимается, когда `guard` выходит из области.
- В выводе `sold 4, apples left 6`: все покупки учтены, гонок нет. Порядок потоков не определён, поэтому какой покупатель пришёл первым, заранее неизвестно.
- После `join` остался один владелец (`owners: 1`): клоны исчезли вместе с потоками.
- Ошибка `E0277` с текстом `cannot be sent between threads safely` связана с маркерным трейтом `Send`: `Rc` его не реализует, потому что счётчик без атомарных операций сломался бы при доступе из двух потоков.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вычислить независимо и собрать результаты | `spawn` + `join` или `scope` | общее состояние |
| потоки читают локальные данные и завершаются здесь же | `thread::scope` (без `move` и `Arc`) | `spawn` с `'static` |
| конвейер: производители и потребитель | канал `mpsc` | `Mutex<Vec<T>>` с опросом |
| общий счётчик или кеш, который меняют многие | `Arc<Mutex<T>>` | глобальная изменяемая переменная |
| много тысяч ожиданий ввода-вывода | `async` ([модуль 13](../13-async-and-tokio/basics.ru.md)) | поток на соединение |

Сравнение с аналогами: Модель сопоставима с [потоками C#](../../../csharp/modules/18-concurrency/overview.ru.md) и [горутинами Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md) (там же каналы), и с [параллелизмом Python](../../../python/modules/15-concurrency/overview.ru.md), где GIL ограничивает потоки. Главное отличие Rust: гонку данных нельзя скомпилировать, и ошибка выявляется до запуска, а не флуктуациями в проде. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если в сценарии убрать `move` из `thread::spawn(move || …)`?
2. Почему в примере с каналом нужен `drop(tx)` и что будет без него?
3. Как изменится результат `sold`, если купить 12 яблок (12 потоков вместо 4)?

<details>
<summary>Ответы</summary>

1. Компилятор откажет: замыкание ссылается на `stock` из функции, а поток может её пережить (`E0373`).
2. `rx.iter()` завершается, когда закрыты все отправители. Оригинальный `tx` остаётся в `main`, поэтому без `drop(tx)` цикл ждёт вечно.
3. Продано 10 (остаток 0): остальные получат `sold out`. Какие именно покупатели, зависит от порядка потоков.

</details>

## Итоги

- `thread::spawn` запускает поток; `join` ждёт его и возвращает результат; замыкание обычно с `move`.
- `thread::scope` позволяет потокам брать локальные данные: все потоки завершаются до выхода из `scope`.
- Канал `mpsc` передаёт значения с переносом владения; итерация заканчивается, когда закрыты все отправители.
- `Arc<Mutex<T>>` — общее изменяемое состояние; замок снимается автоматически вместе с `guard`.
- `Send` и `Sync` проверяются компилятором: гонка данных не компилируется.

**Дальше:** как обслуживать тысячи ожидающих задач без тысяч потоков — `async` и `tokio` — в [модуле 13](../13-async-and-tokio/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [10 · Замыкания и итераторы](../../modules/10-closures-and-iterators/overview.ru.md)
- [Многопоточность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Горутины и каналы в Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)

## Источники

- [The Book: fearless concurrency](https://doc.rust-lang.org/book/ch16-00-concurrency.html)
- [std::thread](https://doc.rust-lang.org/std/thread/)
- [std::sync](https://doc.rust-lang.org/std/sync/)
- [std::sync::atomic](https://doc.rust-lang.org/std/sync/atomic/)
- [Nomicon: Send and Sync](https://doc.rust-lang.org/nomicon/send-and-sync.html)
- [Edition Guide: if let temporary scope](https://doc.rust-lang.org/edition-guide/rust-2024/temporary-if-let-scope.html)
