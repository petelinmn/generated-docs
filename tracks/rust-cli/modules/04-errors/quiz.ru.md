---
title: "Квиз: 04 · Ошибки для пользователя"
lang: ru
track: rust-cli
kind: module
doc: quiz
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# Квиз: 04 · Ошибки для пользователя

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чего не хватает в `No such file or directory (os error 2)`?

- A) кода ошибки
- B) имени файла и действия
- C) имени автора
- D) стека вызовов

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что печатает `{error:#}` у `anyhow::Error`?

- A) только верхний слой
- B) всю цепочку в одну строку
- C) стек
- D) код возврата

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `bail!("…")` — это:

- A) паника
- B) ранний возврат ошибки
- C) предупреждение
- D) выход из процесса

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где уместна паника?

- A) файл не найден
- B) неверный аргумент
- C) нарушено условие, невозможное в верной программе
- D) нет сети

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему сообщения пишут с маленькой буквы и без точки?

<details>
<summary>Ответ</summary>


Они склеиваются в цепочку через двоеточие. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Библиотеке нужны разные действия на разные ошибки вызывающего. Выбор:

- A) `anyhow::Error`
- B) перечисление с `thiserror`
- C) `String`
- D) паника

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как после `.context(…)` узнать, что причина — «файл не найден»?

- A) никак
- B) искать текст «found»
- C) `chain()` и `downcast_ref::<io::Error>()`
- D) `RUST_BACKTRACE`

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем плох `#[from] io::Error` в варианте?

- A) не компилируется
- B) теряется, с каким файлом это случилось
- C) медленный
- D) скрывает причину

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем писать `orders.csv:3: wrong price`?

<details>
<summary>Ответ</summary>


Это привычный вид: редакторы и терминалы превращают его в ссылку на строку. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Сумма по файлу занижена, ошибок нет. В коде `filter_map(|l| l.parse().ok())`. В чём дело?

- A) переполнение
- B) битые строки молча пропущены
- C) кодировка
- D) буфер не сброшен

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Причина напечаталась дважды. Почему?

<details>
<summary>Ответ</summary>


`Display` слоя уже включает причину, и она же возвращается из `source`. Оставьте одно. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему нельзя передать `anyhow::Error` туда, где нужен `impl std::error::Error`?

<details>
<summary>Ответ</summary>


Он не реализует этот трейт из-за пересечения реализаций `From`. → [Экспертная теория](expert.ru.md)


</details>
