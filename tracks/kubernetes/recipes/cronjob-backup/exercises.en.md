---
title: "Exercises: backups with a CronJob"
lang: en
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

# Exercises: backups with a CronJob

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Inspect the schedule

**Task:** print the CronJob's schedule and time zone.

**Expected result:** a line with the cron expression and the zone.

<details><summary>Hint</summary>

`jsonpath`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.spec.schedule} {.spec.timeZone}'; echo
* * * * * Etc/UTC
```

</details>

## 2. 🟡 One more backup

**Task:** create a Job from the CronJob and read its log.

**Expected result:** a line `backup written: …`.

<details><summary>Hint</summary>

`create job --from`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-ex
job.batch/backup-ex created
$ kubectl -n learn-rbk wait --for=condition=complete job/backup-ex --timeout=180s
job.batch/backup-ex condition met
$ kubectl -n learn-rbk logs job/backup-ex
backup written: app-<timestamp>.dump
```

</details>

## 3. 🔴 Cleanup

**Task:** delete the namespace together with the copies.

**Expected result:** the namespace is deleted.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete namespace learn-rbk --wait=true
namespace "learn-rbk" deleted
```

</details>
