---
title: "Индексы"
lang: ru
track: mssql
kind: module
doc: overview
slug: 05-indexes
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Индексы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Индексы превращают чтение всей таблицы в поиск нужных страниц, но замедляют запись.

## Ключевые идеи

- Кластерный — сами строки; некластерных может быть много.
- `INCLUDE` избавляет от Key Lookup.
- Фильтрованный индекс — для части строк.
- Функции и преобразования над столбцом мешают seek.
- Columnstore — для аналитики.

## Минимальный пример

```sql
CREATE INDEX ix_sales_customer ON sales (customer_id) INCLUDE (amount);
```

## Когда применять, а когда нет

- ✅ Частые фильтры, соединения, сортировки по большим таблицам.
- ❌ Крошечные таблицы и столбцы, по которым не ищут.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виды, измерение чтений |
| [2. Продвинутая теория](advanced.ru.md) | покрытие, фильтры, SARG |
| [3. Экспертная теория](expert.ru.md) | устройство, лимиты, columnstore, обслуживание |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 05 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [моделирование и DDL](../03-data-modeling-ddl/overview.ru.md)
- Дальше: [транзакции](../06-transactions/overview.ru.md), [планы](../09-performance-plans/overview.ru.md)
- Аналог: [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)
