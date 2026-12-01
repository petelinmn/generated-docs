---
title: "Квиз: эксплуатация"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: эксплуатация

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем проверить целостность?

<details><summary>Ответ</summary>

`DBCC CHECKDB`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Включать ли `AUTO_SHRINK`?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Кто запускает задания по расписанию?

<details><summary>Ответ</summary>

SQL Server Agent. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где смотреть размеры файлов базы?

<details><summary>Ответ</summary>

`sys.database_files`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что даёт `blocking_session_id`?

<details><summary>Ответ</summary>

Кто блокирует запрос. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что происходит с `tempdb` при запуске?

<details><summary>Ответ</summary>

Создаётся заново. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем несколько файлов `tempdb`?

<details><summary>Ответ</summary>

Снизить конкуренцию за служебные страницы. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что делает `system_health`?

<details><summary>Ответ</summary>

Постоянно собирает диагностические события, в том числе о взаимных блокировках. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что происходит после `KILL` долгой транзакции?

<details><summary>Ответ</summary>

Откат. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: диск с журналом заполнен на 99%. Действия?

<details><summary>Ключевые пункты ответа</summary>

`log_reuse_wait_desc`; копия журнала или поиск долгой транзакции и отставшей реплики; временно добавить файл или место; не переводить в `SIMPLE` не подумав.

→ [Экспертная теория](expert.ru.md)

</details>
