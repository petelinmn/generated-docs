---
title: "Бэкапы через CronJob: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Бэкапы через CronJob: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник полей CronJob

| Поле | Назначение | По умолчанию |
|---|---|---|
| `schedule` | cron-выражение (5 полей) | обязательно |
| `timeZone` | имя часового пояса | пояс kube-controller-manager |
| `concurrencyPolicy` | `Allow`, `Forbid`, `Replace` | `Allow` |
| `startingDeadlineSeconds` | допустимое опоздание старта | не ограничено |
| `suspend` | приостановить новые запуски | `false` |
| `successfulJobsHistoryLimit` | сколько успешных Job хранить | 3 |
| `failedJobsHistoryLimit` | сколько неудачных Job хранить | 1 |
| `jobTemplate.spec.backoffLimit` | повторы | 6 |
| `jobTemplate.spec.activeDeadlineSeconds` | предел длительности | не задан |
| `jobTemplate.spec.ttlSecondsAfterFinished` | удаление завершённых Job | не задан |

> ⚠️ Проверить: значения по умолчанию — из документации Kubernetes; в примерах не выводились.

## Внутреннее устройство

Контроллер CronJob периодически сверяет расписание с `status.lastScheduleTime` и создаёт Job; контроллер Job создаёт поды и считает успехи и неудачи. Если пропущено слишком много запусков (более 100) и не задан `startingDeadlineSeconds`, контроллер перестаёт их навёрстывать и сообщает об ошибке. Имя Job от CronJob содержит метку времени запуска, поэтому имя CronJob ограничено по длине.

> ⚠️ Проверить: порог в 100 пропущенных запусков и ограничение длины имени — по документации; не воспроизводились.

## Подвохи

- **Job может запуститься дважды или не запуститься:** задачи должны быть идемпотентными.
- **`ReadWriteOnce`-том ограничивает под одним узлом.**
- **`pg_dump` не копирует роли и табличные пространства:** для них `pg_dumpall --globals-only`.
- **`--clean` при восстановлении удаляет существующие объекты:** восстанавливайте в отдельную базу, если сомневаетесь.
- **Формат `-Fc` читается `pg_restore`, а не `psql`.**

> ⚠️ Проверить: `pg_dumpall --globals-only` — по документации PostgreSQL; не запускался.

## Компромиссы и альтернативы

- **Логический дамп:** прост и переносим, но медленный на больших объёмах и без восстановления на момент времени.
- **Физический бэкап и WAL:** point-in-time recovery, сложнее.
- **Снимки томов (VolumeSnapshot):** быстро, но согласованность нужно обеспечить.
- **Velero:** бэкап объектов кластера и томов.

> ⚠️ Проверить: WAL-архивацию, VolumeSnapshot и Velero — по документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Как CronJob связан с Job и Pod?</summary>

CronJob по расписанию создаёт Job, Job создаёт поды и отслеживает успех.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>2. Зачем `concurrencyPolicy: Forbid` для бэкапа?</summary>

Чтобы новый дамп не начался, пока идёт предыдущий.

→ [advanced](advanced.ru.md#важные-поля)

</details>

<details><summary>3. Как запустить CronJob вне расписания?</summary>

`kubectl create job --from=cronjob/<имя> <имя-job>`.

→ [basics](basics.ru.md#ручной-запуск)

</details>

<details><summary>4. Зачем писать дамп во временный файл?</summary>

Чтобы незавершённая копия не выглядела готовой.

→ [basics](basics.ru.md#cronjob)

</details>

<details><summary>5. Чем доказать, что бэкап годен?</summary>

Проверенным восстановлением.

→ [basics](basics.ru.md#восстановление)

</details>

<details><summary>6. Какие `restartPolicy` разрешены в Job?</summary>

`Never` и `OnFailure`.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>7. Может ли CronJob запуститься дважды?</summary>

Да, в редких случаях; задача должна быть идемпотентной.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>8. Что не попадает в `pg_dump`?</summary>

Роли и табличные пространства.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Что делает `suspend: true`?</summary>

Прекращает создавать новые Job.

→ [advanced](advanced.ru.md#приостановка)

</details>

<details><summary>10. Достаточно ли хранить копии в томе кластера?</summary>

Нет: при потере кластера пропадут и они.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Хранилище](../../modules/08-storage/overview.ru.md)
- [12 · StatefulSet, Job и другие](../../modules/12-workloads/overview.ru.md)

## Источники

- [Kubernetes: CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [PostgreSQL: Backup and restore](https://www.postgresql.org/docs/17/backup.html)
