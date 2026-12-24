---
title: "CRDs and operators: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 19-crd-and-operators
part: 3
tags: [crd, custom-resource, openapi-schema, validation, defaults, status-subresource, kubectl-explain]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# CRDs and operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Architecture](../02-architecture/overview.en.md), [05 · Deployment](../05-deployments/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-19`. The domain object is a `Widget`: a "widget" that in the [advanced theory](advanced.en.md#a-toy-operator) turns into a Deployment.

## What this module is about

The built-in Kubernetes types (Pod, Service, Deployment) sufficed in modules 04–18. Platforms and teams describe their own concepts: "certificate", "database", "backup". [Module 02](../02-architecture/basics.en.md) showed that any objects pass through the API server and are stored in etcd, so new types can be added to the same API.

By the end of the module the reader can:

- explain how a CustomResourceDefinition (CRD) differs from a custom resource (CR) and from an operator;
- describe a CRD with a schema, defaults and columns for `kubectl get`;
- create objects of a new type and understand how the API server validates them;
- know the consequences of deleting a CRD and of typos in fields.

## Why it matters

Built-in types (Pod, Service, Deployment) are not enough when you need to speak the language of your task: "certificate", "database", "application in Git". A CRD adds such a type to the cluster API, and the familiar `kubectl get/apply/delete`, RBAC, `describe` and `--watch` work with it.

## Create a CRD

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata: {name: widgets.example.com}      # <plural>.<group>
spec:
  group: example.com
  scope: Namespaced
  names: {kind: Widget, listKind: WidgetList, plural: widgets, singular: widget, shortNames: [wg]}
  versions:
  - name: v1
    served: true
    storage: true
    subresources: {status: {}}
    additionalPrinterColumns:
    - {name: Replicas, type: integer, jsonPath: .spec.replicas}
    - {name: Phase, type: string, jsonPath: .status.phase}
    schema:
      openAPIV3Schema:
        type: object
        properties:
          spec:
            type: object
            required: [image]
            properties:
              image: {type: string}
              replicas: {type: integer, minimum: 1, maximum: 5, default: 1}
              tier: {type: string, enum: [free, pro]}
          status:
            type: object
            properties:
              phase: {type: string}
```

- The CRD name must be `<plural>.<group>`.
- `scope`: `Namespaced` or `Cluster`.
- `versions[]`: each version has its own `served` (whether it is served by the API) and `storage` (the version stored in etcd; exactly one).
- `additionalPrinterColumns` sets the `kubectl get` columns.

```text
$ kubectl get crd widgets.example.com
NAME                  CREATED AT
widgets.example.com   2026-11-23T14:00:10Z
$ kubectl api-resources --api-group=example.com
NAME      SHORTNAMES   APIVERSION       NAMESPACED   KIND
widgets   wg           example.com/v1   true         Widget
```

## Create an object

```yaml
apiVersion: example.com/v1
kind: Widget
metadata: {name: w1}
spec: {image: nginx:1.29}
```

```text
$ kubectl -n learn-19 apply -f w1.yaml
widget.example.com/w1 created
$ kubectl -n learn-19 get wg
NAME   REPLICAS   PHASE
w1     1          
$ kubectl -n learn-19 get widget w1 -o yaml     # fragment
spec:
  image: nginx:1.29
  replicas: 1
```

The `Replicas` column is taken from `.spec.replicas`, and the value 1 itself was filled in by the API server from the schema's `default`: it was not in the manifest. The `Phase` column is empty — nobody has written a status yet.

## Schema validation

The API server rejects objects that do not fit the schema. All examples are real responses:

```text
spec: {image: nginx, replicas: 9}
  spec.replicas: Invalid value: 9: spec.replicas in body should be less than or equal to 5

spec: {replicas: 2}
  spec.image: Required value

spec: {image: nginx, tier: gold}
  spec.tier: Unsupported value: "gold": supported values: "free", "pro"

spec: {image: nginx, replicas: "two"}
  spec.replicas: Invalid value: "string": spec.replicas in body must be of type integer: "string"
