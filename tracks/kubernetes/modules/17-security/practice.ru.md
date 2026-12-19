---
title: "Практикум: безопасность"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 17-security
part: 3
tags: [kubernetes, networkpolicy, security-context, pod-security-admission, validating-admission-policy, practice]
versions: "kind v0.30 (kindnet), Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: безопасность

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; UID подов и хеши ReplicaSet у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md). Сетевой плагин kind (kindnet) исполняет NetworkPolicy. Команды с путями внутри контейнера начинаются с `MSYS_NO_PATHCONV=1`.

```bash
kubectl config use-context kind-learn        # work with the learn cluster, not another one
kubectl create namespace learn-17            # server and clients
kubectl create namespace learn-17-other      # a client from another namespace
kubectl label ns learn-17-other team=other
mkdir -p /tmp/k8s17 && cd /tmp/k8s17         # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-17 created
namespace/learn-17-other created
namespace/learn-17-other labeled
```

## Часть 1. Сервер, клиенты и проверка доступа

```bash
cat > net.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: server, namespace: learn-17, labels: {app: server}}
spec:
  containers: [{name: c, image: nginx:1.29}]
---
apiVersion: v1
kind: Service
metadata: {name: server, namespace: learn-17}
spec:
  selector: {app: server}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Pod
metadata: {name: client-ok, namespace: learn-17, labels: {role: frontend}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: client-bad, namespace: learn-17, labels: {role: other}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: outsider, namespace: learn-17-other, labels: {role: frontend}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
EOF
kubectl apply -f net.yaml
kubectl -n learn-17 wait --for=condition=Ready pod --all --timeout=90s
kubectl -n learn-17-other wait --for=condition=Ready pod/outsider --timeout=90s
```

Функции проверки живут только в этом терминале: `wget` с таймаутом 3 секунды до Service `server`.

```bash
check() {  # usage: check <namespace> <pod>
  if kubectl -n "$1" exec "$2" -- wget -q -T 3 -O /dev/null http://server.learn-17.svc 2>/dev/null
  then echo "$2 -> OK"; else echo "$2 -> BLOCKED"; fi
}
checkall() { check learn-17 client-ok; check learn-17 client-bad; check learn-17-other outsider; }
checkall
```

```text
client-ok -> OK
client-bad -> OK
outsider -> OK
```

**Проверка:** без политик сеть открыта для всех.

## Часть 2. default deny и разрешающая политика

```bash
cat > deny.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: default-deny-ingress}
spec:
  podSelector: {}
  policyTypes: [Ingress]
EOF
kubectl -n learn-17 apply -f deny.yaml
sleep 3
checkall
```

```text
networkpolicy.networking.k8s.io/default-deny-ingress created
client-ok -> BLOCKED
client-bad -> BLOCKED
outsider -> BLOCKED
```

```bash
cat > allow.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: allow-frontend}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - podSelector: {matchLabels: {role: frontend}}
    ports: [{protocol: TCP, port: 80}]
EOF
kubectl -n learn-17 apply -f allow.yaml
sleep 3
checkall
kubectl -n learn-17 delete networkpolicy allow-frontend
```

```text
networkpolicy.networking.k8s.io/allow-frontend created
client-ok -> OK
client-bad -> BLOCKED
outsider -> BLOCKED
networkpolicy.networking.k8s.io "allow-frontend" deleted from learn-17 namespace
```

**Проверка:** политики складываются: `default-deny` осталась, но `allow-frontend` открыла путь для `role=frontend` из своего namespace.

## Часть 3. «И» против «ИЛИ» в from

Один элемент с двумя селекторами:

```bash
cat > and.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: from-and}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - namespaceSelector: {matchLabels: {team: other}}
      podSelector: {matchLabels: {role: frontend}}
EOF
kubectl -n learn-17 apply -f and.yaml
sleep 3
echo "== AND"; checkall
kubectl -n learn-17 delete networkpolicy from-and
```

```text
networkpolicy.networking.k8s.io/from-and created
== AND
client-ok -> BLOCKED
client-bad -> BLOCKED
outsider -> OK
networkpolicy.networking.k8s.io "from-and" deleted from learn-17 namespace
```

