---
title: "Practicum: Backups with a CronJob"
lang: en
track: kubernetes
kind: recipe
doc: practice
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Practicum: Backups with a CronJob

🌐 [Русский](practice.ru.md) · **English**

A CronJob takes a backup of PostgreSQL, then a table is dropped and restored from that backup. After that come a run on schedule, a failed backup and the cleanup of old files.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rbk
mkdir -p /tmp/kr-backup && cd /tmp/kr-backup
cat > base.yaml <<'EOT'
apiVersion: v1
kind: Secret
metadata: {name: db}
stringData:
  POSTGRES_USER: app
  POSTGRES_DB: app
  POSTGRES_PASSWORD: change-me    # example value only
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
  selector:
    matchLabels: {app: db}
  template:
    metadata:
      labels: {app: db}
    spec:
      containers:
        - name: postgres
          image: postgres:17-alpine
          envFrom: [{secretRef: {name: db}}]
          readinessProbe:
            exec: {command: ["sh", "-c", "pg_isready -h 127.0.0.1 -U $POSTGRES_USER -d $POSTGRES_DB"]}
            periodSeconds: 3
---
apiVersion: v1
kind: PersistentVolumeClaim
metadata: {name: backups}
spec:
  accessModes: [ReadWriteOnce]
  resources: {requests: {storage: 1Gi}}
