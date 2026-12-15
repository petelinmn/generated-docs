---
title: "Kubernetes security: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Kubernetes security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The API request chain.** Authentication (who) → authorization (RBAC: is the verb over the resource allowed) → admission (mutating, then validating controllers) → write to etcd. A refusal at any step stops the request.

**RBAC.** Rules only allow (there are no denies); rights add up across all of a subject's bindings. A `Role` acts in a namespace, a `ClusterRole` cluster-wide or, bound by a `RoleBinding`, in one namespace. The binding (`roleRef`) is immutable.

**ServiceAccount.** A Pod's identity. The token is mounted automatically unless disabled by `automountServiceAccountToken: false` (as in the example); tokens in modern versions are time- and audience-bound.

**securityContext.** Pod fields (`runAsNonRoot`, `seccompProfile`) and container fields (`allowPrivilegeEscalation`, `capabilities`, `readOnlyRootFilesystem`) configure the kernel mechanisms from [container security](../05-container-security/expert.en.md): `allowPrivilegeEscalation: false` enables `no_new_privs`.

**NetworkPolicy.** Additive: a `default-deny` policy with an empty `podSelector` selects all Pods; further policies only add allows. Without CNI support the object is accepted but has no effect.

> ⚠️ Verify: applying manifests in a cluster, Pod Security Admission, `kubectl auth can-i` checks, Kyverno/OPA Gatekeeper and kube-bench were not run: the test environment has no cluster. Schemas (kubeconform) and the manifest-check model were verified. Check the Pod Security Admission label names and levels against the Kubernetes documentation.

## Reference

| Object/field | Purpose | Recommendation |
|---|---|---|
| `Role`/`ClusterRole` | a set of rights | minimum, no `*` |
| `RoleBinding` | subject binding | per namespace |
| `ServiceAccount` | a Pod's identity | separate, no token if the API is not needed |
| `runAsNonRoot` | non-root | `true` |
| `allowPrivilegeEscalation` | privilege raise | `false` |
| `capabilities.drop` | capabilities | `[ALL]` |
| `seccompProfile` | system-call filter | `RuntimeDefault` |
| `readOnlyRootFilesystem` | writing to root | `true` |
| `NetworkPolicy` | network rules | default-deny + allows |
| Pod Security Admission | profiles by labels | `restricted` |

## Gotchas

### Gotcha 1. A schema does not check security

kubeconform passes the dangerous Pod (verified: 7 of 7 valid); policies are needed.

### Gotcha 2. No denies in RBAC

An extra right cannot be "subtracted" by another rule: remove the binding.

### Gotcha 3. NetworkPolicy without CNI

The object is accepted but does not work if the network plugin does not support it.

### Gotcha 4. `securityContext` at different levels

A container field overrides the Pod's field; check both (the model does so for `runAsNonRoot` and seccomp).

### Gotcha 5. The default ServiceAccount token

Without `automountServiceAccountToken: false` the token is in every Pod: compromise gives API access.

### Gotcha 6. Base64 in a Secret

This is encoding, not encryption; a Secret reader gets the value.

## Code review checklist

- [ ] No `cluster-admin` for applications; Roles without `*`, reading `secrets` justified.
- [ ] Each application has its own ServiceAccount; the token is off if not needed.
- [ ] Pods meet `restricted`: non-root, `drop: ALL`, seccomp, no privileged and hostPath.
- [ ] Each namespace has default-deny and explicit allows.
- [ ] Images are pinned, from a trusted registry, with limits.
- [ ] Secrets are encrypted in etcd or in an external store.
- [ ] Manifests are checked by policies in CI and at admission.

## Interview questions

**1. What does RBAC consist of?**

<details><summary>Answer</summary>

A subject, a role (verbs on resources) and a binding.

</details>

**2. (Trick) (Trick) Can a verb be denied by an RBAC rule?**

<details><summary>Answer</summary>

No: rules only allow; extra is removed by deleting the binding.

</details>

**3. Why `automountServiceAccountToken: false`?**

<details><summary>Answer</summary>

The token does not enter the Pod: compromise does not give API access.

</details>

**4. Name the three Pod Security Standards profiles.**

<details><summary>Answer</summary>

privileged, baseline, restricted.

</details>

**5. (Trick) (Trick) kubeconform passed a Pod with `privileged: true`. Is that a bug?**

<details><summary>Answer</summary>

No: the schema is checked, not the security policy (verified).

</details>

**6. What does a policy with an empty `podSelector` and no rules do?**

<details><summary>Answer</summary>

Selects all Pods and denies the specified directions (default-deny).

</details>

**7. What does `allowPrivilegeEscalation: false` mean?**

<details><summary>Answer</summary>

The process will not get more rights than its parent (`no_new_privs`).

</details>

**8. (Trick) (Trick) A NetworkPolicy is applied but traffic flows. Why?**

<details><summary>Answer</summary>

The CNI may not support NetworkPolicy; the object is accepted but has no effect.

</details>

**9. How to roll out Pod Security Admission safely?**

<details><summary>Answer</summary>

First `warn`/`audit`, fix violations, then `enforce`.

</details>

**10. Is a Secret encrypted in etcd by default?**

<details><summary>Answer</summary>

No; an encryption provider or an external store is enabled.

</details>

## Cheat sheet

```text
RBAC: minimum, no *, an SA per application
restricted: non-root, drop ALL, seccomp, no privileged/hostPath
NetworkPolicy: default-deny + allows
admission: Kyverno/Gatekeeper   secrets: etcd encryption
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
