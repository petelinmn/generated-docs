---
title: "OpenSearch Dashboards: экспертная теория"
lang: ru
track: opensearch
kind: library
doc: expert
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# OpenSearch Dashboards: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Конфигурация

| Ключ `opensearch_dashboards.yml` | Назначение |
|---|---|
| `server.host`, `server.port` | адрес и порт (по умолчанию `localhost` и 5601) |
| `server.basePath`, `server.rewriteBasePath` | работа за прокси по подпути |
| `opensearch.hosts` | узлы OpenSearch |
| `opensearch.username`, `opensearch.password` | служебный пользователь самого сервера |
| `opensearch.ssl.verificationMode`, `opensearch.ssl.certificateAuthorities` | проверка TLS узлов |
| `server.ssl.enabled`, `server.ssl.certificate`, `server.ssl.key` | HTTPS для браузеров |

В Docker часть настроек задаётся переменными окружения, например `OPENSEARCH_HOSTS`.

> ⚠️ Проверить: 

## Тенанты и права

С плагином безопасности пользователь входит под своей учётной записью, а его права на индексы действуют и в интерфейсе. Тенанты разделяют сохранённые объекты между командами, но **не защищают данные**: доступ к данным задают роли на индексы. Сервисному пользователю самого Dashboards нужны только свои права.

> ⚠️ Проверить: 

## Lucene и DQL

Строку поиска можно переключить с DQL на синтаксис Lucene — это тот же `query_string`:

```python
r = client.search(index="web-logs", body={"query": {"query_string": {"query": "status:>=500 AND path.keyword:\\/api\\/*"}}})
print(r["hits"]["total"]["value"])
```

```text
2
```

`query_string` отклоняет синтаксически неверный ввод, поэтому не передавайте туда сырой ввод пользователей своего приложения — используйте `simple_query_string` или явные запросы.

## Подвохи

- Дашборд на «всех данных за год» нагружает кластер так же, как любой тяжёлый запрос.
- Новое поле появляется в pattern после обновления списка полей.
- Агрегировать по `text` нельзя: берите `keyword`.
- Время хранится в UTC, а показывается в часовом поясе из настроек интерфейса.
- Удаление `.kibana` уничтожает все дашборды — включайте их в снимки или в git.
- Автообновление открытого дашборда создаёт постоянную нагрузку.

## Вопросы с собеседований

<details><summary>1. Что такое Dashboards относительно OpenSearch?</summary>

Отдельный сервер-клиент.

→ [основы](basics.ru.md#запуск-и-проверка)

</details>

<details><summary>2. С какими правами выполняется запрос из Dev Tools?</summary>

Пользователя.

→ [основы](basics.ru.md#dev-tools)

</details>

<details><summary>3. Почему Discover пуст?</summary>

Часто из-за интервала времени.

→ [основы](basics.ru.md#index-pattern-и-discover)

</details>

<details><summary>4. Что под гистограммой по времени?</summary>

`date_histogram`.

→ [основы](basics.ru.md#визуализации-и-дашборды)

</details>

<details><summary>5. Зачем `osd-xsrf`?</summary>

Защита от CSRF.

→ [продвинутая](advanced.ru.md#защита-от-csrf)

</details>

<details><summary>6. Где хранятся дашборды?</summary>

В индексе `.kibana*`.

→ [продвинутая](advanced.ru.md#сохранённые-объекты)

</details>

<details><summary>7. Что делает `includeReferencesDeep`?</summary>

Добавляет зависимости.

→ [продвинутая](advanced.ru.md#экспорт)

</details>

<details><summary>8. Защищают ли тенанты данные?</summary>

Нет.

→ [эксперт](expert.ru.md#тенанты-и-права)

</details>

<details><summary>9. Чему соответствует Lucene-режим?</summary>

`query_string`.

→ [эксперт](expert.ru.md#lucene-и-dql)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [04 · Агрегации](../../modules/04-aggregations/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Аналитика логов](../../recipes/log-analytics/overview.ru.md)

## Источники

- [OpenSearch Dashboards quickstart](https://docs.opensearch.org/latest/dashboards/quickstart/)
- [Docker installation of Dashboards](https://docs.opensearch.org/latest/install-and-configure/install-dashboards/docker/)
- [Saved objects API](https://docs.opensearch.org/latest/dashboards/management/saved-objects-api/)
- [Discover and DQL](https://docs.opensearch.org/latest/dashboards/dql/)