```

The schema rules: type (`type`), requiredness (`required`), range (`minimum`/`maximum`), enumeration (`enum`), default (`default`). More flexible checks are written in CEL, see the [advanced theory](advanced.en.md#cel-rules).

## `kubectl explain`: documentation from the schema

The CRD schema also drives hints:

```text
$ kubectl -n learn-19 explain widget.spec
GROUP:      example.com
KIND:       Widget
VERSION:    v1

FIELD: spec <Object>

FIELDS:
  image	<string> -required-
  replicas	<integer>
  …
```

If you add a `description` to the schema, explanations appear here too (in the experiment there were none: `<no description>`).

## The status subresource

The CRD has `subresources: {status: {}}` enabled. Now `status` is special: it is changed not by ordinary changes to the resource but through `/status`. More in the [advanced theory](advanced.en.md#the-status-subresource).

## A scenario: a Backup type for the shop

A team needs an object "database backup": a schedule and the number of copies to keep. The CRD `backups.shop.example.com` describes a type with a schema and the default `keep: 7` (`backup.yaml`):

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata: {name: backups.shop.example.com}
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Backup, plural: backups, singular: backup}
  versions:
    - name: v1
      served: true
      storage: true
      schema:
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                schedule: {type: string}
                keep: {type: integer, default: 7}
```

The object `nightly.yaml` contains a typo: the field `kepe` instead of `keep`:

```yaml
apiVersion: shop.example.com/v1
kind: Backup
metadata: {name: nightly}
spec:
  schedule: "0 3 * * *"
  kepe: 14
```

```text
$ kubectl apply -f backup.yaml
customresourcedefinition.apiextensions.k8s.io/backups.shop.example.com created
$ kubectl -n learn-19 apply -f nightly.yaml
Error from server (BadRequest): error when creating "nightly.yaml": Backup in version "v1" cannot be handled as a Backup: strict decoding error: unknown field "spec.kepe"
$ kubectl -n learn-19 apply -f nightly.yaml --validate=ignore
backup.shop.example.com/nightly created
$ kubectl -n learn-19 get backup nightly -o jsonpath='{.spec}'
{"keep":7,"schedule":"0 3 * * *"}
$ kubectl delete crd backups.shop.example.com
customresourcedefinition.apiextensions.k8s.io "backups.shop.example.com" deleted
$ kubectl -n learn-19 get backups
Error from server (NotFound): Unable to list "shop.example.com/v1, Resource=backups": the server could not find the requested resource (get backups.shop.example.com)
$ kubectl apply -f backup.yaml          # the CRD again
$ kubectl -n learn-19 get backups
No resources found in learn-19 namespace.
```

### Walkthrough

