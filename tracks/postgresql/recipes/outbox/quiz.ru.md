---
title: "Квиз: outbox"
lang: ru
track: postgresql
kind: recipe
doc: quiz
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: outbox

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 Где сохраняется событие?

- A) Только в брокере
- B) В таблице той же транзакцией
- C) В логе приложения
- D) В кэше

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Транзакция откатилась. Событие

- A) Отправится
- B) Не существует
- C) Останется в outbox
- D) Дублируется

<details><summary>Ответ</summary>

**B.** → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 Гарантия доставки

- A) Максимум один раз
- B) Минимум один раз
- C) Ровно один раз автоматически
- D) Никакой

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 4. 🟡 Что даёт `SKIP LOCKED`?

- A) Пропуск заблокированных строк
- B) Отключение блокировок
- C) Глобальный порядок
- D) Удаление строк

<details><summary>Ответ</summary>

**A.** → [Production](advanced.ru.md)

</details>

## 5. 🟡 Как сделать потребителя идемпотентным?

<details><summary>Ответ</summary>

Хранить обработанные `event_id` с первичным ключом и писать их в той же транзакции, что и эффект. → [Production](advanced.ru.md)

</details>

## 6. 🔴 Найдите ошибку: relay читает `WHERE id > :last_id`.

<details><summary>Ответ</summary>

Поздно зафиксированные строки с меньшим `id` будут пропущены. → [Масштаб](expert.ru.md)

</details>

## 7. 🔴 Достаточно ли `NOTIFY` без опроса?

- A) Да
- B) Нет: уведомления не сохраняются для отключённых
- C) Да при `SERIALIZABLE`
- D) Только на реплике

<details><summary>Ответ</summary>

**B.** → [Масштаб](expert.ru.md)

</details>
