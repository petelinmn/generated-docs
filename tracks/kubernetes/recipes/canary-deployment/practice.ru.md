---
title: "Практикум: Canary и blue-green"
lang: ru
track: kubernetes
kind: recipe
doc: practice
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Практикум: Canary и blue-green

🌐 **Русский** · [English](practice.en.md)

Рядом со стабильной версией запускается новая, и каждый шаг меняет долю запросов, которую она получает. В конце то же переключение делается целиком: blue-green.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md).

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rcan
mkdir -p /tmp/kr-canary && cd /tmp/kr-canary
# one template for both versions: arguments are the track, the page text and the replicas
version() { cat <<EOT
apiVersion: v1
kind: ConfigMap
metadata: {name: web-$1}
data:
  index.html: "$2\n"
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: web-$1}
spec:
  replicas: $3
  selector:
    matchLabels: {app: web, track: $1}
  template:
    metadata:
      labels: {app: web, track: $1}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          volumeMounts:
            - {name: html, mountPath: /usr/share/nginx/html}
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
      volumes:
        - name: html
          configMap: {name: web-$1}
EOT
}
version stable v1 4 > stable.yaml
version canary v2 1 > canary.yaml
grep -E 'track|replicas|index' stable.yaml canary.yaml
```

```text
Switched to context "kind-learn".
namespace/learn-rcan created
stable.yaml:  index.html: "v1\n"
stable.yaml:  replicas: 4
stable.yaml:    matchLabels: {app: web, track: stable}
stable.yaml:      labels: {app: web, track: stable}
canary.yaml:  index.html: "v2\n"
canary.yaml:  replicas: 1
canary.yaml:    matchLabels: {app: web, track: canary}
canary.yaml:      labels: {app: web, track: canary}
```

## Часть 1. Стабильная версия и Service

В селекторе Service нет метки `track`, поэтому под него попадут поды обеих версий.

```bash
cat > service.yaml <<'EOT'
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  terminationGracePeriodSeconds: 0
  containers:
    - {name: client, image: "alpine:3.22", command: ["sleep", "infinity"]}
EOT
kubectl -n learn-rcan apply -f stable.yaml -f service.yaml
kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s | tail -1
kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s
ask() { kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c; }
ask
```

```text
configmap/web-stable created
deployment.apps/web-stable created
service/web created
pod/client created
deployment "web-stable" successfully rolled out
pod/client condition met
    200 v1
```

**Проверка:** все 200 ответов — `v1`.

## Часть 2. Одна пятая запросов

```bash
kubectl -n learn-rcan apply -f canary.yaml
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
sleep 3; ask
kubectl -n learn-rcan get pods -l app=web -L track --no-headers | awk '{print $NF}' | sort | uniq -c
```

```text
configmap/web-canary created
deployment.apps/web-canary created
deployment "web-canary" successfully rolled out
    164 v1
     36 v2
      1 canary
      4 stable
```

**Проверка:** новая версия — один под из пяти, её доля около 20 %. Точное число каждый раз другое: под для соединения выбирается случайно.

## Часть 3. Решение: смотреть на ошибки

Canary нужна ради сравнения версий. Здесь сравнивается число ошибочных ответов в логах каждой версии; в настоящем кластере то же делают метрики.

```bash
errors() { for t in stable canary; do echo "$t: $(kubectl -n learn-rcan logs -l app=web,track=$t --tail=-1 | grep -cE '" [45][0-9][0-9] ') errors, $(kubectl -n learn-rcan logs -l app=web,track=$t --tail=-1 | grep -c '" 200 ') ok"; done; }
errors
```

```text
stable: 0 errors, 399 ok
canary: 0 errors, 42 ok
```

Запросы проверки готовности тоже попадают в лог, поэтому успешных ответов больше, чем отправил клиент.

## Часть 4. Половина и отмена

```bash
kubectl -n learn-rcan scale deployment/web-canary --replicas=4
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
sleep 3; ask                                                 # about 50/50
kubectl -n learn-rcan scale deployment/web-canary --replicas=0
sleep 5; ask                                                 # only v1 again
```

```text
deployment.apps/web-canary scaled
deployment "web-canary" successfully rolled out
    104 v1
     96 v2
deployment.apps/web-canary scaled
    200 v1
```

**Проверка:** отмена — это ноль реплик новой версии: стабильные поды всё это время не менялись.

## Часть 5. Blue-green

Обе версии работают полностью, а Service выбирает одну меткой `track`.

```bash
kubectl -n learn-rcan scale deployment/web-canary --replicas=4
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
switch() { kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"'$1'"}}}'; sleep 3; ask; }
switch stable
switch canary
switch stable                                                # the way back is the same command
```

```text
deployment.apps/web-canary scaled
deployment "web-canary" successfully rolled out
service/web patched
    200 v1
service/web patched
    200 v2
service/web patched
    200 v1
```

**Проверка:** после каждого переключения отвечает только одна версия.

## Убрать за собой

```bash
kubectl delete namespace learn-rcan
cd ~ && rm -rf /tmp/kr-canary
```

```text
namespace "learn-rcan" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
