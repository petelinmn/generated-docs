---
title: "Практикум: namespace и RBAC"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 10-namespaces-and-rbac
part: 2
tags: [kubernetes, namespace, rbac, serviceaccount, role, resourcequota, limitrange, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: namespace и RBAC

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; имена подов, время и токены у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Вы работаете как администратор кластера; права других субъектов проверяются через имперсонацию (`--as`).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
mkdir -p /tmp/k8s10 && cd /tmp/k8s10    # all files below go here
kubectl auth whoami                     # who you are in this cluster
```

```text
ATTRIBUTE                                           VALUE
Username                                            kubernetes-admin
Groups                                              [kubeadm:cluster-admins system:authenticated]
Extra: authentication.kubernetes.io/credential-id   [X509SHA256=58b52afeded723a1d3aca9ba5ac02204bdeb18746dca6ea1919f6b0e78be9f34]
```

## Часть 1. Namespace

```bash
kubectl get ns
kubectl create ns learn-10a
kubectl create ns learn-10b
kubectl get ns learn-10a --show-labels        # the name label is added automatically
```

```text
NAME                 STATUS   AGE
default              Active   2d
kube-node-lease      Active   2d
kube-public          Active   2d
kube-system          Active   2d
local-path-storage   Active   2d
namespace/learn-10a created
namespace/learn-10b created
NAME        STATUS   AGE   LABELS
learn-10a   Active   0s    kubernetes.io/metadata.name=learn-10a
```

Одинаковые имена в разных namespace не конфликтуют. Искать объект по имени сразу во всех namespace нельзя, помогает фильтр по полю:

```bash
kubectl -n learn-10a create configmap cfg --from-literal=ns=a
kubectl -n learn-10b create configmap cfg --from-literal=ns=b
kubectl get cm cfg -A                                          # not allowed
kubectl get cm -A --field-selector metadata.name=cfg
```

```text
configmap/cfg created
configmap/cfg created
error: a resource cannot be retrieved by name across all namespaces
NAMESPACE   NAME   DATA   AGE
learn-10a   cfg    1      26s
learn-10b   cfg    1      0s
```

Не всё живёт в namespace:

```bash
kubectl api-resources --namespaced=false --no-headers | awk '{print $1}' | head -14 | tr '\n' ' '; echo
```

```text
componentstatuses namespaces nodes persistentvolumes mutatingwebhookconfigurations validatingadmissionpolicies validatingadmissionpolicybindings validatingwebhookconfigurations customresourcedefinitions apiservices selfsubjectreviews tokenreviews selfsubjectaccessreviews selfsubjectrulesreviews
```

Удаление namespace удаляет всё внутри и ждёт, пока завершатся поды:

```bash
kubectl -n learn-10b run tmp --image=alpine:3.22 --restart=Never -- sleep 3600
time kubectl delete ns learn-10b --wait=true      # about 10 s: sleep ignores SIGTERM
kubectl get ns learn-10b
```

```text
pod/tmp created
namespace "learn-10b" deleted

real	0m10.442s
Error from server (NotFound): namespaces "learn-10b" not found
```

## Часть 2. ServiceAccount, Role и RoleBinding

```bash
kubectl -n learn-10a get sa                            # every namespace has "default"
kubectl -n learn-10a create serviceaccount reader
cat > role.yaml <<'EOF'
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: pod-reader}
rules:
  - apiGroups: [""]
    resources: ["pods", "pods/log"]
    verbs: ["get", "list", "watch"]
