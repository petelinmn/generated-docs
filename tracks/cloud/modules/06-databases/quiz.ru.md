---
title: "Квиз: 06 · Базы данных"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 06 · Базы данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Самое дешёвое чтение в Cosmos DB:

- A) Сканирование change feed
- B) Point read
- C) Запрос по всем партициям
- D) `SELECT *`

<details><summary>Ответ</summary>

**B.** 1 RU за элемент в 1 КБ.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Предел размера элемента Cosmos DB for NoSQL:

- A) 100 МБ
- B) Не ограничен
- C) 2 МБ
- D) 64 КБ

<details><summary>Ответ</summary>

**C.** Большое храните в Blob.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Восстановление на момент времени по умолчанию покрывает:

- A) 1 день
- B) 35 дней
- C) 10 лет
- D) 7 дней

<details><summary>Ответ</summary>

**D.** Настраивается от 1 до 35.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Ключ партиции «текущая дата» плох тем, что:

- A) Вся запись идёт в одну партицию
- B) Даты нельзя хранить
- C) Слишком много значений
- D) Запрещён платформой

<details><summary>Ответ</summary>

**A.** Горячая партиция.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Уровень согласованности, при котором чтение примерно вдвое дороже:

- A) Consistent prefix
- B) Strong
- C) Session
- D) Eventual

<details><summary>Ответ</summary>

**B.** Как и Bounded staleness.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Первое подключение к приостановленной serverless-базе:

- A) Создаст новую базу
- B) Подключится мгновенно
- C) Вернёт ошибку и разбудит базу
- D) Подождёт молча всегда

<details><summary>Ответ</summary>

**C.** Нужен повтор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Правильные паузы повторов для Azure SQL:

- A) Без пауз
- B) Всегда 100 мс
- C) Один раз через час
- D) 5 с, дальше экспоненциально до 60 с

<details><summary>Ответ</summary>

**D.** Не добивайте занятый сервис.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Нужно атомарно изменить документы двух разных партиций:

- A) Транзакция Cosmos DB этого не даст
- B) Обычная транзакция
- C) Уровень Strong это делает
- D) Увеличить RU

<details><summary>Ответ</summary>

**A.** Пересмотрите ключ или используйте сагу.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Результат `COMMIT` неизвестен из-за обрыва. Безопасно:

- A) Считать успехом
- B) Повторять только идемпотентную операцию
- C) Всегда повторять
- D) Никогда не повторять ничего

<details><summary>Ответ</summary>

**B.** Иначе возможен дубль.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что не гарантирует наличие автоматических копий?

- A) Что есть журнал
- B) Что есть полные копии
- C) Что восстановление отрепетировано и уложится в сроки
- D) Что копии делаются

<details><summary>Ответ</summary>

**C.** Проверяйте восстановление.
→ [Экспертная теория](expert.ru.md)

</details>
