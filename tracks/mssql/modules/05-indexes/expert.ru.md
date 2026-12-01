---
title: "Индексы: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Индексы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Строки хранятся на страницах по 8 КБ. B-дерево состоит из корня, промежуточных уровней и листьев. Некластерный индекс ссылается на строку кластерным ключом, а в куче — физическим идентификатором строки (RID). Поэтому широкий кластерный ключ раздувает все индексы.

## Лимиты

| Ограничение | Значение |
|---|---|
| ключевых столбцов в индексе | 32 |
| байт в ключе кластерного | 900 |
| байт в ключе некластерного | 1700 |
| некластерных индексов на таблицу | 999 |

Неключевые столбцы из `INCLUDE` в размер ключа не входят.

## Колоночные индексы (columnstore)

Данные хранятся по столбцам, группами строк (rowgroup) до 1 048 576, со сжатием. Они ускоряют аналитику: агрегаты по большим объёмам. Новые строки малыми порциями сначала попадают в дельта-хранилище (обычное B-дерево); пакетная вставка от 102 400 строк идёт сразу в сжатую группу.

```sql
CREATE NONCLUSTERED COLUMNSTORE INDEX ncci ON sales (customer_id, created, amount);
```

## Обслуживание

| Команда | Что делает |
|---|---|
| `ALTER INDEX ... REORGANIZE` | уплотняет и упорядочивает листья, всегда онлайн |
| `ALTER INDEX ... REBUILD` | строит индекс заново |
| `... WITH (ONLINE = ON)` | перестроение без долгой блокировки; доступность зависит от редакции |
| `... WITH (FILLFACTOR = 90)` | оставить место на страницах |
| `ALTER INDEX ... DISABLE` | отключить; включается перестроением |
| `UPDATE STATISTICS` | обновить статистику |

Фрагментацию показывает `sys.dm_db_index_physical_stats`. Не перестраивайте по расписанию без причины: часто помогает именно обновлённая статистика.

## Подвохи

- Отключённый **кластерный** индекс делает таблицу недоступной.
- Уникальный индекс пропускает только один `NULL`.
- Порядок столбцов в `INCLUDE` для поиска не важен, в ключе — важен.
- Каждый индекс замедляет `INSERT`, `DELETE` и часть `UPDATE`.

## Компромиссы

| Нагрузка | Что подходит |
|---|---|
| поиск по ключам, частые изменения | B-деревья (rowstore) |
| отчёты по миллионам строк | columnstore |
| маленькая «горячая» часть данных | фильтрованный индекс |

## Вопросы с собеседований

**1. Чем кластерный отличается от некластерного?**

<details><summary>Ответ</summary>

В листьях кластерного сами строки; некластерный хранит ключ и ссылку.

</details>

**2. Сколько кластерных индексов возможно?**

<details><summary>Ответ</summary>

Один.

</details>

**3. Что такое Key Lookup?**

<details><summary>Ответ</summary>

Поход в кластерный индекс за столбцами, которых нет в некластерном.

</details>

**4. Что даёт `INCLUDE`?**

<details><summary>Ответ</summary>

Покрытие запроса без расширения ключа.

</details>

**5. Что такое SARG?**

<details><summary>Ответ</summary>

Условие, по которому возможен seek.

</details>

**6. Почему `varchar`-столбец сканируется при `N'...'`?**

<details><summary>Ответ</summary>

Преобразуется тип столбца.

</details>

**7. Подвох: сколько `NULL` допускает уникальный индекс?**

<details><summary>Ответ</summary>

Один.

</details>

**8. Что такое куча?**

<details><summary>Ответ</summary>

Таблица без кластерного индекса.

</details>

**9. Когда нужен columnstore?**

<details><summary>Ответ</summary>

Для аналитики по большим объёмам.

</details>

**10. `REORGANIZE` или `REBUILD`?**

<details><summary>Ответ</summary>

Первый легче и всегда онлайн, второй строит заново.

</details>

**11. Почему случайный GUID плох как кластерный ключ?**

<details><summary>Ответ</summary>

Вставки идут в случайные страницы, вызывая расщепления; ключ к тому же широк.

</details>

## Шпаргалка

- Равенство — первым в ключе.
- Выбираемые столбцы — в `INCLUDE`.
- Без функций над столбцом.
- Измеряйте logical reads.

## Источники

- [Maximum capacity specifications](https://learn.microsoft.com/sql/sql-server/maximum-capacity-specifications-for-sql-server?view=sql-server-ver16)
- [Columnstore indexes: overview](https://learn.microsoft.com/sql/relational-databases/indexes/columnstore-indexes-overview?view=sql-server-ver16)
- [CREATE INDEX](https://learn.microsoft.com/sql/t-sql/statements/create-index-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Секционирование](../10-partitioning/overview.ru.md)
