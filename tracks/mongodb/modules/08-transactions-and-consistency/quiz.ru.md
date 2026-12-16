---
title: "Квиз: транзакции и согласованность"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
status: draft
updated: 2026-12-16
---

# Квиз: транзакции и согласованность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что атомарно без транзакции?

- A) Весь набор
- B) Изменение одного документа
- C) Любой `updateMany`
- D) Два запроса

<details><summary>Ответ</summary>

**B.** Гарантия уровня документа.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где нужны транзакции?

- A) Для индексов
- B) Всегда
- C) При изменении нескольких документов «всё или ничего»
- D) При `find`

<details><summary>Ответ</summary>

**C.** И replica set.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `abortTransaction`?

- A) Фиксирует
- B) Удаляет сессию базы
- C) Ждёт
- D) Отменяет изменения

<details><summary>Ответ</summary>

**D.** Снаружи ничего не видно.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что значит `w: "majority"`?

- A) Подтвердило большинство
- B) Записал один узел
- C) Записал клиент
- D) Без подтверждения

<details><summary>Ответ</summary>

**A.** Переживает смену primary.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что получает вторая транзакция на тот же документ?

- A) Deadlock без ошибки
- B) `WriteConflict`
- C) Тихо ждёт вечно
- D) Успех

<details><summary>Ответ</summary>

**B.** Повторяйте.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что видит snapshot после внешнего изменения?

- A) Ошибку
- B) Null
- C) Старое значение
- D) Новое

<details><summary>Ответ</summary>

**C.** Снимок на начало.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему `w: 3` не прошёл?

- A) Нет прав
- B) Нет индекса
- C) Ошибка синтаксиса
- D) Узел один

<details><summary>Ответ</summary>

**D.** Условие недостижимо.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает `withTransaction`?

- A) Повторяет при временных ошибках
- B) Отключает конфликты
- C) Ускоряет
- D) Блокирует базу

<details><summary>Ответ</summary>

**A.** Удобный помощник.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что означает `UnknownTransactionCommitResult`?

- A) Ошибка схемы
- B) Commit мог пройти; повторить commit
- C) Всё откатилось
- D) Нет соединения навсегда

<details><summary>Ответ</summary>

**B.** Не повторяйте всю транзакцию.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Где выполняется `linearizable`?

- A) На mongos без ограничений
- B) В клиенте
- C) Только на primary
- D) На любом secondary

<details><summary>Ответ</summary>

**C.** Самый строгий уровень.
→ [Экспертная](expert.ru.md)

</details>
