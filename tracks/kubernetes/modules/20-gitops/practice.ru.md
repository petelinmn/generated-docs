---
title: "Практикум: GitOps и Argo CD"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 20-gitops
part: 3
tags: [gitops, argocd, application, sync, self-heal, drift, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1, Argo CD v3.6.7"
status: draft
updated: 2026-12-19
---

# Практикум: GitOps и Argo CD

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; время, хеши подов и IP у вас будут другими. Источник манифестов — публичный репозиторий `argoproj/argocd-example-apps`, свой репозиторий не нужен; коммит `HEAD` у вас может быть новее.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md), доступ в интернет (к GitHub). Argo CD ставится в namespace `argocd` вместе с тремя CRD и ClusterRole — в конце удаляем всё тем же манифестом.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
mkdir -p /tmp/k8s20 && cd /tmp/k8s20    # Application manifests go here
kubectl create namespace argocd
kubectl apply -n argocd --server-side \
  -f https://raw.githubusercontent.com/argoproj/argo-cd/v3.6.7/manifests/install.yaml | tail -2
kubectl -n argocd wait --for=condition=Available deploy --all --timeout=600s   # about 1-2 min: images are pulled
kubectl -n argocd rollout status sts/argocd-application-controller --timeout=300s
kubectl -n argocd get pods
kubectl get crd | grep argoproj | awk '{print $1}'
```

```text
Switched to context "kind-learn".
namespace/argocd created
networkpolicy.networking.k8s.io/argocd-repo-server-network-policy serverside-applied
networkpolicy.networking.k8s.io/argocd-server-network-policy serverside-applied
deployment.apps/argocd-applicationset-controller condition met
deployment.apps/argocd-dex-server condition met
deployment.apps/argocd-notifications-controller condition met
deployment.apps/argocd-redis condition met
deployment.apps/argocd-repo-server condition met
deployment.apps/argocd-server condition met
partitioned roll out complete: 1 new pods have been updated...
NAME                                                READY   STATUS    RESTARTS   AGE
argocd-application-controller-0                     1/1     Running   0          83s
argocd-applicationset-controller-5f846bcd56-gtdzd   1/1     Running   0          83s
argocd-dex-server-588cf778d7-t996r                  1/1     Running   0          83s
argocd-notifications-controller-6565c6fc46-v6l7m    1/1     Running   0          83s
argocd-redis-788c64995c-h4728                       1/1     Running   0          83s
argocd-repo-server-5457977c44-fk69b                 1/1     Running   0          83s
argocd-server-8c58596c4-4hp7c                       1/1     Running   0          83s
applications.argoproj.io
applicationsets.argoproj.io
appprojects.argoproj.io
```

Версия зафиксирована в URL (`v3.6.7`), а не взята из ветки `stable`: так установка воспроизводима. `--server-side` нужен потому, что CRD Argo CD слишком велики для аннотации `last-applied-configuration`.

## Часть 1. Первый Application и ручная синхронизация

```bash
cat > app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    syncOptions: [CreateNamespace=true]
EOF
kubectl apply -f app.yaml
sleep 15                                         # Argo CD clones the repository and compares
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[*]}{.kind}/{.name} {.status}{"\n"}{end}'
kubectl -n argocd get app guestbook -o jsonpath='{.status.sync.revision}{"\n"}'
kubectl get ns learn-20                          # expect: NotFound, nothing applied yet
```

```text
application.argoproj.io/guestbook created
NAME        SYNC STATUS   HEALTH STATUS
guestbook   OutOfSync     Missing
Service/guestbook-ui OutOfSync
Deployment/guestbook-ui OutOfSync
8088f4c0d970abb09e250248cc97e35623447cb5
Error from server (NotFound): namespaces "learn-20" not found
```

Синхронизация без CLI — запись в поле `operation`. Сначала без опций:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"operation":{"sync":{}}}'
sleep 8
kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.phase}{" | "}{.status.operationState.message}{"\n"}'
```

```text
application.argoproj.io/guestbook patched
Failed | one or more objects failed to apply, reason: namespaces "learn-20" not found
```

