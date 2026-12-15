---
title: "Kubernetes security: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Kubernetes security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Pod Security Admission

A built-in controller applies profiles by namespace labels: modes `enforce` (reject), `audit` (record) and `warn` (warn). A typical rollout path: first `warn`/`audit` with `restricted`, fix violations, then `enforce`.

## Admission control

Admission controllers check and mutate objects before they are written to etcd. Policy engines (Kyverno, OPA Gatekeeper) express rules as code: ban `latest`, mandatory limits, images only from your registry, image signing ([supply chain](../09-supply-chain-and-artifacts/overview.en.md)). The same rules are checked in CI before applying ([IaC](../08-iac-security/overview.en.md)).

## RBAC in practice

- Do not use `cluster-admin` and `system:masters` for daily work.
- Dangerous rights: `secrets` (reading), `pods/exec`, `create pods`, `escalate`/`bind`, wildcard. The model finds them automatically:

```text
god -> ['god: wildcard in rule', 'god: reads secrets']
```

- Review bindings regularly; a default ServiceAccount should have no rights.

## Secrets

Enable encryption in etcd (an encryption provider) or use an external store ([secrets](../04-secrets-management/overview.en.md)); restrict reading Secrets through RBAC; do not put secrets into environment variables unless necessary.

## Network and nodes

- NetworkPolicy: deny by default in every namespace, outbound traffic too.
- API server access is limited by network, the kubelet requires authentication.
- Nodes are hardened ([host hardening](../02-host-hardening/overview.en.md)); checking by the CIS Kubernetes Benchmark (kube-bench).

## Detection

API server audit and runtime events (Falco) are sent to monitoring ([detection](../11-detection-and-monitoring/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
