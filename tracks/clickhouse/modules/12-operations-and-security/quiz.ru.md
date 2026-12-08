---
title: "Квиз: эксплуатация и безопасность"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: эксплуатация и безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кому рекомендуется выдавать права?

a) напрямую каждому пользователю / to every user directly
b) ролям / to roles
c) пользователю `default` / to the `default` user

<details><summary>Ответ</summary>

**b.** Роли переиспользуются и проверяются; права на людях быстро расползаются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Роли выдано `SELECT(id, region)`. Что сделает `SELECT *`?

a) вернёт две колонки / returns two columns
b) вернёт ошибку доступа / fails with an access error
c) вернёт все колонки / returns all columns

<details><summary>Ответ</summary>

**b.** `*` включает закрытые колонки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что ограничивает квота?

a) один запрос / a single query
b) суммарное потребление за интервал / total consumption over an interval
c) размер таблицы / the table size

<details><summary>Ответ</summary>

**b.** Один запрос ограничивают настройки профиля.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что защищает от случайного `DROP TABLE` на всех репликах?

a) вторая реплика / a second replica
b) резервная копия / a backup
c) Keeper

<details><summary>Ответ</summary>

**b.** Реплики повторят удаление, а Keeper хранит только метаданные.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что нужно, чтобы восстановить инкрементальную копию?

a) только она / only itself
b) она и вся цепочка до полной / it and the whole chain down to the full one
c) только полная / only the full one

<details><summary>Ответ</summary>

**b.** Без базовой копии часть файлов отсутствует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 BI-инструмент под пользователем с `readonly = 1` падает. Почему?

a) ему нужно право `INSERT` / it needs `INSERT`
b) он меняет настройки сессии / it changes session settings
c) `readonly` запрещает `SELECT` / `readonly` forbids `SELECT`

<details><summary>Ответ</summary>

**b.** Дай `readonly = 2`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: копии делаются `BACKUP … TO File(…)` на том же сервере раз в сутки и ни разу не проверялись.

<details><summary>Ответ</summary>

Копия погибнет вместе с сервером, и неизвестно, восстановится ли она. Нужны внешнее хранилище, регулярные пробные восстановления и мониторинг статуса копий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какие признаки требуют тревоги? (несколько)

a) `ReadonlyReplica > 0`
b) растущее число частей / a growing part count
c) мало свободного места / low free space
d) идёт слияние / a merge is running

<details><summary>Ответ</summary>

**a, b, c.** Слияния — нормальная работа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как безопасно обновить кластер на две LTS-версии вперёд?

<details><summary>Ответ</summary>

Прочитать changelog, проверить на копии данных и запросов, обновлять по этапам (не держа в кластере версии с разницей больше года), по одной реплике, с копией перед началом и настройкой `compatibility` при необходимости.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: к кластеру подключаются сервис загрузки, дашборды для клиентов (каждый видит своё) и аналитики. Опиши доступ и защиту.

<details><summary>Ключевые пункты ответа</summary>

- Роли `loader` (только `INSERT` в нужные таблицы), `dashboard`, `analyst`; TLS и ограничения по адресам.
- Для клиентов — политики строк или фильтрация в доверенном backend; не давать клиентам прямой доступ к серверу.
- Профили: жёсткие лимиты времени и памяти для дашбордов и аналитиков; квоты.
- Скрыть чувствительные колонки правами или представлениями.
- Копии во внешнее хранилище, журнал запросов, тревоги.

→ [Экспертная теория](expert.ru.md)

</details>