Два элемента (лишний `-` перед `podSelector`):

```bash
cat > or.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: from-or}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - namespaceSelector: {matchLabels: {team: other}}
    - podSelector: {matchLabels: {role: frontend}}
EOF
kubectl -n learn-17 apply -f or.yaml
sleep 3
echo "== OR"; checkall
```

```text
networkpolicy.networking.k8s.io/from-or created
== OR
client-ok -> OK
client-bad -> BLOCKED
outsider -> OK
```

**Проверка:** с «И» прошёл только `outsider` (оба условия), с «ИЛИ» — ещё и `client-ok`.

## Часть 4. Egress и DNS

```bash
cat > egress-deny.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: client-egress}
spec:
  podSelector: {matchLabels: {role: frontend}}
  policyTypes: [Egress]
EOF
kubectl -n learn-17 apply -f egress-deny.yaml
sleep 3
check learn-17 client-ok
kubectl -n learn-17 exec client-ok -- nslookup server.learn-17.svc.cluster.local
```

```text
networkpolicy.networking.k8s.io/client-egress created
client-ok -> BLOCKED
;; connection timed out; no servers could be reached

command terminated with exit code 1
```

Исходящий трафик закрыт целиком, включая DNS. Разрешаем CoreDNS и сервер (та же политика, новая версия):

```bash
cat > egress-allow.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: client-egress}
spec:
  podSelector: {matchLabels: {role: frontend}}
  policyTypes: [Egress]
  egress:
  - to:
    - namespaceSelector: {matchLabels: {kubernetes.io/metadata.name: kube-system}}
      podSelector: {matchLabels: {k8s-app: kube-dns}}
    ports: [{protocol: UDP, port: 53}, {protocol: TCP, port: 53}]
  - to:
    - podSelector: {matchLabels: {app: server}}
    ports: [{protocol: TCP, port: 80}]
EOF
kubectl -n learn-17 apply -f egress-allow.yaml
sleep 3
check learn-17 client-ok
kubectl -n learn-17 delete networkpolicy --all   # back to an open network
```

```text
networkpolicy.networking.k8s.io/client-egress configured
client-ok -> OK
networkpolicy.networking.k8s.io "client-egress" deleted from learn-17 namespace
networkpolicy.networking.k8s.io "default-deny-ingress" deleted from learn-17 namespace
networkpolicy.networking.k8s.io "from-or" deleted from learn-17 namespace
```

## Часть 5. securityContext

Контейнер по умолчанию:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec client-ok -- sh -c 'id; grep -E "CapEff|Seccomp:" /proc/1/status; touch /x && echo rootfs-writable'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec client-ok -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
uid=0(root) gid=0(root) groups=0(root),10(wheel)
CapEff:	00000000a80425fb
Seccomp:	2
rootfs-writable
ca.crt
namespace
token
```

Усиленный под (и без токена ServiceAccount):

```bash
cat > secure.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: secure}
spec:
  automountServiceAccountToken: false
  securityContext:
    runAsNonRoot: true
    runAsUser: 10001
    runAsGroup: 10001
    fsGroup: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:
      allowPrivilegeEscalation: false
      readOnlyRootFilesystem: true
      capabilities: {drop: [ALL]}
    volumeMounts: [{name: tmp, mountPath: /tmp}]
  volumes: [{name: tmp, emptyDir: {}}]
EOF
kubectl -n learn-17 apply -f secure.yaml
kubectl -n learn-17 wait --for=condition=Ready pod/secure --timeout=60s
kubectl -n learn-17 exec secure -- id
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- sh -c 'touch /x; touch /tmp/ok && echo tmp-writable'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- sh -c 'grep -E "CapEff|NoNewPrivs|Seccomp:" /proc/1/status'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
pod/secure created
pod/secure condition met
uid=10001 gid=10001 groups=10001
touch: /x: Read-only file system
tmp-writable
CapEff:	0000000000000000
NoNewPrivs:	1
Seccomp:	2
ls: /var/run/secrets/kubernetes.io/serviceaccount: No such file or directory
command terminated with exit code 1
```

`runAsNonRoot` у образа, который запускается от root, и замена capabilities:

```bash
cat > nonroot.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: nonroot-fail}
spec:
  containers:
  - name: c
    image: nginx:1.29
    securityContext: {runAsNonRoot: true}
