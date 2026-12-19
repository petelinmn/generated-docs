---
title: "Практикум: stern"
lang: ru
track: kubernetes
kind: library
doc: practice
slug: stern
part: 2
tags: [stern, logs, kubectl-logs, practice]
versions: "stern 1.35.0, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: stern

🌐 **Русский** · [English](practice.en.md)

Здесь все команды материала идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; хеши подов и номера строк лога у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md). Утилиту кладём во временную папку (одна из двух команд):

```bash
mkdir -p /tmp/st/bin && cd /tmp/st
# Linux / WSL
curl -sSL https://github.com/stern/stern/releases/download/v1.35.0/stern_1.35.0_linux_amd64.tar.gz | tar -xz -C /tmp/st/bin stern
# Git Bash on Windows
curl -sSL https://github.com/stern/stern/releases/download/v1.35.0/stern_1.35.0_windows_amd64.tar.gz | tar -xz -C /tmp/st/bin stern.exe
```

```bash
export PATH=/tmp/st/bin:$PATH          # only for this terminal
stern --version
kubectl config use-context kind-learn
kubectl create namespace learn-stern
```

```text
version: 1.35.0
commit: 37fcd4cfc29f61dcd1cdfdb68de8a75e8b33c5fe
built at: 2026-10-22T13:52:12Z
Switched to context "kind-learn".
namespace/learn-stern created
```

Два Deployment, которые пишут логи: `web` (две реплики, контейнеры `app` и `sidecar`, каждая третья строка — `ERROR`) и `api` (одна реплика):

```bash
cat > app.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
  namespace: learn-stern
  labels: {app: web}
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); if [ $((i % 3)) -eq 0 ]; then echo \"ERROR request $i failed\"; else echo \"INFO request $i ok\"; fi; sleep 1; done"]
        - name: sidecar
          image: alpine:3.22
          command: ["sh", "-c", "while true; do echo \"sidecar heartbeat\"; sleep 2; done"]
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: api
  namespace: learn-stern
  labels: {app: api}
spec:
  replicas: 1
  selector:
    matchLabels: {app: api}
  template:
    metadata:
      labels: {app: api}
    spec:
      containers:
        - name: app
          image: alpine:3.22
          command: ["sh", "-c", "i=0; while true; do i=$((i+1)); echo \"api tick $i\"; sleep 1; done"]
EOF
kubectl apply -f app.yaml
kubectl -n learn-stern rollout status deploy/web --timeout=180s
kubectl -n learn-stern rollout status deploy/api --timeout=180s
sleep 10                                 # let the pods write some lines
kubectl -n learn-stern get pods
```

```text
deployment.apps/web created
deployment.apps/api created
deployment "web" successfully rolled out
deployment "api" successfully rolled out
NAME                   READY   STATUS    RESTARTS   AGE
api-7df4fc94d8-rqw5p   1/1     Running   0          12s
web-74869f46d8-2njtc   2/2     Running   0          12s
web-74869f46d8-2xc4t   2/2     Running   0          12s
```

## Часть 1. Поды по имени, меткам и контейнерам

Первый аргумент — регулярное выражение для имени пода. `sort` нужен только для стабильного порядка: stern читает поды параллельно.

```bash
stern -n learn-stern web --no-follow --tail 2 2>&1 | sort
```

```text
+ web-74869f46d8-2njtc › app
+ web-74869f46d8-2njtc › sidecar
+ web-74869f46d8-2xc4t › app
+ web-74869f46d8-2xc4t › sidecar
- web-74869f46d8-2njtc › app
- web-74869f46d8-2njtc › sidecar
- web-74869f46d8-2xc4t › app
- web-74869f46d8-2xc4t › sidecar
web-74869f46d8-2njtc app ERROR request 18 failed
web-74869f46d8-2njtc app INFO request 19 ok
web-74869f46d8-2njtc sidecar sidecar heartbeat
web-74869f46d8-2njtc sidecar sidecar heartbeat
web-74869f46d8-2xc4t app ERROR request 18 failed
web-74869f46d8-2xc4t app INFO request 19 ok
web-74869f46d8-2xc4t sidecar sidecar heartbeat
web-74869f46d8-2xc4t sidecar sidecar heartbeat
```

Строки `+`/`-` (начало и конец чтения контейнера) идут в stderr. `--only-log-lines` убирает их совсем:

```bash
stern -n learn-stern . --no-follow --tail 1 --only-log-lines | sort     # "." matches every pod
stern -n learn-stern -l app=api --no-follow --tail 1 2>&1              # by label
stern -n learn-stern web -c sidecar --no-follow --tail 1 2>/dev/null | sort   # only this container
stern -n learn-stern web -E sidecar --no-follow --tail 1 2>/dev/null | sort   # all but this container
```

```text
api-7df4fc94d8-rqw5p app api tick 19
web-74869f46d8-2njtc app INFO request 19 ok
web-74869f46d8-2njtc sidecar sidecar heartbeat
web-74869f46d8-2xc4t app INFO request 19 ok
web-74869f46d8-2xc4t sidecar sidecar heartbeat
+ api-7df4fc94d8-rqw5p › app
api-7df4fc94d8-rqw5p app api tick 19
- api-7df4fc94d8-rqw5p › app
web-74869f46d8-2njtc sidecar sidecar heartbeat
web-74869f46d8-2xc4t sidecar sidecar heartbeat
web-74869f46d8-2njtc app INFO request 19 ok
web-74869f46d8-2xc4t app INFO request 19 ok
```

## Часть 2. Режим follow и новые поды

Без `--no-follow` stern не завершается; `timeout` останавливает его, код `124` — признак остановки по таймеру:

