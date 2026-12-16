---
title: "Квиз: rAC и доступность"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
status: draft
updated: 2026-12-16
---

# Квиз: rAC и доступность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что общего у узлов RAC?

- A) Файлы базы
- B) SGA
- C) Процессы
- D) Оперативная память

<details><summary>Ответ</summary>

**A.** Общее хранилище.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 К чему подключается приложение?

- A) К блоку
- B) К сервису
- C) К файлу
- D) К процессу

<details><summary>Ответ</summary>

**B.** Через listener.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое `GV$`?

- A) Индексы
- B) Журналы
- C) Представления всех экземпляров
- D) Таблицы пользователя

<details><summary>Ответ</summary>

**C.** С `INST_ID`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Есть ли RAC в Free?

- A) Да
- B) Только два узла
- C) Только на Linux
- D) Нет

<details><summary>Ответ</summary>

**D.** Опция EE.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что такое Cache Fusion?

- A) Передача блоков между кэшами
- B) Слияние таблиц
- C) Сжатие
- D) Копия на диск

<details><summary>Ответ</summary>

**A.** По interconnect.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что указывают ожидания `gc …`?

- A) Разбор
- B) Межузловую передачу блоков
- C) Чтение архива
- D) Блокировку DDL

<details><summary>Ответ</summary>

**B.** Global cache.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что RAC не защищает?

- A) Падение экземпляра
- B) Плановый перезапуск узла
- C) Потерю общего хранилища
- D) Отказ узла

<details><summary>Ответ</summary>

**C.** Нужен Data Guard.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем FAN?

- A) Ускорить диски
- B) Шифровать
- C) Копировать
- D) Быстро известить клиентов об отказе

<details><summary>Ответ</summary>

**D.** Без ожидания тайм-аута.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем вреден `SEQUENCE … ORDER` в RAC?

- A) Согласование между узлами
- B) Дубликаты
- C) Дыры исчезают
- D) Отключает кэш данных

<details><summary>Ответ</summary>

**A.** Замедление.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что делает Application Continuity?

- A) Строит индексы
- B) Повторяет прерванную работу
- C) Делает копии
- D) Переносит PDB

<details><summary>Ответ</summary>

**B.** Незаметно для пользователя.
→ [Экспертная](expert.ru.md)

</details>
