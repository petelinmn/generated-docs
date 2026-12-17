---
title: "Практикум: локальный кластер и kubectl"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 03-local-cluster-and-kubectl
part: 1
tags: [kubernetes, kind, kubectl, kubeconfig, namespace, manifest, practice]
versions: "kind v0.34 (node image kindest/node:v1.37.0), kubectl 1.36.1, Kubernetes 1.37.0"
status: draft
updated: 2026-12-17
---

# Практикум: локальный кластер и kubectl

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён, адреса и возраст объектов у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash. Откройте его в корне репозитория. Нужны запущенный Docker Desktop, `kubectl` и `kind` (`kind` нужен для создания и удаления кластеров, остальное можно и без него).

```bash
docker version --format 'client {{.Client.Version}} server {{.Server.Version}}'
kubectl version --client
kind version
```

Рабочая папка для файлов опытов (все манифесты ниже создаются в ней) и образ `hello:multi` из [модуля 01](../01-containers/overview.ru.md): без него поду нечего запускать. Если образ уже собран, сборка отработает мгновенно.

```bash
docker build -t hello:multi tracks/kubernetes/modules/01-containers/code/examples/01-hello
mkdir -p /tmp/k8s03 && cd /tmp/k8s03     # all files below go here
```

## Часть 1. Кластер kind

```bash
kind get clusters                    # expect the line: learn
docker ps --filter name=learn-control-plane --format '{{.Names}}'   # a node is a Docker container
```

Если кластера `learn` нет, создайте его (первый раз несколько минут: скачивается образ ноды). Команда сама переключит текущий контекст kubectl на новый кластер:

```bash
kind create cluster --name learn     # skip it if `kind get clusters` already listed learn
kubectl get nodes -o wide
```

```text
NAME                  STATUS   ROLES           AGE   VERSION   INTERNAL-IP   OS-IMAGE                       CONTAINER-RUNTIME
learn-control-plane   Ready    control-plane   22s   v1.37.0   172.18.0.9    Debian GNU/Linux 13 (trixie)   containerd://2.3.4
```

**Проверка:** нода `learn-control-plane` в статусе `Ready`. Список кластеров и удаление — в конце практикума, в разделе очистки.

## Часть 2. kubeconfig и контексты

```bash
kubectl config get-contexts          # * marks the current one
kubectl config current-context       # expect: kind-learn
kubectl --context kind-learn get nodes   # run one command in a context without switching to it
```

```text
CURRENT   NAME             CLUSTER          AUTHINFO         NAMESPACE
          docker-desktop   docker-desktop   docker-desktop
*         kind-learn       kind-learn       kind-learn
```

> ⚠️ Переключить текущий контекст можно командой `kubectl config use-context <имя>`. Прежде чем выполнять опасную команду (`delete`, `apply`), проверяйте `kubectl config current-context`.

```bash
kubectl config use-context kind-learn    # make sure the next parts run in kind-learn
```

## Часть 3. Namespace

```bash
kubectl create namespace learn-03
kubectl -n learn-03 get pods             # -n picks the namespace for one command
```

```text
No resources found in learn-03 namespace.
```

Чтобы не писать `-n` каждый раз, namespace по умолчанию можно записать в контекст, а потом вернуть:

```bash
kubectl config set-context kind-learn --namespace=learn-03
kubectl get pods                         # now means: kubectl -n learn-03 get pods
kubectl config set-context kind-learn --namespace=    # back to the default
```

## Часть 4. Первый манифест

Создайте файл `pod.yaml`: описание пода, который запускает образ `hello:multi`.

```bash
cat > pod.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata:
  name: hello
  labels:
    app: hello
spec:
  containers:
    - name: app
      image: hello:multi
      imagePullPolicy: IfNotPresent
      ports:
        - containerPort: 8080
EOF
```