```bash
timeout 5 stern -n learn-stern api --tail 1 --only-log-lines; echo "exit=$?"
```

```text
api-7df4fc94d8-rqw5p app api tick 19
api-7df4fc94d8-rqw5p app api tick 20
api-7df4fc94d8-rqw5p app api tick 21
api-7df4fc94d8-rqw5p app api tick 22
api-7df4fc94d8-rqw5p app api tick 23
api-7df4fc94d8-rqw5p app api tick 24
exit=124
```

Под, созданный во время слежения, подхватывается сам. Запускаем stern в фоне на 25 секунд и удаляем один под `web`:

```bash
P=$(kubectl -n learn-stern get pod -l app=web -o jsonpath='{.items[0].metadata.name}')
(timeout 25 stern -n learn-stern web -c app --tail 0 2>&1 | grep '^[+-]' > follow.txt) &
sleep 4
kubectl -n learn-stern delete pod $P --wait=false
sleep 23
cat follow.txt
```

```text
pod "web-74869f46d8-2njtc" deleted from learn-stern namespace
+ web-74869f46d8-2xc4t › app
+ web-74869f46d8-2njtc › app
+ web-74869f46d8-dgbjq › app
```

Новый под `dgbjq` появился в выводе без перезапуска stern. Строки `-` для удалённого пода нет: `sh` как процесс 1 не реагирует на `SIGTERM`, и под доживает до конца 30-секундного срока, уже после остановки stern.

## Часть 3. Фильтры строк

```bash
sleep 25                                 # the deleted pod finishes terminating
stern -n learn-stern web -c app -i ERROR --no-follow --tail 6 --only-log-lines | sort
stern -n learn-stern web -c app -i request -e ERROR --no-follow --tail 3 --only-log-lines | sort
```

```text
web-74869f46d8-2xc4t app ERROR request 84 failed
web-74869f46d8-2xc4t app ERROR request 87 failed
web-74869f46d8-dgbjq app ERROR request 48 failed
web-74869f46d8-dgbjq app ERROR request 51 failed
web-74869f46d8-2xc4t app INFO request 86 ok
web-74869f46d8-2xc4t app INFO request 88 ok
web-74869f46d8-dgbjq app INFO request 52 ok
web-74869f46d8-dgbjq app INFO request 53 ok
```

`--tail` отбирает строки до фильтра: из последних шести строк контейнера `ERROR` — только две.

## Часть 4. Форматы вывода и время

```bash
stern -n learn-stern api --no-follow --tail 1 -o raw
stern -n learn-stern api --no-follow --tail 1 -o json
stern -n learn-stern api --no-follow --tail 1 --template '{{.PodName}}/{{.ContainerName}}: {{.Message}}{{"\n"}}'
stern -n learn-stern api --no-follow --tail 1 -t --only-log-lines
```

```text
+ api-7df4fc94d8-rqw5p › app
api tick 92
- api-7df4fc94d8-rqw5p › app
+ api-7df4fc94d8-rqw5p › app
{"message":"api tick 92","nodeName":"learn-control-plane","namespace":"learn-stern","podName":"api-7df4fc94d8-rqw5p","containerName":"app","labels":{"app":"api","pod-template-hash":"7df4fc94d8"},"annotations":null}
- api-7df4fc94d8-rqw5p › app
+ api-7df4fc94d8-rqw5p › app
api-7df4fc94d8-rqw5p/app: api tick 92
- api-7df4fc94d8-rqw5p › app
api-7df4fc94d8-rqw5p app 2026-12-19T23:26:58.464114308+04:00 api tick 92
```

Строки `+`/`-` и здесь идут в stderr: для чистого `raw` или `json` добавьте `2>/dev/null` или `--only-log-lines`.

```bash
stern -n learn-stern api --no-follow --since 3s --only-log-lines | wc -l | tr -d ' '
stern -n learn-stern api --no-follow --tail 0 --only-log-lines 2>&1 | head -1
```

```text
3
Error: --no-follow cannot be used with --tail=0
```

## Часть 5. Несколько namespace и пустая выборка

```bash
stern -A api --no-follow --tail 1 2>/dev/null | cut -c1-110      # every namespace: kube-apiserver matches too
stern -n learn-stern . --exclude-pod '^web' --no-follow --tail 1 --only-log-lines
```

```text
learn-stern api-7df4fc94d8-rqw5p app api tick 98
kube-system kube-apiserver-learn-control-plane kube-apiserver I1219 19:26:40.965365       1 stats.go:136] "Err
api-7df4fc94d8-rqw5p app api tick 98
```

С `-A` перед строкой появляется namespace, а регулярное выражение `api` ловит и чужие поды. Если подходящих подов нет, stern молча завершается с кодом `0` — в скрипте это не ошибка:

```bash
stern -n learn-stern nothing --no-follow; echo "exit=$?"
kubectl -n learn-stern scale deploy/api --replicas=0
kubectl -n learn-stern wait --for=delete pod -l app=api --timeout=90s
stern -n learn-stern api --no-follow --tail 1; echo "exit=$?"
kubectl -n learn-stern scale deploy/api --replicas=1
kubectl -n learn-stern rollout status deploy/api --timeout=120s
```

```text
exit=0
deployment.apps/api scaled
pod/api-7df4fc94d8-rqw5p condition met
exit=0
deployment.apps/api scaled
deployment "api" successfully rolled out
```

## Убрать за собой

```bash
kubectl delete namespace learn-stern
cd ~ && rm -rf /tmp/st                   # the tool, app.yaml and follow.txt
```

```text
namespace "learn-stern" deleted
```

Новый терминал вернёт прежний `PATH`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- `kubectl logs` и события: [практикум модуля 16](../../modules/16-observability/practice.ru.md)
