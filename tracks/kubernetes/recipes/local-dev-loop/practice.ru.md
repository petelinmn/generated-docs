---
title: "Практикум: Быстрый цикл разработки"
lang: ru
track: kubernetes
kind: recipe
doc: practice
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2027-01-02
---

# Практикум: Быстрый цикл разработки

🌐 **Русский** · [English](practice.en.md)

Цикл «изменил код — увидел результат в кластере» собирается по шагам: сначала вручную, затем одним скриптом. По пути видно, почему образ с прежним тегом не обновляет поды.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md).

Нужны также Docker и `kind`: образ собирается на компьютере и загружается в узел.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rdev
mkdir -p /tmp/kr-dev && cd /tmp/kr-dev
cat > app.py <<'EOT'
from http.server import BaseHTTPRequestHandler, HTTPServer

VERSION = "v1"


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200)
        self.end_headers()
        self.wfile.write((VERSION + "\n").encode())


HTTPServer(("0.0.0.0", 8000), Handler).serve_forever()
EOT
cat > Dockerfile <<'EOT'
FROM python:3.12-alpine
ENV PYTHONUNBUFFERED=1
COPY app.py /app.py
CMD ["python", "/app.py"]
EOT
cat > k8s.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      terminationGracePeriodSeconds: 1
      containers:
        - name: web
          image: learn/dev-web:dev
          imagePullPolicy: IfNotPresent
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
EOT
ls
```

```text
Switched to context "kind-learn".
namespace/learn-rdev created
Dockerfile
app.py
k8s.yaml
```

## Часть 1. Первый запуск

```bash
docker build -q -t learn/dev-web:dev .
kubectl -n learn-rdev apply -f k8s.yaml
sleep 8; kubectl -n learn-rdev get pods --no-headers | awk '{print $2, $3}'      # the node has no such image
kind load docker-image learn/dev-web:dev --name learn >/dev/null 2>&1 && echo loaded
kubectl -n learn-rdev delete pod -l app=web >/dev/null                          # do not wait for the next retry
kubectl -n learn-rdev rollout status deployment/web --timeout=60s | tail -1
ask() { kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"; }
ask
```

```text
sha256:<id>
deployment.apps/web created
service/web created
0/1 ContainerCreating
loaded
deployment "web" successfully rolled out
v1
```

**Проверка:** до `kind load` под не мог получить образ, после загрузки запустился и отвечает `v1`.

## Часть 2. Прежний тег не обновляет поды

```bash
sed -i 's/"v1"/"v2"/' app.py
docker build -q -t learn/dev-web:dev .
kind load docker-image learn/dev-web:dev --name learn >/dev/null 2>&1 && echo loaded
kubectl -n learn-rdev apply -f k8s.yaml                      # nothing changed in the manifest
ask                                                          # still v1
kubectl -n learn-rdev rollout restart deployment/web
kubectl -n learn-rdev rollout status deployment/web --timeout=60s | tail -1
sleep 3; ask
```

```text
sha256:<id>
loaded
deployment.apps/web unchanged
service/web unchanged
v1
deployment.apps/web restarted
deployment "web" successfully rolled out
v2
```

**Проверка:** `apply` ответил `unchanged`, и новая версия появилась только после `rollout restart`.

## Часть 3. Один скрипт на весь цикл

Тег считается по содержимому файлов: изменился код — изменился тег, а с ним и Deployment. Контекст указан явно, чтобы скрипт не попал в чужой кластер.

```bash
cat > dev.sh <<'EOT'
#!/usr/bin/env bash
set -euo pipefail
K="kubectl --context kind-learn -n learn-rdev"
TAG="dev-$(cat app.py Dockerfile | sha256sum | cut -c1-12)"
docker build -q -t "learn/dev-web:$TAG" . >/dev/null
kind load docker-image "learn/dev-web:$TAG" --name learn >/dev/null 2>&1
$K set image deployment/web "web=learn/dev-web:$TAG"
$K rollout status deployment/web --timeout=60s >/dev/null
echo "deployed $TAG"
EOT
sed -i 's/"v2"/"v3"/' app.py
time bash dev.sh
sleep 2; ask
bash dev.sh                                                  # no changes: the same tag, no new pods
```

```text
deployment.apps/web image updated
deployed dev-<hash>
real	0m7.457s
user	0m0.243s
sys	0m0.352s
v3
deployed dev-<hash>
```

**Проверка:** первый запуск обновил Deployment, второй напечатал только `deployed` с тем же тегом.

## Часть 4. Браузер и логи

```bash
kubectl -n learn-rdev port-forward svc/web 18161:80 >/dev/null &
PF=$!; sleep 3
curl -s localhost:18161/
kill $PF
kubectl -n learn-rdev logs deploy/web --tail=2 | sed -E 's/\[[^]]*\]/[<time>]/'
```

```text
v3
127.0.0.1 - - [<time>] "GET / HTTP/1.1" 200 -
10.244.0.1 - - [<time>] "GET / HTTP/1.1" 200 -
```

Туннель ведёт в один под. После обновления этот под удаляется, и `port-forward` запускают заново.

## Часть 5. Файл без пересборки

```bash
for i in $(seq 1 30); do [ "$(kubectl -n learn-rdev get pod -l app=web --no-headers | wc -l)" = 1 ] && break; sleep 1; done
POD=$(kubectl -n learn-rdev get pod -l app=web -o jsonpath='{.items[0].metadata.name}')
sed 's/"v3"/"v4"/' app.py > patched.py
kubectl -n learn-rdev cp patched.py $POD:/app.py
kubectl -n learn-rdev exec $POD -- grep VERSION /app.py | head -1
ask                                                          # the process still runs the old code
```

```text
VERSION = "v4"
v3
```

**Проверка:** файл в поде новый, а ответ старый: процесс читает код один раз при старте. Skaffold и Tilt копируют файлы так же, но рассчитывают, что приложение само перечитывает код.

## Убрать за собой

```bash
kubectl delete namespace learn-rdev
docker exec learn-control-plane sh -c "crictl images | awk '/learn.dev-web/ {print \$3}' | sort -u | xargs -r crictl rmi" | grep -c Deleted
docker image ls -q learn/dev-web | sort -u | xargs docker image rm -f >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/kr-dev
```

```text
namespace "learn-rdev" deleted
2
images removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
