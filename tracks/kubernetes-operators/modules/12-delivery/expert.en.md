---
title: "12 · Delivery and upgrades: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Delivery and upgrades: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## The `config/` folder

| Folder | Content |
|---|---|
| `crd/bases` | CRDs created by `controller-gen` |
| `rbac` | roles of the operator, the leader, metrics and users |
| `manager` | the Deployment and the image name |
| `default` | everything together: the namespace, the name prefix, metrics |
| `webhook`, `certmanager` | webhooks and certificates, if any |
| `samples` | sample resources |
| `prometheus`, `network-policy` | collecting metrics, access to the port |

## Helm and CRDs

| | `crds/` | `templates/` |
|---|---|---|
| installation | before other objects | with the rest, CRDs before other kinds |
| `helm upgrade` | does not update | updates |
| `helm uninstall` | does not delete | deletes unless `helm.sh/resource-policy: keep` is set |
| templates inside | no | yes |
| custom resources in the same chart | allowed | no: at the first installation the type is unknown yet |

## Fields of a CRD version

| Field | Meaning |
|---|---|
| `served` | whether the version is available through the API |
| `storage` | the stored one; exactly one |
| `deprecated`, `deprecationWarning` | a warning to the client |
| `status.storedVersions` | in which versions objects may have been written |
| `conversion.strategy` | `None` changes only `apiVersion`, `Webhook` calls a conversion |

## Rewriting objects

| Way | Note |
|---|---|
| `kubectl get … -o json \| kubectl replace -f -` | few objects; a simultaneous edit gives a conflict, repeat |
| the operator rewrites them itself | convenient for users; it can also correct `storedVersions` |
| `StorageVersionMigration` | a built-in controller of the cluster |

In Kubernetes 1.38 the server serves `storagemigration.k8s.io/v1` by default. In an older cluster check for the group with `kubectl api-resources`.

## Gotchas

- Right after a version is removed `kubectl get menus` may answer `404`: it remembers the old list of types. The full name `menus.v2.shop.example.com` or clearing the cache in `~/.kube/cache` helps.
- With the `None` strategy fields missing from the target version's schema are silently dropped.
- `helm rollback` also returns the CRD from `templates/`: if the new version is already the stored one, the server refuses.
- `spec.selector` of the operator's Deployment cannot be changed: an upgrade through Helm fails. Selector labels are chosen once.
- Two charts with one CRD fight for ownership: Helm refuses the second.
- The namespace in `install.yaml` is deleted along with the file, and it may have held other people's objects.

## Interview questions

<details>
<summary>Why does Helm not update the `crds/` folder?</summary>


So that a careless upgrade does not delete fields and data: the decision is left to a person.


</details>

<details>
<summary>What is `storedVersions`?</summary>


A list of versions in which objects may have been written to etcd.


</details>

<details>
<summary>How to remove an old API version?</summary>


Rewrite the objects, correct `storedVersions`, then remove the version from `spec`.


</details>

<details>
<summary>In what order to upgrade?</summary>


The CRD first, then the operator.


</details>

<details>
<summary>What happens when a CRD is deleted?</summary>


All of its objects are deleted.


</details>

<details>
<summary>Why `--server-side` for a CRD?</summary>


A large schema does not fit into the annotation of client-side `apply`.


</details>

<details>
<summary>Why a `distroless` image?</summary>


No shell and no packages: a smaller attack surface and size.


</details>

<details>
<summary>How to remove an operator completely?</summary>


The resources, wait for the finalizers, the operator, the CRD.


</details>

<details>
<summary>Why is a new required field dangerous?</summary>


Old objects cannot be changed until it is filled in.


</details>

<details>
<summary>How to avoid restarting every application by an operator upgrade?</summary>


Compare the Pod template between versions and change it gradually.


</details>

## Code review checklist

- An exact image tag or digest.
- The schema changes compatibly; otherwise there is a new version and a conversion.
- The CRD is not deleted together with the chart.
- The order of upgrade and removal is documented.
- An upgrade from the previous version and a rollback were tested.
- The manifests come from the generator, not from manual edits.

## Related materials

- [Webhooks and API versions](../10-webhooks/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.en.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)

## Sources

- [CustomResourceDefinition reference](https://kubernetes.io/docs/reference/kubernetes-api/extend-resources/custom-resource-definition-v1/)
- [Helm: charts, CRDs](https://helm.sh/docs/topics/charts/#custom-resource-definitions-crds)
- [Storage version migration](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/storage-version-migration/)
