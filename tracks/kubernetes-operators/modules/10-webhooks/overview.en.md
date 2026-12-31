---
title: "10 · Webhooks and API versions"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 10-webhooks
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Webhooks and API versions

🌐 [Русский](overview.ru.md) · **English**

> A webhook is an address the API server asks before saving an object: complete it, accept it or reject it. Through a similar address the server translates objects between API versions.

## In short

The module covers admission webhooks, a validation policy without a server of your own and conversion of CRD versions.

## Key ideas

- A mutating webhook runs before a validating one.
- A webhook is needed when a rule cannot be decided from the object alone; the schema or CEL expresses the rest.
- An unavailable webhook with `failurePolicy: Fail` blocks writes.
- `ValidatingAdmissionPolicy` checks a rule inside the API server.
- An object is stored in one version; the others come from a lossless conversion.

## Minimal example

The policy `policy.yaml` forbids the `latest` tag:

```yaml
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata:
  name: teashop-image
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
      - apiGroups: ["shop.example.com"]
        apiVersions: ["v1"]
        operations: ["CREATE", "UPDATE"]
        resources: ["teashops"]
  validations:
    - expression: "!object.spec.image.endsWith(':latest')"
      messageExpression: "'use an exact version instead of ' + object.spec.image"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata:
  name: teashop-image
spec:
  policyName: teashop-image
  validationActions: ["Deny"]
```

The shop `shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: fresh
spec:
  image: tea-shop:latest
```

```bash
kubectl apply -f policy.yaml
sleep 5   # the server picks up a new policy within seconds
kubectl apply -f shop.yaml || true
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/teashop-image created
validatingadmissionpolicybinding.admissionregistration.k8s.io/teashop-image created
The teashops "fresh" is invalid: : ValidatingAdmissionPolicy 'teashop-image' with binding 'teashop-image' denied request: use an exact version instead of tea-shop:latest
```

## When to use it and when not

| Rule | Means |
|---|---|
| a range, a pattern, a required field | the CRD schema |
| a relation between fields of one object | CEL in the CRD |
| a rule for types you do not own | `ValidatingAdmissionPolicy` |
| other objects or a computation are needed | a webhook |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | completing and checking objects, a CEL policy, a new version |
| [2. Advanced](advanced.en.md) | availability, conversion losses, changing the version |
| [3. Expert](expert.en.md) | the request path, parameters, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 10-webhooks level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 10-webhooks level 6` |

## Related materials

- [Custom resources (CRD)](../03-custom-resources/overview.en.md)
- [Testing operators](../09-testing/overview.en.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [12 · Delivery and upgrades (Kubernetes operators)](../12-delivery/overview.en.md)