EOT
kubectl -n learn-rbk apply -f base.yaml
kubectl -n learn-rbk rollout status deployment/db --timeout=300s | tail -1
```

```text
Switched to context "kind-learn".
namespace/learn-rbk created
secret/db created
service/db created
deployment.apps/db created
persistentvolumeclaim/backups created
deployment "db" successfully rolled out
```

The database has no volume here, so its data lives as long as the pod. Backups are kept separately, on the `backups` volume.

```bash
sql() { kubectl -n learn-rbk exec deploy/db -- psql -U app -d app -tAc "$1"; }
sql "CREATE TABLE notes (body text); INSERT INTO notes VALUES ('first'), ('second')"
sql "SELECT body FROM notes ORDER BY body"
```

```text
CREATE TABLE
INSERT 0 2
first
second
```

## Part 1. The CronJob

The backup goes to a temporary file and is renamed only if `pg_restore --list` could read it. That keeps truncated backups out of the folder.

```bash
cat > cronjob.yaml <<'EOT'
apiVersion: batch/v1
kind: CronJob
metadata: {name: pg-backup}
spec:
  schedule: "0 3 * * *"
  timeZone: "Etc/UTC"
  concurrencyPolicy: Forbid
  startingDeadlineSeconds: 600
  jobTemplate:
    spec:
      backoffLimit: 0
      activeDeadlineSeconds: 900
      template:
        spec:
          restartPolicy: Never
          containers:
            - name: dump
              image: postgres:17-alpine
              envFrom: [{secretRef: {name: db}}]
              env:
                - {name: DB_HOST, value: db}
                - {name: KEEP, value: "3"}
              command:
                - sh
                - -c
                - |
                  set -eu
                  export PGPASSWORD="$POSTGRES_PASSWORD"
                  file="/backups/app-$(date +%Y%m%d-%H%M%S).dump"
                  pg_dump -h "$DB_HOST" -U "$POSTGRES_USER" -d "$POSTGRES_DB" -Fc -f "$file.part"
                  pg_restore --list "$file.part" > /dev/null
                  mv "$file.part" "$file"
                  echo "backup written: $(basename "$file")"
                  ls -1t /backups/*.dump | tail -n +$((KEEP + 1)) | xargs -r rm --
                  echo "backups kept: $(ls -1 /backups/*.dump | wc -l)"
              volumeMounts:
                - {name: backups, mountPath: /backups}
          volumes:
            - name: backups
              persistentVolumeClaim: {claimName: backups}
EOT
kubectl -n learn-rbk apply -f cronjob.yaml
kubectl -n learn-rbk get cronjob pg-backup
```

```text
cronjob.batch/pg-backup created
NAME        SCHEDULE    TIMEZONE   SUSPEND   ACTIVE   LAST SCHEDULE   AGE
pg-backup   0 3 * * *   Etc/UTC    False     0        <none>          <age>
```

## Part 2. A manual run

There is no need to wait for the night: a Job is created from the CronJob template.

```bash
kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-1
kubectl -n learn-rbk wait --for=condition=complete job/backup-1 --timeout=120s
kubectl -n learn-rbk logs job/backup-1
```

```text
job.batch/backup-1 created
job.batch/backup-1 condition met
backup written: app-<timestamp>.dump
backups kept: 1
```

## Part 3. A disaster and a restore

```bash
sql "DROP TABLE notes"                                       # DANGER: the data is gone
sql "SELECT * FROM notes" 2>&1 | head -1
cat > restore.yaml <<'EOT'
apiVersion: batch/v1
kind: Job
metadata: {name: pg-restore}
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
EOT
kubectl -n learn-rbk apply -f restore.yaml
kubectl -n learn-rbk wait --for=condition=complete job/pg-restore --timeout=120s
kubectl -n learn-rbk logs job/pg-restore
sql "SELECT body FROM notes ORDER BY body"
```

```text
DROP TABLE
ERROR:  relation "notes" does not exist
job.batch/pg-restore created
job.batch/pg-restore condition met
restored from app-<timestamp>.dump
first
second
```

**Check:** both rows are back. A backup whose restore has not been tried does not count as a backup.

## Part 4. A run on schedule

The schedule is changed to "every minute" for a while.

```bash
kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"schedule":"* * * * *"}}'
scheduled() { kubectl -n learn-rbk get jobs -o name | grep -E 'pg-backup-[0-9]+$'; }
until scheduled >/dev/null; do sleep 2; done                 # up to a minute
kubectl -n learn-rbk wait --for=condition=complete $(scheduled | head -1) --timeout=60s | sed -E 's/-[0-9]{8} /-<minute> /'
kubectl -n learn-rbk get jobs -o name | sed -E 's/-[0-9]{8}$/-<minute>/' | sort -u
kubectl -n learn-rbk patch cronjob pg-backup -p '{"spec":{"schedule":"0 3 * * *","suspend":true}}'
kubectl -n learn-rbk get cronjob pg-backup -o jsonpath='suspend={.spec.suspend}{"\n"}'
```

```text
cronjob.batch/pg-backup patched
job.batch/pg-backup-<minute> condition met
job.batch/backup-1
job.batch/pg-backup-<minute>
job.batch/pg-restore
cronjob.batch/pg-backup patched
suspend=true
```

**Check:** a Job with a number in its name appeared: the controller created it, not a command.

## Part 5. A failed backup

```bash
sed 's/name: pg-backup/name: pg-backup-bad/; s/value: db}/value: wrong-host}/' cronjob.yaml > bad.yaml
kubectl -n learn-rbk apply -f bad.yaml
kubectl -n learn-rbk create job --from=cronjob/pg-backup-bad backup-bad
kubectl -n learn-rbk wait --for=condition=failed job/backup-bad --timeout=120s
kubectl -n learn-rbk logs job/backup-bad
```

```text
cronjob.batch/pg-backup-bad created
job.batch/backup-bad created
job.batch/backup-bad condition met
pg_dump: error: could not translate host name "wrong-host" to address: Try again
```

**Check:** the Job got the `Failed` condition. The cluster tells nobody about it: an alert on Job metrics or on the time of the last good backup is needed.

## Part 6. Rotation

The three newest backups are kept (`KEEP`), and three more runs show it.

```bash
for i in 2 3 4; do kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-$i >/dev/null; kubectl -n learn-rbk wait --for=condition=complete job/backup-$i --timeout=120s >/dev/null; kubectl -n learn-rbk logs job/backup-$i | tail -1; done
```

```text
backups kept: 3
backups kept: 3
backups kept: 3
```

## Cleaning up

The volume with the backups goes away together with the namespace.

```bash
kubectl delete namespace learn-rbk
cd ~ && rm -rf /tmp/kr-backup
```

```text
namespace "learn-rbk" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
