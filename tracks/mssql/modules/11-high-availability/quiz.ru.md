---
title: "Квиз: высокая доступность"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: высокая доступность

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое RPO?

<details><summary>Ответ</summary>

Допустимая потеря данных. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где данные у FCI?

<details><summary>Ответ</summary>

На общем хранилище, одна копия. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Заменяет ли AG резервные копии?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Есть ли автопереключение у log shipping?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Цена синхронной фиксации?

<details><summary>Ответ</summary>

Задержка транзакций. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `CLUSTER_TYPE = NONE`?

<details><summary>Ответ</summary>

Группу без менеджера кластера, для масштабирования чтения. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что можно с асинхронной репликой при аварии?

<details><summary>Ответ</summary>

Принудительное переключение с возможной потерей. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Сколько синхронных реплик максимум?

<details><summary>Ответ</summary>

Пять, включая первичную. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Отметьте ограничения Basic AG

- [ ] A) одна база
- [ ] B) две реплики
- [ ] C) чтение на вторичной
- [ ] D) копии на вторичной

<details><summary>Ответ</summary>

**A, B.** Чтения и копий на вторичной нет. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: спроектируйте защиту интернет-магазина с двумя площадками.

<details><summary>Ключевые пункты ответа</summary>

RPO/RTO; синхронная реплика рядом, асинхронная в другой площадке; копии вне обеих; listener и повторы; учения.

→ [Экспертная теория](expert.ru.md)

</details>
