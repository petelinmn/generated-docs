---
title: "Практикум: ConfigMap и Secret"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 07-config-and-secrets
part: 1
tags: [kubernetes, configmap, secret, environment-variables, volume, etcd, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: ConfigMap и Secret

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; имена подов, даты и время у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Для части 7 нужен `openssl` (есть в Git Bash и Ubuntu).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl get nodes                       # the node learn-control-plane must be Ready
kubectl create namespace learn-07       # namespace for this module
mkdir -p /tmp/k8s07 && cd /tmp/k8s07    # all files below go here
```

```text
NAME                  STATUS   ROLES           AGE   VERSION
learn-control-plane   Ready    control-plane   47h   v1.34.0
namespace/learn-07 created
```

**Проверка:** нода `Ready`, namespace создан. Если `learn-07` уже есть от прошлого прохода, сначала выполните раздел «Убрать за собой».

## Часть 1. ConfigMap из значений и файлов

```bash
echo 'server { listen 80; }' > nginx.conf
printf 'GREETING=hello\nLOG_LEVEL=debug\n' > app.env
kubectl -n learn-07 create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 --from-file=nginx.conf
kubectl -n learn-07 get cm app-config -o jsonpath='{.data}{"\n"}'    # file name becomes the key
kubectl -n learn-07 create configmap from-env --from-env-file=app.env
kubectl -n learn-07 get cm from-env -o jsonpath='{.data}{"\n"}'      # one key per line of the file
```

```text
configmap/app-config created
{"MODE":"prod","TIMEOUT":"30","nginx.conf":"server { listen 80; }\n"}
configmap/from-env created
{"GREETING":"hello","LOG_LEVEL":"debug"}
```

Две ошибки, которые kubectl ловит сам:

```bash
kubectl -n learn-07 create configmap mixed --from-env-file=app.env --from-literal=A=1
kubectl -n learn-07 create configmap badk --from-literal='bad key=1'
```

```text
error: from-env-file cannot be combined with from-file or from-literal
error: "bad key" is not a valid key name for a ConfigMap: a valid config key must consist of alphanumeric characters, '-', '_' or '.' (e.g. 'key.name',  or 'KEY_NAME',  or 'key-name', regex used for validation is '[-._a-zA-Z0-9]+')
```

## Часть 2. Secret: base64 — не шифрование

```bash
kubectl -n learn-07 create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!'
kubectl -n learn-07 get secret db -o jsonpath='{.data}{"\n"}'
kubectl -n learn-07 get secret db -o jsonpath='{.data.password}' | base64 -d; echo    # anyone who can read it
kubectl -n learn-07 describe secret db | sed -n '/^Data/,$p'                          # sizes only
```

```text
secret/db created
{"password":"UzNjcjN0IQ==","username":"YWRtaW4="}
S3cr3t!
Data
====
password:  7 bytes
username:  5 bytes
```

В манифесте удобнее `stringData`: значения открытым текстом, API сам кодирует их в `data`:

```bash
cat > db2.yaml <<'EOF'
apiVersion: v1
kind: Secret
metadata: {name: db2}
stringData:
  token: plain-text-in-manifest
EOF
kubectl -n learn-07 apply -f db2.yaml
kubectl -n learn-07 get secret db2 -o jsonpath='{.type} {.data.token}{"\n"}'
```

```text
secret/db2 created
Opaque cGxhaW4tdGV4dC1pbi1tYW5pZmVzdA==
```

**Проверка:** тип по умолчанию — `Opaque`. Такой манифест нельзя хранить в Git: пароль в нём открытым текстом.

## Часть 3. Переменные и файлы в поде

Под берёт значения тремя способами: `env` + `valueFrom`, `envFrom` и тома. Третий монтаж — один ключ через `subPath`, он понадобится в части 4.

```bash
cat > app.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: app}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: APP_MODE
          valueFrom: {configMapKeyRef: {name: app-config, key: MODE}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: db, key: password}}
      envFrom:
        - configMapRef: {name: from-env}
      volumeMounts:
        - {name: cfg, mountPath: /etc/cfg}
        - {name: sec, mountPath: /etc/sec, readOnly: true}
        - {name: cfg, mountPath: /etc/mode.txt, subPath: MODE}
  volumes:
    - name: cfg
      configMap: {name: app-config}
    - name: sec
      secret: {secretName: db}
EOF
kubectl -n learn-07 apply -f app.yaml
kubectl -n learn-07 wait --for=condition=Ready pod/app --timeout=60s
kubectl -n learn-07 exec app -- env | grep -E "^(APP_MODE|DB_PASSWORD|LOG_LEVEL|GREETING)="
```

```text
pod/app created
pod/app condition met
GREETING=hello
LOG_LEVEL=debug
APP_MODE=prod
DB_PASSWORD=S3cr3t!
```

Каждый ключ тома — файл, точнее ссылка на `..data/<ключ>`:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- ls -la /etc/cfg
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- cat /etc/cfg/MODE /etc/sec/password; echo
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'mount | grep -E " /etc/(cfg|sec) "'
```

