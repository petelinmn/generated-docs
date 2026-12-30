---
title: "Оркестрация: продвинутая теория"
lang: ru
track: data-engineering
kind: module
doc: advanced
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Оркестрация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ожидание внешних событий

**Сенсор** ждёт файл или запись. Долгое ожидание не должно занимать исполнителя: режим `reschedule` или отложенные (deferrable) задачи.

## Ограничение нагрузки

Пулы ограничивают число одновременных обращений к одной системе; `max_active_runs` — число параллельных запусков DAG.

## Передача данных

XCom — для мелких значений: путь к файлу, число строк. Сами данные лежат в хранилище.

## Условия запуска

По умолчанию нужны все успешные предшественники (`all_success`); есть `all_done`, `one_failed` — например, для уборки или уведомления.

## Динамические задачи

Число задач можно определять во время запуска: по задаче на файл.

## Лучшие практики

- Проверять в CI, что все DAG импортируются.
- Уведомлять о задержке, а не только о падении.

## Частые ошибки

- ❌ Обращения к базе при разборе файла DAG.

## Связанные материалы

- [Качество данных](../10-data-quality/overview.ru.md)

## Источники

- [Airflow: Sensors](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/sensors.html)
- [Airflow: Pools](https://airflow.apache.org/docs/apache-airflow/stable/administration-and-deployment/pools.html)