`CreateNamespace=true` из `syncPolicy` в ручную операцию не попал: у операции свои `syncOptions`. Указываем опцию явно:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"operation":{"sync":{"syncOptions":["CreateNamespace=true"]}}}'
sleep 3
kubectl -n argocd get app guestbook
kubectl -n learn-20 rollout status deploy/guestbook-ui --timeout=300s
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.syncResult.resources[*].message}{"\n"}'
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.metadata.annotations.argocd\.argoproj\.io/tracking-id}{"\n"}'
```

```text
application.argoproj.io/guestbook patched
NAME        SYNC STATUS   HEALTH STATUS
guestbook   Synced        Progressing
Waiting for deployment "guestbook-ui" rollout to finish: 0 of 1 updated replicas are available...
deployment "guestbook-ui" successfully rolled out
NAME        SYNC STATUS   HEALTH STATUS
guestbook   Synced        Healthy
namespace/learn-20 created service/guestbook-ui created deployment.apps/guestbook-ui created
guestbook:apps/Deployment:learn-20/guestbook-ui
```

**Проверка:** `Synced` + `Healthy`; по аннотации `tracking-id` Argo CD узнаёт «свои» объекты.

## Часть 2. Дрейф и self-heal

```bash
kubectl -n learn-20 scale deploy guestbook-ui --replicas=3      # manual change: drift
sleep 20
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[?(@.status=="OutOfSync")]}{.kind}/{.name}{"\n"}{end}'
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}{"\n"}'
```

```text
deployment.apps/guestbook-ui scaled
NAME        SYNC STATUS   HEALTH STATUS
guestbook   OutOfSync     Healthy
Deployment/guestbook-ui
3
```

Автосинхронизация без `selfHeal` дрейф не исправляет: эта ревизия Git уже применена. С `selfHeal` — исправляет:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"selfHeal":false}}}}'
sleep 20
kubectl -n argocd get app guestbook --no-headers
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}{"\n"}'
kubectl -n argocd patch app guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"selfHeal":true}}}}'
for i in $(seq 1 10); do sleep 2; r=$(kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}'); echo "t=$((i*2)) replicas=$r"; [ "$r" = 1 ] && break; done
kubectl -n argocd get app guestbook --no-headers
```

```text
application.argoproj.io/guestbook patched
guestbook   OutOfSync   Healthy
3
application.argoproj.io/guestbook patched
t=2 replicas=1
guestbook   Synced   Healthy
```

Теперь ручные правки живут секунды, а удалённый объект возвращается:

```bash
kubectl -n learn-20 scale deploy guestbook-ui --replicas=5
for i in $(seq 1 10); do sleep 2; r=$(kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}'); echo "t=$((i*2)) replicas=$r"; [ "$r" = 1 ] && break; done
kubectl -n learn-20 delete svc guestbook-ui
sleep 6
kubectl -n learn-20 get svc                      # a new Service with a new ClusterIP
```

```text
deployment.apps/guestbook-ui scaled
t=2 replicas=1
service "guestbook-ui" deleted from learn-20 namespace
NAME           TYPE        CLUSTER-IP      EXTERNAL-IP   PORT(S)   AGE
guestbook-ui   ClusterIP   10.96.152.102   <none>        80/TCP    2s
```

Дрейф — это только расхождение в том, что описано в Git. Лишняя аннотация и посторонний объект его не создают:

```bash
kubectl -n learn-20 annotate deploy guestbook-ui note=manual
kubectl -n learn-20 create configmap extra --from-literal=a=1
sleep 15
kubectl -n argocd get app guestbook --no-headers
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.metadata.annotations.note}{"\n"}'
kubectl -n learn-20 get cm extra --no-headers
```

```text
deployment.apps/guestbook-ui annotated
configmap/extra created
guestbook   Synced   Healthy
manual
extra   1     15s
```

## Часть 3. Helm как источник

```bash
cat > helm-app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: helm-guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: helm-guestbook
    helm:
      parameters: [{name: replicaCount, value: "2"}]
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    automated: {prune: true, selfHeal: true}
EOF
kubectl apply -f helm-app.yaml
sleep 5
kubectl -n learn-20 rollout status deploy/helm-guestbook --timeout=300s
kubectl -n argocd get app
kubectl -n argocd get app helm-guestbook -o jsonpath='{.status.sourceType}{"\n"}'
kubectl -n learn-20 get deploy
kubectl -n learn-20 get secret -l owner=helm     # Argo CD runs helm template, no release is stored
```

```text
application.argoproj.io/helm-guestbook created
deployment "helm-guestbook" successfully rolled out
NAME             SYNC STATUS   HEALTH STATUS
guestbook        Synced        Healthy
helm-guestbook   Synced        Healthy
Helm
NAME             READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui     1/1     1            1           2m33s
helm-guestbook   2/2     2            2           4s
No resources found in learn-20 namespace.
```

Изменение `spec` приложения — новое желаемое состояние, автосинхронизация применяет его сразу:

