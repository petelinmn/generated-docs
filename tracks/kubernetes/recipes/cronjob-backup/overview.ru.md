---
title: "Бэкапы через CronJob"
lang: ru
track: kubernetes
kind: recipe
doc: overview
slug: cronjob-backup
part: 2
levels: [1, 2, 3, 4]
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Бэкапы через CronJob

🌐 **Русский** · [English](overview.en.md)

> Рецепт: резервные копии PostgreSQL по расписанию — CronJob запускает `pg_dump` в отдельный том, проверяет файл и хранит несколько последних копий.

## Коротко

CronJob создаёт Job по расписанию в формате cron. Job запускает под с `pg_dump`: он пишет дамп во временный файл, проверяет, что файл читается (`pg_restore --list`), и только потом переименовывает — так в каталоге не остаётся «половинных» копий. `concurrencyPolicy: Forbid` не даёт запускам накладываться. Бэкап без проверенного восстановления не считается бэкапом, поэтому рецепт включает восстановление. Проверено в kind, Kubernetes 1.37.0, PostgreSQL 17.

## Ключевые идеи

- CronJob → Job → Pod; расписание и часовой пояс задаются в `spec`.
- Запись во временный файл и переименование защищают от неполных копий.
- `concurrencyPolicy`, `backoffLimit`, `activeDeadlineSeconds` ограничивают запуски.
- Ручной запуск: `kubectl create job --from=cronjob/…`.
- Том в том же кластере не защищает от потери кластера: копии нужно выносить наружу.
- Восстановление проверяют регулярно.

## Минимальный пример

```console
$ kubectl -n learn-rbk apply -f cronjob.yaml
cronjob.batch/pg-backup created
$ kubectl -n learn-rbk get cronjob pg-backup
NAME        SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
pg-backup   0 3 * * *   Etc/UTC    False     0        <none>          <age>
```

```console
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-manual
job.batch/backup-manual created
$ kubectl -n learn-rbk wait --for=condition=complete job/backup-manual --timeout=180s
job.batch/backup-manual condition met
$ kubectl -n learn-rbk logs job/backup-manual
backup written: app-<timestamp>.dump
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Небольшая база, dev и простой прод | CronJob с `pg_dump` |
| Большая база, восстановление на момент времени | физические бэкапы и WAL (pgBackRest, оператор) |
| Управляемая база | бэкапы провайдера |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | CronJob с pg_dump на отдельный том, ручной запуск, восстановление |
| [2. Продвинутая теория](advanced.ru.md) | расписание, concurrencyPolicy, история, проверка бэкапов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/cronjob-backup level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/cronjob-backup level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [12 · StatefulSet, Job и другие](../../modules/12-workloads/overview.ru.md)
- [08 · Хранилище](../../modules/08-storage/overview.ru.md)
- [Веб-приложение с БД](../deploy-web-app-with-db/overview.ru.md)
