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
updated: 2026-12-08
---

# Квиз: Конвейер exactly-once

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой параметр делает продюсера транзакционным?

- A) `client.id`
- B) `transactional.id`
- C) `group.id`
- D) `acks=0`

<details><summary>Ответ</summary>

**B.** По нему работает fencing.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Нужен ли авто-коммит в таком конвейере?

- A) Всё равно
- B) Только для первой пачки
- C) Нет, он должен быть выключен
- D) Да

<details><summary>Ответ</summary>

**C.** Смещения идут в транзакцию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой уровень изоляции у читателя результата?

- A) `read_uncommitted`
- B) `serializable`
- C) Не задаётся
- D) `read_committed`

<details><summary>Ответ</summary>

**D.** Иначе видны отменённые записи.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что случилось с записями отменённой транзакции?

- A) Остаются в журнале, но скрыты от `read_committed`
- B) Физически стираются сразу
- C) Уходят в DLT
- D) Видны всем

<details><summary>Ответ</summary>

**A.** Помечаются маркером отмены.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Два экземпляра с одним `transactional.id`. Что будет?

- A) Ничего
- B) Более новый отсечёт старый
- C) Оба работают параллельно
- D) Брокер объединит транзакции

<details><summary>Ответ</summary>

**B.** Эпоха растёт при `init_transactions`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `abort_transaction` пачку не перечитали. Итог?

- A) Брокер вернёт позицию
- B) Ничего страшного
- C) Она потеряна для результата
- D) Она повторится сама

<details><summary>Ответ</summary>

**C.** Позиция потребителя в памяти не откатывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Ошибка с `fatal() == True`. Что делать?

- A) Повторять вызов
- B) Отменить и продолжить
- C) Игнорировать
- D) Остановить экземпляр

<details><summary>Ответ</summary>

**D.** Продюсер больше не пригоден.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Транзакция открыта 50 секунд. Что с читателями `read_committed`?

- A) Не видят записи после её начала
- B) Видят всё
- C) Получают ошибку
- D) Читают другую партицию вместо

<details><summary>Ответ</summary>

**A.** Ограничены last stable offset.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Конвейер шлёт письмо перед `commit_transaction`. Гарантия письма «ровно раз»?

- A) Только при одной партиции
- B) Нет, может повториться
- C) Да
- D) Только с `acks=all`

<details><summary>Ответ</summary>

**B.** Внешний эффект не откатить.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как получить «ровно раз» в базе-приёмнике?

- A) Больше партиций
- B) `read_committed` в базе
- C) Смещения в той же транзакции базы
- D) `transactional.id` у потребителя

<details><summary>Ответ</summary>

**C.** Атомарность обеспечивает сама база.
→ [Экспертная теория](expert.ru.md)

</details>
