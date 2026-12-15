---
title: "Kubernetes security: basics"
lang: en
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

# Kubernetes security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Kubernetes: namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md), [container security](../05-container-security/basics.en.md) · **Time:** ~3 h

Manifests were checked by kubeconform 0.8.0 (schemas), the check model is Python 3.14 with PyYAML. The output was copied from the run.

## RBAC and ServiceAccount

RBAC links a **subject** (user, group, ServiceAccount) with a **role** (a set of allowed verbs on resources) through a binding. A namespaced role is a `Role`, a cluster-wide one a `ClusterRole`. Grant the minimum. An application gets its own ServiceAccount and, if it does not need the API, no token (`automountServiceAccountToken: false`).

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

All 7 objects pass schema validation (RBAC, NetworkPolicy and two Pods including the "bad" one: the schema knows nothing about security — that is the policies' job).

## Pod Security Standards and securityContext

Three profiles: **privileged** (no restrictions), **baseline** (forbids the obviously dangerous) and **restricted** (current best practices). A good Pod configuration:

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

And this is a dangerous Pod:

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

A check model that finds such settings:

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

The good Pod raises no findings; the dangerous one has 9: host network, the Docker socket mount, privileged, privilege escalation, root, no `drop: ALL`, no seccomp, `latest`, no limits.

## NetworkPolicy

By default any Pod talks to any. The `default-deny` policy (above) closes all inbound and outbound traffic in the namespace, and `allow-web-to-app` opens only `web → api:8080`. A NetworkPolicy works if the network plugin (CNI) supports it.

> ⚠️ Verify: applying manifests in a cluster, Pod Security Admission, `kubectl auth can-i` checks, Kyverno/OPA Gatekeeper and kube-bench were not run: the test environment has no cluster. Schemas (kubeconform) and the manifest-check model were verified. Check the Pod Security Admission label names and levels against the Kubernetes documentation.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
