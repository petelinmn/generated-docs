---
title: "Бэкапы через CronJob: продвинутая теория"
lang: ru
track: kubernetes
kind: recipe
doc: advanced
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Бэкапы через CronJob: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Запуск по расписанию

Расписание временно изменено на ежеминутное; через 100 секунд контроллер уже создал Job сам:

```console
$ kubectl -n learn-rbk apply -f soon.yaml
cronjob.batch/pg-backup configured
$ sleep 100
$ kubectl -n learn-rbk get jobs -o name | grep -c pg-backup-
1
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.status.lastSuccessfulTime}' | grep -c T
1
```

Число созданных Job зависит от того, на какой секунде минуты применён манифест.

## Приостановка

```console
$ kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"suspend":true}}'
cronjob.batch/pg-backup patched
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.spec.suspend}'; echo
true
```

## Когда бэкап падает

Неверный хост базы:

```console
$ kubectl -n learn-rbk apply -f bad.yaml > /dev/null
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup-bad backup-bad
job.batch/backup-bad created
$ kubectl -n learn-rbk wait --for=condition=failed job/backup-bad --timeout=180s
job.batch/backup-bad condition met
$ kubectl -n learn-rbk logs job/backup-bad
pg_dump: error: could not translate host name "wrong-host" to address: Try again
```

Job получает условие `Failed`, а временный файл `.part` не переименовывается. Сам по себе CronJob никого не уведомит: следите за метриками Job или `lastSuccessfulTime`.

## Проверка расписания

API проверяет выражение cron:

```console
$ kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"schedule":"not a schedule"}}' 2>&1 | head -2
The CronJob "pg-backup" is invalid: spec.schedule: Invalid value: "not a schedule": expected exactly 5 fields, found 3: [not a schedule]
```

## Важные поля

- `concurrencyPolicy`: `Allow` (по умолчанию), `Forbid`, `Replace`.
- `startingDeadlineSeconds`: сколько можно опоздать с запуском.
- `backoffLimit`: число повторов пода; `activeDeadlineSeconds`: предел длительности Job.
- `timeZone`: без него расписание трактуется в часовом поясе контроллера.

## Частые ошибки

- **`restartPolicy: Always`:** для Job допустимы только `Never` и `OnFailure`.
- **Нет проверки и временного файла:** в каталоге остаются битые копии.
- **Копии только в том же кластере.**
- **Пароль в аргументах команды:** используйте переменные окружения или `.pgpass`.
- **Никогда не проверенное восстановление.**

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)

## Источники

- [Kubernetes: CronJob limitations](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/#cron-job-limitations)
- [Kubernetes: Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/)