EOF
kubectl -n learn-10a apply -f role.yaml
SA=system:serviceaccount:learn-10a:reader
kubectl -n learn-10a auth can-i list pods --as=$SA     # before the binding
kubectl -n learn-10a create rolebinding read-pods --role=pod-reader --serviceaccount=learn-10a:reader
kubectl -n learn-10a auth can-i list pods --as=$SA     # after the binding
```

```text
NAME      SECRETS   AGE
default   0         11s
serviceaccount/reader created
role.rbac.authorization.k8s.io/pod-reader created
no
rolebinding.rbac.authorization.k8s.io/read-pods created
yes
```

Права — ровно то, что перечислено в Role, и только в её namespace:

```bash
kubectl -n learn-10a auth can-i get pods/log --as=$SA
kubectl -n learn-10a auth can-i delete pods --as=$SA
kubectl -n learn-10a auth can-i list secrets --as=$SA
kubectl -n learn-10a auth can-i list pods -n default --as=$SA
kubectl get pods --as=$SA -n default
kubectl -n learn-10a auth can-i --list --as=$SA | head -6
```

```text
yes
no
no
no
Error from server (Forbidden): pods is forbidden: User "system:serviceaccount:learn-10a:reader" cannot list resource "pods" in API group "" in the namespace "default"
Resources                                       Non-Resource URLs                      Resource Names   Verbs
selfsubjectreviews.authentication.k8s.io        []                                     []               [create]
selfsubjectaccessreviews.authorization.k8s.io   []                                     []               [create]
selfsubjectrulesreviews.authorization.k8s.io    []                                     []               [create]
pods/log                                        []                                     []               [get list watch]
pods                                            []                                     []               [get list watch]
```

## Часть 3. Токен ServiceAccount в поде

Под `apiclient` работает под `reader` и ходит в API со своим токеном; под `noauto` отказывается от токена.

```bash
cat > apiclient.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: apiclient}
spec:
  serviceAccountName: reader
  terminationGracePeriodSeconds: 1
  containers:
    - {name: c, image: "curlimages/curl:8.17.0", command: ["sleep", "3600"]}
---
apiVersion: v1
kind: Pod
metadata: {name: noauto}
spec:
  serviceAccountName: reader
  automountServiceAccountToken: false
  terminationGracePeriodSeconds: 1
  containers:
    - {name: c, image: "alpine:3.22", command: ["sleep", "3600"]}
