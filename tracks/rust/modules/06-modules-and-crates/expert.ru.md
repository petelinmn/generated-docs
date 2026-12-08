---
title: "06 · Модули и крейты: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Модули и крейты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## SemVer и разрешение

- Cargo выбирает одну версию на каждый совместимый диапазон; несовместимые мажорные версии одного крейта могут сосуществовать.
- Типы из разных мажорных версий — разные типы: отсюда ошибки вида «expected `X`, found `X`».
- `cargo tree -d` показывает дубликаты.
- Для `0.x` изменение второй цифры считается несовместимым.
- `[patch]` временно подменяет зависимость, например на исправленную ветку.
- `resolver = "3"` (по умолчанию в edition 2024) учитывает требуемую крейтом минимальную версию Rust (`rust-version`).

> ⚠️ Проверить: 

## Профили сборки

| Настройка | `dev` | `release` |
|---|---|---|
| `opt-level` | 0 | 3 |
| `debug` | да | нет |
| `debug-assertions` | да | нет |
| `overflow-checks` | да | нет |
| `lto` | нет | нет |
| `codegen-units` | 256 | 16 |

`lto = true` и `codegen-units = 1` ускоряют программу ценой долгой сборки.

> ⚠️ Проверить: 

## Build-скрипт и безопасность цепочки поставок

`build.rs` — программа, выполняемая перед компиляцией крейта: генерирует код, ищет системные библиотеки. Вместе с процедурными макросами она запускает код зависимостей **на вашей машине во время сборки**. Поэтому проверяйте новые зависимости, коммитьте `Cargo.lock` и используйте инструменты вроде `cargo audit` и `cargo deny`.

Перед публикацией (`cargo publish`) заполняют `license`, `description` и `repository`; опубликованную версию нельзя удалить, можно только отозвать (`cargo yank`).

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какая видимость по умолчанию?</summary>

Приватная.

→ [основы](basics.ru.md#модули-и-видимость)

</details>

<details><summary>2. Что делает `pub use`?</summary>

Переэкспортирует имя.

→ [основы](basics.ru.md#раскладка-по-файлам)

</details>

<details><summary>3. Отличие `mod` от `use`?</summary>

`mod` включает код, `use` сокращает путь.

→ [основы](basics.ru.md#раскладка-по-файлам)

</details>

<details><summary>4. Что значит `pub(crate)`?</summary>

Видно во всём крейте, но не снаружи.

→ [основы](basics.ru.md#уровни-видимости)

</details>

<details><summary>5. Что допускает `"1.2.3"`?</summary>

Любую совместимую 1.x не ниже.

→ [продвинутая](advanced.ru.md#зависимости)

</details>

<details><summary>6. Почему features только добавляют?</summary>

Они объединяются по всему графу.

→ [продвинутая](advanced.ru.md#features)

</details>

<details><summary>7. Что общее в workspace?</summary>

`Cargo.lock` и `target`.

→ [продвинутая](advanced.ru.md#workspace)

</details>

<details><summary>8. Могут ли две мажорные версии крейта жить вместе?</summary>

Да.

→ [эксперт](expert.ru.md#semver-и-разрешение)

</details>

<details><summary>9. Когда выполняется `build.rs`?</summary>

Во время сборки на вашей машине.

→ [эксперт](expert.ru.md#build-скрипт-и-безопасность-цепочки-поставок)

</details>

<details><summary>10. Можно ли удалить опубликованную версию?</summary>

Нет, только `yank`.

→ [эксперт](expert.ru.md#build-скрипт-и-безопасность-цепочки-поставок)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Пакеты и модули в Go](../../../golang/modules/06-packages-and-modules/overview.ru.md)
- [Модули и пакеты в Python](../../../python/modules/04-modules-and-packages/overview.ru.md)

## Источники

- [The Book: packages, crates and modules](https://doc.rust-lang.org/book/ch07-00-managing-growing-projects-with-packages-crates-and-modules.html)
- [Reference: visibility and privacy](https://doc.rust-lang.org/reference/visibility-and-privacy.html)
- [Cargo: specifying dependencies](https://doc.rust-lang.org/cargo/reference/specifying-dependencies.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [Cargo: workspaces](https://doc.rust-lang.org/cargo/reference/workspaces.html)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
