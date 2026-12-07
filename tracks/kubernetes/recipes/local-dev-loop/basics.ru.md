---
title: "Цикл разработки: базовая теория"
lang: ru
track: kubernetes
kind: recipe
doc: basics
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Цикл разработки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено: kind (кластер `learn-k8s-1`), Kubernetes 1.37.0.

## Приложение

`app.py`:

```python
from http.server import BaseHTTPRequestHandler, HTTPServer

VERSION = "v1"


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200)
        self.end_headers()
        self.wfile.write((VERSION + "\n").encode())


HTTPServer(("0.0.0.0", 8000), Handler).serve_forever()
```

`Dockerfile`:

```text
FROM python:3.12-alpine
ENV PYTHONUNBUFFERED=1
COPY app.py /app.py
CMD ["python", "/app.py"]
```

`k8s.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: learn/dev-web:dev
          imagePullPolicy: IfNotPresent
          ports: [{containerPort: 8000}]
          readinessProbe:
            httpGet: {path: /, port: 8000}
            periodSeconds: 1
---
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80, targetPort: 8000}]
```

## Первый запуск

```console
$ docker build -q -t learn/dev-web:dev . > /dev/null && echo built
built
$ kind load docker-image learn/dev-web:dev --name learn-k8s-1 > /dev/null 2>&1 && echo loaded
loaded
$ kubectl -n learn-rdev apply -f k8s.yaml
deployment.apps/web created
service/web created
$ kubectl -n learn-rdev rollout status deployment/web --timeout=300s
deployment "web" successfully rolled out
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v1
```

## Тот же тег не обновляет поды

Меняем код, пересобираем и загружаем образ с тем же тегом:

```console
$ sed -i 's/"v1"/"v2"/' app.py
$ docker build -q -t learn/dev-web:dev . > /dev/null && echo built
built
$ kind load docker-image learn/dev-web:dev --name learn-k8s-1 > /dev/null 2>&1 && echo loaded
loaded
$ kubectl -n learn-rdev apply -f k8s.yaml
deployment.apps/web unchanged
service/web unchanged
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v1
```

Ответ всё ещё `v1`: `apply` сообщил `unchanged`, и новые поды не создавались. Нужен перезапуск:

```console
$ kubectl -n learn-rdev rollout restart deployment/web
deployment.apps/web restarted
$ kubectl -n learn-rdev rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 5
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v2
```

## Скрипт цикла

Надёжнее давать каждой сборке свой тег — здесь это хэш исходников:

`dev.sh`:

```text
#!/usr/bin/env bash
# One iteration of the inner loop: build, load into kind, deploy a new tag.
set -euo pipefail
NS=learn-rdev
TAG="dev-$(cat app.py Dockerfile | sha256sum | cut -c1-12)"
docker build -q -t "learn/dev-web:$TAG" . > /dev/null
kind load docker-image "learn/dev-web:$TAG" --name learn-k8s-1 > /dev/null 2>&1
kubectl -n "$NS" set image deployment/web "web=learn/dev-web:$TAG" > /dev/null
kubectl -n "$NS" rollout status deployment/web --timeout=120s > /dev/null
echo "deployed $TAG"
```

```console
$ sed -i 's/"v2"/"v3"/' app.py
$ bash dev.sh
deployed dev-<hash>
$ sleep 5
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v3
$ bash dev.sh
deployed dev-<hash>
```

Повторный запуск без изменений даёт тот же тег, и Deployment не обновляется.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Локальный кластер и kubectl](../../modules/03-local-cluster-and-kubectl/overview.ru.md)

## Источники

- [kind: Loading an image into your cluster](https://kind.sigs.k8s.io/docs/user/quick-start/#loading-an-image-into-your-cluster)
- [Kubernetes: Images — pull policy](https://kubernetes.io/docs/concepts/containers/images/#image-pull-policy)
