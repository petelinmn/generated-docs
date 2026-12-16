---
title: "Планы запросов: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Планы запросов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как выбирается план

Оптимизатор пробует подходящие индексы, соревнуя их на части работы, и кэширует победителя для «формы» запроса (набор полей фильтра, сортировки, проекции). Кэш сбрасывается при изменении индексов и перезапуске; посмотреть и очистить можно через `getPlanCache()`. `hint` принудительно задаёт план.

## Что означает соотношение

`nReturned` ≈ `totalKeysExamined` ≈ `totalDocsExamined` — хорошо. Много ключей — неудачный порядок полей; много документов — поле не в индексе.

## Справочник

| Стадия | Значение |
|---|---|
| `COLLSCAN` | вся коллекция |
| `IXSCAN` | обход индекса |
| `FETCH` | чтение документов |
| `SORT` | сортировка в памяти |
| `PROJECTION_COVERED` | только индекс |
| `AND_SORTED` | пересечение индексов |
| `EXPRESS` | быстрый путь по `_id` и уникальным полям |

| Режим `explain` | Что даёт |
|---|---|
| `queryPlanner` | выбранный план |
| `executionStats` | и счётчики выполнения |
| `allPlansExecution` | и отвергнутые планы |

## Подвохи

### Подвох 1. Тест на пустой коллекции

План на крошечных данных отличается; проверяйте на объёмах, близких к рабочим.

### Подвох 2. Профилировщик уровня 2 в production

Заметная нагрузка и быстро растущая коллекция.

### Подвох 3. `hint` навсегда

Данные изменятся, а подсказка останется.

## Чек-лист code review

- [ ] Есть `explain` для нового запроса
- [ ] Соотношение прочитанного к возвращённому близко к 1
- [ ] Нет `SORT` на больших наборах
- [ ] Профилировщик не оставлен на 2
- [ ] Медленные запросы мониторятся
- [ ] Неиспользуемые индексы пересмотрены

## Вопросы с собеседований

**1. Что показывает `explain`?**

<details><summary>Ответ</summary>

План и статистику выполнения.

</details>

**2. Как понять, что индекс плох?**

<details><summary>Ответ</summary>

Читается много больше, чем возвращается.

</details>

**3. Что такое plan cache?**

<details><summary>Ответ</summary>

Запомненный план для формы запроса.

</details>

**4. Что такое `rejectedPlans`?**

<details><summary>Ответ</summary>

Проигравшие кандидаты.

</details>

**5. Подвох: используется ли индекс для `/ann/`?**

<details><summary>Ответ</summary>

Просматриваются все ключи, это не поиск по диапазону.

</details>

**6. Где смотреть медленные запросы?**

<details><summary>Ответ</summary>

Лог и `system.profile`.

</details>

**7. Порог медленной операции?**

<details><summary>Ответ</summary>

100 мс по умолчанию.

</details>

**8. Что делает `hint`?**

<details><summary>Ответ</summary>

Задаёт индекс.

</details>

**9. Что такое `FETCH`?**

<details><summary>Ответ</summary>

Чтение документов по ключам.

</details>

**10. Как найти ненужные индексы?**

<details><summary>Ответ</summary>

`$indexStats`.

</details>

## Шпаргалка

```text
explain("executionStats"): nReturned vs keys vs docs
winningPlan: IXSCAN -> FETCH (-> SORT)
profiler: level 1 + slowms; never leave level 2 on
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
