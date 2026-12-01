---
title: "Квиз: резервные копии"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: резервные копии

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 В какой модели нет копий журнала?

<details><summary>Ответ</summary>

`SIMPLE`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `VERIFYONLY`?

<details><summary>Ответ</summary>

Проверяет читаемость копии. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Модель `FULL`, копий журнала нет. Что будет?

<details><summary>Ответ</summary>

Журнал будет расти. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где хранить копии?

<details><summary>Ответ</summary>

Вне диска и сервера базы. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что содержит разностная копия?

<details><summary>Ответ</summary>

Изменения с последней полной. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Порядок восстановления?

<details><summary>Ответ</summary>

Полная, разностная, журналы. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите ошибку: восстановили полную с `RECOVERY`, затем пытаются применить журнал.

<details><summary>Ответ</summary>

Нужно было `NORECOVERY`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `STOPAT`?

<details><summary>Ответ</summary>

Останавливает применение журнала на моменте. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что означает тип `I` в `backupset`?

<details><summary>Ответ</summary>

Разностная копия. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: кто-то удалил таблицу в 14:05. Действия?

<details><summary>Ключевые пункты ответа</summary>

Копия хвоста журнала; восстановление в отдельную базу на 14:04; перенос данных; разбор причин и прав.

→ [Экспертная теория](expert.ru.md)

</details>
