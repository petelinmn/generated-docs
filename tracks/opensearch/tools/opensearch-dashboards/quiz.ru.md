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
updated: 2026-12-07
---

# Квиз: OpenSearch Dashboards

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что связывает Discover с индексами?

- A) Шаблон индекса
- B) Index pattern
- C) ISM-политика
- D) Алиас роли

<details><summary>Ответ</summary>

**B.** Pattern задаёт имена и поле времени.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где писать произвольные REST-запросы?

- A) Visualize
- B) Management
- C) Dev Tools
- D) Discover

<details><summary>Ответ</summary>

**C.** Это консоль.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какая агрегация строит топ путей?

- A) `date_histogram`
- B) `avg`
- C) `cardinality`
- D) `terms`

<details><summary>Ответ</summary>

**D.** `cardinality` лишь считает уникальные.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 POST к API без `osd-xsrf` вернёт:

- A) 400
- B) 200
- C) 500
- D) Перенаправление

<details><summary>Ответ</summary>

**A.** Заголовок обязателен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как переносить дашборды между средами?

- A) Скриншотами
- B) Экспорт и импорт NDJSON
- C) Копировать контейнер
- D) `_reindex` данных

<details><summary>Ответ</summary>

**B.** Это сохранённые объекты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что сделает `overwrite=true` при импорте?

- A) Создаст копии
- B) Перезапишет данные индексов
- C) Заменит объекты с теми же id
- D) Удалит все остальные

<details><summary>Ответ</summary>

**C.** Только объекты интерфейса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `references` у сохранённого поиска?

- A) Права доступа
- B) История изменений
- C) Кэш
- D) Связь с index pattern

<details><summary>Ответ</summary>

**D.** Экспорт идёт по ссылкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Тенант команды A и тенант B. Видит ли B данные A?

- A) Да, если роли это разрешают
- B) Никогда
- C) Только в Dev Tools нельзя
- D) Только после экспорта

<details><summary>Ответ</summary>

**A.** Тенанты делят объекты, а не данные.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что случится при удалении `.kibana`?

- A) Кластер станет red
- B) Пропадут дашборды
- C) Пропадут документы приложения
- D) Ничего

<details><summary>Ответ</summary>

**B.** Там настройки интерфейса.
→ [Экспертная теория](expert.ru.md)

</details>
