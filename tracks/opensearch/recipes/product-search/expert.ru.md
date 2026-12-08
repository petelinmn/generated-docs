---
title: "Поиск по каталогу товаров: экспертная теория"
lang: ru
track: opensearch
kind: recipe
doc: expert
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Поиск по каталогу товаров: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Бизнес-сигналы

```python
show({"query": {"function_score": {
    "query": {"multi_match": {"query": "laptop", "fields": ["name^3", "description"]}},
    "field_value_factor": {"field": "popularity", "modifier": "log1p"},
    "boost_mode": "multiply"}}})
```

```text
 2.91 Laptop stand        39.0 accessories
 2.10 Notebook Air 13    899.0 computers
 1.79 Laptop sleeve       19.0 accessories
 1.76 Laptop Pro 14     1499.0 computers
```

Популярность переставила результаты: популярный Notebook Air обогнал чехол, а подставка ушла в отрыв. Множитель легко перевешивает текстовую релевантность: ограничивайте его (`max_boost`) и проверяйте на реальных запросах.

## Измерение качества

```python
def evaluate(fields):
    body = {"requests": [{"id": "q1",
                          "request": {"query": {"multi_match": {"query": "laptop", "fields": fields}}},
                          "ratings": [{"_index": "products-v2", "_id": "1", "rating": 1},
                                      {"_index": "products-v2", "_id": "2", "rating": 1}]}],
            "metric": {"precision": {"k": 2, "relevant_rating_threshold": 1}}}
    return client.rank_eval(index="products", body=body)["metric_score"]


print(evaluate(["name^3", "description"]))
print(evaluate(["description"]))
```

```text
0.0
0.5
```

Оценки `ratings` — ваше суждение, какие товары должны быть наверху (здесь — два компьютера). Точность первых двух позиций равна 0 при `name^3` и 0.5 при поиске только по описанию: настройка, казавшаяся очевидной, подняла аксессуары. Здесь помог бы бонус категории `computers` через `should`. Прогоняйте набор запросов перед каждым изменением анализа или весов.

## Группировка и пустая выдача

```python
show({"query": {"match_all": {}}, "collapse": {"field": "category"}, "sort": [{"price": "asc"}]})
```

```text
 0.00 Laptop sleeve       19.0 accessories
 0.00 Television 55      599.0 tv
 0.00 Notebook Air 13    899.0 computers
```

`collapse` оставляет по одному результату на значение поля — удобно для вариантов одного товара (`product_group_id`). Общее число хитов при этом считается без учёта группировки.

```python
def search(text):
    for label, extra in (("strict", {"operator": "and"}), ("relaxed", {"fuzziness": "AUTO"})):
        hits = client.search(index="products", body={"query": {"multi_match": {
            "query": text, "fields": ["name^3", "description"], **extra}}})["hits"]["hits"]
        if hits:
            return label, [h["_source"]["name"] for h in hits]
    return "none", []


print(search("laptop stand"))
print(search("quiet keybord"))
print(search("zzz"))
```

```text
('strict', ['Laptop stand'])
('relaxed', ['Wireless mouse', 'Notebook Air 13'])
('none', [])
```

Двухступенчатый поиск: сначала строгий, потом мягкий. Показывайте пользователю, что результаты приблизительные.

## Эксплуатация и альтернативы

- Источник истины — база данных; индекс всегда должно быть можно пересобрать. Изменения доставляйте через outbox или очередь, а не двойной записью из обработчика запроса.
- Каталог в миллионы товаров обычно помещается в несколько шардов; больше шардов — не значит быстрее.
- Не передавайте ввод пользователя в `query_string`; используйте `multi_match`.
- Не отдавайте OpenSearch напрямую браузеру: запросы строит ваш сервер.
- Глубокую постраничность ограничьте; для выгрузки есть PIT.
- Альтернативы подсказкам: тип `search_as_you_type`, completion suggester. Для обучаемого ранжирования есть плагин Learning to Rank.

## Вопросы с собеседований

<details><summary>1. Зачем алиас с самого начала?</summary>

Чтобы переключать индексы без изменения приложения.

→ [основы](basics.ru.md#индекс)

</details>

<details><summary>2. Почему цена в `filter`?</summary>

Не должна влиять на оценку.

→ [основы](basics.ru.md#фильтры)

</details>

<details><summary>3. Что учесть при выводе подсветки?</summary>

Экранирование HTML.

→ [основы](basics.ru.md#подсветка)

</details>

<details><summary>4. Где применять синонимы?</summary>

В поисковом анализаторе.

→ [продвинутая](advanced.ru.md#синонимы-и-формы-слов)

</details>

<details><summary>5. Почему у `name.prefix` разные анализаторы?</summary>

Запрос не должен дробиться на префиксы.

→ [продвинутая](advanced.ru.md#подсказки-при-наборе)

</details>

<details><summary>6. Чем `post_filter` отличается от `filter`?</summary>

Применяется после агрегаций.

→ [продвинутая](advanced.ru.md#фасеты)

</details>

<details><summary>7. Что теряется при `_reindex`?</summary>

Записи, пришедшие во время копирования.

→ [продвинутая](advanced.ru.md#переиндексация-без-простоя)

</details>

<details><summary>8. Чем опасен буст популярности?</summary>

Перевешивает релевантность.

→ [эксперт](expert.ru.md#бизнес-сигналы)

</details>

<details><summary>9. Что нужно для `_rank_eval`?</summary>

Запросы и оценки документов.

→ [эксперт](expert.ru.md#измерение-качества)

</details>

<details><summary>10. Как держать индекс в согласии с базой?</summary>

Outbox или поток изменений.

→ [эксперт](expert.ru.md#эксплуатация-и-альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Отображения и анализ](../../modules/02-mappings-and-analysis/overview.ru.md)
- [03 · Поисковые запросы](../../modules/03-search-queries/overview.ru.md)
- [06 · Настройка релевантности](../../modules/06-relevance-tuning/overview.ru.md)
- [Гибридный поиск](../hybrid-search/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)

## Источники

- [Multi-match query](https://docs.opensearch.org/latest/query-dsl/full-text/multi-match/)
- [Post filter](https://docs.opensearch.org/latest/search-plugins/searching-data/post-filter/)
- [Synonym graph token filter](https://docs.opensearch.org/latest/analyzers/token-filters/synonym-graph/)
- [Ranking evaluation](https://docs.opensearch.org/latest/api-reference/search-apis/rank-eval/)