EOF
cat > caps.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: capsdemo}
spec:
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:
      capabilities: {drop: [NET_RAW], add: [NET_ADMIN]}
EOF
kubectl -n learn-17 apply -f nonroot.yaml -f caps.yaml
kubectl -n learn-17 wait --for=condition=Ready pod/capsdemo --timeout=60s
kubectl -n learn-17 get pod nonroot-fail
kubectl -n learn-17 describe pod nonroot-fail | grep 'Error:'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec capsdemo -- sh -c 'grep CapEff /proc/1/status; ping -c1 -W1 127.0.0.1'
kubectl -n learn-17 exec client-ok -- ping -c1 -W1 127.0.0.1 | head -2
```

```text
pod/nonroot-fail created
pod/capsdemo created
pod/capsdemo condition met
NAME           READY   STATUS                       RESTARTS   AGE
nonroot-fail   0/1     CreateContainerConfigError   0          2s
  Warning  Failed     1s (x2 over 2s)  kubelet            Error: container has runAsNonRoot and image will run as root (pod: "nonroot-fail_learn-17(e67b0889-...)", container: c)
CapEff:	00000000a80415fb
PING 127.0.0.1 (127.0.0.1): 56 data bytes
ping: permission denied (are you root?)
command terminated with exit code 1
PING 127.0.0.1 (127.0.0.1): 56 data bytes
64 bytes from 127.0.0.1: seq=0 ttl=64 time=0.040 ms
```

**Проверка:** у `secure` ноль capabilities и корень только для чтения; без `NET_RAW` не работает `ping`, а `NET_ADMIN` добавил бит в `CapEff`.

## Часть 6. Pod Security Admission

```bash
kubectl create namespace learn-17-psa
kubectl label ns learn-17-psa \
  pod-security.kubernetes.io/enforce=baseline \
  pod-security.kubernetes.io/warn=restricted \
  pod-security.kubernetes.io/audit=restricted
kubectl -n learn-17-psa run priv --image=nginx:1.29 \
  --overrides='{"spec":{"containers":[{"name":"priv","image":"nginx:1.29","securityContext":{"privileged":true}}]}}'
