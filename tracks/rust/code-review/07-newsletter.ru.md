---
title: "07 · Рассылка"
lang: ru
track: rust
kind: code-review
doc: task
slug: 07-newsletter
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 07 · Рассылка 🟡

🌐 **Русский** · [English](07-newsletter.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Функция рассылает письма. Требования:

- Письмо получает **каждый** активный пользователь.
- `send` возвращает `false` при неудаче; функция возвращает адреса, до которых не дошло.
- `personalise(emails, names)` составляет пары; разная длина списков — ошибка данных, `None`.

## Код

`newsletter.rs`:

```rust
pub struct User {
    pub email: String,
    pub active: bool,
}

pub fn send_all(users: &Vec<User>, send: impl Fn(&str) -> bool) -> Vec<String> {
    let mut failed = Vec::new();
    let _ = users.iter().take_while(|u| u.active).map(|u| {
        if !send(&u.email) {
            failed.push(u.email.clone());
        }
    });
    failed
}

pub fn personalise(emails: &[String], names: &[String]) -> Option<Vec<(String, String)>> {
    Some(emails.iter().cloned().zip(names.iter().cloned()).collect())
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · мелочь · `&Vec<T>` вместо среза**

`&[User]` принимает и вектор, и массив, и часть вектора. Clippy: `ptr_arg`.

**Комментарий к PR:** «nit: `&[User]`»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · блокер · `take_while` вместо `filter`**

`take_while` останавливается на первом неактивном: все после него не получат письмо. Нужен `filter`.

**Комментарий к PR:** «Блокер: нужен `filter`»

</details>

<details><summary>Проблема 3</summary>

**Строки 8 и 9 · блокер · ленивый итератор не выполняется**

`map` ничего не делает, пока итератор не потреблён. Не уходит ни одно письмо, а функция сообщает, что всё в порядке. `let _ =` скрыл предупреждение компилятора. Используй `for` или `filter(..).collect()`.

**Комментарий к PR:** «Блокер: ничего не отправляется»

</details>

<details><summary>Проблема 4</summary>

**Строка 17 · важно · `zip` молча отбрасывает хвост**

`zip` заканчивается на более коротком списке, а функция всегда возвращает `Some`. Сравни длины.

**Комментарий к PR:** «Разная длина должна давать `None`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Публичные поля в простой структуре с данными — нормально: инвариантов, которые нужно защищать, нет.

</details>

<details><summary>Замечания вне счёта</summary>

Письма уходят по одному; параллельная отправка нужна, только если это требование. `bool` не сообщает причину неудачи — лучше `Result`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/newsletter.rs](code/src/fixed/newsletter.rs), [code/tests/newsletter.rs](code/tests/newsletter.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test newsletter
```

</details>

<details><summary>Связанные материалы</summary>

- [10 · Замыкания и итераторы](../modules/10-closures-and-iterators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Iterator adapters are lazy](https://doc.rust-lang.org/book/ch13-02-iterators.html)
- [Iterator::take_while](https://doc.rust-lang.org/std/iter/trait.Iterator.html#method.take_while)
- [Iterator::zip](https://doc.rust-lang.org/std/iter/trait.Iterator.html#method.zip)

</details>
