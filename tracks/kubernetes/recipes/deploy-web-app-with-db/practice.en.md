---
title: "Practicum: A web application with a database"
lang: en
track: kubernetes
kind: recipe
doc: practice
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Practicum: A web application with a database

🌐 [Русский](practice.ru.md) · **English**

A web application and PostgreSQL are deployed to the cluster. Then the database pod is deleted, the database is stopped, the application is updated, and each time the data and the requests are checked.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed. The application image is built on the computer, so Docker and `kind` are needed too. The application files come first:

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
mkdir -p /tmp/kr-webdb/k8s && cd /tmp/kr-webdb
cat > app.py <<'EOT'
import os

import psycopg
from flask import Flask

app = Flask(__name__)
DSN = "host={0} dbname={1} user={2} password={3} connect_timeout=2".format(
    os.environ["DB_HOST"], os.environ["POSTGRES_DB"],
    os.environ["POSTGRES_USER"], os.environ["POSTGRES_PASSWORD"])


@app.get("/healthz")
def healthz():
    return {"status": "ok"}


@app.get("/readyz")
def readyz():
    try:
        with psycopg.connect(DSN) as conn:
            conn.execute("SELECT 1")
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
EOT
printf 'flask==3.1.*\ngunicorn==23.*\npsycopg[binary]==3.*\n' > requirements.txt
cat > Dockerfile <<'EOT'
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1 PYTHONUNBUFFERED=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER 65534
CMD ["gunicorn", "-b", "0.0.0.0:8000", "--threads", "4", "app:app"]
EOT
ls
```

```text
Switched to context "kind-learn".
Dockerfile
app.py
k8s
requirements.txt
```

## Part 1. The image in the cluster

A kind node does not see the Docker images of the computer, they have to be loaded. In a real cluster the image goes to a registry.

```bash
docker build -q -t learn/rdb-web:1 .
kind load docker-image learn/rdb-web:1 --name learn 2>&1 | grep -c loading
docker exec learn-control-plane crictl images | grep rdb-web | awk '{print $1, $2}'
```

```text
sha256:<id>
1
docker.io/learn/rdb-web 1
```

**Check:** the image is in the list of the node.

## Part 2. Manifests

```bash
cat > k8s/secret.yaml <<'EOT'
apiVersion: v1
kind: Secret
metadata: {name: db}
stringData:
  POSTGRES_USER: app
  POSTGRES_DB: app
  POSTGRES_PASSWORD: change-me    # example value only: keep real secrets out of Git
EOT
cat > k8s/db.yaml <<'EOT'
apiVersion: v1
kind: Service
metadata: {name: db}
spec:
  clusterIP: None
  selector: {app: db}
  ports: [{port: 5432}]
---
apiVersion: apps/v1
kind: StatefulSet
metadata: {name: db}
spec:
  serviceName: db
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
          env:
            - {name: PGDATA, value: /var/lib/postgresql/data/pgdata}
          readinessProbe:
            exec: {command: ["sh", "-c", "pg_isready -U $POSTGRES_USER -d $POSTGRES_DB"]}
            periodSeconds: 3
          volumeMounts:
            - {name: data, mountPath: /var/lib/postgresql/data}
  volumeClaimTemplates:
    - metadata: {name: data}
      spec:
        accessModes: [ReadWriteOnce]
        resources: {requests: {storage: 1Gi}}
EOT
cat > k8s/web.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 2
  strategy:
    rollingUpdate: {maxUnavailable: 0}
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
          envFrom: [{secretRef: {name: db}}]
          env:
            - {name: DB_HOST, value: db}
          readinessProbe:
            httpGet: {path: /readyz, port: 8000}
            periodSeconds: 3
          livenessProbe:
            httpGet: {path: /healthz, port: 8000}
          resources:
            requests: {cpu: 50m, memory: 64Mi}
            limits: {memory: 128Mi}
