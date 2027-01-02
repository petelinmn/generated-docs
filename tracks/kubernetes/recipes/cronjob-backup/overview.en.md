---
title: "Backups with a CronJob"
lang: en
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

# Backups with a CronJob

🌐 [Русский](overview.ru.md) · **English**

> Recipe: scheduled PostgreSQL backups — a CronJob runs `pg_dump` into a separate volume, checks the file and keeps a few latest copies.

## In short

A CronJob creates a Job on a cron-format schedule. The Job runs a pod with `pg_dump`: it writes the dump into a temporary file, checks that the file is readable (`pg_restore --list`) and only then renames it — so no half-written copies remain in the directory. `concurrencyPolicy: Forbid` keeps runs from overlapping. A backup without a tested restore is not a backup, so the recipe includes restoring. Verified in kind, Kubernetes 1.37.0, PostgreSQL 17.

## Key ideas

- CronJob → Job → Pod; the schedule and time zone are set in `spec`.
- Writing to a temporary file and renaming protects against partial copies.
- `concurrencyPolicy`, `backoffLimit`, `activeDeadlineSeconds` limit runs.
- Manual run: `kubectl create job --from=cronjob/…`.
- A volume in the same cluster does not protect against losing the cluster: copies must go elsewhere.
- Restores are tested regularly.

## Minimal example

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

## When to use and when not

| Situation | Approach |
|---|---|
| A small database, dev and simple production | a CronJob with `pg_dump` |
| A large database, point-in-time recovery | physical backups and WAL (pgBackRest, an operator) |
| A managed database | the provider's backups |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a CronJob with pg_dump to a separate volume, manual runs, restore |
| [2. Advanced theory](advanced.en.md) | the schedule, concurrencyPolicy, history, verifying backups |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/cronjob-backup level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/cronjob-backup level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [12 · StatefulSet, Job and others](../../modules/12-workloads/overview.en.md)
- [08 · Storage](../../modules/08-storage/overview.en.md)
- [A web application with a database](../deploy-web-app-with-db/overview.en.md)
