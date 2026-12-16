---
title: "Квиз: объектные типы и конвейерные функции"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
status: draft
updated: 2026-12-16
---

# Квиз: объектные типы и конвейерные функции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что объединяет объектный тип?

- A) Атрибуты и методы
- B) Таблицы и индексы
- C) Права
- D) Курсоры

<details><summary>Ответ</summary>

**A.** Данные и поведение.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как читать коллекцию как таблицу?

- A) `MAP`
- B) `TABLE(…)`
- C) `CURSOR`
- D) `PIPE`

<details><summary>Ответ</summary>

**B.** Оператор коллекции.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `PIPE ROW`?

- A) Фиксирует
- B) Сортирует
- C) Отдаёт строку потребителю
- D) Вставляет в таблицу

<details><summary>Ответ</summary>

**C.** Конвейер.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое `SELF`?

- A) Текущий сеанс
- B) Схема
- C) Пакет
- D) Текущий объект

<details><summary>Ответ</summary>

**D.** Экземпляр.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем `MAP`-метод?

- A) Порядок и сравнение объектов
- B) Права
- C) Копирование
- D) Сериализация

<details><summary>Ответ</summary>

**A.** Для `ORDER BY`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что в `RETURN` конвейерной функции?

- A) Курсор
- B) Ничего
- C) Вся коллекция
- D) Число строк

<details><summary>Ответ</summary>

**B.** Строки уже отданы.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда возникает `NO_DATA_NEEDED`?

- A) Ошибка типов
- B) Нет прав
- C) Потребитель перестал читать
- D) Пустая таблица

<details><summary>Ответ</summary>

**C.** Досрочная остановка.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что значит `NOT FINAL`?

- A) Нельзя менять
- B) Нет методов
- C) Временный тип
- D) Разрешены подтипы

<details><summary>Ответ</summary>

**D.** Наследование.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Пересоздание типа с зависимой таблицей?

- A) ORA-02303
- B) Успех
- C) Удалит таблицу
- D) Предупреждение

<details><summary>Ответ</summary>

**A.** Нужен `ALTER TYPE`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Переменная `shape_t` хранит `square_t`. Какой `area`?

- A) Оба
- B) Метод `square_t`
- C) Метод `shape_t`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Динамическая диспетчеризация.
→ [Экспертная](expert.ru.md)

</details>