```bash
kubectl -n argocd patch app helm-guestbook --type=json -p '[{"op":"replace","path":"/spec/source/helm/parameters/0/value","value":"3"}]'
for i in $(seq 1 15); do sleep 2; r=$(kubectl -n learn-20 get deploy helm-guestbook -o jsonpath='{.spec.replicas}'); [ "$r" = 3 ] && { echo "t=$((i*2)) replicas=$r"; break; }; done
kubectl -n argocd get app helm-guestbook -o jsonpath='{range .status.history[*]}{.id} replicaCount={.source.helm.parameters[0].value}{"\n"}{end}'
```

```text
application.argoproj.io/helm-guestbook patched
t=2 replicas=3
0 replicaCount=2
1 replicaCount=3
```

## Часть 4. Kustomize и prune

Каталог `kustomize-guestbook` добавляет префикс `kustomize-`. Сменим префикс в приложении: старые объекты пропадут из желаемого состояния.

```bash
cat > kust-app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: kust-guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: kustomize-guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    automated: {prune: false, selfHeal: true}
EOF
kubectl apply -f kust-app.yaml
sleep 10
kubectl -n argocd get app kust-guestbook -o jsonpath='{.status.sourceType} {.status.sync.status}{"\n"}'
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"spec":{"source":{"kustomize":{"namePrefix":"k2-"}}}}'
sleep 10
kubectl -n learn-20 get deploy
kubectl -n argocd get app kust-guestbook
kubectl -n argocd get app kust-guestbook -o jsonpath='{range .status.resources[?(@.requiresPruning==true)]}{.kind}/{.name} requiresPruning{"\n"}{end}'
```

```text
application.argoproj.io/kust-guestbook created
Kustomize Synced
application.argoproj.io/kust-guestbook patched
NAME                     READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui             1/1     1            1           3m13s
helm-guestbook           3/3     3            3           44s
k2-guestbook-ui          1/1     1            1           9s
kustomize-guestbook-ui   1/1     1            1           20s
NAME             SYNC STATUS   HEALTH STATUS
kust-guestbook   OutOfSync     Healthy
Service/kustomize-guestbook-ui requiresPruning
Deployment/kustomize-guestbook-ui requiresPruning
```

С `prune: false` новые объекты созданы, а старые остались и помечены `requiresPruning`. Включим `prune`:

```bash
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"prune":true}}}}'
sleep 40
kubectl -n learn-20 get deploy                   # kustomize-guestbook-ui is still here
kubectl -n argocd get app kust-guestbook -o jsonpath='{.status.sync.status} | {.status.operationState.message}{"\n"}'
```

```text
application.argoproj.io/kust-guestbook patched
NAME                     READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui             1/1     1            1           4m4s
helm-guestbook           3/3     3            3           95s
k2-guestbook-ui          1/1     1            1           60s
kustomize-guestbook-ui   1/1     1            1           71s
OutOfSync | successfully synced (all tasks run)
```

Подвох: смена политики не создаёт новой операции — эта ревизия с этим `source` уже синхронизирована. Удаляем лишнее ручной операцией с `prune`:

```bash
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"operation":{"sync":{"prune":true}}}'
sleep 6
kubectl -n learn-20 get deploy,svc
kubectl -n argocd get app kust-guestbook --no-headers
```

```text
application.argoproj.io/kust-guestbook patched
NAME                              READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/guestbook-ui      1/1     1            1           4m14s
deployment.apps/helm-guestbook    3/3     3            3           105s
deployment.apps/k2-guestbook-ui   1/1     1            1           70s

NAME                      TYPE        CLUSTER-IP      EXTERNAL-IP   PORT(S)   AGE
service/guestbook-ui      ClusterIP   10.96.152.102   <none>        80/TCP    2m17s
service/helm-guestbook    ClusterIP   10.96.206.39    <none>        80/TCP    105s
service/k2-guestbook-ui   ClusterIP   10.96.66.111    <none>        80/TCP    70s
kust-guestbook   Synced   Healthy
```

## Часть 5. Ошибки: нет каталога, нет namespace

```bash
cat > broken.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: broken, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: no-such-dir
  destination: {server: https://kubernetes.default.svc, namespace: learn-20b}
  syncPolicy:
    automated: {}
EOF
kubectl apply -f broken.yaml
sleep 10
kubectl -n argocd get app broken
kubectl -n argocd get app broken -o jsonpath='{range .status.conditions[*]}{.type}: {.message}{"\n"}{end}'
```

