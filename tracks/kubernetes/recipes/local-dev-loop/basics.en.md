---
title: "Development loop: basic theory"
lang: en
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

# Development loop: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified: kind (cluster `learn-k8s-1`), Kubernetes 1.37.0.

## The application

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

## The first run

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

## The same tag does not update pods

Change the code, rebuild and load the image with the same tag:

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

The answer is still `v1`: `apply` reported `unchanged`, and no new pods were created. A restart is needed:

```console
$ kubectl -n learn-rdev rollout restart deployment/web
deployment.apps/web restarted
$ kubectl -n learn-rdev rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 5
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v2
```

## A loop script

It is more reliable to give each build its own tag — here a hash of the sources:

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

A repeated run without changes gives the same tag, and the Deployment is not updated.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Local cluster and kubectl](../../modules/03-local-cluster-and-kubectl/overview.en.md)

## Sources

- [kind: Loading an image into your cluster](https://kind.sigs.k8s.io/docs/user/quick-start/#loading-an-image-into-your-cluster)
- [Kubernetes: Images — pull policy](https://kubernetes.io/docs/concepts/containers/images/#image-pull-policy)
