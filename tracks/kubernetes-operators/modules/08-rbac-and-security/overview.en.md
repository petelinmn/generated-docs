---
title: "08 · RBAC and security"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 08-rbac-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 08 · RBAC and security

🌐 [Русский](overview.ru.md) · **English**

> An operator acts on behalf of a service account and can do only what that account is allowed. The fewer permissions, the less harm from a bug or a break-in.

## In short

The module covers RBAC permissions of an operator, the markers they are generated from, checking permissions and running the container without root.

## Key ideas

- Permissions list exactly the verbs the code calls.
- The role is generated from `+kubebuilder:rbac` markers next to the code.
- `kubectl auth can-i --as=…` checks permissions before deployment.
- Whoever creates a Pod can obtain the permissions of any service account in the same namespace.
- The operator's container passes the `restricted` profile.

## Minimal example

```bash
SA=system:serviceaccount:teashop-system:teashop-controller-manager
check() { printf '%-56s %s\n' "$*" "$(kubectl auth can-i "$@" --as=$SA -n default 2>/dev/null)"; }
check create deployments.apps
check delete deployments.apps
check get secrets
check update teashops.shop.example.com
check patch teashops.shop.example.com --subresource=status
```

```text
create deployments.apps                                  yes
delete deployments.apps                                  no
get secrets                                              no
update teashops.shop.example.com                         no
patch teashops.shop.example.com --subresource=status     yes
```

## When to use it and when not

| Situation | Choice |
|---|---|
| the operator serves the whole cluster | `ClusterRole` and `ClusterRoleBinding` |
| an operator of one team | a `Role` in its namespace and a restricted cache |
| development on your machine | administrator permissions, but checked with `--as` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | permission markers, checking, a container without root |
| [2. Advanced](advanced.en.md) | one namespace, hidden paths to permissions, secrets |
| [3. Expert](expert.en.md) | calls and verbs, container settings, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 08-rbac-and-security level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 08-rbac-and-security level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [12 · Delivery and upgrades (Kubernetes operators)](../12-delivery/overview.en.md)
