---
title: "Практикум: Бэкапы через CronJob"
lang: ru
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

# Практикум: Бэкапы через CronJob

🌐 **Русский** · [English](practice.en.md)

CronJob снимает копию PostgreSQL, затем таблица удаляется и восстанавливается из этой копии. После этого проверяется запуск по расписанию, неудачная копия и очистка старых файлов.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md).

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

База здесь без тома, поэтому её данные живут, пока жив под. Копии хранятся отдельно, на томе `backups`.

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

## Часть 1. CronJob

Копия пишется во временный файл и переименовывается, только если `pg_restore --list` смог её прочитать. Так в папке не появляются оборванные копии.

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

## Часть 2. Запуск вручную

Ждать ночи не нужно: Job создаётся из шаблона CronJob.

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

## Часть 3. Авария и восстановление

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

**Проверка:** обе строки вернулись. Копия, восстановление которой не проверено, не считается копией.

## Часть 4. Запуск по расписанию

Расписание временно меняется на «каждую минуту».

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

**Проверка:** появился Job с числом в имени: его создал контроллер, а не команда.

## Часть 5. Неудачная копия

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

**Проверка:** Job получил условие `Failed`. Сам кластер никому об этом не сообщит: нужен алерт по метрикам Job или по времени последней удачной копии.

## Часть 6. Ротация

Хранятся три последние копии (`KEEP`), ещё три запуска это показывают.

```bash
for i in 2 3 4; do kubectl -n learn-rbk create job --from=cronjob/pg-backup backup-$i >/dev/null; kubectl -n learn-rbk wait --for=condition=complete job/backup-$i --timeout=120s >/dev/null; kubectl -n learn-rbk logs job/backup-$i | tail -1; done
```

```text
backups kept: 3
backups kept: 3
backups kept: 3
```

## Убрать за собой

Вместе с namespace удаляется и том с копиями.

```bash
kubectl delete namespace learn-rbk
cd ~ && rm -rf /tmp/kr-backup
```

```text
namespace "learn-rbk" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
