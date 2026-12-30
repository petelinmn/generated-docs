---
title: "Data lake и lakehouse: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake и lakehouse: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Протокол

Версия — файл журнала с действиями `add`, `remove`, `metaData`, `protocol`. Периодические контрольные точки избавляют от чтения всей истории.

## Параллельные записи

Оптимистичный контроль: писатель читает версию, пишет файлы, пытается создать следующую запись журнала; при конфликте проверяет совместимость и повторяет. Нужна атомарная операция «создать, если нет».

## Iceberg

Дерево метаданных: metadata file → manifest list → manifests; каталог атомарно переключает указатель. Скрытое партиционирование.

> ⚠️ Проверить: протоколы описаны по спецификациям.

## Подвохи

- Разные движки поддерживают разные версии протокола.
- Часовой пояс влияет на партиции по дате.
- Time travel по времени зависит от отметок файлов журнала.
- Удалённые файлы после `vacuum` не вернуть.
- Статистика собирается не по всем столбцам.

## Компромиссы

Открытость формата против удобства управляемого хранилища.

## Code review

Плохо:

```python
files = glob.glob(f"{path}/*.parquet")
df = pd.concat(map(pd.read_parquet, files))
```

Замечания: читаются и удалённые, и устаревшие файлы — дубли.

Лучше: читать через `DeltaTable(path)`.

## Чек-лист code review

- Читают ли через формат?
- Настроены ли компакция и очистка?
- Что с запросом на удаление?
- Возможны ли конфликты писателей?

## Вопросы с собеседований

**1. Что такое lakehouse?**

<details><summary>Ответ</summary>

Озеро с табличными свойствами.

</details>

**2. Как обеспечивается атомарность?**

<details><summary>Ответ</summary>

Одной записью в журнал.

</details>

**3. Как устроено обновление?**

<details><summary>Ответ</summary>

Переписывание файлов или пометки.

</details>

**4. Что такое time travel?**

<details><summary>Ответ</summary>

Чтение старой версии.

</details>

**5. Зачем компакция?**

<details><summary>Ответ</summary>

Мелкие файлы замедляют.

</details>

**6. Что делает vacuum?**

<details><summary>Ответ</summary>

Удаляет ненужные файлы.

</details>

**7. Как решаются конфликты?**

<details><summary>Ответ</summary>

Оптимистично с повтором.

</details>

**8. Copy-on-write против merge-on-read?**

<details><summary>Ответ</summary>

Дорогая запись против дорогого чтения.

</details>

**9. Зачем каталог?**

<details><summary>Ответ</summary>

Имена, права, указатели.

</details>

**10. Удалён ли пользователь после DELETE?**

<details><summary>Ответ</summary>

Физически — после vacuum.

</details>

**11. Schema evolution?**

<details><summary>Ответ</summary>

Явное разрешение изменения схемы.

</details>

## Шпаргалка

- Пишем через формат, компактим, чистим.

## Связанные материалы

- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Delta transaction log protocol](https://github.com/delta-io/delta/blob/master/PROTOCOL.md)
- [Iceberg table spec](https://iceberg.apache.org/spec/)