kubectl -n learn-17-psa run hostnet --image=nginx:1.29 --overrides='{"spec":{"hostNetwork":true}}'
kubectl -n learn-17-psa apply -f caps.yaml       # NET_ADMIN is not allowed by baseline
kubectl -n learn-17-psa run plain --image=nginx:1.29
kubectl -n learn-17-psa apply -f secure.yaml     # meets restricted: no warning
```

```text
namespace/learn-17-psa created
namespace/learn-17-psa labeled
Error from server (Forbidden): pods "priv" is forbidden: violates PodSecurity "baseline:latest": privileged (container "priv" must not set securityContext.privileged=true)
Error from server (Forbidden): pods "hostnet" is forbidden: violates PodSecurity "baseline:latest": host namespaces (hostNetwork=true)
Error from server (Forbidden): error when creating "caps.yaml": pods "capsdemo" is forbidden: violates PodSecurity "baseline:latest": non-default capabilities (container "c" must not include "NET_ADMIN" in securityContext.capabilities.add)
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "plain" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "plain" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "plain" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "plain" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
pod/plain created
pod/secure created
```

Deployment и ужесточение `enforce` до `restricted`:

```bash
kubectl -n learn-17-psa create deployment dep --image=nginx:1.29
kubectl -n learn-17-psa rollout status deploy/dep --timeout=60s
kubectl label ns learn-17-psa pod-security.kubernetes.io/enforce=restricted --overwrite
kubectl -n learn-17-psa rollout restart deploy/dep
sleep 5
kubectl -n learn-17-psa get rs
kubectl -n learn-17-psa get events --field-selector reason=FailedCreate -o custom-columns=MSG:.message | head -2 | cut -c1-160
kubectl -n learn-17-psa get deploy dep -o jsonpath='{range .status.conditions[*]}{.type}={.status} {end}{"\n"}'
```

```text
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "nginx" ...)
deployment.apps/dep created
deployment "dep" successfully rolled out
Warning: existing pods in namespace "learn-17-psa" violate the new PodSecurity enforce level "restricted:latest"
Warning: dep-78f6c69b9c-vzj8f (and 1 other pod): allowPrivilegeEscalation != false, unrestricted capabilities, runAsNonRoot != true, seccompProfile
namespace/learn-17-psa labeled
Warning: would violate PodSecurity "restricted:latest": ...
deployment.apps/dep restarted
NAME             DESIRED   CURRENT   READY   AGE
dep-69cf96f7fb   1         0         0       6s
dep-78f6c69b9c   1         1         1       22s
MSG
Error creating: pods "dep-69cf96f7fb-6bhng" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "nginx" must se
Available=True Progressing=True ReplicaFailure=True
```

Проверить ужесточение заранее, ничего не меняя:

```bash
kubectl label --dry-run=server --overwrite ns learn-17 pod-security.kubernetes.io/enforce=restricted
kubectl get ns learn-17 --show-labels           # the label was not set
```

```text
Warning: existing pods in namespace "learn-17" violate the new PodSecurity enforce level "restricted:latest"
Warning: capsdemo (and 3 other pods): allowPrivilegeEscalation != false, unrestricted capabilities, runAsNonRoot != true, seccompProfile
Warning: nonroot-fail: allowPrivilegeEscalation != false, unrestricted capabilities, seccompProfile
namespace/learn-17 labeled (server dry run)
NAME       STATUS   AGE     LABELS
learn-17   Active   2m16s   kubernetes.io/metadata.name=learn-17
```

**Проверка:** `enforce` отказывает подам, а не контроллерам: Deployment и новый ReplicaSet созданы, но подов у него нет (`ReplicaFailure=True`).

## Часть 7. ValidatingAdmissionPolicy

Политика и привязка — объекты уровня кластера; привязка ограничивает действие namespace `learn-17`.

```bash
cat > vap.yaml <<'EOF'
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata: {name: no-latest-17}
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
    - apiGroups: [""]
      apiVersions: ["v1"]
      operations: ["CREATE","UPDATE"]
      resources: ["pods"]
  validations:
  - expression: "object.spec.containers.all(c, !c.image.endsWith(':latest'))"
    message: "image tag :latest is not allowed"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata: {name: no-latest-17}
spec:
  policyName: no-latest-17
  validationActions: [Deny]
  matchResources:
    namespaceSelector: {matchLabels: {kubernetes.io/metadata.name: learn-17}}
EOF
kubectl apply -f vap.yaml
sleep 3
kubectl -n learn-17 run lat --image=nginx:latest          # expect: denied
kubectl -n learn-17 run notlat --image=nginx:1.29
kubectl -n learn-17-other run lat --image=nginx:latest    # another namespace: allowed
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/no-latest-17 created
validatingadmissionpolicybinding.admissionregistration.k8s.io/no-latest-17 created
The pods "lat" is invalid: : ValidatingAdmissionPolicy 'no-latest-17' with binding 'no-latest-17' denied request: image tag :latest is not allowed
pod/notlat created
pod/lat created
```

## Убрать за собой

```bash
kubectl delete -f vap.yaml                       # cluster-scoped: remove explicitly
kubectl delete namespace learn-17 learn-17-other learn-17-psa
cd ~ && rm -rf /tmp/k8s17
kubectl get ns | grep learn-17                   # expect: nothing
kubectl get validatingadmissionpolicy            # expect: No resources found
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io "no-latest-17" deleted
validatingadmissionpolicybinding.admissionregistration.k8s.io "no-latest-17" deleted
namespace "learn-17" deleted
namespace "learn-17-other" deleted
namespace "learn-17-psa" deleted
No resources found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [логи, события и метрики](../16-observability/practice.ru.md)
