---
title: "10 · Webhooks and API versions: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Webhooks and API versions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## The path of a write request

1. Authentication and authorization.
2. Conversion to the requested version, defaults from the schema.
3. Mutating admission: built-in plugins, `MutatingAdmissionPolicy`, webhooks.
4. Validation of the schema and the CEL rules of the CRD.
5. Validating admission: `ValidatingAdmissionPolicy`, webhooks (in parallel).
6. Conversion to the stored version and a write to etcd.

## Parameters of the `webhook` marker

| Parameter | Meaning |
|---|---|
| `path` | the address; for type `v1` of group `shop.example.com` it is `/validate-shop-example-com-v1-teashop` |
| `mutating` | mutating or validating |
| `failurePolicy` | `fail` or `ignore` |
| `sideEffects` | `None` or `NoneOnDryRun`; `v1` accepts no other values |
| `verbs` | `create`, `update`, `delete`, `connect` |
| `matchPolicy` | `Equivalent` (default): the webhook also gets requests to other versions of the type |
| `timeoutSeconds` | from 1 to 30 |
| `admissionReviewVersions` | protocol versions, usually `v1` |

## What a CEL policy can use

| Element | Purpose |
|---|---|
| `object`, `oldObject`, `request` | the new and the previous object, the request |
| `paramKind`, `params` | settings from a separate object |
| `namespaceObject` | labels of the namespace |
| `authorizer` | checking the caller's permissions |
| `variables` | shared subexpressions |
| `validationActions` | `Deny`, `Warn`, `Audit` |

## Gotchas

- A limit counted in a webhook from a list is not strict: two simultaneous requests see the same number. A strict limit comes from a `ResourceQuota` for `count/teashops.shop.example.com`.
- Deletion is checked by `ValidateDelete`, but it must be enabled in the marker: `verbs=delete`.
- A refusal in `ValidateUpdate` can lock an object: if the old value became invalid, the operator cannot even remove a finalizer. For an object with `deletionTimestamp` return `nil`.
- A conversion webhook must keep `metadata.name`, `namespace` and `uid`; only labels and annotations may change.
- An unavailable conversion webhook blocks not only writes but reads as well, including the garbage collector and namespace deletion.
- The server calls conversion for `List` too: on a large cluster that is a noticeable load.

## Interview questions

<details>
<summary>How does a mutating webhook differ from a validating one?</summary>


The first returns corrections to the object, the second only a decision; it sees the final object.


</details>

<details>
<summary>When is a webhook not needed?</summary>


When the rule can be expressed by the schema, CEL in the CRD or a `ValidatingAdmissionPolicy`.


</details>

<details>
<summary>What happens if the webhook is unavailable?</summary>


It depends on `failurePolicy`: `Fail` rejects the request, `Ignore` lets it through unchecked.


</details>

<details>
<summary>Why should a webhook not create objects?</summary>


The request may be rejected later or be a `--dry-run`; the side effect would remain.


</details>

<details>
<summary>What is a hub?</summary>


The version through which the others are converted.


</details>

<details>
<summary>How many versions are stored in etcd?</summary>


Each object in one, the stored version at its last write; different objects may be in different ones.


</details>

<details>
<summary>Why must a conversion not lose data?</summary>


Reading in one version and writing back would corrupt the object.


</details>

<details>
<summary>Where does a webhook get its certificate?</summary>


Usually from cert-manager; the root is put into `caBundle`.


</details>

<details>
<summary>How not to break a cluster with a webhook?</summary>


Narrow rules, excluded system namespaces, a small timeout, several replicas.


</details>

<details>
<summary>Can the operator trust the webhook's check?</summary>


No: the object may have appeared before the webhook or under `Ignore`.


</details>

## Code review checklist

- The rule really needs a webhook.
- `failurePolicy`, the timeout and the selectors are chosen deliberately.
- The mutating webhook is idempotent and does not override the user.
- The check does not hinder deletion or removal of finalizers.
- There is a round-trip conversion test for edge values.
- There are no side effects.

## Related materials

- [Custom resources (CRD)](../03-custom-resources/overview.en.md)
- [Testing operators](../09-testing/overview.en.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Admission webhook configuration](https://kubernetes.io/docs/reference/access-authn-authz/extensible-admission-controllers/#webhook-configuration)
- [Webhook markers](https://book.kubebuilder.io/reference/markers/webhook.html)
- [Webhook conversion](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/#webhook-conversion)
