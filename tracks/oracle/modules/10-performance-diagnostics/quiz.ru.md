---
title: "Квиз: диагностика производительности"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
status: draft
updated: 2026-12-16
---

# Квиз: диагностика производительности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Из чего состоит DB time?

- A) Только CPU
- B) Время клиента
- C) Размер базы
- D) CPU и не-idle ожидания

<details><summary>Ответ</summary>

**D.** Работа на сервере.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое idle-ожидание?

- A) Сеансу нечего делать
- B) Ошибка
- C) Блокировка
- D) Медленный диск

<details><summary>Ответ</summary>

**A.** Его не учитывают.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где смотреть статистику запросов?

- A) `V$LOG`
- B) `V$SQL`
- C) `USER_TABLES`
- D) `DUAL`

<details><summary>Ответ</summary>

**B.** Выполнения и буферы.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что показывает `buffer_gets`?

- A) Размер таблицы
- B) Время разбора
- C) Чтения блоков из кэша
- D) Число пользователей

<details><summary>Ответ</summary>

**C.** Логические чтения.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем собирает данные ASH?

- A) Трассой всех запросов
- B) Снимком раз в сутки
- C) Журналом redo
- D) Выборками активных сеансов раз в секунду

<details><summary>Ответ</summary>

**D.** Сэмплирование.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что обычно означает `enq: TX - row lock contention`?

- A) Ожидание чужой строки
- B) Нехватку памяти
- C) Плохой план
- D) Сеть

<details><summary>Ответ</summary>

**A.** Блокировка строки.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем `SET_MODULE`?

- A) Открыть транзакцию
- B) Видеть, какая часть приложения нагружает базу
- C) Ускорить запрос
- D) Дать права

<details><summary>Ответ</summary>

**B.** Атрибуция нагрузки.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что требует AWR в Enterprise Edition?

- A) RAC
- B) Partitioning
- C) Лицензию Diagnostics Pack
- D) Ничего

<details><summary>Ответ</summary>

**C.** Платный пакет.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 В топе `SQL*Net message from client`. Вывод?

- A) Медленный диск
- B) Deadlock
- C) Нужен индекс
- D) База ждёт клиента

<details><summary>Ответ</summary>

**D.** Idle.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему hit ratio обманчив?

- A) Логические чтения тоже стоят CPU
- B) Он всегда 0
- C) Не считается
- D) Зависит от redo

<details><summary>Ответ</summary>

**A.** Можно эффективно делать ненужную работу.
→ [Экспертная](expert.ru.md)

</details>
