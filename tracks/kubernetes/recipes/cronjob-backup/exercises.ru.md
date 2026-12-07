---
title: "Упражнения: бэкапы через CronJob"
lang: ru
track: kubernetes
kind: recipe
doc: exercises
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Упражнения: бэкапы через CronJob

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Посмотреть расписание

**Задача:** выведите расписание и часовой пояс CronJob.

**Ожидаемый результат:** строка с cron-выражением и поясом.

<details><summary>Подсказка</summary>

`jsonpath`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.spec.schedule} {.spec.timeZone}'; echo
* * * * * Etc/UTC
```

</details>

## 2. 🟡 Ещё один бэкап

**Задача:** создайте Job из CronJob и посмотрите лог.

**Ожидаемый результат:** строка `backup written: …`.

<details><summary>Подсказка</summary>

`create job --from`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-ex
job.batch/backup-ex created
$ kubectl -n learn-rbk wait --for=condition=complete job/backup-ex --timeout=180s
job.batch/backup-ex condition met
$ kubectl -n learn-rbk logs job/backup-ex
backup written: app-<timestamp>.dump
```

</details>

## 3. 🔴 Уборка

**Задача:** удалите пространство имён вместе с копиями.

**Ожидаемый результат:** пространство имён удалено.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete namespace learn-rbk --wait=true
namespace "learn-rbk" deleted
```

</details>
