---
title: "Квиз: эксплуатация"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: эксплуатация

🌐 **Русский** · [English](quiz.en.md)

> Отметка показывает уровень: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Параметр с `context = postmaster` применяется

- A) После reload
- B) После перезапуска
- C) Сразу в сессии
- D) Никогда

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда пишет `ALTER SYSTEM`?

- A) `pg_hba.conf`
- B) `postgresql.auto.conf`
- C) В системную таблицу сессии
- D) `.psqlrc`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как отменить запрос, не разрывая соединение?

- A) `pg_cancel_backend`
- B) `pg_terminate_backend`
- C) `kill -9`
- D) Перезапуск

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где увидеть выполняющиеся запросы?

- A) `pg_class`
- B) `pg_stat_activity`
- C) `pg_settings`
- D) `information_schema.tables`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что нужно для `pg_stat_statements`?

- A) `shared_preload_libraries` и `CREATE EXTENSION`
- B) Только `CREATE EXTENSION` без перезапуска
- C) `wal_level=logical`
- D) Реплика

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Порог autovacuum по умолчанию

- A) 50 строк + 20 %
- B) 1000 строк
- C) 50 %
- D) Раз в сутки

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Отметь верное про `VACUUM FULL`

- [ ] A) Переписывает таблицу
- [ ] B) Берёт `ACCESS EXCLUSIVE`
- [ ] C) Не мешает чтению
- [ ] D) Может уменьшить файл

<details><summary>Ответ</summary>

**A, B, D.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `work_mem` — это лимит

- A) На сервер
- B) На соединение
- C) На операцию сортировки или хэша
- D) На таблицу

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Настройка `ALTER DATABASE ... SET` действует

- A) В текущей сессии сразу
- B) С новых подключений
- C) После перезапуска сервера
- D) Никогда

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 `pg_reload_conf()` вернул `t`. Значит ли это, что всё применено?

- A) Да
- B) Нет: проверьте `pending_restart` и `pg_file_settings`
- C) Только на standby
- D) Только для `work_mem`

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что мешает `VACUUM` убрать мёртвые строки?

- A) Старая открытая транзакция
- B) Индекс
- C) `work_mem`
- D) Размер таблицы

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: диск базы быстро растёт. Ваш план?

<details><summary>Ключевые пункты ответа</summary>

- Разделить: данные, WAL, временные файлы, логи.
- Слоты репликации и статус архивирования.
- Мёртвые строки и долгие транзакции.
- Крупнейшие отношения: `pg_total_relation_size`.

→ [Экспертная теория](expert.ru.md)

</details>
