---
title: "Практикум: 08 · Права и безопасность"
lang: ru
track: kubernetes-operators
kind: module
doc: practice
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: 08 · Права и безопасность

🌐 **Русский** · [English](practice.en.md)

Учётная запись оператора получает минимальные права, каждое проверяется, а небезопасный Pod отклоняется.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума Kubernetes](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.ru.md).

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op8
kubectl config set-context --current --namespace=learn-op8
kubectl create serviceaccount operator
```

```text
Switched to context "kind-learn".
namespace/learn-op8 created
Context "kind-learn" modified.
serviceaccount/operator created
```

## Часть 1. Права по списку

```bash
cat > role.yaml <<'EOT'
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: operator}
rules:
  - {apiGroups: [apps], resources: [deployments], verbs: [get, list, watch, create, update]}
  - {apiGroups: [""], resources: [configmaps], resourceNames: [settings], verbs: [get]}
EOT
kubectl apply -f role.yaml
kubectl create rolebinding operator --role=operator --serviceaccount=learn-op8:operator
check() { printf '%-36s %s\n' "$*" "$(kubectl auth can-i "$@" --as=system:serviceaccount:learn-op8:operator 2>/dev/null)"; }
check create deployments.apps
check delete deployments.apps
check get secrets
check get configmaps/settings
check list configmaps
check create deployments.apps -n default
```

```text
role.rbac.authorization.k8s.io/operator created
rolebinding.rbac.authorization.k8s.io/operator created
create deployments.apps              yes
delete deployments.apps              no
get secrets                          no
get configmaps/settings              yes
list configmaps                      no
create deployments.apps -n default   no
```

**Проверка:** разрешено только перечисленное и только в своём пространстве имён.

## Часть 2. Настоящий запрос

```bash
kubectl create configmap settings --from-literal=a=1
AS=--as=system:serviceaccount:learn-op8:operator
kubectl get configmap settings $AS -o jsonpath='{.data}{"\n"}'
kubectl get secrets $AS 2>&1 | head -1
```

```text
configmap/settings created
{"a":"1"}
Error from server (Forbidden): secrets is forbidden: User "system:serviceaccount:learn-op8:operator" cannot list resource "secrets" in API group "" in the names…
```

Текст ошибки называет действие и ресурс: их и добавляют в роль.

## Часть 3. Нельзя выдать больше, чем имеешь

```bash
kubectl create role rbac-admin --verb=create,get --resource=roles.rbac.authorization.k8s.io
kubectl create rolebinding rbac-admin --role=rbac-admin --serviceaccount=learn-op8:operator
kubectl create role sneaky --verb=get --resource=secrets $AS 2>&1 | grep -oE 'attempting to grant.*'
```

```text
role.rbac.authorization.k8s.io/rbac-admin created
rolebinding.rbac.authorization.k8s.io/rbac-admin created
attempting to grant RBAC permissions not currently held:
```

**Проверка:** право создавать роли не позволяет выдать себе доступ к секретам.

## Часть 4. Обходной путь

```bash
kubectl create secret generic db --from-literal=password=learn-secret
cat > reader.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: reader}
spec:
  selector: {matchLabels: {app: reader}}
  template:
    metadata: {labels: {app: reader}}
    spec:
      containers:
        - name: c
          image: nginx:1.29
          command: [sh, -c, 'echo "got $PASSWORD"; sleep 3600']
          env: [{name: PASSWORD, valueFrom: {secretKeyRef: {name: db, key: password}}}]
EOT
kubectl apply -f reader.yaml $AS
kubectl rollout status deployment/reader | tail -1; kubectl logs deployment/reader
```

```text
secret/db created
deployment.apps/reader created
deployment "reader" successfully rolled out
got learn-secret
```

**Проверка:** права читать секреты нет, но тот, кто создаёт Pod, может подключить к нему любой секрет пространства имён. Поэтому секреты разных команд хранят в разных пространствах.

## Часть 5. Контейнер без root

```bash
kubectl label namespace learn-op8 pod-security.kubernetes.io/enforce=restricted 2>&1 | grep labeled
kubectl run plain --image=nginx:1.29 2>&1 | grep -oE 'violates PodSecurity "[^"]*"'
cat > safe.yaml <<'EOT'
apiVersion: v1
kind: Pod
metadata: {name: safe}
spec:
  serviceAccountName: operator
  securityContext: {runAsNonRoot: true, runAsUser: 10001, seccompProfile: {type: RuntimeDefault}}
  containers:
    - name: manager
      image: nginx:1.29
      command: [sh, -c, 'id -u; touch /x; sleep 3600']
      securityContext: {allowPrivilegeEscalation: false, readOnlyRootFilesystem: true, capabilities: {drop: [ALL]}}
EOT
kubectl apply -f safe.yaml; kubectl wait --for=condition=Ready pod/safe --timeout=60s; kubectl logs safe
```

```text
namespace/learn-op8 labeled
violates PodSecurity "restricted:latest"
pod/safe created
pod/safe condition met
10001
touch: cannot touch '/x': Read-only file system
```

**Проверка:** Pod без ограничений отклонён. Разрешённый работает под номером 10001 и не может писать в свою файловую систему.

## Часть 6. Токен

```bash
kubectl create token operator --duration=10m | cut -d. -f2 | tr '_-' '/+' | base64 -d 2>/dev/null | grep -oE '"(sub|aud)":[^,]*'
MSYS_NO_PATHCONV=1 kubectl exec safe -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
"aud":["https://kubernetes.default.svc.cluster.local"]
"sub":"system:serviceaccount:learn-op8:operator"}
ca.crt
namespace
token
```

Если программе не нужен API кластера, токен отключают: `automountServiceAccountToken: false`.

## Убрать за собой

```bash
rm role.yaml reader.yaml safe.yaml
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op8
```

```text
Context "kind-learn" modified.
namespace "learn-op8" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