```text
application.argoproj.io/broken created
NAME     SYNC STATUS   HEALTH STATUS
broken   Unknown       Healthy
ComparisonError: Failed to load target state: failed to generate manifest for source 1 of 1: rpc error: code = Unknown desc = no-such-dir: app path does not exist
```

`Unknown` — Argo CD не смог построить желаемое состояние, сравнивать не с чем. Исправим путь; namespace `learn-20b` всё ещё нет, а `CreateNamespace` не задан:

```bash
kubectl -n argocd patch app broken --type=merge -p '{"spec":{"source":{"path":"guestbook"}}}'
sleep 12
kubectl -n argocd get app broken -o jsonpath='{.status.operationState.phase} | {.status.operationState.message}{"\n"}'
kubectl -n argocd get app broken -o jsonpath='{.status.operationState.operation.retry}{"\n"}'
kubectl create namespace learn-20b
sleep 40
kubectl -n argocd get app broken
kubectl -n learn-20b get deploy
```

```text
application.argoproj.io/broken patched
Running | one or more objects failed to apply, reason: namespaces "learn-20b" not found. Retrying attempt #2 at 2026-12-19T18:56:03Z.
{"limit":5}
namespace/learn-20b created
NAME     SYNC STATUS   HEALTH STATUS
broken   Synced        Healthy
NAME           READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui   1/1     1            1           21s
```

В Argo CD v3.6.7 автоматическая операция получила `retry.limit: 5` (в `spec.syncPolicy` его нет) и повторялась с паузами; очередная попытка после создания namespace прошла. Ручная операция из части 1 так не повторялась.

## Часть 6. Удаление Application

```bash
kubectl -n argocd delete app helm-guestbook      # no finalizer
sleep 5
kubectl -n learn-20 get deploy                   # helm-guestbook is still running
kubectl -n argocd patch app guestbook --type=merge -p '{"metadata":{"finalizers":["resources-finalizer.argocd.argoproj.io"]}}'
kubectl -n argocd delete app guestbook           # with the finalizer: cascade
kubectl -n learn-20 get deploy,svc
kubectl -n argocd get app
```

```text
application.argoproj.io "helm-guestbook" deleted from argocd namespace
NAME              READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui      1/1     1            1           5m50s
helm-guestbook    3/3     3            3           3m21s
k2-guestbook-ui   1/1     1            1           2m46s
Warning: metadata.finalizers: "resources-finalizer.argocd.argoproj.io": prefer a domain-qualified finalizer name including a path (/) to avoid accidental conflicts with other finalizer writers
application.argoproj.io/guestbook patched
application.argoproj.io "guestbook" deleted from argocd namespace
NAME                              READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/helm-guestbook    3/3     3            3           3m24s
deployment.apps/k2-guestbook-ui   1/1     1            1           2m49s

NAME                      TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)   AGE
service/helm-guestbook    ClusterIP   10.96.206.39   <none>        80/TCP    3m24s
service/k2-guestbook-ui   ClusterIP   10.96.66.111   <none>        80/TCP    2m49s
NAME             SYNC STATUS   HEALTH STATUS
broken           Synced        Healthy
kust-guestbook   Synced        Healthy
```

**Проверка:** без финализатора ресурсы `helm-guestbook` осиротели и продолжают работать; с финализатором `guestbook-ui` удалён вместе с приложением.

## Часть 7. CLI argocd в режиме core

Режим `--core` обращается к Kubernetes API напрямую, без входа на `argocd-server`. Он берёт namespace из текущего контекста kubectl, поэтому переключаем его на `argocd` (в конце вернём).

Установка CLI (одна из двух команд):

```bash
# Linux / WSL
curl -sSL -o argocd https://github.com/argoproj/argo-cd/releases/download/v3.6.7/argocd-linux-amd64 && chmod +x argocd && sudo mv argocd /usr/local/bin/
# Git Bash on Windows
mkdir -p ~/bin && curl -sSL -o ~/bin/argocd.exe https://github.com/argoproj/argo-cd/releases/download/v3.6.7/argocd-windows-amd64.exe
```

```bash
argocd version --client --short
kubectl config set-context --current --namespace=argocd
argocd app list --core
argocd app get kust-guestbook --core
```

