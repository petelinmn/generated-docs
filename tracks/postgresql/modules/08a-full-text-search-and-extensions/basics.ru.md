---
title: "Полнотекстовый поиск и расширения: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Полнотекстовый поиск и расширения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексы](../05-indexes/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В каталоге магазина покупатель вводит «red teapot». Нужно найти «teapots», поставить вперёд совпадения в названии и не читать всю таблицу. К концу модуля читатель строит такой поиск на чистом PostgreSQL.

## Подготовка

PostgreSQL 17 и `psql`.

## Модель: предметный указатель

В конце книги есть указатель: слово → страницы. Окончания не важны, служебных слов там нет. Полнотекстовый поиск строит такой же указатель.

```mermaid
flowchart LR
  T["text"] --> P["parser: tokens"] --> D["dictionaries: stems, stop words"] --> V["tsvector"]
  Q["user input"] --> TQ["tsquery"]
  V --> M{"@@"}
  TQ --> M
```

## tsvector: что остаётся от текста

```sql
SELECT to_tsvector('english','The customers ordered two red teapots');
SELECT to_tsvector('russian','Покупатели заказали два красных чайника');
```

```text
 'custom':2 'order':3 'red':5 'teapot':6 'two':4
 'заказа':2 'красн':4 'покупател':1 'чайник':5
```

Артикль «The» исчез (стоп-слово), «teapots» стало `teapot`. Числа — позиции слов. Основа — не обязательно настоящее слово: «custom», «красн».

## tsquery: запрос

```sql
SELECT to_tsquery('english','teapot & red'),
       plainto_tsquery('english','red teapots'),
       phraseto_tsquery('english','red teapots'),
       websearch_to_tsquery('english','"red teapot" or mug -glass');
```

```text
 'teapot' & 'red' | 'red' & 'teapot' | 'red' <-> 'teapot' | 'red' <-> 'teapot' | 'mug' & !'glass'
```

`<->` — «следом за». Для ввода пользователя берите `websearch_to_tsquery`: синтаксис как в поисковиках, и она не падает на мусоре. `to_tsquery` для строки `red teapot` выдаёт `syntax error`.

## Таблица с поиском

```sql
CREATE TABLE products (id int PRIMARY KEY, name text NOT NULL, description text NOT NULL,
  search tsvector GENERATED ALWAYS AS (
    setweight(to_tsvector('english', name),'A') ||
    setweight(to_tsvector('english', description),'B')) STORED);
INSERT INTO products (id,name,description) VALUES
 (1,'Red teapot','Ceramic teapot for two cups'),
 (2,'Glass mug','A mug that keeps tea warm'),
 (3,'Tea towel','Cotton towel with a red teapot print'),
 (4,'Coffee grinder','Manual grinder with ceramic burrs');
CREATE INDEX products_search_idx ON products USING gin (search);

SELECT id, name, ts_rank(search, q) AS rank
FROM products, websearch_to_tsquery('english','red teapot') q
WHERE search @@ q ORDER BY rank DESC, id;
```

```text
 id |    name    |    rank
----+------------+------------
  1 | Red teapot | 0.99655414
  3 | Tea towel  | 0.39641288
```

Разбор: генерируемый столбец обновляется сам; вес `A` у названия поднимает чайник выше полотенца; `@@` — проверка совпадения, `ts_rank` — оценка.

Подсветить найденное помогает `ts_headline`:

```sql
SELECT id, ts_headline('english', description, q)
FROM products, websearch_to_tsquery('english','teapot') q
WHERE search @@ q ORDER BY id;
```

```text
  1 | Ceramic <b>teapot</b> for two cups
  3 | Cotton towel with a red <b>teapot</b> print
```

Текст из базы при этом не экранируется: перед вставкой в HTML его надо обезвредить.

## Когда использовать

| Задача | Решение |
|---|---|
| слова в тексте, формы слова | полнотекстовый поиск |
| опечатки, часть слова | `pg_trgm` |
| точное начало строки | B-tree и `LIKE 'abc%'` (с подходящим классом операторов) |
| релевантность и фасеты в большом объёме | OpenSearch |

## Попробуйте сами

<details>
<summary>Найдите <code>teapto</code>.</summary>

Ничего: полнотекстовый поиск не исправляет опечаток.

</details>

<details>
<summary>Найдите <code>teap</code>, а затем <code>teap:*</code> через <code>to_tsquery</code>.</summary>

Первый запрос пуст, второй находит товары 1 и 3: `:*` — поиск по префиксу.

</details>

## Ошибки новичка

- ❌ `to_tsvector(description)` без имени конфигурации — зависит от настройки сеанса и не годится для индекса по выражению.
- ❌ Разные конфигурации у документа и запроса.
- ❌ `to_tsquery` от пользовательского ввода.

## Итоги

- Документ — `tsvector`, запрос — `tsquery`, совпадение — `@@`.
- Веса и `ts_rank` задают порядок.
- GIN-индекс обязателен на больших таблицах.

**Дальше:** опечатки и другие расширения — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Индексы](../05-indexes/advanced.ru.md)

## Источники

- [Full text search](https://www.postgresql.org/docs/17/textsearch.html)
- [Controlling text search](https://www.postgresql.org/docs/17/textsearch-controls.html)
