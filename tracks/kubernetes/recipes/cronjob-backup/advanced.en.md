---
title: "Backups with a CronJob: advanced theory"
lang: en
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

# Backups with a CronJob: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Running on schedule

The schedule is temporarily changed to every minute; after 100 seconds the controller has already created a Job itself:

```console
$ kubectl -n learn-rbk apply -f soon.yaml
cronjob.batch/pg-backup configured
$ sleep 100
$ kubectl -n learn-rbk get jobs -o name | grep -c pg-backup-
1
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.status.lastSuccessfulTime}' | grep -c T
1
```

The number of created Jobs depends on the second of the minute at which the manifest was applied.

## Suspending

```console
$ kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"suspend":true}}'
cronjob.batch/pg-backup patched
$ kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='{.spec.suspend}'; echo
true
```

## When a backup fails

A wrong database host:

```console
$ kubectl -n learn-rbk apply -f bad.yaml > /dev/null
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup-bad backup-bad
job.batch/backup-bad created
$ kubectl -n learn-rbk wait --for=condition=failed job/backup-bad --timeout=180s
job.batch/backup-bad condition met
$ kubectl -n learn-rbk logs job/backup-bad
pg_dump: error: could not translate host name "wrong-host" to address: Try again
```

The Job gets the `Failed` condition and the temporary `.part` file is not renamed. A CronJob by itself notifies nobody: watch Job metrics or `lastSuccessfulTime`.

## Checking the schedule

The API validates the cron expression:

```console
$ kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"schedule":"not a schedule"}}' 2>&1 | head -2
The CronJob "pg-backup" is invalid: spec.schedule: Invalid value: "not a schedule": expected exactly 5 fields, found 3: [not a schedule]
```

## Important fields

- `concurrencyPolicy`: `Allow` (default), `Forbid`, `Replace`.
- `startingDeadlineSeconds`: how late a start may be.
- `backoffLimit`: pod retries; `activeDeadlineSeconds`: the Job duration limit.
- `timeZone`: without it the schedule is interpreted in the controller's time zone.

## Common mistakes

- **`restartPolicy: Always`:** a Job allows only `Never` and `OnFailure`.
- **No verification and no temporary file:** broken copies remain in the directory.
- **Copies only in the same cluster.**
- **A password in command arguments:** use environment variables or `.pgpass`.
- **A restore that was never tested.**

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [16 · Observability](../../modules/16-observability/overview.en.md)

## Sources

- [Kubernetes: CronJob limitations](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/#cron-job-limitations)
- [Kubernetes: Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/)
