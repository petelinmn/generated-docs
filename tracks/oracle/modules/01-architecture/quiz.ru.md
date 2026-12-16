---
title: "Квиз: архитектура Oracle"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
status: draft
updated: 2026-12-16
---

# Квиз: архитектура Oracle

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что входит в экземпляр Oracle?

- A) SGA и фоновые процессы
- B) Только файлы данных
- C) Все PDB на диске
- D) Клиент и сервер

<details><summary>Ответ</summary>

**A.** Экземпляр — память и процессы; файлы образуют базу данных.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое схема?

- A) Группа табличных пространств
- B) Набор объектов пользователя с тем же именем
- C) Файл на диске
- D) Подключаемая база

<details><summary>Ответ</summary>

**B.** В Oracle схема и пользователь связаны один к одному.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Только что созданная пустая таблица в `USER_SEGMENTS`…

- A) видна как индекс
- B) вызывает ошибку
- C) обычно отсутствует
- D) всегда занимает 1 ГБ

<details><summary>Ответ</summary>

**C.** Сегмент создаётся при первой вставке.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Минимальная единица чтения и записи данных?

- A) Экстент
- B) Сегмент
- C) Табличное пространство
- D) Блок

<details><summary>Ответ</summary>

**D.** Экстент и сегмент складываются из блоков.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что должен записать Oracle на диск, чтобы `COMMIT` завершился?

- A) Redo транзакции
- B) Все изменённые блоки данных
- C) Весь Buffer Cache
- D) Ничего

<details><summary>Ответ</summary>

**A.** `LGWR` пишет redo; блоки запишет `DBW0` позже.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как называется `MyTable`, созданная без кавычек?

- A) Имя запрещено
- B) `MYTABLE`
- C) `MyTable`
- D) `mytable`

<details><summary>Ответ</summary>

**B.** Имена без кавычек приводятся к верхнему регистру.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где кэшируются планы запросов?

- A) PGA клиента
- B) Файлы данных
- C) Shared Pool
- D) Redo Buffers

<details><summary>Ответ</summary>

**C.** Курсоры и планы — в Shared Pool.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 100 запросов с разными литералами дают…

- A) 1 курсор
- B) 0 курсоров
- C) ошибку
- D) 100 курсоров

<details><summary>Ответ</summary>

**D.** Тексты различаются, значит различаются и курсоры (при `CURSOR_SHARING=EXACT`).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 После `DELETE` всех строк полное сканирование таблицы…

- A) читает блоки до high water mark
- B) не читает ничего
- C) читает только индекс
- D) сначала сжимает таблицу

<details><summary>Ответ</summary>

**A.** Отметка опускается при `TRUNCATE`, shrink или `MOVE`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему не стоит хранить `ROWID` в другой таблице как ссылку?

- A) Он одинаков у всех строк
- B) Адрес меняется при перемещении строк
- C) Он всегда `NULL`
- D) Его нельзя выбрать

<details><summary>Ответ</summary>

**B.** `MOVE`, shrink и секционные операции меняют адреса.
→ [Экспертная](expert.ru.md)

</details>
