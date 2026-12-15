---
title: "Kubernetes security"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 06-kubernetes-security
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Kubernetes security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Kubernetes security is built in several layers: who can access the API (authentication and RBAC), what Pods can do (Pod Security Standards and `securityContext`), which traffic is allowed (NetworkPolicy), what gets into the cluster (admission control) and how secrets are stored. Each layer is open by default: you must close it explicitly.

## Key ideas

- RBAC: roles grant only needed verbs on needed resources; the wildcard `*` is forbidden.
- Each application has its own ServiceAccount; the token is mounted only if needed.
- Pod Security Standards: privileged, baseline, restricted profiles; the target is restricted.
- `securityContext`: non-root, no privilege escalation, `drop: ALL`, seccomp RuntimeDefault, a read-only file system.
- NetworkPolicy: first "deny all", then explicit allows.
- Admission control checks and mutates objects before writing: policies, images, restrictions.
- Kubernetes Secrets are not encrypted in etcd by default: encryption or an external store is needed.

## Minimal example

```bash
kubeconform -strict -summary pod.yaml
```

```text
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## When to use and when not to

- ✅ Any cluster with several teams or external traffic.
- ✅ Checking manifests in CI before applying.
- ❌ Granting `cluster-admin` to applications and people "for convenience".
- ❌ Assuming that inside the cluster "everyone is trusted".

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | RBAC, ServiceAccount, Pod Security, securityContext |
| [2. Advanced](advanced.en.md) | NetworkPolicy, admission control, secrets |
| [3. Expert](expert.en.md) | a manifest-check model, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: container security](../05-container-security/overview.en.md)
- [Next module: cloud security](../07-cloud-security/overview.en.md)
- [Kubernetes: namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Kubernetes: security](../../../kubernetes/modules/17-security/overview.en.md)
- [Identity: authorization](../../../identity/modules/05-authorization-models/overview.en.md)
- [Track glossary](../../glossary.en.md)
