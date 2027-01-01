---
title: "Квиз: 01 · Первая утилита"
lang: ru
track: rust-cli
kind: module
doc: quiz
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Первая утилита

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько аргументов увидит программа в `shop add "green tea"`, не считая имени?

- A) один
- B) два
- C) три
- D) четыре

<details>
<summary>Ответ</summary>


**B.** Кавычки объединили слова. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Куда писать «файл не найден»?

- A) stdout
- B) stderr
- C) в файл журнала рядом
- D) никуда, хватит кода

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой код вернуть, если пользователь забыл обязательный аргумент?

- A) 0
- B) 2
- C) 101
- D) −1

<details>
<summary>Ответ</summary>


**B.** 101 — это паника. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что попадёт в `out.txt` после `shop tea lamp > out.txt`?

- A) всё, что видно на экране
- B) только stdout
- C) только stderr
- D) код возврата

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 `cargo run --verbose tea`: почему программа не увидела `--verbose`?

<details>
<summary>Ответ</summary>


Его забрал Cargo. Нужно `cargo run -- --verbose tea`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `main` вернул `Err(error)`. Что увидит пользователь?

- A) ничего
- B) отладочный вид ошибки и код 1
- C) текст `Display` и код 2
- D) панику

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Утилита падает с паникой на `shop | head`. Причина?

- A) мало памяти
- B) `println!` паникует при закрытой трубе
- C) `head` несовместим с Rust
- D) нет `flush`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем читать аргумент-путь, чтобы принять любое имя файла?

- A) `args()`
- B) `args_os()`
- C) `env::var`
- D) `stdin`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем программе знать, терминал ли на выходе?

<details>
<summary>Ответ</summary>


Чтобы включать цвет и прогресс только для человека и не портить файлы и конвейеры. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что означает код 137?

- A) ошибка разбора
- B) завершение сигналом 9 (SIGKILL)
- C) нет прав
- D) паника

<details>
<summary>Ответ</summary>


**B.** 128 + 9; частая причина — нехватка памяти. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 После `process::exit(1)` в глубине кода остался временный файл. Почему?

<details>
<summary>Ответ</summary>


`exit` не выполняет деструкторы, а удаление было в `Drop`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как удалить файл с именем `-rf` и при чём тут разбор аргументов?

<details>
<summary>Ответ</summary>


`rm -- -rf` или `rm ./-rf`. После `--` программа обязана считать всё позиционным. → [Экспертная теория](expert.ru.md)


</details>