- A plain `apply` rejected the object with the error `unknown field "spec.kepe"`: strict field validation is on by default, and a typo is detected at once. This protects against silent configuration errors.
- The `--validate=ignore` mode turns the check off, and then a CRD property shows: fields that are not in the schema are **silently dropped** (pruning, see [advanced theory](advanced.en.md#pruning-unknown-fields)). Only `schedule` and `keep` remained in the stored object; the number 14 from `kepe` is lost, and `keep` got the schema default 7. If the typo goes unnoticed, backups will be kept for 7 days instead of 14.
- The value `keep: 7` was not in the manifest: the API server substituted it from `default`. Defaults, types and schema constraints are checked and applied on the server side, so they are the same for all clients: `kubectl`, web interfaces and controllers.
- Deleting the CRD deleted all objects of this type too: after recreating the same CRD the list is empty. A CRD is not a "description" but the very storage of the type, and `kubectl delete crd` in a working cluster demands the same care as dropping a table in a database.
- A `Backup` object does nothing by itself: it only stores the desired state. A controller must act, one that reads such objects and creates a CronJob with a backup. A CRD together with such a controller is called an operator ([advanced theory](advanced.en.md#a-toy-operator)).

## How to work with someone else's CRDs

In real clusters most CRDs arrive with installed platforms: cert-manager, Gateway API, database operators. They can be worked with using the same commands as built-in types. The list of types is shown by `kubectl api-resources`, the description of fields by `kubectl explain <type>.spec`, and the current state and failure causes are usually recorded in an object's `status` and in events (`kubectl describe`). So instead of reading an operator's source code one starts with `explain` and `describe`.

A typical lifecycle looks like this. First the CRD and the controller are installed (often with one Helm chart, [module 13](../13-helm/basics.en.md)). Then objects of the new type are created, like ordinary manifests in Git. The controller notices an object and brings the cluster to the described state, reflecting progress in `status`. When removing a platform the CRD must be removed last: while the CRD exists, objects are stored in etcd, and when it is deleted they disappear together with all data about them. Upgrading a platform with a new schema version should be tested on a test cluster: a schema change may reject previously accepted objects on their next change.

## Why a schema and strict validation

A schema in a CRD plays the same role as types in a programming language: it moves an error from the moment a controller runs to the moment an object is created. Without a schema a typo in a field name would be discovered by strange behaviour hours or days later, while with one the API server answers at once and names the field. That is why the fields the controller needs are marked `required`, allowed values are restricted with `enum`, `minimum` and `maximum`, and optional fields get a `default` so that behaviour does not depend on who created the object and how. A working habit: after writing a schema, try two or three invalid manifests and make sure the API server rejects them, as the example above does.

## When to use what

| Task | Solution | Why |
|---|---|---|
| store application settings | ConfigMap ([module 07](../07-config-and-secrets/basics.en.md)) | no new type needed |
| describe a domain concept with a schema and checks | CRD | types, defaults, `kubectl` and RBAC |
| automate a lifecycle (a database, a certificate) | CRD and a controller (an operator) | the object describes "what", the controller does "how" |
| plug in ready functionality (cert-manager, Gateway API) | ready CRDs and operators | do not write it yourself |
| a complex check at object creation | an admission webhook or CEL rules | a schema cannot do cross-field checks |
| only a scheduled script is needed | CronJob ([module 12](../12-workloads/basics.en.md)) | an operator is excessive |

Comparison: a CRD is like adding a table with constraints to a database, and an operator is like a stored procedure or a background service that processes that table. Platforms that Kubernetes uses "out of the box" (Gateway API, [module 09](../09-ingress-and-gateway-api/basics.en.md)) are delivered as sets of CRDs.

## Try it yourself

1. Apply `nightly.yaml` with the correct field `keep: 14`. Which value will end up in the object?
2. What happens if the `default` of `keep` in the CRD is changed to 30 and the existing objects are left alone?
3. How to make sure a CRD is created without creating objects?

<details>
<summary>Answers</summary>

1. 14: an explicit value takes priority over `default`.
2. Already stored values stay the same (7 is already recorded in the stored object), new objects without `keep` will get 30.
3. `kubectl get crd backups.shop.example.com` or `kubectl api-resources --api-group=shop.example.com`.

</details>

## Beginner mistakes

- ❌ A CRD name not of the form `<plural>.<group>` → ✅ per the documentation it must match `names.plural` and `group` (not verified by running).
- ❌ Expecting a CRD object to "do something by itself" → ✅ a controller is needed.
- ❌ Forgetting `required` and defaults in the schema → ✅ the schema is the contract.
- ❌ Putting a field in the manifest that is not in the schema → ✅ see pruning.
- ❌ Changing the schema of `v1` incompatibly → ✅ add a new version (see the [expert theory](expert.en.md)).

## Summary

- A CRD adds a new type to the cluster API; objects of this type are validated by a schema and work with `kubectl` and RBAC.
- A schema sets types, constraints and defaults; unknown fields are rejected or silently dropped (pruning).
- Deleting a CRD deletes all objects of the type.
- An object stores the desired state; a controller acts, and a CRD together with a controller forms an operator.
- For simple settings a ConfigMap is enough, for one-off scheduled tasks a CronJob.

**Next:** what remains is to assemble everything into a deployment workflow: keep manifests in Git and apply them automatically. [Module 20](../20-gitops/basics.en.md) shows GitOps.

## Related materials

- Next: [advanced theory](advanced.en.md) — CEL, pruning, a toy operator, cert-manager
- Controllers and the API server: [02 · Architecture](../02-architecture/overview.en.md)
- Namespace and RBAC: [10 · Namespaces and RBAC](../10-namespaces-and-rbac/overview.en.md)

## Sources

- [Custom Resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/)
- [Extend the Kubernetes API with CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/)
- [Operator pattern](https://kubernetes.io/docs/concepts/extend-kubernetes/operator/)