EOF
kubectl -n learn-10a apply -f apiclient.yaml
kubectl -n learn-10a wait --for=condition=Ready pod/apiclient pod/noauto --timeout=90s
MSYS_NO_PATHCONV=1 kubectl -n learn-10a exec apiclient -- ls /var/run/secrets/kubernetes.io/serviceaccount
MSYS_NO_PATHCONV=1 kubectl -n learn-10a exec noauto -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
pod/apiclient created
pod/noauto created
pod/apiclient condition met
pod/noauto condition met
ca.crt
namespace
token
ls: /var/run/secrets/kubernetes.io/serviceaccount: No such file or directory
command terminated with exit code 1
```

Три запроса к API изнутри пода с его токеном (скрипт передаётся в `sh` через stdin):

```bash
cat > call.sh <<'EOF'
D=/var/run/secrets/kubernetes.io/serviceaccount
for p in /api/v1/namespaces/learn-10a/pods /api/v1/namespaces/default/pods /api/v1/namespaces/learn-10a/secrets; do
  code=$(curl -s -o /dev/null -w '%{http_code}' --cacert $D/ca.crt -H "Authorization: Bearer $(cat $D/token)" https://kubernetes.default.svc$p)
  echo "$code $p"
done
EOF
kubectl -n learn-10a exec -i apiclient -- sh < call.sh
```

```text
200 /api/v1/namespaces/learn-10a/pods
403 /api/v1/namespaces/default/pods
403 /api/v1/namespaces/learn-10a/secrets
```

Что внутри токена (вторая часть JWT в base64url):

```bash
T=$(MSYS_NO_PATHCONV=1 kubectl -n learn-10a exec apiclient -- cat /var/run/secrets/kubernetes.io/serviceaccount/token)
p=$(echo "$T" | cut -d. -f2 | tr '_-' '/+'); while [ $(( ${#p} % 4 )) -ne 0 ]; do p="$p="; done
echo "$p" | base64 -d; echo
kubectl -n learn-10a get secrets        # no Secret holds this token
```

```text
{"aud":["https://kubernetes.default.svc.cluster.local"],"exp":1829236797,"iat":1797700797,"iss":"https://kubernetes.default.svc.cluster.local","jti":"a5276103-e821-4e38-a390-6347cd99ba76","kubernetes.io":{"namespace":"learn-10a","node":{"name":"learn-control-plane","uid":"4ac3b960-3f65-4f14-b642-f846f85b6a5e"},"pod":{"name":"apiclient","uid":"ca817dde-3bb6-4608-ad5f-600093c6e125"},"serviceaccount":{"name":"reader","uid":"766d08f3-274f-4d0f-8b95-5c1c9a7faa24"},"warnafter":1797704404},"nbf":1797700797,"sub":"system:serviceaccount:learn-10a:reader"}
No resources found in learn-10a namespace.
```

Токен привязан к поду и ноде. Короткоживущий токен для внешнего клиента:

```bash
T2=$(kubectl -n learn-10a create token reader --duration=10m)
p=$(echo "$T2" | cut -d. -f2 | tr '_-' '/+'); while [ $(( ${#p} % 4 )) -ne 0 ]; do p="$p="; done
echo "$p" | base64 -d | grep -o '"exp":[0-9]*\|"iat":[0-9]*' | tr '\n' ' '; echo     # exp - iat = 600
kubectl -n learn-10a delete pod apiclient noauto --now
```

```text
"exp":1797701400 "iat":1797700800
```

## Часть 4. ResourceQuota и LimitRange

```bash
cat > quota.yaml <<'EOF'
apiVersion: v1
kind: ResourceQuota
metadata: {name: compute}
spec:
  hard:
    pods: "3"
    requests.cpu: 500m
    requests.memory: 256Mi
    limits.cpu: "1"
    limits.memory: 512Mi
    configmaps: "5"
EOF
kubectl -n learn-10a apply -f quota.yaml
kubectl -n learn-10a describe quota compute
kubectl -n learn-10a run nolimits --image=alpine:3.22 --restart=Never -- sleep 3600   # rejected
```

```text
resourcequota/compute created
Name:            compute
Namespace:       learn-10a
Resource         Used  Hard
--------         ----  ----
configmaps       2     5
limits.cpu       0     1
limits.memory    0     512Mi
pods             0     3
requests.cpu     0     500m
requests.memory  0     256Mi
Error from server (Forbidden): pods "nolimits" is forbidden: failed quota: compute: must specify limits.cpu for: nolimits; limits.memory for: nolimits; requests.cpu for: nolimits; requests.memory for: nolimits
```

Квота на CPU и память требует, чтобы у каждого пода они были заданы. LimitRange подставит значения по умолчанию:

```bash
cat > limits.yaml <<'EOF'
apiVersion: v1
kind: LimitRange
metadata: {name: defaults}
spec:
  limits:
    - type: Container
      default: {cpu: 200m, memory: 128Mi}
      defaultRequest: {cpu: 100m, memory: 64Mi}
      max: {cpu: 400m, memory: 200Mi}
      min: {cpu: 50m, memory: 32Mi}
EOF
kubectl -n learn-10a apply -f limits.yaml
kubectl -n learn-10a run p1 --image=alpine:3.22 --restart=Never -- sleep 3600
kubectl -n learn-10a get pod p1 -o jsonpath='{.spec.containers[0].resources}{"\n"}'
kubectl -n learn-10a wait --for=condition=Ready pod/p1 --timeout=60s
kubectl -n learn-10a get pod p1 -o jsonpath='qos={.status.qosClass}{"\n"}'
```

```text
limitrange/defaults created
pod/p1 created
{"limits":{"cpu":"200m","memory":"128Mi"},"requests":{"cpu":"100m","memory":"64Mi"}}
pod/p1 condition met
qos=Burstable
```

Граница `max` и исчерпание квоты:

```bash
cat > toobig.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: toobig}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      resources: {limits: {cpu: "1"}}
EOF
kubectl -n learn-10a apply -f toobig.yaml
kubectl -n learn-10a run q1 --image=alpine:3.22 --restart=Never -- sleep 3600
kubectl -n learn-10a run q2 --image=alpine:3.22 --restart=Never -- sleep 3600
kubectl -n learn-10a run q3 --image=alpine:3.22 --restart=Never -- sleep 3600     # the fourth pod
kubectl -n learn-10a describe quota compute | tail -8
```

```text
Error from server (Forbidden): error when creating "toobig.yaml": pods "toobig" is forbidden: maximum cpu usage per Container is 400m, but limit is 1
pod/q1 created
pod/q2 created
Error from server (Forbidden): pods "q3" is forbidden: exceeded quota: compute, requested: pods=1, used: pods=3, limited: pods=3
Resource         Used   Hard
--------         ----   ----
configmaps       2      5
limits.cpu       600m   1
limits.memory    384Mi  512Mi
pods             3      3
requests.cpu     300m   500m
requests.memory  192Mi  256Mi
```

Deployment, упёршийся в квоту, не падает, а молча недобирает реплики:

```bash
kubectl -n learn-10a delete pod q1 q2 --now
kubectl -n learn-10a create deployment dep --image=alpine:3.22 --replicas=4 -- sleep 3600
sleep 10
kubectl -n learn-10a get deploy dep
kubectl -n learn-10a get deploy dep -o jsonpath='{range .status.conditions[*]}{.type}={.status} ({.reason}): {.message}{"\n"}{end}'
```

```text
deployment.apps/dep created
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
dep    2/4     2            2           10s
Available=False (MinimumReplicasUnavailable): Deployment does not have minimum availability.
ReplicaFailure=True (FailedCreate): pods "dep-6cf569f-fn5tj" is forbidden: exceeded quota: compute, requested: pods=1, used: pods=3, limited: pods=3
Progressing=True (ReplicaSetUpdated): ReplicaSet "dep-6cf569f" is progressing.
```

**Проверка:** причину видно только в условии `ReplicaFailure` (и в событиях `FailedCreate`), сам Deployment ошибкой не завершается.

```bash
kubectl -n learn-10a delete deploy dep
kubectl -n learn-10a delete pod p1 --now
```

## Часть 5. ClusterRole и привязки

```bash
kubectl auth can-i list nodes --as=$SA
kubectl create clusterrole node-reader --verb=get,list --resource=nodes
kubectl create clusterrolebinding reader-nodes --clusterrole=node-reader --serviceaccount=learn-10a:reader
kubectl auth can-i list nodes --as=$SA
```

```text
Warning: resource 'nodes' is not namespace scoped

no
clusterrole.rbac.authorization.k8s.io/node-reader created
clusterrolebinding.rbac.authorization.k8s.io/reader-nodes created
Warning: resource 'nodes' is not namespace scoped

yes
```

Встроенная ClusterRole `view` через RoleBinding действует только в namespace привязки, и секретов в ней нет:

```bash
kubectl -n learn-10a create rolebinding view-here --clusterrole=view --serviceaccount=learn-10a:reader
kubectl -n learn-10a auth can-i list deployments --as=$SA
kubectl -n default auth can-i list deployments --as=$SA
kubectl -n learn-10a auth can-i get secrets --as=$SA
kubectl get clusterrole cluster-admin -o jsonpath='{.rules}{"\n"}'
kubectl get clusterrole view -o jsonpath='{.aggregationRule}{"\n"}'          # view is assembled from labels
kubectl get clusterrolebinding -o jsonpath='{range .items[?(@.roleRef.name=="cluster-admin")]}{.metadata.name}: {.subjects[*].name}{"\n"}{end}'
```

```text
rolebinding.rbac.authorization.k8s.io/view-here created
yes
no
no
[{"apiGroups":["*"],"resources":["*"],"verbs":["*"]},{"nonResourceURLs":["*"],"verbs":["*"]}]
{"clusterRoleSelectors":[{"matchLabels":{"rbac.authorization.k8s.io/aggregate-to-view":"true"}}]}
cluster-admin: system:masters
kubeadm:cluster-admins: kubeadm:cluster-admins
```

## Часть 6. Группы и имперсонация

```bash
kubectl -n learn-10a auth can-i list pods --as=jane --as-group=devs
kubectl -n learn-10a create rolebinding devs-view --clusterrole=view --group=devs
kubectl -n learn-10a auth can-i list pods --as=jane --as-group=devs
kubectl -n learn-10a auth can-i list pods --as=jane                      # without the group
kubectl -n learn-10a auth can-i list pods --as=no-such-user-at-all        # --as does not check existence
```

```text
no
rolebinding.rbac.authorization.k8s.io/devs-view created
yes
no
no
```

Пользователей в Kubernetes нет как объектов: `--as` принимает любое имя, а права даёт только привязка. Права можно выдать даже на ресурс, которого не существует:

```bash
cat > ghost.yaml <<'EOF'
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: ghost}
rules:
  - {apiGroups: ["example.com"], resources: ["foobars"], verbs: ["get"]}
EOF
kubectl -n learn-10a apply -f ghost.yaml
```

```text
role.rbac.authorization.k8s.io/ghost created
```

## Часть 7. Защита от повышения прав и опасные права

`rbadmin` может создавать RoleBinding, но выдать роль `edit`, которой у него нет, не может:

```bash
kubectl -n learn-10a create serviceaccount rbadmin
kubectl -n learn-10a create role rb-manager --verb=create,get,list --resource=rolebindings.rbac.authorization.k8s.io
kubectl -n learn-10a create rolebinding rbadmin-rb --role=rb-manager --serviceaccount=learn-10a:rbadmin
kubectl -n learn-10a create rolebinding evil --clusterrole=edit --serviceaccount=learn-10a:rbadmin \
  --as=system:serviceaccount:learn-10a:rbadmin 2>&1 | head -2
```

```text
serviceaccount/rbadmin created
role.rbac.authorization.k8s.io/rb-manager created
rolebinding.rbac.authorization.k8s.io/rbadmin-rb created
error: failed to create rolebinding: rolebindings.rbac.authorization.k8s.io "evil" is forbidden: user "system:serviceaccount:learn-10a:rbadmin" (groups=["system:serviceaccounts" "system:serviceaccounts:learn-10a" "system:authenticated"]) is attempting to grant RBAC permissions not currently held:
{APIGroups:[""], Resources:["bindings"], Verbs:["get" "list" "watch"]}
```

Право `create pods` без права читать Secret всё равно даёт к ним доступ: под может смонтировать любой Secret своего namespace.

```bash
kubectl -n learn-10a create secret generic db --from-literal=password='S3cr3t!'
kubectl -n learn-10a create serviceaccount podmaker
kubectl -n learn-10a create role pod-creator --verb=create --resource=pods
kubectl -n learn-10a create rolebinding podmaker-rb --role=pod-creator --serviceaccount=learn-10a:podmaker
kubectl -n learn-10a auth can-i get secrets --as=system:serviceaccount:learn-10a:podmaker
cat > steal.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: steal}
spec:
  restartPolicy: Never
  containers:
    - name: c
      image: alpine:3.22
      command: ["cat", "/s/password"]
      resources: {limits: {cpu: 100m, memory: 64Mi}}
      volumeMounts: [{name: s, mountPath: /s}]
  volumes:
    - name: s
      secret: {secretName: db}
EOF
kubectl -n learn-10a create -f steal.yaml --as=system:serviceaccount:learn-10a:podmaker   # create, not apply: apply needs get
sleep 10
kubectl -n learn-10a logs steal; echo
```

```text
secret/db created
serviceaccount/podmaker created
role.rbac.authorization.k8s.io/pod-creator created
rolebinding.rbac.authorization.k8s.io/podmaker-rb created
no
pod/steal created
S3cr3t!
```

**Проверка:** `podmaker` не может читать Secret, но его под прочитал пароль. Право создавать поды — фактически право на все секреты, ServiceAccount и ноды, доступные поду.

## Убрать за собой

```bash
kubectl delete ns learn-10a                         # Roles, RoleBindings, SAs and pods inside
kubectl delete clusterrolebinding reader-nodes      # cluster-wide objects go separately
kubectl delete clusterrole node-reader
cd ~ && rm -rf /tmp/k8s10
kubectl get ns learn-10a                            # expect: NotFound
```

```text
namespace "learn-10a" deleted
clusterrolebinding.rbac.authorization.k8s.io "reader-nodes" deleted
clusterrole.rbac.authorization.k8s.io "node-reader" deleted
Error from server (NotFound): namespaces "learn-10a" not found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [Ingress и Gateway API](../09-ingress-and-gateway-api/practice.ru.md)
