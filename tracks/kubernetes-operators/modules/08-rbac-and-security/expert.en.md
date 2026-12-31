---
title: "08 · RBAC and security: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · RBAC and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## Call and permission

| Client call | Verb |
|---|---|
| `Get` through the cache | `get`, `list`, `watch` |
| `Get` through `APIReader` | `get` |
| `List` through the cache | `list`, `watch` |
| `Create` | `create` |
| `Update` | `update` |
| `Patch` | `patch` |
| `Apply` | `patch`; for a missing object also `create` |
| `Delete` / `DeleteAllOf` | `delete` / `deletecollection` |
| `Status().Update` | `update` on `<resource>/status` |
| changing finalizers | `update` or `patch` on the resource itself |

## Parameters of the `rbac` marker

| Parameter | Meaning |
|---|---|
| `groups` | API groups; the empty one is `""` |
| `resources` | resources and subresources separated by `;` |
| `verbs` | verbs separated by `;` |
| `resourceNames` | object names |
| `namespace` | create a `Role` in this namespace |
| `urls` | non-resource addresses such as `/metrics` |

## Container settings

| Field | Value | Purpose |
|---|---|---|
| `runAsNonRoot` | `true` | kubelet refuses to start the container as UID 0 |
| `allowPrivilegeEscalation` | `false` | forbids gaining permissions through setuid |
| `readOnlyRootFilesystem` | `true` | files cannot be replaced; the `restricted` profile does not require it |
| `capabilities.drop` | `["ALL"]` | no kernel privileges |
| `seccompProfile.type` | `RuntimeDefault` | system calls are limited |

## Gotchas

- A marker keeps granting a permission for code that is gone: remove the call, remove the marker.
- If the `OwnerReferencesPermissionEnforcement` check is on (in OpenShift, for example), `blockOwnerDeletion: true` needs `update` on `teashops/finalizers`. Without the check there is no error, and the missing permission shows up only in another cluster.
- `runAsNonRoot: true` with an image whose user is given by name does not start: kubelet cannot verify the UID. Use a number.
- The `edit` and `view` roles do not cover new CRDs by themselves: roles labelled `rbac.authorization.k8s.io/aggregate-to-edit` do that.
- A Pod Security warning for a Deployment does not block its creation: the Pods are the ones rejected.
- `kubectl auth can-i` prints `yes` even if the resource does not exist in the cluster yet.

## Interview questions

<details>
<summary>Why does an operator need `list` and `watch` if the code only calls `Get`?</summary>


Reads go through the cache, which is built from a list and a watch.


</details>

<details>
<summary>How to check permissions before deployment?</summary>


`kubectl auth can-i … --as=system:serviceaccount:<ns>:<name>` or a pass with `Impersonate`.


</details>

<details>
<summary>Why is permission to create Pods dangerous?</summary>


One can run a container under any service account of the namespace and mount any of its `Secret` objects.


</details>

<details>
<summary>Does RBAC have denying rules?</summary>


No, only permissions.


</details>

<details>
<summary>Why can't an operator create a role broader than its own?</summary>


The server prevents privilege escalation; the way around is the `escalate` verb.


</details>

<details>
<summary>Why is there a separate permission for `teashops/status`?</summary>


So that the user changes `spec` and the controller changes only `status`.


</details>

<details>
<summary>How to restrict an operator to one namespace?</summary>


`Role`, `RoleBinding` and `cache.Options.DefaultNamespaces`.


</details>

<details>
<summary>What does the `restricted` profile require?</summary>


Non-root, no privilege escalation, `drop: ALL`, seccomp `RuntimeDefault` or `Localhost`.


</details>

<details>
<summary>Why is `list` on `secrets` dangerous?</summary>


The answer contains the secrets' content, not only their names.


</details>

<details>
<summary>How does an operator read one `Secret` with minimal permissions?</summary>


`get` with `resourceNames` and `APIReader` bypassing the cache.


</details>

## Code review checklist

- Every marker matches a call in the code, and there are no extra ones.
- No `*`, `cluster-admin`, `escalate`, `impersonate`.
- `secrets` are restricted by name or namespace.
- Security fields from the user's `spec` are not carried over blindly.
- The container passes `restricted`.
- The cache is restricted where the permissions are.

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [RBAC: privilege escalation prevention](https://kubernetes.io/docs/reference/access-authn-authz/rbac/#privilege-escalation-prevention-and-bootstrapping)
- [Admission controllers: OwnerReferencesPermissionEnforcement](https://kubernetes.io/docs/reference/access-authn-authz/admission-controllers/#ownerreferencespermissionenforcement)
- [Configure a security context](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
