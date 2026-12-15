---
title: "Безопасность Kubernetes: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Безопасность Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Kubernetes: пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md), [безопасность контейнеров](../05-container-security/basics.ru.md) · **Время:** ~3 ч

Манифесты проверены kubeconform 0.8.0 (схемы), модель проверки — Python 3.14 с PyYAML. Вывод скопирован из запуска.

## RBAC и ServiceAccount

RBAC связывает **субъект** (пользователь, группа, ServiceAccount) с **ролью** (набор разрешённых глаголов на ресурсах) через привязку. Роль в пространстве имён — `Role`, на весь кластер — `ClusterRole`. Выдавайте минимум. Приложению — своя ServiceAccount и, если API ему не нужен, без токена (`automountServiceAccountToken: false`).

```yaml
apiVersion: v1
kind: ServiceAccount
metadata: {name: reader, namespace: learn-01}
automountServiceAccountToken: false
---
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: pod-reader, namespace: learn-01}
rules:
- apiGroups: [""]
  resources: ["pods"]
  verbs: ["get", "list", "watch"]
---
apiVersion: rbac.authorization.k8s.io/v1
kind: RoleBinding
metadata: {name: read-pods, namespace: learn-01}
subjects:
- {kind: ServiceAccount, name: reader, namespace: learn-01}
roleRef: {kind: Role, name: pod-reader, apiGroup: rbac.authorization.k8s.io}
---
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: default-deny, namespace: learn-01}
spec:
  podSelector: {}
  policyTypes: [Ingress, Egress]
---
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: allow-web-to-app, namespace: learn-01}
spec:
  podSelector: {matchLabels: {app: api}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - podSelector: {matchLabels: {app: web}}
    ports:
    - {protocol: TCP, port: 8080}
```

```text
Summary: 7 resources found in 3 files - Valid: 7, Invalid: 0, Errors: 0, Skipped: 0
```

Все 7 объектов проходят проверку схем (RBAC, NetworkPolicy и два Pod'а, включая «плохой»: схема не знает о безопасности — это работа политик).

## Pod Security Standards и securityContext

Три профиля: **privileged** (без ограничений), **baseline** (запрещает заведомо опасное) и **restricted** (текущие лучшие практики). Хорошая настройка Pod'а:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: hardened
  namespace: learn-01
spec:
  serviceAccountName: reader
  automountServiceAccountToken: false
  securityContext:
    runAsNonRoot: true
    runAsUser: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
  - name: app
    image: nginx:1.27
    securityContext:
      allowPrivilegeEscalation: false
      readOnlyRootFilesystem: true
      capabilities: {drop: [ALL]}
    resources:
      limits: {memory: 128Mi, cpu: 250m}
```

А так выглядит опасный Pod:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: bad, namespace: learn-01}
spec:
  hostNetwork: true
  containers:
  - name: app
    image: nginx:latest
    securityContext: {privileged: true}
    volumeMounts: [{name: sock, mountPath: /var/run/docker.sock}]
  volumes: [{name: sock, hostPath: {path: /var/run/docker.sock}}]
```

Модель проверки, которая находит такие настройки:

```python
import yaml

def pod_findings(doc):
    spec = doc["spec"]
    psc = spec.get("securityContext", {})
    out = []
    for k in ("hostNetwork", "hostPID", "hostIPC"):
        if spec.get(k):
            out.append(f"{k}: true")
    for v in spec.get("volumes", []):
        if "hostPath" in v:
            out.append(f"hostPath volume: {v['hostPath']['path']}")
    for c in spec["containers"]:
        sc = c.get("securityContext", {})
        n = c["name"]
        if sc.get("privileged"):
            out.append(f"{n}: privileged")
        if sc.get("allowPrivilegeEscalation", True):
            out.append(f"{n}: allowPrivilegeEscalation not false")
        if not (sc.get("runAsNonRoot") or psc.get("runAsNonRoot")):
            out.append(f"{n}: runAsNonRoot not set")
        if "ALL" not in sc.get("capabilities", {}).get("drop", []):
            out.append(f"{n}: capabilities.drop lacks ALL")
        if (sc.get("seccompProfile") or psc.get("seccompProfile") or {}).get("type") not in ("RuntimeDefault", "Localhost"):
            out.append(f"{n}: no seccompProfile")
        if c["image"].endswith(":latest"):
            out.append(f"{n}: image uses latest")
        if "limits" not in c.get("resources", {}):
            out.append(f"{n}: no resource limits")
    return out

def rbac_findings(doc):
    out = []
    for r in doc.get("rules", []):
        if "*" in r.get("verbs", []) or "*" in r.get("resources", []):
            out.append(f"{doc['metadata']['name']}: wildcard in rule")
        if "secrets" in r.get("resources", []) and set(r.get("verbs", [])) & {"get", "list", "watch", "*"}:
            out.append(f"{doc['metadata']['name']}: reads secrets")
    return out
```

```text
pod.yaml -> no findings
pod-bad.yaml -> ['hostNetwork: true', 'hostPath volume: /var/run/docker.sock', 'app: privileged', 'app: allowPrivilegeEscalation not false', 'app: runAsNonRoot not set', 'app: capabilities.drop lacks ALL', 'app: no seccompProfile', 'app: image uses latest', 'app: no resource limits']
rbac.yaml -> no findings
god -> ['god: wildcard in rule', 'god: reads secrets']
```

Хороший Pod замечаний не вызывает; у опасного — 9: сеть хоста, монтирование сокета Docker, privileged, повышение прав, root, нет `drop: ALL`, нет seccomp, `latest`, нет лимитов.

## NetworkPolicy

По умолчанию любой Pod разговаривает с любым. Политика `default-deny` (выше) закрывает всё входящее и исходящее в пространстве имён, а `allow-web-to-app` открывает только `web → api:8080`. NetworkPolicy работает, если сетевой плагин (CNI) её поддерживает.

> ⚠️ Проверить: применение манифестов в кластере, Pod Security Admission, проверки `kubectl auth can-i`, Kyverno/OPA Gatekeeper и kube-bench не запускались: в тестовой среде нет кластера. Проверены схемы (kubeconform) и модель проверки манифестов. Имена меток Pod Security Admission и уровни сверьте с документацией Kubernetes.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
