---
title: "Backups with a CronJob: basic theory"
lang: en
track: kubernetes
kind: recipe
doc: basics
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Backups with a CronJob: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified: kind, Kubernetes 1.37.0, PostgreSQL 17.

## The database and a volume for copies

`base.yaml`:

```yaml
apiVersion: v1
kind: Secret
metadata: {name: db}
stringData:
  POSTGRES_USER: app
  POSTGRES_DB: app
  POSTGRES_PASSWORD: change-me   # example value only
---
apiVersion: v1
kind: Service
metadata: {name: db}
spec:
  selector: {app: db}
  ports: [{port: 5432}]
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: db}
spec:
  selector: {matchLabels: {app: db}}
  template:
    metadata: {labels: {app: db}}
    spec:
      containers:
        - name: postgres
          image: postgres:17-alpine
          envFrom: [{secretRef: {name: db}}]
          readinessProbe:
            exec: {command: ["sh", "-c", "pg_isready -U $POSTGRES_USER -d $POSTGRES_DB"]}
            periodSeconds: 3
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: backups}
spec:
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
```

```console
$ kubectl -n learn-rbk apply -f base.yaml
secret/db created
service/db created
deployment.apps/db created
persistentvolumeclaim/backups created
$ kubectl -n learn-rbk rollout status deployment/db --timeout=300s
deployment "db" successfully rolled out
$ kubectl -n learn-rbk exec deploy/db -- psql -U app -d app -tAc "CREATE TABLE notes (body text); INSERT INTO notes VALUES ('first'), ('second')"
CREATE TABLE
INSERT 0 2
```

## The CronJob

`cronjob.yaml`:

```yaml
apiVersion: batch/v1
kind: CronJob
metadata:
  name: pg-backup
spec:
  schedule: "0 3 * * *"
  timeZone: "Etc/UTC"
  concurrencyPolicy: Forbid          # never run two dumps at once
  startingDeadlineSeconds: 600
  successfulJobsHistoryLimit: 3
  failedJobsHistoryLimit: 3
  jobTemplate:
    spec:
      backoffLimit: 2
      activeDeadlineSeconds: 900
      template:
        spec:
          restartPolicy: Never
          containers:
            - name: dump
              image: postgres:17-alpine
              envFrom: [{secretRef: {name: db}}]
              command:
                - sh
                - -c
                - |
                  set -eu
                  export PGPASSWORD="$POSTGRES_PASSWORD"
                  file="/backups/app-$(date +%Y%m%d-%H%M%S).dump"
                  pg_dump -h db -U "$POSTGRES_USER" -d "$POSTGRES_DB" -Fc -f "$file.part"
                  pg_restore --list "$file.part" > /dev/null
                  mv "$file.part" "$file"
                  echo "backup written: $(basename "$file")"
                  # keep the 7 newest files
                  ls -1t /backups/*.dump | tail -n +8 | xargs -r rm --
              volumeMounts:
                - {name: backups, mountPath: /backups}
          volumes:
            - name: backups
              persistentVolumeClaim: {claimName: backups}
```

```console
$ kubectl -n learn-rbk apply -f cronjob.yaml
cronjob.batch/pg-backup created
$ kubectl -n learn-rbk get cronjob pg-backup
NAME        SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
pg-backup   0 3 * * *   Etc/UTC    False     0        <none>          <age>
```

## A manual run

No need to wait for night: a Job is created from the CronJob template.

```console
$ kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-manual
job.batch/backup-manual created
$ kubectl -n learn-rbk wait --for=condition=complete job/backup-manual --timeout=180s
job.batch/backup-manual condition met
$ kubectl -n learn-rbk logs job/backup-manual
backup written: app-<timestamp>.dump
```

## Restoring

Simulate data loss:

```console
$ kubectl -n learn-rbk exec deploy/db -- psql -U app -d app -tAc 'DROP TABLE notes'
DROP TABLE
$ kubectl -n learn-rbk exec deploy/db -- psql -U app -d app -tAc 'SELECT * FROM notes'
ERROR:  relation "notes" does not exist
LINE 1: SELECT * FROM notes
                      ^
command terminated with exit code 1
```

A Job takes the newest file and restores it:

`restore.yaml`:

```yaml
apiVersion: batch/v1
kind: Job
metadata:
  name: pg-restore
spec:
  backoffLimit: 0
  template:
    spec:
      restartPolicy: Never
      containers:
        - name: restore
          image: postgres:17-alpine
          envFrom: [{secretRef: {name: db}}]
          command:
            - sh
            - -c
            - |
              set -eu
              export PGPASSWORD="$POSTGRES_PASSWORD"
              file=$(ls -1t /backups/*.dump | head -n 1)
              pg_restore -h db -U "$POSTGRES_USER" -d "$POSTGRES_DB" --clean --if-exists "$file"
              echo "restored from $(basename "$file")"
          volumeMounts:
            - {name: backups, mountPath: /backups, readOnly: true}
      volumes:
        - name: backups
          persistentVolumeClaim: {claimName: backups}
```

```console
$ kubectl -n learn-rbk apply -f restore.yaml
job.batch/pg-restore created
$ kubectl -n learn-rbk wait --for=condition=complete job/pg-restore --timeout=180s
job.batch/pg-restore condition met
$ kubectl -n learn-rbk logs job/pg-restore
restored from app-<timestamp>.dump
$ kubectl -n learn-rbk exec deploy/db -- psql -U app -d app -tAc 'SELECT body FROM notes ORDER BY body'
first
second
```

## Related materials

- [Advanced theory](advanced.en.md)
- [12 · StatefulSet, Job and others](../../modules/12-workloads/overview.en.md)

## Sources

- [Kubernetes: CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [PostgreSQL: pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
- [PostgreSQL: pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
