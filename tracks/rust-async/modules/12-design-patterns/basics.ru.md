---
title: "12 · Проектирование асинхронных программ: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Проектирование асинхронных программ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-channels-and-sync/basics.ru.md), [модуль 05](../05-timeouts-and-shutdown/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Отдельные средства уже известны: каналы, отмена, таймауты, потоки. Осталось собрать из них сервис «Лавки чая», который не падает под наплывом покупателей и понятен новому человеку в команде. К концу модуля читатель умеет:

- оформлять задачу-владельца как удобный объект;
- ставить пределы и отказывать вовремя;
- отделять правила от ожидания.

## Модель: лавка с прилавком

Покупатели не заходят на склад: они говорят с прилавком. Склад разбирает просьбы по одной. У прилавка очередь на десять человек; одиннадцатому честно говорят «сегодня не успеем». А цену чая считают по прейскуранту, и для этого никого ждать не нужно.

```mermaid
flowchart LR
  subgraph shell["async shell"]
    H1[handler] --> SH[StockHandle]
    H2[handler] --> SH
    SH -->|bounded queue| A[stock actor]
  end
  subgraph core["sync core"]
    R[total, discounts, checks]
  end
  H1 --> R
  A --> R
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) с `tokio` и `tokio-util`.

## Актор с дескриптором

В [модуле 03](../03-channels-and-sync/basics.ru.md) покупатели сами собирали сообщения и каналы для ответа. Спрячем это:

```rust
use tokio::sync::{mpsc, oneshot};

enum Message {
    Take { quantity: u32, reply: oneshot::Sender<Result<u32, u32>> },
    Add { quantity: u32 },
}

struct Stock {
    inbox: mpsc::Receiver<Message>,
    left: u32,
}

impl Stock {
    async fn run(mut self) {
        while let Some(message) = self.inbox.recv().await {
            match message {
                Message::Take { quantity, reply } => {
                    let result = self.left.checked_sub(quantity).ok_or(self.left);
                    if let Ok(left) = result {
                        self.left = left;
                    }
                    let _ = reply.send(result);
                }
                Message::Add { quantity } => self.left += quantity,
            }
        }
        println!("stock stopped with {} left", self.left);
    }
}

#[derive(Clone)]
struct StockHandle {
    outbox: mpsc::Sender<Message>,
}

impl StockHandle {
    fn start(left: u32) -> (Self, tokio::task::JoinHandle<()>) {
        let (outbox, inbox) = mpsc::channel(32);
        (Self { outbox }, tokio::spawn(Stock { inbox, left }.run()))
    }

    async fn take(&self, quantity: u32) -> Result<u32, u32> {
        let (reply, answer) = oneshot::channel();
        self.outbox.send(Message::Take { quantity, reply }).await.expect("stock is running");
        answer.await.expect("stock is running")
    }

    async fn add(&self, quantity: u32) {
        self.outbox.send(Message::Add { quantity }).await.expect("stock is running");
    }
}

#[tokio::main]
async fn main() {
    let (stock, task) = StockHandle::start(5);
    let web = stock.clone();
    println!("{:?}", web.take(3).await);
    println!("{:?}", stock.take(3).await);
    stock.add(10).await;
    println!("{:?}", web.take(3).await);

    drop((stock, web)); // the last handle is gone: the actor stops
    task.await.unwrap();
}
```

```text
Ok(2)
Err(2)
Ok(9)
stock stopped with 9 left
```

Разбор:

- **Актор** (actor) — структура `Stock` с циклом `run`. Состояние лежит в обычном поле, замков нет.
- **Дескриптор** (handle) — `StockHandle` с методами. Вызывающий код не знает о канале и видит `stock.take(3).await`.
- Дескриптор дёшево копируется: внутри только отправитель.
- Когда уничтожен последний дескриптор, канал закрывается, и актор останавливается. Отдельный сигнал не нужен.

## Предел и отказ

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let ovens = Arc::new(Semaphore::new(3));
    let busy = Arc::new(AtomicU32::new(0));
    let refused = Arc::new(AtomicU32::new(0));
    let peak = Arc::new(AtomicU32::new(0));

    let mut orders = JoinSet::new();
    for _ in 0..10 {
        let (ovens, busy, refused, peak) = (ovens.clone(), busy.clone(), refused.clone(), peak.clone());
        orders.spawn(async move {
            let Ok(_permit) = ovens.try_acquire() else {
                refused.fetch_add(1, Ordering::SeqCst); // answer 503 at once
                return;
            };
            peak.fetch_max(busy.fetch_add(1, Ordering::SeqCst) + 1, Ordering::SeqCst);
            tokio::time::sleep(Duration::from_millis(100)).await;
            busy.fetch_sub(1, Ordering::SeqCst);
        });
    }
    orders.join_all().await;
    println!("at once {}, refused {}", peak.load(Ordering::SeqCst), refused.load(Ordering::SeqCst));
}
```