---
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80, targetPort: 8000}]
EOT
kubectl create namespace learn-rdb
kubectl -n learn-rdb apply --dry-run=server -f k8s/          # the server checks the manifests, nothing is created
```

```text
namespace/learn-rdb created
Warning: spec.SessionAffinity is ignored for headless services
service/db created (server dry run)
statefulset.apps/db created (server dry run)
secret/db created (server dry run)
deployment.apps/web created (server dry run)
service/web created (server dry run)
```

## Part 3. Starting

```bash
kubectl -n learn-rdb apply -f k8s/
kubectl -n learn-rdb rollout status statefulset/db --timeout=300s | tail -1
kubectl -n learn-rdb rollout status deployment/web --timeout=300s | tail -1
kubectl -n learn-rdb get pods,pvc
```

```text
Warning: spec.SessionAffinity is ignored for headless services
service/db created
statefulset.apps/db created
secret/db created
deployment.apps/web created
service/web created
partitioned roll out complete: 1 new pods have been updated...
deployment "web" successfully rolled out
NAME                       READY   STATUS    RESTARTS   AGE
pod/db-0                   1/1     Running   0          <age>
pod/web-<hash>   1/1     Running   0          <age>
pod/web-<hash>   1/1     Running   0          <age>
NAME                              STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
persistentvolumeclaim/data-db-0   Bound    pvc-0f69eaf0-5aff-4e3a-9373-629fdce7dab3   1Gi        RWO            standard       <unset>                 <age>
```

Requests come from inside the cluster by the Service name:

```bash
hit() { kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"; }
hit; hit; hit
```

```text
{"visits":1}
{"visits":2}
{"visits":3}
```

## Part 4. Access from the computer

```bash
kubectl -n learn-rdb port-forward svc/web 18171:80 >/dev/null &
PF=$!; sleep 3
curl -s localhost:18171/
kill $PF
```

```text
{"visits":4}
```

## Part 5. Deleting the database pod

```bash
kubectl -n learn-rdb delete pod db-0                         # StatefulSet creates it again with the same name
kubectl -n learn-rdb rollout status statefulset/db --timeout=120s | tail -1
kubectl -n learn-rdb wait --for=condition=ready pod -l app=web --timeout=60s
hit
```

```text
pod "db-0" deleted from learn-rdb namespace
partitioned roll out complete: 1 new pods have been updated...
pod/web-<hash> condition met
pod/web-<hash> condition met
{"visits":5}
```

**Check:** the counter went on: the new `db-0` pod got the same volume.

## Part 6. The database is down

```bash
kubectl -n learn-rdb scale statefulset/db --replicas=0
kubectl -n learn-rdb wait --for=delete pod/db-0 --timeout=60s >/dev/null
sleep 45                                                     # longer than three failed liveness checks
kubectl -n learn-rdb get pods -l app=web
kubectl -n learn-rdb get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{range .items[*].endpoints[*]}ready={.conditions.ready}{"\n"}{end}'
```

```text
statefulset.apps/db scaled
NAME                   READY   STATUS    RESTARTS   AGE
web-<hash>   0/1     Running   0          <age>
web-<hash>   0/1     Running   0          <age>
ready=false
ready=false
```

**Check:** the pods are `0/1`, but there are no restarts: readiness took them out of the Service, and liveness knows nothing about the database.

This is where `--threads 4` in the Dockerfile helps. With a single thread gunicorn would wait for the database in `/readyz`, miss `/healthz`, and the kubelet would restart the pods.

```bash
kubectl -n learn-rdb scale statefulset/db --replicas=1
kubectl -n learn-rdb rollout status statefulset/db --timeout=120s | tail -1
kubectl -n learn-rdb wait --for=condition=available deployment/web --timeout=60s
hit
```

```text
statefulset.apps/db scaled
partitioned roll out complete: 1 new pods have been updated...
deployment.apps/web condition met
{"visits":6}
```

## Part 7. A new application version

```bash
sed -i 's/{"visits": count}/{"visits": count, "version": 2}/' app.py
docker build -q -t learn/rdb-web:2 .
kind load docker-image learn/rdb-web:2 --name learn >/dev/null 2>&1
kubectl -n learn-rdb set image deployment/web web=learn/rdb-web:2
kubectl -n learn-rdb rollout status deployment/web --timeout=120s | tail -1
sleep 3; hit
```

```text
sha256:<id>
deployment.apps/web image updated
deployment "web" successfully rolled out
{"version":2,"visits":7}
```

**Check:** the new version answers, and the counter goes on. The new tag matters: with the old tag the Deployment would see no change.

## Cleaning up

Deleting the namespace also deletes the PVC and the database data with it.

```bash
kubectl delete namespace learn-rdb
docker exec learn-control-plane crictl rmi learn/rdb-web:1 learn/rdb-web:2 2>/dev/null | grep -c Deleted
docker image rm learn/rdb-web:1 learn/rdb-web:2 >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/kr-webdb
```

```text
namespace "learn-rdb" deleted
2
images removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
