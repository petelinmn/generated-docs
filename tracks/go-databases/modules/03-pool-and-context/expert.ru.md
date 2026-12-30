---
title: "03 · Пул и context: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Пул и context: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Настройки и хуки pgxpool

| Поле | Назначение |
|---|---|
| `MaxConns`, `MinConns`, `MinIdleConns` | размер и запас |
| `MaxConnLifetime`, `MaxConnLifetimeJitter` | пересоздание соединений, разнесённое во времени |
| `MaxConnIdleTime` | закрытие лишних |
| `HealthCheckPeriod` | период обслуживания пула |
| `BeforeConnect` | изменить настройки перед подключением (например, свежий токен) |
| `AfterConnect` | настроить новое соединение, зарегистрировать типы |
| `PrepareConn` | проверить соединение перед выдачей |
| `AfterRelease` | решить, возвращать ли в пул |
| `BeforeClose` | уборка перед закрытием |

`PrepareConn` заменил `BeforeAcquire`, объявленный устаревшим.

## Подвохи

- `pgxpool.New` не устанавливает соединение: проверяют `Ping`.
- `pool.Query` держит соединение до закрытия `Rows`; вложенный запрос из цикла по строкам берёт второе и при маленьком пуле приводит к взаимной блокировке всех обработчиков.
- `pool.Close` ждёт возврата всех соединений: утечка подвесит остановку сервиса.
- Отмена запроса закрывает соединение; массовые таймауты вызывают лавину переподключений.
- После переключения на реплику старые соединения остаются на прежнем сервере до истечения срока жизни.

## Вопросы с собеседований

<details>
<summary>Зачем нужен пул?</summary>


Переиспользовать соединения и ограничить их число.


</details>

<details>
<summary>Что происходит, когда пул занят?</summary>


Запрос ждёт до освобождения или отмены контекста.


</details>

<details>
<summary>Как выбрать размер пула?</summary>


Из лимита сервера, числа экземпляров и измерений ожидания.


</details>

<details>
<summary>Что делает `context.WithTimeout` для запроса?</summary>


Отменяет его по истечении времени.


</details>

<details>
<summary>Зачем `statement_timeout`, если есть контекст?</summary>


Защита на сервере от клиентов без дедлайна.


</details>

<details>
<summary>Чем опасен `SET` в пуле?</summary>


Настройка достаётся следующему пользователю.


</details>

<details>
<summary>Что такое `MaxConnLifetimeJitter`?</summary>


Разброс срока жизни, чтобы соединения не пересоздавались разом.


</details>

<details>
<summary>Как возникает взаимная блокировка на пуле?</summary>


Все держат по соединению и ждут ещё одно.


</details>

<details>
<summary>Как проверить здоровье базы?</summary>


`Ping` с коротким таймаутом.


</details>

<details>
<summary>Когда нужен PgBouncer?</summary>


Когда экземпляров много и соединений не хватает.


</details>

## Чек-лист code review

- Один пул, размер обоснован.
- У каждого запроса дедлайн.
- `Release` и `Close` через `defer`.
- Нет запросов внутри цикла по открытым строкам.
- Нет `SET` без `LOCAL`.
- Статистика пула попадает в метрики.

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [pgx](../02-pgx/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [pgxpool.Config](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool#Config)
- [pgxpool.Stat](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool#Stat)
- [PgBouncer usage](https://www.pgbouncer.org/usage.html)
