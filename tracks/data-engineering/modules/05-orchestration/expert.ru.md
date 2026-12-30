---
title: "Оркестрация: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Оркестрация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Части Airflow

Планировщик создаёт запуски и ставит задачи в очередь; исполнитель (executor) решает, где их выполнять (локально, Celery, Kubernetes); база метаданных хранит состояние; отдельный процесс разбирает файлы DAG; веб-интерфейс показывает.

> ⚠️ Проверить: устройство описано по документации, не на работающей установке.

## Расписание и интервалы

В Airflow 3 смысл `logical_date` и интервала зависит от выбранного типа расписания (timetable); проверяйте на своей версии.

## Подвохи

- Переименование задачи рвёт историю.
- Изменение `start_date` не ведёт себя интуитивно.
- Часовые пояса и переход на летнее время.
- Задача, убитая по памяти, может не выполнить свой обработчик ошибки.
- `catchup=True` создаст сотни запусков при первом включении.

## Компромиссы

Мощность против сложности эксплуатации; управляемые сервисы снимают часть забот.

## Code review

Плохо:

```python
rows = requests.get(URL).json()          # at module level

@task
def load():
    insert(rows, day=date.today())
```

Замечания: запрос при каждом разборе файла; дата по часам; повтор вставит дубли.

Лучше: запрос внутри задачи, день из интервала, замена периода.

## Чек-лист code review

- Идемпотентна ли каждая задача?
- Есть ли тайм-ауты и повторы?
- Нет ли работы на уровне модуля?
- Кто получит уведомление?

## Вопросы с собеседований

**1. Что такое DAG?**

<details><summary>Ответ</summary>

Граф зависимостей без циклов.

</details>

**2. Зачем оркестратор вместо cron?**

<details><summary>Ответ</summary>

Зависимости, повторы, история, backfill.

</details>

**3. Что такое интервал данных?**

<details><summary>Ответ</summary>

Период, обрабатываемый запуском.

</details>

**4. Требование к задаче с повторами?**

<details><summary>Ответ</summary>

Идемпотентность.

</details>

**5. Что такое сенсор?**

<details><summary>Ответ</summary>

Задача ожидания события.

</details>

**6. Что передают через XCom?**

<details><summary>Ответ</summary>

Мелкие значения.

</details>

**7. Что такое пул?**

<details><summary>Ответ</summary>

Ограничение одновременности.

</details>

**8. Что делает executor?**

<details><summary>Ответ</summary>

Определяет, где выполнять задачи.

</details>

**9. Как перезапустить прошлый день?**

<details><summary>Ответ</summary>

Очистить задачи запуска или backfill.

</details>

**10. Почему не считать всё в задаче Python?**

<details><summary>Ответ</summary>

Оркестратор не вычислительный движок.

</details>

**11. Что такое `catchup`?**

<details><summary>Ответ</summary>

Создание пропущенных запусков.

</details>

## Шпаргалка

- Мелкие идемпотентные задачи, период извне, повторы, уведомления.

## Связанные материалы

- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Airflow: Executor](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/executor/index.html)
- [Airflow: Timetables](https://airflow.apache.org/docs/apache-airflow/stable/authoring-and-scheduling/timetable.html)
