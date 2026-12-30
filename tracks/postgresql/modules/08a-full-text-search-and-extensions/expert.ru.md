---
title: "Полнотекстовый поиск и расширения: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Полнотекстовый поиск и расширения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: разбор текста

`ts_debug` показывает, что парсер сделал с каждым куском:

```sql
SELECT alias, token, lexemes FROM ts_debug('english','The mugs cost $5 at shop.example.com');
```

```text
   alias   |      token       |      lexemes
-----------+------------------+--------------------
 asciiword | The              | {}
 asciiword | mugs             | {mug}
 asciiword | cost             | {cost}
 uint      | 5                | {5}
 asciiword | at               | {}
 host      | shop.example.com | {shop.example.com}
```

(строки с пробелами опущены). Конфигурация — это соответствие «тип токена → словари по очереди»: фильтрующий словарь вроде `unaccent` меняет слово и передаёт дальше, стеммер завершает цепочку.

## Ранжирование

```sql
SELECT ts_rank(to_tsvector('english','teapot'), to_tsquery('english','teapot')) AS one,
       ts_rank(to_tsvector('english','teapot teapot teapot'), to_tsquery('english','teapot')) AS three,
       ts_rank(to_tsvector('english','teapot teapot teapot and a very long description of many other things'),
               to_tsquery('english','teapot'), 2) AS normalized;
```

```text
    one     |    three    | normalized
------------+-------------+-------------
 0.06079271 | 0.082745634 | 0.011820805
```

Третий аргумент — способ нормализации; 2 делит на длину документа. `ts_rank_cd` дополнительно учитывает близость слов.

## Индексы

| Индекс | Свойства |
|---|---|
| GIN | быстрый поиск, дороже запись; буферизует вставки (`fastupdate`) |
| GiST | меньше, с перепроверкой строк; поддерживает сортировку по расстоянию `<->` для триграмм |

Для `ORDER BY ... <<->` нужен именно GiST (`gist_trgm_ops`): GIN расстояния не упорядочивает.

## Справочник

| Объект | Назначение |
|---|---|
| `&`, `\|`, `!`, `<->`, `<N>` | операторы `tsquery` |
| `:*`, `:A` | префикс, ограничение по весу |
| `ts_stat` | частоты лексем в корпусе |
| `numnode`, `querytree` | анализ запроса |
| `ALTER EXTENSION ... UPDATE` | обновить расширение |

## Подвохи

- Запрос из одних стоп-слов пуст: `to_tsquery('english','the')` ничего не находит и даёт `NOTICE`.
- `websearch_to_tsquery('english','a & (b')` возвращает `'b'`, а `to_tsquery` — ошибку.
- Конфигурация `simple` не убирает стоп-слова и не выделяет основы.
- Изменение словаря не переиндексирует уже сохранённые `tsvector`.

## Code review

Плохо:

```sql
SELECT * FROM products
WHERE to_tsvector(name || ' ' || description) @@ to_tsquery($1);
```

Замечания: конфигурация не указана, индекс не используется, `to_tsquery` падает на обычном вводе, `description` со значением NULL обнулит весь документ.

Лучше:

```sql
SELECT id, name FROM products, websearch_to_tsquery('english', $1) q
WHERE search @@ q
ORDER BY ts_rank(search, q) DESC, id
LIMIT 20;
```

## Чек-лист code review

- Конфигурация одна и указана явно?
- Есть ли индекс и совпадает ли выражение с ним?
- Ввод идёт через `websearch_to_tsquery`?
- Есть ли `LIMIT` и устойчивый порядок?
- Экранируется ли результат `ts_headline`?
- Расширение создаётся миграцией?

## Вопросы с собеседований

**1. Чем `tsvector` отличается от текста?**

<details><summary>Ответ</summary>

Это отсортированные лексемы с позициями и весами.

</details>

**2. Почему `LIKE` — не замена?**

<details><summary>Ответ</summary>

Нет форм слов и ранжирования; `%x%` без триграммного индекса читает всё.

</details>

**3. GIN или GiST?**

<details><summary>Ответ</summary>

GIN быстрее ищет, GiST компактнее и умеет сортировать по расстоянию.

</details>

**4. Что такое триграмма?**

<details><summary>Ответ</summary>

Три подряд идущих символа; похожесть — по общим триграммам.

</details>

**5. Как искать с опечаткой?**

<details><summary>Ответ</summary>

`pg_trgm` с подобранным порогом.

</details>

**6. Где действует расширение?**

<details><summary>Ответ</summary>

В базе, где выполнен `CREATE EXTENSION`.

</details>

**7. Зачем `btree_gist`?**

<details><summary>Ответ</summary>

Чтобы сочетать `=` и `&&` в ограничении-исключении.

</details>

**8. Почему `ts_rank` дорог?**

<details><summary>Ответ</summary>

Читает `tsvector` каждой найденной строки.

</details>

**9. Как поднять совпадения в названии?**

<details><summary>Ответ</summary>

`setweight` с весом `A`.

</details>

**10. Когда нужен отдельный поисковик?**

<details><summary>Ответ</summary>

Сложная релевантность, фасеты, большая нагрузка, много языков.

</details>

## Шпаргалка

- `to_tsvector` + `websearch_to_tsquery` + `@@`.
- GIN по генерируемому столбцу.
- Опечатки — `pg_trgm`.

## Связанные материалы

- [Анализ текста в OpenSearch](../../../opensearch/modules/02-mappings-and-analysis/overview.ru.md)

## Источники

- [Testing and debugging text search](https://www.postgresql.org/docs/17/textsearch-debugging.html)
- [Preferred index types](https://www.postgresql.org/docs/17/textsearch-indexes.html)
- [Trusted extensions](https://www.postgresql.org/docs/17/sql-createextension.html)