```text
drwxrwxrwx    3 root     root          4096 Dec 19 17:00 .
drwxr-xr-x    1 root     root          4096 Dec 19 17:00 ..
drwxr-xr-x    2 root     root          4096 Dec 19 17:00 ..2026_12_19_17_00_05.225658652
lrwxrwxrwx    1 root     root            31 Dec 19 17:00 ..data -> ..2026_12_19_17_00_05.225658652
lrwxrwxrwx    1 root     root            11 Dec 19 17:00 MODE -> ..data/MODE
lrwxrwxrwx    1 root     root            14 Dec 19 17:00 TIMEOUT -> ..data/TIMEOUT
lrwxrwxrwx    1 root     root            17 Dec 19 17:00 nginx.conf -> ..data/nginx.conf
prodS3cr3t!
/dev/sde on /etc/cfg type ext4 (ro,relatime)
tmpfs on /etc/sec type tmpfs (ro,relatime,size=32697496k,noswap)
```

Том Secret — `tmpfs` в памяти: секрет не пишется на диск ноды. Но секрет в переменной виден в окружении процесса:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'cat /proc/1/environ | tr "\0" "\n" | grep DB_PASSWORD'
```

```text
DB_PASSWORD=S3cr3t!
```

## Часть 4. Обновление значений

Измените ConfigMap и подождите, пока изменится файл в томе (цикл проверяет раз в 5 секунд):

```bash
kubectl -n learn-07 patch cm app-config -p '{"data":{"MODE":"dev"}}'
start=$(date +%s)
while [ "$(MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- cat /etc/cfg/MODE)" != dev ]; do sleep 5; done
echo "volume updated after $(( $(date +%s) - start ))s"
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'echo env=$APP_MODE file=$(cat /etc/cfg/MODE) subPath=$(cat /etc/mode.txt)'
```

```text
configmap/app-config patched
volume updated after 85s
env=prod file=dev subPath=prod
```

**Проверка:** файл в томе обновился (через минуту-полторы: это период синхронизации kubelet плюс кэш), а переменная и файл через `subPath` остались старыми. Приложение должно само перечитывать файл.

## Часть 5. Правка ConfigMap не перезапускает поды

```bash
kubectl -n learn-07 create deployment web --image=alpine:3.22 -- sleep 3600
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 set env deploy/web --from=configmap/app-config     # keys become env references
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 get rs -l app=web --no-headers | wc -l             # ReplicaSets before
kubectl -n learn-07 patch cm app-config -p '{"data":{"MODE":"changed"}}'
sleep 5
kubectl -n learn-07 get rs -l app=web --no-headers | wc -l             # and after: the same
kubectl -n learn-07 exec deploy/web -- sh -c 'echo MODE=$MODE'
```

```text
deployment.apps/web created
deployment "web" successfully rolled out
Warning: key nginx.conf transferred to NGINX_CONF
deployment.apps/web env updated
deployment "web" successfully rolled out
2
configmap/app-config patched
2
MODE=dev
```

Шаблон пода не изменился — нового ReplicaSet нет, в поде старое значение. Перезапуск подхватывает новое:

```bash
kubectl -n learn-07 rollout restart deploy/web
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 exec deploy/web -- sh -c 'echo MODE=$MODE'
```

```text
deployment.apps/web restarted
deployment "web" successfully rolled out
MODE=changed
```

## Часть 6. Неизменяемые объекты и отсутствующие ссылки

```bash
kubectl -n learn-07 create configmap frozen --from-literal=a=1
kubectl -n learn-07 patch cm frozen -p '{"immutable":true}'
kubectl -n learn-07 patch cm frozen -p '{"data":{"a":"2"}}'      # data is locked
kubectl -n learn-07 patch cm frozen -p '{"immutable":false}'     # and so is the flag itself
```

```text
configmap/frozen created
configmap/frozen patched
The ConfigMap "frozen" is invalid: data: Forbidden: field is immutable when `immutable` is set
The ConfigMap "frozen" is invalid: immutable: Forbidden: field is immutable when `immutable` is set
```

Три пода со ссылками: на несуществующий ConfigMap, на несуществующий ключ и необязательная ссылка:

```bash
cat > refs.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: missing}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: nope, key: MODE}}
---
apiVersion: v1
kind: Pod
metadata: {name: badkey}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: app-config, key: nokey}}
---
apiVersion: v1
kind: Pod
metadata: {name: optional}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: nope, key: MODE, optional: true}}
EOF
kubectl -n learn-07 apply -f refs.yaml
sleep 10
kubectl -n learn-07 get pods missing badkey optional
kubectl -n learn-07 describe pod missing | grep -m1 'Error:'
kubectl -n learn-07 describe pod badkey | grep -m1 'Error:'
```

```text
NAME       READY   STATUS                       RESTARTS   AGE
missing    0/1     CreateContainerConfigError   0          11s
badkey     0/1     CreateContainerConfigError   0          11s
optional   1/1     Running                      0          11s
  Warning  Failed     10s (x2 over 10s)  kubelet            Error: configmap "nope" not found
  Warning  Failed     10s (x2 over 10s)  kubelet            Error: couldn't find key nokey in ConfigMap learn-07/app-config
