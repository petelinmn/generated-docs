---
title: "Веб-приложение с БД: базовая теория"
lang: ru
track: kubernetes
kind: recipe
doc: basics
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Веб-приложение с БД: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено: kind, Kubernetes 1.37.0, PostgreSQL 17, Flask 3 и psycopg 3.

## Приложение

Эндпоинты: `/healthz` (жив ли процесс), `/readyz` (доступна ли база), `/` (счётчик посещений в таблице).

`app.py`:

```python
import os

import psycopg
from flask import Flask

app = Flask(__name__)
DSN = "host={0} dbname={1} user={2} password={3} connect_timeout=2".format(
    os.environ["DB_HOST"], os.environ["POSTGRES_DB"],
    os.environ["POSTGRES_USER"], os.environ["POSTGRES_PASSWORD"])


def query(sql):
    with psycopg.connect(DSN) as conn:
        return conn.execute(sql).fetchone()


@app.get("/healthz")
def healthz():
    return {"status": "ok"}


@app.get("/readyz")
def readyz():
    try:
        query("SELECT 1")
    except psycopg.Error:
        return {"db": "unavailable"}, 503
    return {"db": "ok"}


@app.get("/")
def index():
    with psycopg.connect(DSN) as conn:
        conn.execute("CREATE TABLE IF NOT EXISTS visits (id serial PRIMARY KEY)")
        conn.execute("INSERT INTO visits DEFAULT VALUES")
        count = conn.execute("SELECT count(*) FROM visits").fetchone()[0]
    return {"visits": count}
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1 PYTHONUNBUFFERED=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER 65534
CMD ["gunicorn", "-b", "0.0.0.0:8000", "--threads", "4", "app:app"]
```

Образ собирается локально и загружается в кластер kind (в настоящем кластере образ публикуют в реестр):

```console
$ docker build -q -t learn/rdb-web:1 . > /dev/null && echo built
built
$ kind load docker-image learn/rdb-web:1 --name learn-k8s-1 2>&1 | tail -1 | sed 's/with ID "[^"]*" //'
Image: "learn/rdb-web:1" not yet present on node "learn-k8s-1-control-plane", loading...
```

## Манифесты

Конфигурация и пароль:

`k8s/secret.yaml`:

```yaml
apiVersion: v1
kind: Secret
metadata:
  name: db
stringData:
  POSTGRES_USER: app
  POSTGRES_DB: app
  # example value only: generate and inject real secrets outside Git
  POSTGRES_PASSWORD: change-me
```

База данных:

`k8s/db.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: db
spec:
  clusterIP: None        # headless: stable DNS name of the pod
  selector: {app: db}
  ports:
    - port: 5432
---
apiVersion: apps/v1
kind: StatefulSet
metadata:
  name: db
spec:
  serviceName: db
  replicas: 1
  selector:
    matchLabels: {app: db}
  template:
    metadata:
      labels: {app: db}
    spec:
      containers:
        - name: postgres
          image: postgres:17-alpine
          envFrom:
            - secretRef: {name: db}
          env:
            - name: PGDATA
              value: /var/lib/postgresql/data/pgdata
          ports:
            - containerPort: 5432
          readinessProbe:
            exec:
              command: ["sh", "-c", "pg_isready -U $POSTGRES_USER -d $POSTGRES_DB"]
            periodSeconds: 3
          volumeMounts:
            - name: data
              mountPath: /var/lib/postgresql/data
  volumeClaimTemplates:
    - metadata:
        name: data
      spec:
        accessModes: ["ReadWriteOnce"]
        resources:
          requests: {storage: 1Gi}
```

Приложение и его Service:

`k8s/web.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: learn/rdb-web:1
          imagePullPolicy: IfNotPresent
          envFrom:
            - secretRef: {name: db}
          env:
            - name: DB_HOST
              value: db
          ports:
            - containerPort: 8000
          readinessProbe:
            httpGet: {path: /readyz, port: 8000}
            periodSeconds: 3
          livenessProbe:
            httpGet: {path: /healthz, port: 8000}
            periodSeconds: 10
          resources:
            requests: {cpu: 50m, memory: 64Mi}
            limits: {memory: 128Mi}
---
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector: {app: web}
  ports:
    - port: 80
      targetPort: 8000
```

## Запуск

```console
$ kubectl create namespace learn-rdb
namespace/learn-rdb created
$ kubectl -n learn-rdb apply -f k8s/
service/db created
statefulset.apps/db created
secret/db created
deployment.apps/web created
service/web created
$ kubectl -n learn-rdb rollout status statefulset/db --timeout=300s
partitioned roll out complete: 1 new pods have been updated...
$ kubectl -n learn-rdb rollout status deployment/web --timeout=300s
deployment "web" successfully rolled out
```

```console
$ kubectl -n learn-rdb get pods,svc,pvc -o name
pod/db-0
pod/web-<hash>
pod/web-<hash>
service/db
service/web
persistentvolumeclaim/data-db-0
```

## Проверка

Запрос выполняется изнутри кластера (из пода приложения по имени Service `web`), и счётчик растёт:

```console
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":1}
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":2}
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
{"visits":3}
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Хранилище](../../modules/08-storage/overview.ru.md)
- [06 · Services](../../modules/06-services/overview.ru.md)

## Источники

- [Kubernetes: StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [PostgreSQL: образ Docker](https://hub.docker.com/_/postgres)
