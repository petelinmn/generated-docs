---
title: "Форматы файлов: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Форматы файлов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Внутри Parquet

Файл: группы строк → блоки столбцов (column chunks) → страницы. Метаданные и статистика в конце файла (footer). Кодирование: словарное, RLE, bit packing, delta; затем сжатие страницы. Вложенные структуры кодируются уровнями определения и повторения.

## Индексы

Статистика страниц (page index) и фильтры Блума дополняют статистику групп, если писатель их включил.

## Кодеки

| Кодек | Характер |
|---|---|
| snappy | быстро, умеренное сжатие |
| zstd | хорошее сжатие при приемлемой скорости |
| gzip | сильное, медленное; файл не делится |

## Подвохи

- Большой gzip-файл нельзя читать параллельно.
- `timestamp` без часового пояса трактуется по-разному.
- Статистика строк зависит от порядка сравнения.
- Словарное кодирование отключается при большом словаре.
- `NaN` и пропуск — разные вещи.

## Компромиссы

Степень сжатия против времени процессора; крупные группы хороши для сканирования и требуют памяти при записи.

## Code review

Плохо:

```python
df = pd.read_csv("orders.csv")
df.to_parquet(f"lake/{uuid4()}.parquet")
```

Замечания: типы угаданы; файл на каждый запуск без периода, повтор дублирует.

Лучше: явные `dtype` и даты; путь по периоду; замена файла периода.

## Чек-лист code review

- Заданы ли типы и часовой пояс?
- Совместимо ли изменение схемы?
- Идемпотентен ли путь записи?
- Не слишком ли мелкие файлы?

## Вопросы с собеседований

**1. Строчный против колоночного?**

<details><summary>Ответ</summary>

Записи целиком против чтения отдельных столбцов.

</details>

**2. Что такое predicate pushdown?**

<details><summary>Ответ</summary>

Пропуск данных по статистике до чтения.

</details>

**3. Почему колонки сжимаются лучше?**

<details><summary>Ответ</summary>

Значения однотипны и повторяются.

</details>

**4. Что такое row group?**

<details><summary>Ответ</summary>

Порция строк со своими столбцовыми блоками.

</details>

**5. Как добавить поле совместимо?**

<details><summary>Ответ</summary>

Со значением по умолчанию.

</details>

**6. Почему плохи мелкие файлы?**

<details><summary>Ответ</summary>

Накладные расходы на открытие и метаданные.

</details>

**7. Можно ли изменить строку в Parquet?**

<details><summary>Ответ</summary>

Нет, файл переписывают.

</details>

**8. Зачем реестр схем?**

<details><summary>Ответ</summary>

Контроль совместимости.

</details>

**9. Чем плох `double` для денег?**

<details><summary>Ответ</summary>

Двоичное приближение.

</details>

**10. Почему сортировка помогает?**

<details><summary>Ответ</summary>

Узкие диапазоны в статистике.

</details>

**11. JSON Lines против массива JSON?**

<details><summary>Ответ</summary>

Можно дописывать и читать построчно.

</details>

## Шпаргалка

- Передача — Avro; анализ — Parquet; людям — CSV.

## Связанные материалы

- [Data lake и lakehouse](../09-data-lake-and-lakehouse/overview.ru.md)

## Источники

- [Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- [Parquet: Page index](https://parquet.apache.org/docs/file-format/pageindex/)
