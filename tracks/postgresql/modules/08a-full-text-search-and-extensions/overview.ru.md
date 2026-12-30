---
title: "Полнотекстовый поиск и расширения"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 08a-full-text-search-and-extensions
part: 2
levels: [1, 2, 3, 4]
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Полнотекстовый поиск и расширения

🌐 **Русский** · [English](overview.en.md)

## Коротко

`LIKE '%чайник%'` не знает о формах слов и не ранжирует результаты. Полнотекстовый поиск PostgreSQL разбирает текст на лексемы и ищет по индексу, а расширения добавляют нечёткий поиск по триграммам и другие возможности без отдельного сервера.

## Ключевые идеи

- `tsvector` — документ в виде нормализованных слов с позициями, `tsquery` — запрос.
- Конфигурация языка убирает стоп-слова и приводит формы к основе.
- GIN-индекс делает поиск быстрым.
- `pg_trgm` находит опечатки и ускоряет `ILIKE '%...%'`.
- Расширение подключается командой `CREATE EXTENSION` в каждой базе отдельно.

## Минимальный пример

```sql
SELECT to_tsvector('english', 'two red teapots') @@ to_tsquery('english', 'teapot');  -- true
```

## Когда применять, а когда нет

- ✅ Поиск по каталогу, статьям, заявкам внутри основной базы.
- ❌ Сложная релевантность, фасеты и большой поисковый трафик — лучше [OpenSearch](../../../opensearch/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | tsvector, tsquery, ранжирование, индекс |
| [2. Продвинутая теория](advanced.ru.md) | триграммы, unaccent, citext, exclusion constraint |
| [3. Экспертная теория](expert.ru.md) | конфигурации, парсер, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 08a-full-text-search-and-extensions level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 08a-full-text-search-and-extensions level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [05 · Индексы](../05-indexes/overview.ru.md), [08 · JSON](../08-json-and-operators/overview.ru.md)
- В других треках: [поисковые запросы OpenSearch](../../../opensearch/modules/03-search-queries/overview.ru.md)
