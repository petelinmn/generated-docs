---
title: "Квиз: резервные копии"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: резервные копии

🌐 **Русский** · [English](quiz.en.md)

> Отметка показывает уровень: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что копирует `pg_dump`?

- A) Весь кластер
- B) Одну базу
- C) Только WAL
- D) Роли и все базы

<details><summary>Ответ</summary>

**B.** Роли — `pg_dumpall --globals-only`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем восстановить обычный SQL-дамп?

- A) `pg_restore`
- B) `psql`
- C) `pg_basebackup`
- D) `createdb`

<details><summary>Ответ</summary>

**B.** `pg_restore` — для форматов custom, directory, tar. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Блокирует ли `pg_dump` запись?

- A) Да, всю базу
- B) Нет; конфликтует с исключительными блокировками
- C) Только вставки
- D) Только на реплике

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что сделать после логического восстановления?

- A) `ANALYZE`
- B) `DROP`
- C) `pg_promote()`
- D) Ничего никогда

<details><summary>Ответ</summary>

**A.** Статистики в дампе нет. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой формат поддерживает параллельный дамп?

- A) plain
- B) custom
- C) directory
- D) tar

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что восстановит `pg_restore -t c`?

- A) Таблицу со всеми зависимостями
- B) Таблицу и данные без её ключей и индексов
- C) Только индексы
- D) Всю схему

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Отметь всё, что нужно для PITR

- [ ] A) Физическая копия
- [ ] B) Архив WAL с момента копии
- [ ] C) `recovery.signal`
- [ ] D) Логическая подписка

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найди ошибку: `archive_command = 'cp %p /arch/%f; true'`

<details><summary>Ответ</summary>

Всегда возвращает успех: неудачная копия считается архивированной, WAL удаляется, цепочка рвётся. И может перезаписать файл. Нужно `test ! -f /arch/%f && cp %p /arch/%f`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что такое RPO?

- A) Время восстановления
- B) Допустимый объём потерянных данных
- C) Число реплик
- D) Размер копии

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Действие по умолчанию при достижении цели восстановления?

- A) `promote`
- B) `pause`
- C) `shutdown`
- D) Откат

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что нужно включить для инкрементальной копии?

- A) `summarize_wal`
- B) `hot_standby_feedback`
- C) `wal_level=minimal`
- D) `fsync=off`

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: в 14:05 удалили таблицу. Как восстановить, не потеряв то, что записано после?

<details><summary>Ключевые пункты ответа</summary>

- Восстановить копию с PITR в **отдельный** кластер на момент до удаления.
- Выгрузить нужную таблицу `pg_dump` и перенести в рабочую базу.
- Не откатывать рабочий кластер.

→ [Экспертная теория](expert.ru.md)

</details>