```

Создайте недостающий объект — под стартует сам:

```bash
kubectl -n learn-07 create configmap nope --from-literal=MODE=late
sleep 15
kubectl -n learn-07 get pod missing
```

```text
configmap/nope created
NAME      READY   STATUS    RESTARTS   AGE
missing   1/1     Running   0          26s
```

## Часть 7. Права файлов, бинарные данные, типы Secret

Один ключ по своему пути и с правами `0400`:

```bash
cat > modes.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: modes}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      volumeMounts:
        - {name: sec, mountPath: /etc/sec, readOnly: true}
  volumes:
    - name: sec
      secret:
        secretName: db
        defaultMode: 0400
        items:
          - {key: password, path: nested/pw.txt}
EOF
kubectl -n learn-07 apply -f modes.yaml
kubectl -n learn-07 wait --for=condition=Ready pod/modes --timeout=60s
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec modes -- sh -c 'ls -lL /etc/sec/nested; ls /etc/sec'
```

```text
-r--------    1 root     root             7 Dec 19 17:02 pw.txt
nested
```

Двоичный файл kubectl кладёт в `binaryData`:

```bash
printf 'b:ya\x16\xa4\xd5k?t\xfa?9\x16\xb2\x1e' > bin.dat
kubectl -n learn-07 create configmap bin --from-file=bin.dat
kubectl -n learn-07 get cm bin -o jsonpath='{.binaryData}{"\n"}'
```

```text
configmap/bin created
{"bin.dat":"Yjp5YRak1Ws/dPo/ORayHg=="}
```

Типы Secret и проверка их ключей:

```bash
kubectl -n learn-07 create secret docker-registry regcred --docker-server=registry.example.com --docker-username=u --docker-password=p
kubectl -n learn-07 get secret regcred -o jsonpath='{.type}{"\n"}'
kubectl -n learn-07 get secret regcred -o jsonpath='{.data.\.dockerconfigjson}' | base64 -d; echo
MSYS_NO_PATHCONV=1 openssl req -x509 -newkey rsa:2048 -nodes -keyout tls.key -out tls.crt -days 1 -subj "/CN=demo" 2>/dev/null
kubectl -n learn-07 create secret tls demo-tls --cert=tls.crt --key=tls.key
kubectl -n learn-07 create secret generic bad --type=kubernetes.io/tls --from-literal=a=b    # rejected
```

```text
secret/regcred created
kubernetes.io/dockerconfigjson
{"auths":{"registry.example.com":{"username":"u","password":"p","auth":"dTpw"}}}
secret/demo-tls created
error: failed to create secret Secret "bad" is invalid: [data[tls.crt]: Required value, data[tls.key]: Required value]
```

## Часть 8. Под капотом: etcd, RBAC и размер

Прочитайте Secret прямо из etcd (сертификаты лежат на ноде):

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl \
  --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key \
  get /registry/secrets/learn-07/db --print-value-only | tr -c '[:print:]' '.' | grep -o 'password\.\..*admin'
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c 'grep -c encryption-provider-config /etc/kubernetes/manifests/kube-apiserver.yaml'
```

```text
password..S3cr3t!....username..admin
0
```

**Проверка:** пароль в etcd лежит открытым текстом (даже не base64), шифрование в API server не включено (0 совпадений).

Права на чтение Secret и предел размера объекта:

```bash
kubectl -n learn-07 auth can-i get secrets --as=system:serviceaccount:learn-07:default
head -c 1100000 /dev/zero | tr '\0' 'a' > big.txt          # a file of ~1.05 MiB
kubectl -n learn-07 create configmap big --from-file=big.txt
```

```text
no
error: failed to create configmap: ConfigMap "big" is invalid: []: Too long: may not be more than 1048576 bytes
```

## Убрать за собой

```bash
kubectl delete namespace learn-07     # ConfigMaps, Secrets, pods and the Deployment
cd ~ && rm -rf /tmp/k8s07             # tls.key is a private key: do not keep it around
kubectl get namespace learn-07        # expect: NotFound
```

```text
namespace "learn-07" deleted
Error from server (NotFound): namespaces "learn-07" not found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [Service](../06-services/practice.ru.md)
