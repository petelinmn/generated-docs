---
title: "12 · Delivery and upgrades: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Delivery and upgrades: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 08](../08-rbac-and-security/basics.en.md), [module 11](../11-performance-and-ha/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The operator still lives on the developer's machine. For others to use it, it needs an image, manifests and a clear way to upgrade. By the end of the module you can:

- build an image and an installation file;
- release a Helm chart;
- upgrade a CRD without losing users' objects.

## The model: a franchise

The chain of tea stalls sells a franchise. A partner gets a box: equipment (the image), instructions and passes (manifests and permissions), an order form (the CRD). Equipment is easy to replace: bring the new, take away the old. The form is harder: the partners have old forms already filled in. A new form must accept them, or somebody must rewrite them.

```mermaid
flowchart LR
  C[code] --> I[image]
  M[markers] --> Y[manifests: CRD, RBAC, Deployment]
  I --> D[install.yaml or Helm chart]
  Y --> D
  D -->|1. CRD| K[cluster]
  D -->|2. operator| K
```

## Setup

The `teashop` project after [module 07](../07-status-and-events/basics.en.md), a development cluster, `kustomize` and [Helm](../../../kubernetes/modules/13-helm/basics.en.md) 4. Run the commands in the project's root.

## The image

Go builds the program into one file that needs neither libraries nor a shell:

```bash
CGO_ENABLED=0 GOOS=linux GOARCH=amd64 go build -trimpath -ldflags="-s -w" -o bin/manager ./cmd
du -m bin/manager
```

```text
51	bin/manager
```

The first number is the size in megabytes. `CGO_ENABLED=0` removes the dependency on system libraries, `-s -w` the debugging tables, `-trimpath` the paths of your machine.

Kubebuilder's `Dockerfile` does the same in the first stage and in the second puts the file into the `distroless/static:nonroot` image: it has no shell and no packages, hence almost no vulnerabilities. Build and publish:

```bash
make docker-build docker-push IMG=registry.example.com/teashop-operator:1.0.0
```

> ⚠️ Verify: the image build was not run, it needs Docker and a registry of your own.

The tag is an exact version. With `latest` you cannot tell what runs in the cluster, and there is nothing to roll back to.

## The installation file

The manifests lie in `config/` in parts: the CRD, permissions, the Deployment. **Kustomize** joins them into one file (see the [Kustomize module](../../../kubernetes/modules/14-kustomize/overview.en.md)):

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

`make build-installer IMG=…` does the same. Ten roles and bindings are not a mistake: the operator's permissions, leader election, access to metrics and three roles for users (`admin`, `editor`, `viewer`).

Installation is one command:

```bash
kubectl apply --server-side -f dist/install.yaml
kubectl get deployment -n teashop-system
```

```text
namespace/teashop-system serverside-applied
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com serverside-applied
deployment.apps/teashop-controller-manager serverside-applied
NAME                         READY   UP-TO-DATE   AVAILABLE   AGE
teashop-controller-manager   0/1     0            0           1s
```

`READY` becomes `1/1` once a node pulls the image. The `--server-side` option is there because of the CRD: a plain `kubectl apply` copies the whole manifest into an annotation, and a large schema does not fit its 256 KB limit.

## A Helm chart

Partners need different settings: the number of replicas, resources, their own registry. Kubebuilder builds a chart from `dist/install.yaml`:

```bash
kubectl delete -f dist/install.yaml --wait=false > /dev/null
kubebuilder edit --plugins=helm/v2-alpha
find dist/chart -type f | sort
```