Примените манифест. Кластер не знает локальный образ, поэтому под не запустится: kubelet пойдёт за образом в Docker Hub. Подождите около 15 секунд и посмотрите причину.

```bash
kubectl -n learn-03 apply -f pod.yaml
kubectl -n learn-03 get pod hello                  # repeat after ~15 s
kubectl -n learn-03 describe pod hello | tail -4   # the events at the end
```

```text
pod/hello created
NAME    READY   STATUS         RESTARTS   AGE
hello   0/1     ErrImagePull   0          12s
 ...
 Warning  Failed  kubelet  Failed to pull image "hello:multi": failed to resolve reference "docker.io/library/hello:multi": pull access denied, repository does not exist or may require authorization
```

Загрузите образ в ноду и пересоздайте под:

```bash
kind load docker-image hello:multi --name learn
kubectl -n learn-03 delete pod hello --now
kubectl -n learn-03 apply -f pod.yaml
kubectl -n learn-03 wait --for=condition=Ready pod/hello --timeout=60s
```

```text
pod "hello" deleted
pod/hello created
pod/hello condition met
```

## Часть 5. Базовые команды на этом поде

```bash
kubectl -n learn-03 logs hello                       # stdout of the container
kubectl -n learn-03 get pod hello -o wide            # IP and node
kubectl -n learn-03 port-forward pod/hello 18090:8080 > /dev/null &   # forward a port in the background
PF=$!
sleep 2
curl -s localhost:18090                              # the pod answers on your machine
kill $PF
```

```text
listening on :8080
NAME    READY   STATUS    IP            NODE
hello   1/1     Running   10.244.0.18   learn-control-plane
Hello from hello
```

