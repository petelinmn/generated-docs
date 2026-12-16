---
title: "04 · Складской учёт"
lang: ru
track: rust
kind: code-review
doc: task
slug: 04-stock-book
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 04 · Складской учёт 🟢

🌐 **Русский** · [English](04-stock-book.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Учёт остатков по артикулам. Требования:

- `receive` увеличивает остаток.
- `ship` списывает; если товара нет или не хватает, возвращает `false` и ничего не меняет.
- `stock` неизвестного артикула — 0.
- `report` возвращает строки `sku=qty`, отсортированные по артикулу.

## Код

`stock_book.rs`:

```rust
use std::collections::HashMap;

#[derive(Default)]
pub struct Ledger {
    items: HashMap<String, u32>,
}

impl Ledger {
    pub fn receive(&mut self, sku: &str, qty: u32) {
        self.items.insert(sku.to_string(), qty);
    }

    pub fn ship(&mut self, sku: &str, qty: u32) -> bool {
        let left = self.items.get_mut(sku).unwrap();
        *left -= qty;
        true
    }

    pub fn stock(&self, sku: &str) -> u32 {
        self.items[sku]
    }

    pub fn report(&self) -> Vec<String> {
        self.items
            .iter()
            .map(|(sku, qty)| format!("{sku}={qty}"))
            .collect()
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 4 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · важно · порядок `HashMap` случаен**

Отчёт должен быть отсортирован, а порядок обхода `HashMap` меняется от запуска к запуску. Возьми `BTreeMap` или сортируй перед возвратом.

**Комментарий к PR:** «Отчёт не отсортирован: `BTreeMap`»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · блокер · поставка заменяет остаток**

`insert` перезаписывает значение. Нужен `entry(..).or_default()` и прибавление.

**Комментарий к PR:** «Блокер: прежний остаток теряется»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · блокер · неизвестный артикул роняет программу**

По требованию это `false`, а `unwrap` паникует. Используй `let Some(..) = .. else`.

**Комментарий к PR:** «Блокер: panic вместо `false`»

</details>

<details><summary>Проблема 4</summary>

**Строка 15 · блокер · нет проверки остатка**

При нехватке товара вычитание `u32` паникует в debug и даёт около четырёх миллиардов в release. Нужен `checked_sub`.

**Комментарий к PR:** «Блокер: `checked_sub` и `false`»

</details>

<details><summary>Проблема 5</summary>

**Строка 20 · блокер · индексация карты паникует**

`map[key]` паникует при отсутствии ключа. Нужен `get(..).copied().unwrap_or(0)`.

**Комментарий к PR:** «Блокер: для неизвестного артикула должен быть 0»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** Копия ключа нужна: карта владеет своими строками, а функция получает только ссылку.

</details>

<details><summary>Замечания вне счёта</summary>

`bool` не говорит, почему отгрузка не прошла; `Result<(), ShipError>` был бы полезнее. `entry` требует `String` даже для существующего ключа.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/stock_book.rs](code/src/fixed/stock_book.rs), [code/tests/stock_book.rs](code/tests/stock_book.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test stock_book
```

</details>

<details><summary>Связанные материалы</summary>

- [04 · Коллекции и строки](../modules/04-collections-and-strings/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [BTreeMap](https://doc.rust-lang.org/std/collections/struct.BTreeMap.html)
- [u32::checked_sub](https://doc.rust-lang.org/std/primitive.u32.html#method.checked_sub)

</details>
