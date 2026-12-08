---
title: "Квиз: elasticsearch и отличия от OpenSearch"
lang: ru
track: opensearch
kind: module
doc: quiz
slug: 15-elasticsearch
part: 3
tags: [elasticsearch, opensearch, es-ql, dense-vector, data-stream, ilm, licensing, migration]
versions: "Elasticsearch 9.6.0; elasticsearch-py 9.6.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Квиз: elasticsearch и отличия от OpenSearch

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 От какой версии Elasticsearch произошёл OpenSearch?

a) 6.8
b) 7.10.2
c) 8.0

<details><summary>Ответ</summary>

**b.** Ответвление сделано от последней версии под Apache 2.0; 6.8 старше, а 8.0 вышла уже под новой лицензией.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт, если вызвать `info()` клиентом `elasticsearch` на узле OpenSearch?

a) вернётся версия 3.10.1 / returns version 3.10.1
b) `UnsupportedProductError`
c) таймаут / timeout

<details><summary>Ответ</summary>

**b.** Клиент проверяет, что сервер — Elasticsearch. Версия не вернётся, а таймаута нет: ответ приходит сразу.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какое поле хранит векторы в Elasticsearch?

a) `knn_vector`
b) `dense_vector`
c) `flat_object`

<details><summary>Ответ</summary>

**b.** `knn_vector` и `flat_object` — типы OpenSearch; второй к векторам не относится.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что из перечисленного совпадает в обоих движках? Выбери все.

a) `bool`-запрос / the `bool` query
b) `_bulk`
c) `/_ilm/policy`
d) агрегация `terms` / the `terms` aggregation

<details><summary>Ответ</summary>

**a, b, d.** Это общее наследие. `/_ilm/policy` есть только в Elasticsearch — в OpenSearch используется ISM.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что сделает ES|QL-запрос без `LIMIT`?

a) вернёт все строки / returns all rows
b) добавит лимит 1000 и предупредит / adds a limit of 1000 and warns
c) вернёт ошибку / fails

<details><summary>Ответ</summary>

**b.** Сервер добавляет ограничение по умолчанию. Всех строк не будет, и это не ошибка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди проблему: в поток `logs-app-default` пишут документы, а через год диск заполнен, хотя «логи же ротируются».

<details><summary>Ответ</summary>

Встроенная политика `logs` делает только rollover (30 дней или 50 ГБ), фазы удаления в ней нет. Нужно задать удаление в ILM или перейти на data stream lifecycle со сроком хранения и отключить `prefer_ilm`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что вернётся в `_source` после индексации `{"title": "x", "v": [1, 0, 0]}` в поле `v` типа `dense_vector`?

a) оба поля / both fields
b) только `title` / only `title`
c) пусто / nothing

<details><summary>Ответ</summary>

**b.** Векторы по умолчанию исключаются из `_source`; остальные поля остаются. Вектор можно вернуть с `exclude_vectors: false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какие возможности на лицензии basic вернут 403? Выбери все.

a) `retriever` с `rrf` / with `rrf`
b) `knn` вместе с `query` / together with `query`
c) роль с ограничением по документам / a role with document level security
d) ключ API / an API key

<details><summary>Ответ</summary>

**a, c.** Это платные функции. Сочетание `knn` с `query` и ключи API бесплатны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Порог `min_score: 1.0` перенесли из Elasticsearch в OpenSearch 3, и половина результатов пропала. Почему?

<details><summary>Ответ</summary>

Оценки BM25 в OpenSearch 3 меньше в `k1 + 1 = 2,2` раза: из формулы убран постоянный множитель. Порядок тот же, но абсолютные пороги и веса нужно пересчитать.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: нужно перевести поиск по логам с Elasticsearch на OpenSearch без остановки приёма. Опиши план.

<details><summary>Ключевые пункты ответа</summary>

- Инвентаризация несовместимостей: клиенты, ILM → ISM, ES|QL → PPL/SQL, `dense_vector`, права доступа.
- Создать в новом кластере шаблоны, политики, роли.
- Двойная запись (или разветвление в очереди, например [Kafka](../../../kafka/overview.ru.md)).
- Перенести историю или дождаться, пока она устареет по сроку хранения.
- Сравнить выдачу и производительность, переключить чтение, оставить путь назад.

→ [Экспертная теория](expert.ru.md)

</details>
