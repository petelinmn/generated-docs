---
title: "Квиз: mongoDB в приложениях"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
status: draft
updated: 2026-12-16
---

# Квиз: mongoDB в приложениях

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько клиентов создавать?

- A) Один на документ
- B) Один на процесс
- C) Один на запрос
- D) Один на коллекцию

<details><summary>Ответ</summary>

**B.** Пул внутри клиента.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что напечатала вторая вставка платежа?

- A) Программа упала
- B) Ничего
- C) already processed
- D) inserted

<details><summary>Ответ</summary>

**C.** Уникальный индекс.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чем задать имя поля в C#?

- A) `JsonIgnore`
- B) `Key`
- C) `Column`
- D) `BsonElement`

<details><summary>Ответ</summary>

**D.** Атрибут драйвера.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Каким типом хранить деньги?

- A) `Decimal128`
- B) `double`
- C) Строкой
- D) `int32` в рублях

<details><summary>Ответ</summary>

**A.** Точные десятичные.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему второй писатель изменил `0` документов?

- A) Транзакция открыта
- B) Версия уже другая
- C) Нет прав
- D) Нет индекса

<details><summary>Ответ</summary>

**B.** Условие не совпало.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Где появится ошибка неверного адреса?

- A) При импорте
- B) При `close`
- C) На первой операции
- D) В конструкторе

<details><summary>Ответ</summary>

**C.** Подключение ленивое.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что будет без `session=`?

- A) Ошибка всегда
- B) Автоматический откат
- C) Ничего не изменится
- D) Операция вне транзакции

<details><summary>Ответ</summary>

**D.** Сессия связывает операции.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нельзя делать внутри `with_transaction`?

- A) Слать письма
- B) Читать
- C) Обновлять
- D) Бросать исключения

<details><summary>Ответ</summary>

**A.** Функция может повториться.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Значение `maxPoolSize` по умолчанию?

- A) Без предела
- B) 100
- C) 1
- D) 10

<details><summary>Ответ</summary>

**B.** Пул на сервер.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что делают retryable writes?

- A) Защищают от двойных нажатий пользователя
- B) Откатывают транзакции
- C) Повторяют запись один раз после сетевой ошибки или смены primary
- D) Повторяют бесконечно

<details><summary>Ответ</summary>

**C.** Это защита от сбоя доставки, не от повторного запроса.
→ [Экспертная](expert.ru.md)

</details>
