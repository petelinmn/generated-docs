---
title: "Квиз: psql"
lang: ru
track: postgresql
kind: library
doc: quiz
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Квиз: psql

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Описание таблицы `t`?

- A) `\d t`
- B) `describe t`
- C) `\q t`
- D) `show t`

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вертикальный вывод включает

- A) `\x`
- B) `\v`
- C) `\h`
- D) `-A`

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Скрипт с ошибкой, без `ON_ERROR_STOP`. Код возврата `psql -f`?

- A) 0
- B) 1
- C) 3
- D) 2

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Безопасная подстановка строки

- A) `:v`
- B) `:'v'`
- C) `':v'`
- D) `$v`

<details><summary>Ответ</summary>

**B.** C даёт буквальный текст. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `\copy` читает файл

- A) На сервере
- B) На клиенте
- C) Из базы
- D) Из реплики

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🔴 Что делает `\gexec`?

- A) Выполняет строки результата как команды
- B) Экспортирует CSV
- C) Выходит
- D) Редактирует запрос

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>