```text
at once 3, refused 7
```

Печей три, поэтому три заказа готовятся, а семь отклонены сразу. **Семафор** (semaphore) выдаёт ограниченное число разрешений; `try_acquire` не ждёт.

Почему не поставить всех в очередь? Если работы приходит больше, чем система успевает, очередь растёт без конца. Покупатель ушёл, а его заказ всё ещё готовят. Быстрый отказ сохраняет время для тех, кого успеют обслужить. Небольшая очередь полезна для коротких всплесков.

## Синхронное ядро

```rust
// The core: no async, no Tokio, tested with plain #[test].
fn total(prices: &[u32], discount_percent: u32) -> u32 {
    let sum: u32 = prices.iter().sum();
    sum - sum * discount_percent / 100
}

// The shell: waits for data, calls the core, sends the result.
async fn checkout(ids: &[u32]) -> u32 {
    let prices = load_prices(ids).await;
    total(&prices, 10)
}

async fn load_prices(ids: &[u32]) -> Vec<u32> {
    tokio::task::yield_now().await;
    ids.iter().map(|id| id * 100).collect()
}

fn main() {
    // A synchronous program can own a runtime and call the async part.
    let runtime = tokio::runtime::Builder::new_current_thread().enable_all().build().unwrap();
    println!("{}", runtime.block_on(checkout(&[1, 2, 3])));
}
```

```text
540
```

Разбор:

- `total` ничего не ждёт, поэтому она не `async`. Её проверяет обычный тест, и её вызовет любой код.
- `checkout` — оболочка: получить данные, вызвать ядро, отдать результат.
- `async` распространяется вверх: вызвать асинхронную функцию может только асинхронная. Чем тоньше оболочка, тем меньше кода это затрагивает.
- Синхронной программе не нужно становиться асинхронной целиком: `block_on` запускает одну часть.

## Когда использовать

| Критерий | Актор | `Arc<Mutex<…>>` | Без общего состояния |
|---|---|---|---|
| ожидание внутри операции | естественно | замок держится долго | — |
| порядок и отмена | очередь | не задан | — |
| количество кода | больше | мало | меньше всего |
| узкое место | одна задача | замок | нет |

Сначала проверьте последний столбец: часто состояние живёт в базе, и в программе его хранить не нужно.

## Попробуйте сами

<details>
<summary>Замените `try_acquire()` на `acquire().await`. Что изменится в выводе?</summary>


`refused 0`: все десять дождутся очереди, но последние — около 400 мс вместо 100.


</details>

<details>
<summary>Сохраните копию дескриптора внутри самого актора. Остановится ли он?</summary>


Нет: один отправитель всегда жив, и канал не закроется. Для таких случаев есть `WeakSender`.


</details>

## Ошибки новичка

- ❌ Всё `async` на всякий случай → ✅ только то, что ждёт.
- ❌ `spawn` в цикле без предела → ✅ семафор или `buffer_unordered`.
- ❌ Актор ради счётчика → ✅ `AtomicU64`.

## Итоги

- Дескриптор превращает канал в удобный объект.
- Предел и отказ защищают от перегрузки.
- Правила живут в синхронном ядре.
- Время жизни задачи привязано к её владельцу.

**Дальше:** приёмы трека в настоящем сервисе — [Rust: веб-сервисы](../../../rust-web/overview.ru.md), в работе с данными — [Rust: базы данных](../../../rust-databases/overview.ru.md).

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Проектирование и идиомы (Rust)](../../../rust/modules/20-design-and-idioms/overview.ru.md)
- [Rust: веб-сервисы](../../../rust-web/overview.ru.md)

## Источники

- [Alice Ryhl: actors with Tokio](https://ryhl.io/blog/actors-with-tokio/)
- [Semaphore](https://docs.rs/tokio/1/tokio/sync/struct.Semaphore.html)
- [Tokio: bridging with sync code](https://tokio.rs/tokio/topics/bridging)