```text
dist/chart/.helmignore
dist/chart/Chart.yaml
dist/chart/templates/NOTES.txt
dist/chart/templates/_helpers.tpl
dist/chart/templates/crd/teashops.shop.example.com.yaml
dist/chart/templates/manager/manager.yaml
dist/chart/templates/metrics/controller-manager-metrics-service.yaml
dist/chart/templates/network-policy/allow-metrics-traffic.yaml
dist/chart/templates/prometheus/controller-manager-metrics-monitor.yaml
dist/chart/templates/rbac/controller-manager.yaml
dist/chart/templates/rbac/leader-election-role.yaml
dist/chart/templates/rbac/leader-election-rolebinding.yaml
dist/chart/templates/rbac/manager-role.yaml
dist/chart/templates/rbac/manager-rolebinding.yaml
dist/chart/templates/rbac/metrics-auth-role.yaml
dist/chart/templates/rbac/metrics-auth-rolebinding.yaml
dist/chart/templates/rbac/metrics-reader.yaml
dist/chart/templates/rbac/teashop-admin-role.yaml
dist/chart/templates/rbac/teashop-editor-role.yaml
dist/chart/templates/rbac/teashop-viewer-role.yaml
dist/chart/values.yaml
```

A check without a cluster, and the installation:

```bash
helm lint dist/chart
helm template teashop dist/chart -n teashop-system --set manager.replicas=2 | grep -E '^kind: (Deployment|Custom)|^  replicas:|image: '
```

```text
==> Linting dist/chart
[INFO] Chart.yaml: icon is recommended

1 chart(s) linted, 0 chart(s) failed
kind: CustomResourceDefinition
kind: Deployment
  replicas: 2
        image: "registry.example.com/teashop-operator:1.0.0"
```

```bash
helm install teashop dist/chart -n teashop --create-namespace
helm upgrade teashop dist/chart -n teashop --set manager.replicas=2
kubectl get deployment -n teashop -o jsonpath='{.items[0].spec.replicas}{"\n"}'
helm uninstall teashop -n teashop
kubectl get crd teashops.shop.example.com -o name
```

```text
NAME: teashop
NAMESPACE: teashop
STATUS: deployed
REVISION: 1
STATUS: deployed
REVISION: 2
2
These resources were kept due to the resource policy:
[CustomResourceDefinition] teashops.shop.example.com

release "teashop" uninstalled
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com
```

What happened:

- `helm upgrade` changed the number of replicas and created a second revision: `helm rollback teashop 1` returns to the first.
- The CRD stayed after `helm uninstall`: it has the annotation `helm.sh/resource-policy: keep`. Had Helm deleted the CRD, all of the partner's shops would be gone with it.

## Upgrading a CRD

In a new version of the operator the resource got a `v2`. We follow the upgrade on a small CRD. The file `crd-v1.yaml` describes only `v1`:

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: menus.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Menu, plural: menus, singular: menu}
  versions:
    - name: v1
      served: true
      storage: true
      schema: &schema
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                tea: {type: string}
```

`crd-v1-v2.yaml` adds `v2` and makes it the stored version:

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: menus.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: Menu, plural: menus, singular: menu}
  versions:
    - name: v1
      served: true
      storage: false
      schema: &schema
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              properties:
                tea: {type: string}
    - name: v2
      served: true
      storage: true
      schema: *schema
```

The object `menu.yaml` was created by a user earlier:

```yaml
apiVersion: shop.example.com/v1
kind: Menu
metadata:
  name: summer
spec:
  tea: sencha
```

```bash
kubectl apply -f crd-v1.yaml
kubectl wait --for=condition=Established crd/menus.shop.example.com
sleep 2
kubectl apply -f menu.yaml
kubectl apply -f crd-v1-v2.yaml
kubectl get crd menus.shop.example.com -o jsonpath='{.status.storedVersions}{"\n"}'
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"remove","path":"/spec/versions/0"}]' || true
```

```text
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com created
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com condition met
menu.shop.example.com/summer created
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com configured
["v1","v2"]
The CustomResourceDefinition "menus.shop.example.com" is invalid: status.storedVersions[0]: Invalid value: "v1": missing from spec.versions; v1 was previously a storage version, and must remain in spec.versions until a storage migration ensures no data remains persisted in v1 and removes v1 from status.storedVersions
```

