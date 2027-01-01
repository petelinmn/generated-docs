---
title: "Квиз: 02 · Разбор аргументов с clap"
lang: ru
track: rust-cli
kind: module
doc: quiz
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Разбор аргументов с clap

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поле `name: String` без атрибутов — это:

- A) опция `--name`
- B) обязательный позиционный аргумент
- C) необязательный аргумент
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как сделать флаг `--force`?

- A) `force: String`
- B) `#[arg(long)] force: bool`
- C) `force: bool` без атрибута
- D) `#[arg(long)] force: Option<bool>`

<details>
<summary>Ответ</summary>


**B.** D потребует значение: `--force true`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Откуда берётся текст справки?

- A) из файла README
- B) из комментариев `///` и имён полей
- C) из отдельной строки в `main`
- D) из `Cargo.lock`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сколько раз указан `-v` в `-vvn`, где `n` — другой флаг?

- A) один
- B) два
- C) три
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему подкоманды описывают перечислением?

<details>
<summary>Ответ</summary>


Выбрана всегда ровно одна, у каждой свои данные, и `match` заставит обработать все. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Формат вывода — одно из трёх слов. Лучшее описание:

- A) `String` и `match`
- B) перечисление с `ValueEnum`
- C) три флага `bool`
- D) `u8`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Указаны и `SHOP_CATALOG`, и `--catalog`. Что победит?

- A) переменная
- B) аргумент
- C) значение по умолчанию
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Нужно ровно одно из `--id` и `--name`:

- A) два `Option` и проверка в коде
- B) группа `required = true, multiple = false`
- C) `requires`
- D) `global = true`

<details>
<summary>Ответ</summary>


**B.** A работает, но не отражается в справке. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Что делает `#[command(flatten)]`?

<details>
<summary>Ответ</summary>


Вставляет аргументы вложенной структуры на тот же уровень — для повторного использования набора. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Две опции получили одинаковое `-p`. Когда об этом станет известно?

- A) при компиляции
- B) при запуске отладочной сборки или в тесте `debug_assert`
- C) никогда
- D) при `cargo clippy`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `--change -5` даёт ошибку. Почему и что делать?

<details>
<summary>Ответ</summary>


`-5` похоже на короткую опцию. Разрешить `allow_negative_numbers` или писать `--change=-5`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Опцию `--colour` решили назвать `--color`. Как не сломать чужие скрипты?

<details>
<summary>Ответ</summary>


Оставить старое имя через `alias`. → [Экспертная теория](expert.ru.md)


</details>
