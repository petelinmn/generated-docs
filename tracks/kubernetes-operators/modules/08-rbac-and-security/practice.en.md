---
title: "Practicum: 08 · RBAC and security"
lang: en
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

# Practicum: 08 · RBAC and security

🌐 [Русский](practice.ru.md) · **English**

The operator account gets minimal rights, each of them is checked, and an unsafe Pod is refused.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [Kubernetes practicum](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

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

## Part 1. Rights from a list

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

**Check:** only what is listed is allowed, and only in its own namespace.

## Part 2. A real request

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

The error text names the verb and the resource: add those to the role.

## Part 3. You cannot give more than you have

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

**Check:** the right to create roles does not let the account grant itself access to secrets.

## Part 4. A way around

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

**Check:** there is no right to read secrets, but whoever creates Pods can attach any secret of the namespace to them. That is why secrets of different teams are kept in different namespaces.

## Part 5. A container without root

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

**Check:** the Pod with no restrictions was refused. The allowed one runs as user 10001 and cannot write to its file system.

## Part 6. The token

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

If a program does not need the cluster API, turn the token off: `automountServiceAccountToken: false`.

## Cleaning up

```bash
rm role.yaml reader.yaml safe.yaml
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op8
```

```text
Context "kind-learn" modified.
namespace "learn-op8" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
