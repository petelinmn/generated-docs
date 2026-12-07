---
title: "Квиз: Конвейер exactly-once"
lang: ru
track: kafka
kind: recipe
doc: quiz
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Квиз: Конвейер exactly-once

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужен ли авто-коммит в таком конвейере?

- A) Только для первой пачки
- B) Нет, он должен быть выключен
- C) Да
- D) Всё равно

<details><summary>Ответ</summary>

**B.** Смещения идут в транзакцию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой уровень изоляции у читателя результата?

- A) `serializable`
- B) Не задаётся
- C) `read_committed`
- D) `read_uncommitted`

<details><summary>Ответ</summary>

**C.** Иначе видны отменённые записи.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что случилось с записями отменённой транзакции?

- A) Физически стираются сразу
- B) Уходят в DLT
- C) Видны всем
- D) Остаются в журнале, но скрыты от `read_committed`

<details><summary>Ответ</summary>

**D.** Помечаются маркером отмены.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Два экземпляра с одним `transactional.id`. Что будет?

- A) Более новый отсечёт старый
- B) Оба работают параллельно
- C) Брокер объединит транзакции
- D) Ничего

<details><summary>Ответ</summary>

**A.** Эпоха растёт при `init_transactions`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 После `abort_transaction` пачку не перечитали. Итог?

- A) Ничего страшного
- B) Она потеряна для результата
- C) Она повторится сама
- D) Брокер вернёт позицию

<details><summary>Ответ</summary>

**B.** Позиция потребителя в памяти не откатывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Ошибка с `fatal() == True`. Что делать?

- A) Отменить и продолжить
- B) Игнорировать
- C) Остановить экземпляр
- D) Повторять вызов

<details><summary>Ответ</summary>

**C.** Продюсер больше не пригоден.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Транзакция открыта 50 секунд. Что с читателями `read_committed`?

- A) Видят всё
- B) Получают ошибку
- C) Читают другую партицию вместо
- D) Не видят записи после её начала

<details><summary>Ответ</summary>

**D.** Ограничены last stable offset.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Конвейер шлёт письмо перед `commit_transaction`. Гарантия письма «ровно раз»?

- A) Нет, может повториться
- B) Да
- C) Только с `acks=all`
- D) Только при одной партиции

<details><summary>Ответ</summary>

**A.** Внешний эффект не откатить.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как получить «ровно раз» в базе-приёмнике?

- A) `read_committed` в базе
- B) Смещения в той же транзакции базы
- C) `transactional.id` у потребителя
- D) Больше партиций

<details><summary>Ответ</summary>

**B.** Атомарность обеспечивает сама база.
→ [Экспертная теория](expert.ru.md)

</details>
