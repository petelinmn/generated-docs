---
title: "Эксплуатация: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Эксплуатация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Конфигурация сервера

`sp_configure` и `RECONFIGURE` меняют настройки; текущие значения — в `sys.configurations`. На что смотрят в первую очередь:

| Настройка | Зачем |
|---|---|
| `max server memory` | оставить память операционной системе |
| `max degree of parallelism`, `cost threshold for parallelism` | параллельные планы |
| мгновенная инициализация файлов | быстрый рост файлов данных |
| `optimize for ad hoc workloads` | много разовых запросов |

## Справочник наблюдения

| DMV | Что показывает |
|---|---|
| `sys.dm_exec_sessions`, `sys.dm_exec_requests` | сессии и запросы |
| `sys.dm_os_waiting_tasks`, `sys.dm_os_wait_stats` | ожидания |
| `sys.dm_tran_locks` | блокировки |
| `sys.dm_io_virtual_file_stats` | ввод-вывод по файлам |
| `sys.dm_db_index_usage_stats` | использование индексов |
| `sys.dm_exec_query_stats` | запросы из кэша планов |

Для трассировки событий используют **Extended Events**; встроенная сессия `system_health` уже собирает, например, отчёты о взаимных блокировках.

## Подвохи

- Перезапуск «лечит», но стирает диагностику.
- `KILL` долгой транзакции запускает откат, который тоже длится.
- Увеличение файла мелкими шагами создаёт много виртуальных сегментов журнала.
- Express и контейнер для разработки не имеют всех возможностей production-редакций; в учебном контейнере заданий Agent нет.

## Порядок разбора инцидента

1. Что изменилось и когда началось.
2. Активные запросы и блокировки.
3. Ожидания и ресурсы.
4. Query Store.
5. Действие с минимальным риском и запись результата.

## Вопросы с собеседований

**1. Что такое DMV?**

<details><summary>Ответ</summary>

Представления о состоянии сервера.

</details>

**2. Что хранит `tempdb`?**

<details><summary>Ответ</summary>

Временные объекты, рабочие данные запросов, версии строк.

</details>

**3. Сохраняется ли `tempdb` после перезапуска?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Зачем `max server memory`?**

<details><summary>Ответ</summary>

Чтобы сервер не забрал всю память ОС.

</details>

**5. Зачем `CHECKDB`?**

<details><summary>Ответ</summary>

Найти повреждения, пока есть годные копии.

</details>

**6. Как найти блокирующую сессию?**

<details><summary>Ответ</summary>

`blocking_session_id` в `sys.dm_exec_requests`.

</details>

**7. Подвох: мгновенно ли действует `KILL`?**

<details><summary>Ответ</summary>

Нет: идёт откат.

</details>

**8. Почему плох `AUTO_SHRINK`?**

<details><summary>Ответ</summary>

Циклы усадки и роста, фрагментация.

</details>

**9. Чем собирать события?**

<details><summary>Ответ</summary>

Extended Events.

</details>

**10. С чего начать при «всё тормозит»?**

<details><summary>Ответ</summary>

Активные запросы, блокировки, ожидания.

</details>

## Шпаргалка

- Копии, `CHECKDB`, статистика.
- Следить за местом и журналом.
- Сначала собрать данные, потом перезапускать.

## Источники

- [Server configuration options](https://learn.microsoft.com/sql/database-engine/configure-windows/server-configuration-options-sql-server?view=sql-server-ver16)
- [Extended Events](https://learn.microsoft.com/sql/relational-databases/extended-events/extended-events?view=sql-server-ver16)
- [system_health session](https://learn.microsoft.com/sql/relational-databases/extended-events/use-the-system-health-session?view=sql-server-ver16)
- [KILL](https://learn.microsoft.com/sql/t-sql/language-elements/kill-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Высокая доступность](../11-high-availability/overview.ru.md)
