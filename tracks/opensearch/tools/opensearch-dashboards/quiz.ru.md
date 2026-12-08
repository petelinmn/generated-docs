---
title: "Квиз: OpenSearch Dashboards"
lang: ru
track: opensearch
kind: library
doc: quiz
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-08
---

# Квиз: OpenSearch Dashboards

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 На каком порту по умолчанию Dashboards?

- A) 3000
- B) 5601
- C) 9200
- D) 9300

<details><summary>Ответ</summary>

**B.** 9200 — это REST API OpenSearch.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что связывает Discover с индексами?

- A) Алиас роли
- B) Шаблон индекса
- C) Index pattern
- D) ISM-политика

<details><summary>Ответ</summary>

**C.** Pattern задаёт имена и поле времени.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где писать произвольные REST-запросы?

- A) Discover
- B) Visualize
- C) Management
- D) Dev Tools

<details><summary>Ответ</summary>

**D.** Это консоль.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая агрегация строит топ путей?

- A) `terms`
- B) `date_histogram`
- C) `avg`
- D) `cardinality`

<details><summary>Ответ</summary>

**A.** `cardinality` лишь считает уникальные.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 POST к API без `osd-xsrf` вернёт:

- A) Перенаправление
- B) 400
- C) 200
- D) 500

<details><summary>Ответ</summary>

**B.** Заголовок обязателен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как переносить дашборды между средами?

- A) `_reindex` данных
- B) Скриншотами
- C) Экспорт и импорт NDJSON
- D) Копировать контейнер

<details><summary>Ответ</summary>

**C.** Это сохранённые объекты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что сделает `overwrite=true` при импорте?

- A) Удалит все остальные
- B) Создаст копии
- C) Перезапишет данные индексов
- D) Заменит объекты с теми же id

<details><summary>Ответ</summary>

**D.** Только объекты интерфейса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `references` у сохранённого поиска?

- A) Связь с index pattern
- B) Права доступа
- C) История изменений
- D) Кэш

<details><summary>Ответ</summary>

**A.** Экспорт идёт по ссылкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Тенант команды A и тенант B. Видит ли B данные A?

- A) Только после экспорта
- B) Да, если роли это разрешают
- C) Никогда
- D) Только в Dev Tools нельзя

<details><summary>Ответ</summary>

**B.** Тенанты делят объекты, а не данные.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что случится при удалении `.kibana`?

- A) Ничего
- B) Кластер станет red
- C) Пропадут дашборды
- D) Пропадут документы приложения

<details><summary>Ответ</summary>

**C.** Там настройки интерфейса.
→ [Экспертная теория](expert.ru.md)

</details>