The `status.storedVersions` field remembers every version in which objects were ever written. The server does not let `v1` go: somewhere in etcd the object `summer` lies in this version and cannot be read without it.

First the objects are rewritten, since on a write the server saves them in the current stored version, and then the status is told so:

```bash
kubectl get menus --all-namespaces -o json | kubectl replace -f -
kubectl patch crd menus.shop.example.com --subresource=status --type=merge -p '{"status":{"storedVersions":["v2"]}}'
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"remove","path":"/spec/versions/0"}]'
kubectl get menus.v2.shop.example.com summer -o jsonpath='{.apiVersion} {.spec.tea}{"\n"}'
```

```text
menu.shop.example.com/summer replaced
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
shop.example.com/v2 sencha
```

The versions have the same fields here, so changing `apiVersion` is enough. If they differ, the webhook from [module 10](../10-webhooks/basics.en.md) is needed.

## The order of an upgrade

1. Apply the new CRD: it accepts both old and new objects.
2. Upgrade the operator.
3. Move the objects and the clients.
4. Remove the old version in the next release.

The reverse order is dangerous: the new operator would work with fields the schema does not know yet, and the server silently drops them on a write.

## When to use it

| Way | Fits | Does not fit |
|---|---|---|
| `install.yaml` | one installation, GitOps (see the [GitOps module](../../../kubernetes/modules/20-gitops/overview.en.md)) | different settings |
| Helm with the CRD in `templates/` | the CRD is upgraded with the chart | a CRD shared by several installations |
| Helm with the `crds/` folder | the first installation only | upgrades: Helm no longer touches this folder |
| a separate chart for CRDs | a large operator | a small internal one |
| Operator Lifecycle Manager | a catalogue and automatic upgrades | a cluster without OLM |

## Try it yourself

1. Install the chart with `--set crd.enabled=false` into an empty cluster. What happens?

<details>
<summary>Answer</summary>


The operator starts, but its cache for `TeaShop` does not fill: there is no such type. The manager exits on a timeout and the Pod keeps restarting.


</details>

2. Run `kubectl delete crd teashops.shop.example.com` while shops are running. What remains?

<details>
<summary>Answer</summary>


Nothing: the server deletes all `TeaShop` objects and the garbage collector deletes their Deployments. With finalizers the deletion hangs if the operator is already gone.


</details>

3. Skip `kubectl replace` and correct `storedVersions` at once. What happens?

<details>
<summary>Answer</summary>


The server believes you and lets `v1` be removed, but the object in etcd stays in `v1` and can no longer be read: the server does not know such a version.


</details>

## Beginner mistakes

- ❌ Delete and recreate a CRD to upgrade it → ✅ `kubectl apply --server-side`: deletion destroys the objects.
- ❌ Rely on the `crds/` folder during `helm upgrade` → ✅ upgrade CRDs in a separate step or keep them in the templates.
- ❌ Remove the operator first and the resources later → ✅ the other way round: otherwise nobody removes the finalizers.
- ❌ Tighten the schema within the same version → ✅ a new version or an optional field.

## Summary

- The image is a static file in `distroless` with an exact tag.
- Kustomize builds the installation file, a chart adds settings.
- The CRD is upgraded first and survives the chart's removal.
- A version leaves the CRD after the objects are rewritten.

## Next

This is the last module of the roadmap: the operator has come from a request to the API to a release. A useful next step is to write your own: take an external resource your team creates by hand and describe it with a type. For the cluster it runs in see the [Kubernetes track](../../../kubernetes/overview.en.md).

## Related materials

- [Webhooks and API versions](../10-webhooks/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.en.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.en.md)

## Sources

- [Versions in CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/#upgrade-existing-objects-to-a-new-stored-version)
- [Helm: custom resource definitions](https://helm.sh/docs/chart_best_practices/custom_resource_definitions/)
- [Kubebuilder: distributing your project](https://book.kubebuilder.io/getting-started.html#distribute-your-project)
