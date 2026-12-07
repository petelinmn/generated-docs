---
title: "Backups with a CronJob: expert theory"
lang: en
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

# Backups with a CronJob: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## CronJob field reference

| Field | Purpose | Default |
|---|---|---|
| `schedule` | a cron expression (5 fields) | required |
| `timeZone` | a time zone name | the kube-controller-manager's zone |
| `concurrencyPolicy` | `Allow`, `Forbid`, `Replace` | `Allow` |
| `startingDeadlineSeconds` | allowed start delay | unlimited |
| `suspend` | pause new runs | `false` |
| `successfulJobsHistoryLimit` | how many successful Jobs to keep | 3 |
| `failedJobsHistoryLimit` | how many failed Jobs to keep | 1 |
| `jobTemplate.spec.backoffLimit` | retries | 6 |
| `jobTemplate.spec.activeDeadlineSeconds` | duration limit | unset |
| `jobTemplate.spec.ttlSecondsAfterFinished` | removal of finished Jobs | unset |

> ⚠️ Check: the default values are from the Kubernetes documentation; they were not printed in the examples.

## Internals

The CronJob controller periodically compares the schedule with `status.lastScheduleTime` and creates a Job; the Job controller creates pods and counts successes and failures. If too many runs were missed (more than 100) and `startingDeadlineSeconds` is unset, the controller stops catching up and reports an error. The name of a Job from a CronJob contains the run timestamp, so the CronJob name is limited in length.

> ⚠️ Check: the threshold of 100 missed runs and the name length limit — see the documentation; not reproduced.

## Gotchas

- **A Job may run twice or not at all:** tasks must be idempotent.
- **A `ReadWriteOnce` volume pins the pod to one node.**
- **`pg_dump` does not copy roles and tablespaces:** use `pg_dumpall --globals-only` for them.
- **`--clean` on restore drops existing objects:** restore into a separate database if in doubt.
- **The `-Fc` format is read by `pg_restore`, not `psql`.**

> ⚠️ Check: `pg_dumpall --globals-only` — see the PostgreSQL documentation; not run.

## Trade-offs and alternatives

- **A logical dump:** simple and portable, but slow at large sizes and no point-in-time recovery.
- **Physical backup plus WAL:** point-in-time recovery, more complex.
- **Volume snapshots (VolumeSnapshot):** fast, but consistency has to be ensured.
- **Velero:** backup of cluster objects and volumes.

> ⚠️ Check: WAL archiving, VolumeSnapshot and Velero — see the documentation; not run.

## Interview questions

<details><summary>1. How are a CronJob, a Job and a Pod related?</summary>

A CronJob creates a Job on schedule, the Job creates pods and tracks success.

→ [expert](expert.en.md#internals)

</details>

<details><summary>2. Why `concurrencyPolicy: Forbid` for a backup?</summary>

So a new dump does not start while the previous one runs.

→ [advanced](advanced.en.md#important-fields)

</details>

<details><summary>3. How to run a CronJob off schedule?</summary>

`kubectl create job --from=cronjob/<name> <job-name>`.

→ [basics](basics.en.md#a-manual-run)

</details>

<details><summary>4. Why write the dump into a temporary file?</summary>

So an unfinished copy does not look ready.

→ [basics](basics.en.md#the-cronjob)

</details>

<details><summary>5. What proves that a backup is good?</summary>

A tested restore.

→ [basics](basics.en.md#restoring)

</details>

<details><summary>6. Which `restartPolicy` values are allowed in a Job?</summary>

`Never` and `OnFailure`.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>7. Can a CronJob run twice?</summary>

Yes, in rare cases; the task must be idempotent.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>8. What does `pg_dump` not include?</summary>

Roles and tablespaces.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. What does `suspend: true` do?</summary>

It stops creating new Jobs.

→ [advanced](advanced.en.md#suspending)

</details>

<details><summary>10. Is keeping copies in a cluster volume enough?</summary>

No: if the cluster is lost, they are lost too.

→ [advanced](advanced.en.md#common-mistakes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [08 · Storage](../../modules/08-storage/overview.en.md)
- [12 · StatefulSet, Job and others](../../modules/12-workloads/overview.en.md)

## Sources

- [Kubernetes: CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [PostgreSQL: Backup and restore](https://www.postgresql.org/docs/17/backup.html)
