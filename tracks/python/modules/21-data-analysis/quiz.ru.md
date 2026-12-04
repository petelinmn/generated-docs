---
title: "Квиз: Анализ данных"
lang: ru
track: python
kind: module
doc: quiz
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Анализ данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `np.array([[1, 2], [3, 4]]).sum(axis=0)`?

- A) `[1 2 3 4]`
- B) `[4 6]`
- C) `[3 7]`
- D) `10`

<details><summary>Ответ</summary>

**B.** `axis=0` — вниз по столбцам.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как отфильтровать строки, где `qty > 5` и `region == "north"`?

- A) `df.filter(qty > 5)`
- B) `df.loc[qty > 5, north]`
- C) `df[(df.qty > 5) & (df.region == "north")]`
- D) `df[df.qty > 5 and df.region == "north"]`

<details><summary>Ответ</summary>

**C.** `and` с `Series` даёт ошибку.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем `iloc[0:2]` отличается от `loc[0:2]` при индексе 0..N?

- A) Ничем
- B) `loc` — 2, `iloc` — 3
- C) `loc` не поддерживает срезы
- D) `iloc` — 2 строки, `loc` — 3 (конец включён)

<details><summary>Ответ</summary>

**D.** Метки против позиций.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как посчитать выручку по продуктам?

- A) `df.groupby("product")["revenue"].sum()`
- B) `df.sum("product")`
- C) `df["product"].sum()`
- D) Цикл по строкам

<details><summary>Ответ</summary>

**A.** Split–apply–combine.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что такое broadcasting?

- A) Копирование массива
- B) Согласование форм массивов для поэлементных операций
- C) Параллельное выполнение
- D) Рассылка данных процессам

<details><summary>Ответ</summary>

**B.** Размерности сравниваются с конца.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Зачем `validate="many_to_one"` в `merge`?

- A) Удалить пропуски
- B) Отсортировать результат
- C) Поймать неожиданные дубликаты ключей справа
- D) Ускорить соединение

<details><summary>Ответ</summary>

**C.** Дубликаты размножают строки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему `df.apply(f, axis=1)` медленный?

- A) Он всегда однопоточный в C
- B) Он копирует файл
- C) Он не медленный
- D) Вызов функции Python на каждую строку

<details><summary>Ответ</summary>

**D.** Ищите векторную замену.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `pl.scan_csv(...)`?

- A) Создаёт ленивый план, файл читается при `collect()`
- B) Читает файл сразу
- C) Проверяет формат
- D) Конвертирует в Parquet

<details><summary>Ответ</summary>

**A.** Оптимизатор видит весь запрос.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем Parquet лучше CSV для аналитики?

- A) Он не требует библиотек
- B) Колоночный, сжатый, хранит типы
- C) Его читают люди
- D) Он текстовый

<details><summary>Ответ</summary>

**B.** Можно читать часть столбцов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как агрегировать продажи по месяцам при индексе дат?

- A) `df.rolling(30).sum()`
- B) `df.shift(30)`
- C) `df.resample("MS").sum()`
- D) `df.groupby("month")` без столбца

<details><summary>Ответ</summary>

**C.** `MS` — начало месяца.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 В pandas 3: `sub = df[df.a > 1]; sub["b"] = 0`. Изменится ли `df`?

- A) Да
- B) Будет `SettingWithCopyError`
- C) Зависит от размера
- D) Нет, Copy-on-Write

<details><summary>Ответ</summary>

**D.** Меняйте через `df.loc[mask, "b"]`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему целочисленный столбец стал `float64` после `left merge`?

- A) Появились NaN, а NumPy `int64` их не хранит
- B) Ошибка pandas
- C) Из-за сортировки
- D) Так всегда при `merge`

<details><summary>Ответ</summary>

**A.** Решение — `Int64`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что выведет `np.array([2_000_000_000] * 2, dtype=np.int32).sum()`?

- A) `inf`
- B) `4000000000` — сумма считается в int64
- C) Отрицательное число
- D) `OverflowError`

<details><summary>Ответ</summary>

**B.** `sum` повышает тип аккумулятора, а `a + a` — нет.
→ [Экспертная теория](expert.ru.md)

</details>
