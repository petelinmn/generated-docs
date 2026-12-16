---
title: "Квиз: оптимизатор и статистика"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
status: draft
updated: 2026-12-16
---

# Квиз: оптимизатор и статистика

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 По чему оптимизатор выбирает план?

- A) По порядку таблиц в `FROM`
- B) Случайно
- C) По алфавиту
- D) По статистике и стоимости

<details><summary>Ответ</summary>

**D.** Он стоимостный.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что даёт гистограмма?

- A) Распределение значений столбца
- B) Копию таблицы
- C) Индекс
- D) Блокировку

<details><summary>Ответ</summary>

**A.** Нужна при перекосе.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чем собирают статистику?

- A) `DBMS_OUTPUT`
- B) `DBMS_STATS`
- C) `VACUUM`
- D) `ANALYZE INDEX` только

<details><summary>Ответ</summary>

**B.** Это основной пакет.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Два значения без гистограммы, 100 000 строк. Оценка равенства?

- A) 1
- B) 100 000
- C) 50 000
- D) 100

<details><summary>Ответ</summary>

**C.** `num_rows / num_distinct`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему `city = … AND country = …` дало 25 000?

- A) Нет индекса
- B) Ошибка данных
- C) Мало памяти
- D) Условия сочтены независимыми

<details><summary>Ответ</summary>

**D.** Селективности перемножены.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что помогает для связанных столбцов?

- A) `CREATE_EXTENDED_STATS`
- B) `TRUNCATE`
- C) Второй первичный ключ
- D) `NOLOGGING`

<details><summary>Ответ</summary>

**A.** Статистика по группе.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда статистика помечается `STALE`?

- A) Никогда
- B) При изменении заметной доли строк
- C) Каждую минуту
- D) Только вручную

<details><summary>Ответ</summary>

**B.** Порог по умолчанию 10%.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что значит опечатка в хинте?

- A) Запрос не выполнится
- B) Полное сканирование всегда
- C) Хинт молча игнорируется
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**C.** Это комментарий.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где увидеть, что хинт не применился?

- A) `USER_HINTS`
- B) alert log
- C) Нигде
- D) `DISPLAY` с `+HINT_REPORT`

<details><summary>Ответ</summary>

**D.** Отчёт перечисляет неразобранные хинты.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем рискованна статистика, собранная на пустой таблице перед загрузкой?

- A) План рассчитывает на крошечную таблицу
- B) Таблица не загрузится
- C) Индексы удалятся
- D) Ничем

<details><summary>Ответ</summary>

**A.** Типичная причина nested loops на миллионах строк.
→ [Экспертная](expert.ru.md)

</details>