Образ собран на `scratch`: в нём нет `sh`, поэтому `exec` падает так же, как `docker exec` в [модуле 01](../01-containers/expert.ru.md#подвох-в-образе-на-scratch-нет-shell):

```bash
kubectl -n learn-03 exec hello -- sh
```

```text
error: Internal error occurred: ... OCI runtime exec failed: exec failed: unable to start container process: exec: "sh": executable file not found in $PATH
```

Метки и селекторы:

```bash
kubectl -n learn-03 label pod hello tier=backend
kubectl -n learn-03 get pods -l app=hello,tier=backend --show-labels
kubectl -n learn-03 get pods -l 'tier in (frontend)'     # no match
```

```text
NAME    READY   STATUS    RESTARTS   AGE   LABELS
hello   1/1     Running   0          1s    app=hello,tier=backend
No resources found in learn-03 namespace.
```

## Часть 6. create и apply

`create` императивно создаёт объект и падает, если он есть; `apply` декларативно приводит объект к манифесту и безопасен при повторе.

```bash
kubectl -n learn-03 delete pod hello --now
kubectl -n learn-03 create -f pod.yaml     # created
kubectl -n learn-03 create -f pod.yaml     # AlreadyExists
kubectl -n learn-03 apply -f pod.yaml      # a warning: no last-applied annotation, then configured
kubectl -n learn-03 apply -f pod.yaml      # unchanged
```

```text
pod/hello created
Error from server (AlreadyExists): error when creating "pod.yaml": pods "hello" already exists
Warning: resource pods/hello is missing the kubectl.kubernetes.io/last-applied-configuration annotation which is required by kubectl apply. ...
pod/hello configured
pod/hello unchanged
```

## Часть 7. diff и dry-run

Изменим порт в копии манифеста и посмотрим разницу, не применяя её. Сервер отвергнет изменение, потому что большинство полей запущенного пода менять нельзя:

```bash
sed 's/8080/8081/' pod.yaml > pod2.yaml
kubectl -n learn-03 diff -f pod2.yaml
kubectl create deployment demo --image=nginx:1.29 --dry-run=client -o yaml   # prints a manifest, creates nothing
```

```text
The Pod "hello" is invalid: spec: Forbidden: pod updates may not change fields other than `spec.containers[*].image`, ...
@@ -104,7 +104,7 @@
-     "ContainerPort": 8080,
+     "ContainerPort": 8081,
apiVersion: apps/v1
kind: Deployment
...
```

## Часть 8. explain и форматы вывода

Создайте Deployment `demo` из двух подов и выведите данные разными способами:

```bash
kubectl -n learn-03 create deployment demo --image=nginx:1.29 --replicas=2
kubectl -n learn-03 rollout status deploy/demo
kubectl explain deployment.spec.strategy.rollingUpdate | head -12      # field reference from the API schema
kubectl -n learn-03 get pods -o jsonpath='{range .items[*]}{.metadata.name}{"\t"}{.status.podIP}{"\n"}{end}'
kubectl -n learn-03 get pods -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image,NODE:.spec.nodeName
kubectl get ns learn-03 -o go-template='{{.metadata.name}}{{"\n"}}'
```

```text
GROUP:      apps
KIND:       Deployment
VERSION:    v1

FIELD: rollingUpdate <RollingUpdateDeployment>
...
demo-5c7d8c66b4-4mk2x   10.244.0.5
demo-5c7d8c66b4-xz9qt   10.244.0.7
NAME                    IMAGE        NODE
demo-5c7d8c66b4-4mk2x   nginx:1.29   learn-control-plane
demo-5c7d8c66b4-xz9qt   nginx:1.29   learn-control-plane
learn-03
```

Удаление по селектору (все объекты с меткой `app=demo`; поды при этом пересоздаст Deployment, поэтому удаляем сам Deployment):

```bash
kubectl -n learn-03 delete deployment -l app=demo
kubectl -n learn-03 get pods
```

## Часть 9. Несколько kubeconfig

Экспортируйте kubeconfig одного кластера в файл и объедините его с основным через `KUBECONFIG`. Разделитель путей — `:` в Linux и WSL, `;` в Git Bash на Windows. Команда `kind get kubeconfig` требует `kind`.

```bash
kind get kubeconfig --name learn > kc-learn.yaml
# run ONE of the two lines, for your shell:
KUBECONFIG="kc-learn.yaml:$HOME/.kube/config" kubectl config get-contexts -o name     # Linux / WSL: separator ':'
KUBECONFIG="kc-learn.yaml;$USERPROFILE/.kube/config" kubectl config get-contexts -o name   # Git Bash on Windows: separator ';'
```

## Часть 10 (необязательно). Многоузловой кластер

Второй кластер из трёх нод. Нужно заметно больше ресурсов Docker; в конце практикума он удаляется. Манифест `kind-multi.yaml`:

```bash
cat > kind-multi.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
  - role: worker
  - role: worker
EOF
kind create cluster --name learn-multi --config kind-multi.yaml --wait 120s
kubectl --context kind-learn-multi get nodes       # workers may be NotReady for a few seconds
kubectl config use-context kind-learn              # create switched the context: go back
```

```text
NAME                        STATUS   ROLES           AGE   VERSION
learn-multi-control-plane   Ready    control-plane   26s   v1.37.0
learn-multi-worker          Ready    <none>          11s   v1.37.0
learn-multi-worker2         Ready    <none>          11s   v1.37.0
```

## Убрать за собой

```bash
kubectl config use-context kind-learn              # deleting a cluster can leave kubectl without a current context
kubectl config current-context                     # must be kind-learn
kubectl delete namespace learn-03                  # removes the pod and everything else in it
kind delete cluster --name learn-multi             # only if you did part 10
cd ~ && rm -rf /tmp/k8s03
```

Чтобы удалить и основной кластер: `kind delete cluster --name learn` (другие модули трека используют его, поэтому делайте это, только когда закончите).

Опыты из экспертной теории (версии kubectl, плагины, подвохи) повторяются командами в самом [экспертном файле](expert.ru.md). Дальше: [упражнения](exercises.ru.md), [квиз](quiz.ru.md).
