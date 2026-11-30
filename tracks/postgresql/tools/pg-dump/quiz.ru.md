---
title: "Квиз: pg_dump"
lang: ru
track: postgresql
kind: library
doc: quiz
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Квиз: pg_dump

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем восстановить `-Fc`?

- A) `psql`
- B) `pg_restore`
- C) `createdb`
- D) `pg_dumpall`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько баз выгружает `pg_dump` за раз?

- A) Все
- B) Одну
- C) Две
- D) Ни одной

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `--exclude-table-data=t` означает

- A) Таблицы нет совсем
- B) Структура есть, строк нет
- C) Строки есть, структуры нет
- D) Ошибка

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Зачем кавычки в `-t 'items*'`?

<details><summary>Ответ</summary>

Чтобы шаблон получил `pg_dump`, а не раскрыла оболочка. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Какой формат поддерживает `-j` при дампе?

- A) c
- B) d
- C) t
- D) p

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>
