---
title: "01 · Превью сообщения"
lang: ru
track: rust
kind: code-review
doc: task
slug: 01-message-preview
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 01 · Превью сообщения 🟢

🌐 **Русский** · [English](01-message-preview.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Функции для списка чатов. Тексты на любых языках, с эмодзи. Требования:

- `preview` возвращает не больше `max` символов; если текст обрезан, добавляется `…`.
- `initials` возвращает первые буквы слов имени в верхнем регистре; имя приходит от пользователя как есть.
- `is_valid_username`: от 3 до 16 символов.

## Код

`message_preview.rs`:

```rust
pub fn preview(text: &str, max: usize) -> String {
    format!("{}…", &text[..max])
}

pub fn initials(name: &str) -> String {
    name.split(' ')
        .map(|word| word.chars().next().unwrap().to_ascii_uppercase())
        .collect()
}

pub fn is_valid_username(name: &str) -> bool {
    name.len() >= 3 && name.len() <= 16
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · блокер · срез строки по байтам**

Индексы `str` — это байты UTF-8. Если `max` попадает внутрь символа (кириллица, эмодзи) или больше длины, программа паникует. Найди границу через `char_indices().nth(max)`. И `…` нужно добавлять, только если текст действительно обрезан.

**Комментарий к PR:** «Блокер: panic на не-ASCII и на коротком тексте»

</details>

<details><summary>Проблема 2</summary>

**Строка 7 · блокер · `unwrap` на пустом слове**

`split(' ')` даёт пустые строки на двойном пробеле и пробеле в конце. Используй `split_whitespace` и `filter_map`. Ещё `to_ascii_uppercase` не меняет не-ASCII буквы.

**Комментарий к PR:** «Блокер: двойной пробел в имени роняет процесс»

</details>

<details><summary>Проблема 3</summary>

**Строка 12 · важно · `len` считает байты**

`"ян"` — 4 байта и проходит проверку, а имя из 12 русских букв не проходит. Считай `chars().count()`.

**Комментарий к PR:** «Длина в символах, а не в байтах»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 2.** Возвращать новую `String` здесь оправданно: к срезу добавляется символ. `&str` вернуть было бы нельзя.

</details>

<details><summary>Замечания вне счёта</summary>

`chars()` — это скалярные значения Unicode, а не видимые символы: составной эмодзи можно разрезать. Для точности нужен крейт `unicode-segmentation`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/message_preview.rs](code/src/fixed/message_preview.rs), [code/tests/message_preview.rs](code/tests/message_preview.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test message_preview
```

</details>

<details><summary>Связанные материалы</summary>

- [04 · Коллекции и строки](../modules/04-collections-and-strings/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [str: char_indices](https://doc.rust-lang.org/std/primitive.str.html#method.char_indices)
- [Storing UTF-8 text with strings](https://doc.rust-lang.org/book/ch08-02-strings.html)

</details>
