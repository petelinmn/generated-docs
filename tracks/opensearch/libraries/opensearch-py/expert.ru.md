---
title: "opensearch-py: экспертная теория"
lang: ru
track: opensearch
kind: library
doc: expert
slug: opensearch-py
part: 2
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# opensearch-py: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параметры и произвольные запросы

```python
print(client.transport.perform_request("GET", "/_cat/count/numbers", params={"h": "count"}).strip())
r = client.search(index="numbers", params={"filter_path": "hits.total.value", "request_timeout": 30})
print(r)
```

```text
1200
{'hits': {'total': {'value': 1200}}}
```

`perform_request` нужен для эндпоинтов, у которых нет метода. `params` передаются в строку запроса; `request_timeout` и `ignore` обрабатывает сам клиент.

## Объектный DSL

```python
from opensearchpy import Document, Integer, Search, Text


class Book(Document):
    title = Text()
    year = Integer()

    class Index:
        name = "dsl-books"


Book.init(using=client)
Book(title="Emma", year=1815).save(using=client, refresh=True)
Book(title="Ulysses", year=1922).save(using=client, refresh=True)
s = Search(using=client, index="dsl-books").query("match", title="emma").filter("range", year={"lt": 1900})
print(s.to_dict())
print([(h.title, h.year) for h in s.execute()])
```

```text
{'query': {'bool': {'filter': [{'range': {'year': {'lt': 1900}}}], 'must': [{'match': {'title': 'emma'}}]}}}
[('Emma', 1815)]
```

DSL строит тот же JSON: смотрите `to_dict()`, когда запрос ведёт себя неожиданно. `Document.init` создаёт отображение; изменить тип существующего поля он не может.

## Асинхронный клиент

Нужен дополнительный пакет: `pip install "opensearch-py[async]"` (ставит aiohttp).

```python
import asyncio
from opensearchpy import AsyncOpenSearch
from opensearchpy.helpers import async_bulk


async def main():
    async with AsyncOpenSearch(hosts=[{"host": "localhost", "port": 9200}]) as aclient:
        ok, _ = await async_bulk(aclient, [{"_index": "a", "n": i} for i in range(10)], refresh=True)
        counts = await asyncio.gather(aclient.count(index="a"), aclient.count(index="numbers"))
        print(ok, [c["count"] for c in counts])


asyncio.run(main())
```

```text
10 [10, 1200]
```

`async with` закрывает соединения. Не смешивайте синхронный клиент с циклом событий: он его блокирует.

## Кластер, прокси и AWS

| Настройка | Назначение |
|---|---|
| `hosts` со списком узлов | запросы распределяются по кругу, неотвечающий узел временно исключается |
| `sniff_on_start`, `sniff_on_connection_fail` | узнать узлы из кластера; не включайте за балансировщиком |
| `http_compress=True` | сжимать тела запросов |
| `opaque_id` | пометить запросы для slow log и tasks API |
| `RequestsHttpConnection`, `AWSV4SignerAuth` | подпись запросов для Amazon OpenSearch Service |
| `client_cert`, `client_key` | вход по клиентскому сертификату |

> ⚠️ Проверить: 

## Подвохи

- Новый клиент на каждый запрос — это новые соединения и TLS-рукопожатия.
- `client.search` без `size` возвращает только 10 документов.
- `hits.total` может быть нижней оценкой (`relation: gte`) после 10 000.
- Не используйте клиент Elasticsearch новых версий: он отказывается работать с OpenSearch.
- Не отключайте `verify_certs` вне учебного стенда.
- `body` и `params` — разные вещи: `refresh` можно передать параметром, а не частью документа.

## Вопросы с собеседований

<details><summary>1. Сколько клиентов создавать?</summary>

Один на приложение.

→ [основы](basics.ru.md#подключение)

</details>

<details><summary>2. Почему только что записанный документ не находится?</summary>

Ещё не было refresh.

→ [основы](basics.ru.md#поиск)

</details>

<details><summary>3. Базовый класс ошибок HTTP?</summary>

`TransportError`.

→ [основы](basics.ru.md#ошибки)

</details>

<details><summary>4. Размер пачки `helpers.bulk` по умолчанию?</summary>

500 документов.

→ [продвинутая](advanced.ru.md#helpersbulk)

</details>

<details><summary>5. Откатываются ли успешные документы при `BulkIndexError`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#ошибки-bulk)

</details>

<details><summary>6. Почему `parallel_bulk` «ничего не делает»?</summary>

Результат не прочитан.

→ [продвинутая](advanced.ru.md#parallel_bulk)

</details>

<details><summary>7. Чем PIT лучше scroll для страниц?</summary>

Согласованный снимок без привязки к одному запросу.

→ [продвинутая](advanced.ru.md#обход-всех-документов)

</details>

<details><summary>8. Повторяется ли таймаут по умолчанию?</summary>

Нет.

→ [продвинутая](advanced.ru.md#пул-таймауты-и-повторы)

</details>

<details><summary>9. Как увидеть JSON запроса DSL?</summary>

`to_dict()`.

→ [эксперт](expert.ru.md#объектный-dsl)

</details>

<details><summary>10. Что нужно для `AsyncOpenSearch`?</summary>

Extra `async` с aiohttp.

→ [эксперт](expert.ru.md#асинхронный-клиент)

</details>

<details><summary>11. Когда не включать sniffing?</summary>

За балансировщиком или прокси.

→ [эксперт](expert.ru.md#кластер-прокси-и-aws)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [OpenSearch.Client для .NET](../opensearch-net/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)

## Источники

- [opensearch-py user guide](https://github.com/opensearch-project/opensearch-py/blob/main/USER_GUIDE.md)
- [Python client](https://docs.opensearch.org/latest/clients/python-low-level/)
- [Point in Time](https://docs.opensearch.org/latest/search-plugins/searching-data/point-in-time/)
