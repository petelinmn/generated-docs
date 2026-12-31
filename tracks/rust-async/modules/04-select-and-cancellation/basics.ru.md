---
title: "04 · select! и отмена: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 04 · select! и отмена: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-channels-and-sync/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Обработчик заказов «Лавки чая» ждёт сразу трёх вещей: нового заказа, времени отчёта и сигнала закрытия. [Каналы](../03-channels-and-sync/basics.ru.md) доставляют события, но `recv().await` ждёт только одно. К концу модуля читатель умеет:

- ждать первое из нескольких событий;
- писать цикл обработчика с остановкой;
- объяснять, что произойдёт с невыбранной веткой.

## Модель: официант и несколько звонков

Официант слушает звонки со всех столов и идёт к первому. **`select!`** опрашивает несколько будущих и выполняет тело той ветви, чьё будущее готово раньше. Остальные он бросает: уничтожает значения будущих. Это **отмена** (cancellation). Отдельной команды «отменить» нет: будущее, которое никто не опрашивает, [не выполняется](../01-futures-and-executor/basics.ru.md).

```mermaid
flowchart TD
  S[select!] --> O[orders.recv]
  S --> R[report.tick]
  S --> C[stop]
  O -->|ready first| B[run its body]
  R -.->|dropped| X[cancelled]
  C -.->|dropped| X
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) с `tokio` и `features = full`.

## Первый ответ

Цену спрашивают у двух поставщиков, а нужен один ответ:

```rust
use std::time::Duration;
use tokio::time::sleep;

async fn supplier(name: &str, delay: u64) -> String {
    sleep(Duration::from_millis(delay)).await;
    println!("{name}: answer is ready");
    format!("{name}: 450")
}

#[tokio::main]
async fn main() {
    let price = tokio::select! {
        price = supplier("fast", 20) => price,
        price = supplier("slow", 60) => price,
    };
    println!("chosen {price}");

    sleep(Duration::from_millis(100)).await;
    println!("done");
}
```

```text
fast: answer is ready
chosen fast: 450
done
```

Строки `slow: answer is ready` нет, хотя программа подождала ещё 100 мс. Медленный запрос не завершился в фоне, а исчез вместе со своим будущим. Этим `select!` отличается от `tokio::spawn`: запущенная задача продолжила бы работу.

## Что происходит при отмене

```rust
use std::time::Duration;
use tokio::time::sleep;

struct Table(&'static str);

impl Drop for Table {
    fn drop(&mut self) {
        println!("{} is free again", self.0);
    }
}

async fn serve() {
    let _table = Table("table 7");
    println!("tea is being made");
    sleep(Duration::from_secs(5)).await;
    println!("tea is served");
}

#[tokio::main]
async fn main() {
    tokio::select! {
        _ = serve() => println!("guest is happy"),
        _ = sleep(Duration::from_millis(30)) => println!("guest left"),
    }
    println!("next guest");
}
```

```text
tea is being made
table 7 is free again
guest left
next guest
```

Разбор:

- `serve` дошла до `sleep` и остановилась на `await`.
- Гость ушёл раньше, и ветвь `serve` уничтожена. Строка `tea is served` не выполнится никогда.
- Локальные переменные уничтожены, как при обычном выходе: стол освобождён. Поэтому файлы, соединения и замки не утекают.
- Стол освободился **до** строки `guest left`: `select!` сначала бросает остальные ветви, затем выполняет тело.

Отмена возможна только на `await`. Код между двумя `await` выполняется целиком.

## Цикл обработчика

```rust
use std::time::Duration;
use tokio::sync::{mpsc, oneshot};
use tokio::time::{interval, sleep};

#[tokio::main]
async fn main() {
    let (orders_tx, mut orders) = mpsc::channel::<u32>(8);
    let (stop_tx, mut stop) = oneshot::channel::<()>();

    tokio::spawn(async move {
        for id in 1..=2 {
            sleep(Duration::from_millis(40)).await;
            orders_tx.send(id).await.unwrap();
        }
        sleep(Duration::from_millis(40)).await;
        stop_tx.send(()).unwrap();
        orders_tx.closed().await; // keep the channel open
    });

    let mut report = interval(Duration::from_millis(100));
    report.tick().await; // the first tick is immediate
    loop {
        tokio::select! {
            Some(id) = orders.recv() => println!("order {id}"),
            _ = report.tick() => println!("report"),
            _ = &mut stop => {
                println!("closing");
                break;
            }
        }
    }
}
```

```text
order 1
order 2
report
closing
```

Разбор:

- На каждом шаге цикла ветви создаются заново, и выполняется одна из них.
- `Some(id) = orders.recv()` — образец: если канал закрыт и пришёл `None`, ветвь отключается до конца этого `select!`.
- `&mut stop` передаёт будущее по ссылке, чтобы оно пережило шаг цикла: `oneshot::Receiver` сам является будущим.
- Невыбранный `recv` брошен много раз, но заказы не потерялись. Для `recv` это гарантировано, для произвольной функции — нет.

## Когда использовать

| Критерий | `select!` | `join!` | `spawn` |
|---|---|---|---|
| сколько результатов | первый | все | каждый отдельно |
| остальные | отменяются | выполняются | живут сами |
| параллельность на ядрах | нет | нет | есть |
| доступ к локальным переменным | да | да | только `'static` |

Аналог в Go — [`select` по каналам](../../../golang/modules/09-goroutines-and-channels/overview.ru.md), но там невыбранная операция просто не происходит, а здесь бросается начатая работа.

## Попробуйте сами

<details>
<summary>В первой программе запустите медленного поставщика через `tokio::spawn` и ждите его `JoinHandle` в `select!`. Что изменится?</summary>


Появится строка `slow: answer is ready`: уничтожение `JoinHandle` не останавливает задачу.


</details>

<details>
<summary>В третьей программе замените `&mut stop` на `stop`. Что скажет компилятор?</summary>


Ошибку о перемещённом значении: первый шаг цикла забрал бы `stop` себе.


</details>

## Ошибки новичка

- ❌ Считать, что невыбранная ветвь доработает → ✅ она уничтожена.
- ❌ Важная запись в файл внутри ветви → ✅ отдельная задача и канал.
- ❌ Долгий синхронный код в теле ветви → ✅ пока он идёт, остальные ветви не опрашиваются.

## Итоги

- `select!` берёт первое готовое будущее.
- Отмена — это уничтожение будущего на `await`.
- `Drop` срабатывает всегда.
- Цикл с `select!` — обычный вид долгоживущей задачи.

**Дальше:** как ограничить время работы и остановить всю программу: [модуль 05](../05-timeouts-and-shutdown/overview.ru.md).

## Связанные материалы

- [Каналы и синхронизация](../03-channels-and-sync/overview.ru.md)
- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Горутины и каналы (Go)](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Tokio: select](https://tokio.rs/tokio/tutorial/select)
- [tokio::select!](https://docs.rs/tokio/1/tokio/macro.select.html)
