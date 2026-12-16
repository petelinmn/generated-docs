---
title: "10 · Перевод между счетами"
lang: ru
track: rust
kind: code-review
doc: task
slug: 10-bank-transfer
part: 3
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 10 · Перевод между счетами 🔴

🌐 **Русский** · [English](10-bank-transfer.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Счета используются из многих потоков. Требования:

- `transfer` переводит сумму; при нехватке денег — `false`, балансы не меняются.
- Баланс никогда не уходит в минус; общая сумма денег сохраняется.
- Встречные переводы и перевод самому себе не приводят к зависанию.

## Код

`bank_transfer.rs`:

```rust
use std::sync::Mutex;
use std::thread;
use std::time::Duration;

pub struct Account {
    pub id: u32,
    pub balance: Mutex<i64>,
}

pub fn transfer(from: &Account, to: &Account, amount: i64) -> bool {
    if *from.balance.lock().unwrap() < amount {
        return false;
    }
    audit(from.id, to.id, amount);

    let mut source = from.balance.lock().unwrap();
    audit(from.id, to.id, amount);
    let mut target = to.balance.lock().unwrap();
    *source -= amount;
    *target += amount;
    true
}

// stands for a slow call, such as writing to an audit log
fn audit(_from: u32, _to: u32, _amount: i64) {
    thread::sleep(Duration::from_millis(20));
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 11 · блокер · проверка и списание под разными блокировками**

Блокировка отпускается в конце условия, а списание берёт её заново. Два потока проходят проверку и оба списывают — баланс отрицательный. Проверяй под той же блокировкой, под которой меняешь. Отрицательная `amount` тоже проходит и переводит деньги в обратную сторону.

**Комментарий к PR:** «Блокер: TOCTOU и отрицательная сумма»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · важно · медленный вызов под блокировкой**

Пока идёт запись в аудит, счёт заблокирован для всех. Делай это до захвата или после освобождения.

**Комментарий к PR:** «Не вызывай `audit` под блокировкой»

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · блокер · блокировки берутся в порядке аргументов**

`transfer(a, b)` и `transfer(b, a)` захватывают по одной блокировке и ждут друг друга. А `transfer(a, a)` берёт один `Mutex` дважды и зависает сразу. Захватывай в порядке `id` и отсекай `from.id == to.id`.

**Комментарий к PR:** «Блокер: deadlock»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** `i64` для денег в минимальных единицах — правильный выбор; `Mutex` внутри структуры тоже. Менять на `AtomicI64` нельзя: нужно согласованно изменить два значения.

</details>

<details><summary>Замечания вне счёта</summary>

`*target += amount` может переполниться. `bool` не различает причины отказа. Аудит до проверки баланса запишет и отклонённый перевод — решите, что должно попадать в журнал.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/bank_transfer.rs](code/src/fixed/bank_transfer.rs), [code/tests/bank_transfer.rs](code/tests/bank_transfer.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test bank_transfer
```

</details>

<details><summary>Связанные материалы</summary>

- [12 · Многопоточность](../modules/12-concurrency/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Mutex](https://doc.rust-lang.org/std/sync/struct.Mutex.html)
- [Shared-state concurrency](https://doc.rust-lang.org/book/ch16-03-shared-state.html)

</details>