```text
argocd: v3.6.7+803c55c
Context "kind-learn" modified.
NAME                   CLUSTER                         NAMESPACE  PROJECT  STATUS  HEALTH   SYNCPOLICY  CONDITIONS  REPO                                                 PATH                 TARGET
argocd/broken          https://kubernetes.default.svc  learn-20b  default  Synced  Healthy  Auto        <none>      https://github.com/argoproj/argocd-example-apps.git  guestbook            HEAD
argocd/kust-guestbook  https://kubernetes.default.svc  learn-20   default  Synced  Healthy  Auto-Prune  <none>      https://github.com/argoproj/argocd-example-apps.git  kustomize-guestbook  HEAD
Name:               argocd/kust-guestbook
...
Source:
- Repo:             https://github.com/argoproj/argocd-example-apps.git
  Target:           HEAD
  Path:             kustomize-guestbook
  Name Prefix:      k2-
Sync Policy:        Automated (Prune)
Sync Status:        Synced to HEAD (8088f4c)
Health Status:      Healthy

GROUP  KIND        NAMESPACE  NAME                    STATUS     HEALTH   HOOK  MESSAGE
apps   Deployment  learn-20   kustomize-guestbook-ui  Succeeded  Pruned         pruned
       Service     learn-20   k2-guestbook-ui         Synced     Healthy
apps   Deployment  learn-20   k2-guestbook-ui         Synced     Healthy
```

В отличие от ручной записи `operation`, `argocd app sync` берёт `syncOptions` из политики. Копия первого приложения с namespace `learn-20c`, которого нет:

```bash
sed -e 's/name: guestbook, namespace: argocd/name: cli-guestbook, namespace: argocd/' \
    -e 's/namespace: learn-20}/namespace: learn-20c}/' app.yaml > cli-app.yaml
kubectl apply -f cli-app.yaml
sleep 8
argocd app sync cli-guestbook --core | tail -5
```

```text
application.argoproj.io/cli-guestbook created

GROUP  KIND        NAMESPACE  NAME          STATUS   HEALTH   HOOK  MESSAGE
       Namespace              learn-20c     Running  Synced         namespace/learn-20c created
       Service     learn-20c  guestbook-ui  Synced   Healthy        service/guestbook-ui created
apps   Deployment  learn-20c  guestbook-ui  Synced   Healthy        deployment.apps/guestbook-ui created
```

Дрейф виден как diff (код возврата 1 — есть различия), а каждая синхронизация попадает в историю:

```bash
kubectl -n learn-20c scale deploy guestbook-ui --replicas=2
sleep 5
argocd app diff cli-guestbook --core; echo "exit=$?"
argocd app sync cli-guestbook --core > /dev/null
kubectl -n learn-20c get deploy guestbook-ui --no-headers
argocd app history cli-guestbook --core
```

```text
deployment.apps/guestbook-ui scaled

===== apps/Deployment learn-20c/guestbook-ui ======
106c106
<   replicas: 2
---
>   replicas: 1
exit=1
guestbook-ui   1/1   1     1     29s
SOURCE  https://github.com/argoproj/argocd-example-apps.git
ID      DATE                           REVISION
0       2026-12-19 22:57:30 +0400 +04  HEAD (8088f4c)
1       2026-12-19 22:57:57 +0400 +04  HEAD (8088f4c)
```

## Убрать за собой

Приложения удаляем раньше Argo CD: без контроллера финализатор на приложении не снять. Манифест установки удаляет и CRD, и ClusterRole.

```bash
kubectl -n argocd delete app --all
kubectl delete namespace learn-20 learn-20b learn-20c
kubectl delete -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/v3.6.7/manifests/install.yaml | tail -1
kubectl delete namespace argocd
kubectl config set-context --current --namespace=   # back to the default namespace
cd ~ && rm -rf /tmp/k8s20
kubectl get crd                                      # expect: No resources found
```

```text
application.argoproj.io "broken" deleted from argocd namespace
application.argoproj.io "cli-guestbook" deleted from argocd namespace
application.argoproj.io "kust-guestbook" deleted from argocd namespace
namespace "learn-20" deleted
namespace "learn-20b" deleted
namespace "learn-20c" deleted
networkpolicy.networking.k8s.io "argocd-server-network-policy" deleted from argocd namespace
namespace "argocd" deleted
Context "kind-learn" modified.
No resources found
```

Если ставили CLI, удалите его: `sudo rm /usr/local/bin/argocd` (Linux) или `rm ~/bin/argocd.exe` (Git Bash).

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Kustomize и Helm вручную: [практикум модуля 14](../14-kustomize/practice.ru.md), [практикум модуля 13](../13-helm/practice.ru.md)
- Предыдущий практикум: [CRD и операторы](../19-crd-and-operators/practice.ru.md)
