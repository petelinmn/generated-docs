---
title: "12 · Delivery and upgrades"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 12-delivery
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Delivery and upgrades

🌐 [Русский](overview.ru.md) · **English**

> Delivering an operator means an image, manifests with permissions and CRDs. The CRDs are the hardest to upgrade: other people's objects have been created from them.

## In short

The module covers building the image, manifests with kustomize, a Helm chart and a safe CRD upgrade.

## Key ideas

- The image holds one static file and nothing else.
- `dist/install.yaml` installs with one command, a chart installs with settings.
- CRDs are upgraded before the operator.
- Deleting a CRD deletes all of its objects.
- An old version is removed from a CRD only after the objects are rewritten.

## Minimal example

```bash
cd config/manager && kustomize edit set image controller=registry.example.com/teashop-operator:1.0.0 && cd ../..
kustomize build config/default > dist/install.yaml
grep '^kind:' dist/install.yaml | sort | uniq -c
grep 'teashop-operator' dist/install.yaml
```

```text
      6 kind: ClusterRole
      2 kind: ClusterRoleBinding
      1 kind: CustomResourceDefinition
      1 kind: Deployment
      1 kind: Namespace
      1 kind: Role
      1 kind: RoleBinding
      1 kind: Service
      1 kind: ServiceAccount
        image: registry.example.com/teashop-operator:1.0.0
```

## When to use it and when not

| Way | When |
|---|---|
| one manifest file | an internal operator, GitOps |
| a Helm chart | many installations with different settings |
| OLM | an operator catalogue, OpenShift |
| `make deploy` | development only |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the image, an installation file, a chart, a CRD upgrade |
| [2. Advanced](advanced.en.md) | safe schema changes, testing an upgrade |
| [3. Expert](expert.en.md) | Helm and CRDs, version fields, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 12-delivery level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 12-delivery level 6` |

## Related materials

- [Webhooks and API versions](../10-webhooks/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.en.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)
