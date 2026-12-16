---
title: "02 · Строки заказа"
lang: ru
track: rust
kind: code-review
doc: task
slug: 02-order-lines
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 02 · Строки заказа 🟢

🌐 **Русский** · [English](02-order-lines.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сумма заказа считается по строкам вида `name;price_cents;qty` из загруженного файла. Требования:

- Цена и количество — неотрицательные целые.
- Любая неправильная строка — ошибка с номером строки; сервис не должен паниковать.
- Сумма не помещается в `u64` — ошибка.

## Код

`order_lines.rs`:

```rust
pub fn total(input: &str) -> Result<u64, String> {
    let mut sum = 0u64;
    for line in input.lines() {
        let parts: Vec<&str> = line.split(';').collect();
        let price: u64 = parts[1].parse().unwrap();
        let qty: i64 = parts[2].parse().unwrap();
        sum += price * qty as u64;
    }
    Ok(sum)
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · блокер · индексация и `unwrap` на данных пользователя**

Строка без `;` или с нечисловой ценой вызывает panic, хотя функция объявляет `Result`. Разбери строку шаблоном `let [_, price, qty] = parts[..] else` и переведи ошибки через `map_err`.

**Комментарий к PR:** «Блокер: panic вместо `Err`»

</details>

<details><summary>Проблема 2</summary>

**Строка 7 · блокер · `as` превращает отрицательное в огромное**

`-1i64 as u64` — это `u64::MAX`, без всякой ошибки. Разбирай количество сразу в `u64`: тогда минус отклонит `parse`.

**Комментарий к PR:** «Блокер: `-1` даёт гигантскую сумму»

</details>

<details><summary>Проблема 3</summary>

**Строка 7 · важно · переполнение не обрабатывается**

В debug-сборке переполнение паникует, в release молча заворачивается по модулю. Нужны `checked_mul` и `checked_add`.

**Комментарий к PR:** «`checked_mul`/`checked_add`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** `lines()` корректно обрабатывает и `\n`, и `\r\n`, а пустой ввод просто даёт сумму 0. Отдельно резать `\r` не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

`Result<u64, String>` — для библиотеки лучше собственный тип ошибки с номером строки и причиной. Имя товара не проверяется.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/order_lines.rs](code/src/fixed/order_lines.rs), [code/tests/order_lines.rs](code/tests/order_lines.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test order_lines
```

</details>

<details><summary>Связанные материалы</summary>

- [05 · Обработка ошибок](../modules/05-error-handling/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [u64::checked_mul](https://doc.rust-lang.org/std/primitive.u64.html#method.checked_mul)
- [Type cast expressions](https://doc.rust-lang.org/reference/expressions/operator-expr.html#type-cast-expressions)

</details>
