---
title: "12 · Delivery and upgrades: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Delivery and upgrades: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## Which schema changes are safe

| Change | Within the same version |
|---|---|
| a new optional field | allowed |
| a new field with a `default` | allowed; old objects get the value on reading |
| loosening a limit | allowed |
| a new required field | not allowed |
| tightening a limit | with care, see below |
| renaming a field, changing a type | not allowed: a new version is needed |

What happens when the required field `price` is added while objects already exist:

```bash
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"add","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/required","value":["price"]},{"op":"add","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/properties/price","value":{"type":"integer"}}]'
sleep 2
kubectl label menus.v2.shop.example.com summer season=summer || true
kubectl patch menus.v2.shop.example.com summer --type=merge -p '{"spec":{"tea":"gyokuro"}}' || true
```

```text
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
menu.shop.example.com/summer labeled
The Menu "summer" is invalid: spec.price: Required value
```

The label could be added: the server forgives violations in unchanged parts of an object (validation ratcheting). But the very first change of `spec` is rejected although the user edited only the kind of tea. To them the operator's upgrade looks like a breakage.

## Testing an upgrade

Before a release run in a separate cluster:

1. install the previous version and create objects with edge values;
2. upgrade the CRD and the operator;
3. make sure that child objects were not recreated: `uid` and Pod restart counts are the same;
4. roll the operator back and check that the old version works with the new CRD.

Step 3 catches the most expensive mistake: the new version fills the Pod template differently, and all shops restart at once during the upgrade. Roll such changes out gradually or only when `spec` changes.

## Compatibility

| What to state | Where |
|---|---|
| supported Kubernetes versions | the README and `kubeVersion` in `Chart.yaml` |
| from which version one can upgrade | the release notes |
| deprecated API versions | `+kubebuilder:deprecatedversion:warning="…"`: `kubectl` shows a warning |

## Trust in the image

- A reference by digest `image@sha256:…` does not change even if the tag is rewritten.
- A signature and a list of components: `cosign sign`, SBOM; a [Trivy](../../../kubernetes/tools/trivy/overview.en.md) scan in CI.
- A build for `amd64` and `arm64`: `make docker-buildx`.

## Related materials

- [Webhooks and API versions](../10-webhooks/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.en.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)

## Sources

- [CRD validation ratcheting](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-ratcheting)
- [API changes](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api_changes.md)
- [Helm plugin of Kubebuilder](https://book.kubebuilder.io/plugins/available/helm-v2-alpha.html)
