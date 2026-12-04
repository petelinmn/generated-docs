---
title: "Квиз: Rich"
lang: ru
track: python
kind: library
doc: quiz
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Rich

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `console.print("[bogus]text")`?

- A) Пустую строку
- B) `text`
- C) `[bogus]text`
- D) `MarkupError`

<details><summary>Ответ</summary>

**B.** Неизвестный тег молча удаляется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как безопасно вывести строку от пользователя?

- A) `Text.from_markup(value)`
- B) Ничего не нужно
- C) `escape(value)` или `markup=False`
- D) `repr(value)`

<details><summary>Ответ</summary>

**C.** `from_markup` как раз разбирает разметку.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `RichHandler`?

- A) Структурные JSON-логи
- B) Ротацию файлов
- C) Отправку в Sentry
- D) Оформленный вывод записей `logging`

<details><summary>Ответ</summary>

**D.** Это обработчик logging.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Есть ли цвет, если вывод перенаправлен в файл?

- A) Нет, если не задан `force_terminal`/`FORCE_COLOR`
- B) Да, всегда
- C) Только на Linux
- D) Только для таблиц

<details><summary>Ответ</summary>

**A.** `isatty()` ложно.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как протестировать функцию, печатающую через Rich?

- A) Через `rich.test`
- B) Передать `Console(file=io.StringIO(), width=N)` и сравнить текст
- C) Только скриншотом
- D) `capsys` невозможен

<details><summary>Ответ</summary>

**B.** Также `console.capture()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что вернуть из `__rich__`?

- A) ANSI-строку
- B) `None`
- C) Строку разметки или renderable
- D) Только `Segment`

<details><summary>Ответ</summary>

**C.** `Segment` выдаёт `__rich_console__`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как объединить несколько renderables в одной `Panel`?

- A) Сложить строки `+`
- B) `Columns` обязательно
- C) Нельзя
- D) `Group(...)`

<details><summary>Ответ</summary>

**D.** `Group` — один renderable из многих.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для чего `record=True`?

- A) Экспорт вывода в текст/HTML/SVG
- B) Запись в лог-файл
- C) Запись нажатий клавиш
- D) Ускорение вывода

<details><summary>Ответ</summary>

**A.** `export_text` и др.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что сделает `console.print("[/b] x")`?

- A) Ничего
- B) Поднимет `MarkupError`
- C) Выведет `x`
- D) Выведет `[/b] x`

<details><summary>Ответ</summary>

**B.** Лишний закрывающий тег — ошибка.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какая переменная проверяется первой при определении терминала?

- A) `TERM`
- B) `COLUMNS`
- C) `TTY_COMPATIBLE`
- D) `NO_COLOR`

<details><summary>Ответ</summary>

**C.** Потом `FORCE_COLOR`, затем `isatty()`.
→ [Экспертная теория](expert.ru.md)

</details>
