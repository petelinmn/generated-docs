---
title: "Квиз: redo и восстановление"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
status: draft
updated: 2026-12-16
---

# Квиз: redo и восстановление

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что записывается на диск к моменту завершения `COMMIT`?

- A) Redo
- B) Все блоки данных
- C) Индексы
- D) Ничего

<details><summary>Ответ</summary>

**A.** Write-ahead.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как используются группы журналов?

- A) Для чтения запросов
- B) По кругу
- C) Один раз
- D) Только при сбое

<details><summary>Ответ</summary>

**B.** Переключение по заполнении.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт `ARCHIVELOG`?

- A) Сжатие
- B) Отключение redo
- C) Восстановление на момент времени
- D) Быстрые запросы

<details><summary>Ответ</summary>

**C.** Журналы сохраняются.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое roll forward?

- A) Откат
- B) Сбор статистики
- C) Копирование
- D) Повтор изменений из redo

<details><summary>Ответ</summary>

**D.** Первый этап восстановления.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему `UPDATE` даёт много redo?

- A) Пишутся изменения данных и undo
- B) Всегда копирует таблицу
- C) Из-за статистики
- D) Из-за индексов всегда

<details><summary>Ответ</summary>

**A.** Обе части журналируются.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что ждёт сеанс при `log file sync`?

- A) Сеть клиента
- B) Запись redo
- C) Чтение таблицы
- D) Блокировку строки

<details><summary>Ответ</summary>

**B.** Фиксация.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что после сбоя откатывается по undo?

- A) Ничего
- B) Только DDL
- C) Незафиксированные транзакции
- D) Все транзакции

<details><summary>Ответ</summary>

**C.** Второй этап.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Переполнился диск архивов. Что будет?

- A) Архивы удалятся сами всегда
- B) База удалится
- C) Redo отключится
- D) Изменения остановятся

<details><summary>Ответ</summary>

**D.** Группу нельзя перезаписать.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Может ли `DBW0` записать незафиксированный блок?

- A) Да
- B) Нет
- C) Только при `NOLOGGING`
- D) Только в RAC

<details><summary>Ответ</summary>

**A.** Поэтому нужен undo.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что рискованно после `NOLOGGING`-загрузки?

- A) Растёт redo
- B) Блоки не восстановить из журналов
- C) Индексы исчезнут
- D) Нельзя читать

<details><summary>Ответ</summary>

**B.** Нужна новая копия.
→ [Экспертная](expert.ru.md)

</details>
