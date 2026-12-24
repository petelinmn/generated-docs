---
title: "Kustomize: basic theory"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 14-kustomize
part: 2
tags: [kustomize, overlay, base, namespace, name-prefix, images, replicas]
versions: "Kustomize 5.8.1 (bundled with kubectl 1.36.1), Kubernetes 1.37.0 (kind v0.34)"
status: draft
updated: 2026-11-23
---

# Kustomize: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Deployment](../05-deployments/overview.en.md), [03 · kubectl](../03-local-cluster-and-kubectl/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0) with the commands `kubectl kustomize` and `kubectl apply -k` (Kustomize 5.8.1 bundled with kubectl 1.36.1). Nothing separate needs to be installed.

## What this module is about

[Helm](../13-helm/basics.en.md) solves the task of different environments with templates. Kustomize solves it differently: the source manifests stay ordinary YAML, and the differences between environments are applied on top as transformations. The tool is built into `kubectl`, so nothing extra needs to be installed.

By the end of the module the reader can:

- organise a directory of a base and overlays;
- change the namespace, name prefix, replica count and image tag without editing the base;
- generate a ConfigMap and understand why a hash appears in the name;
- check the result with `kubectl kustomize` before applying.

## Why this is needed

One service is deployed to dev and prod: prod has more replicas, a fresh image, limits and a different configuration. Copying manifests is risky: every fix must be made everywhere. Kustomize keeps the shared part once (the **base**) and describes the environment differences separately (**overlays**), leaving the source files as plain YAML.

## Structure

```text
app/
├── base/
│   ├── deployment.yaml
│   ├── service.yaml
│   └── kustomization.yaml
└── overlays/
    ├── dev/kustomization.yaml
    └── prod/
        ├── kustomization.yaml
        └── resources-patch.yaml
```

`base/kustomization.yaml` simply lists the files:

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
resources:
  - deployment.yaml
  - service.yaml
```

`base/deployment.yaml` is an ordinary Deployment (`web`, `nginx:1.28`, 1 replica), `service.yaml` is a Service on the same `app: web`.

## Overlay

An overlay plugs in the base through `resources` and adds transformations. For dev:

```yaml
# overlays/dev/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-dev
namePrefix: dev-
labels:
  - pairs: {env: dev}
    includeSelectors: true
resources:
  - ../../base
```

```text
$ kubectl kustomize overlays/dev
apiVersion: v1
kind: Service
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  ports:
  - port: 80
  selector:
    app: web
    env: dev
---
apiVersion: apps/v1
kind: Deployment
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  replicas: 1
  selector:
    matchLabels:
      app: web
      env: dev
…
```

The result: names with the `dev-` prefix, the namespace filled in, the label `env: dev` added to the `selector` as well (because of `includeSelectors: true`). The base files did not change.

For prod we change the replicas and the image:

```yaml
# overlays/prod/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-prod
namePrefix: prod-
labels:
  - pairs: {env: prod}
resources:
  - ../../base
replicas:
  - name: web
    count: 3
images:
  - name: nginx
    newTag: "1.29"
```

```text
$ kubectl kustomize overlays/prod | grep -E "replicas|image:"
  replicas: 3
      - image: nginx:1.29
```

Here `labels` has no `includeSelectors`: the label `env: prod` landed on the objects but not in the selectors (the Service `selector` stayed `app: web`).

## Applying

The commands are the same as for ordinary manifests, but with the `-k` flag and a directory:

```text
$ kubectl apply -k overlays/prod
configmap/prod-app-config-dfk4bdbtkk created
service/prod-web created
deployment.apps/prod-web created
$ kubectl get -k overlays/prod
NAME                                   DATA   AGE
configmap/prod-app-config-47668c6k28   1      35s
…
$ kubectl delete -k overlays/prod
configmap "prod-app-config-47668c6k28" deleted from learn-14-prod namespace
service "prod-web" deleted from learn-14-prod namespace
deployment.apps "prod-web" deleted from learn-14-prod namespace
```

The overlay's namespace must exist beforehand: Kustomize does not create it.

```text
$ kubectl apply -k overlays/nons          # namespace: learn-14-missing
Error from server (NotFound): error when creating "overlays/nons": namespaces "learn-14-missing" not found
```

To create the namespace together with the application, add a Namespace manifest to `resources`.

## Main transformers

| Field | What it does |
|---|---|
| `namespace` | sets the namespace on all objects |
| `namePrefix`, `nameSuffix` | adds a prefix or suffix to names and updates references |
| `labels` | adds labels (with `includeSelectors: true` — to selectors too) |
| `images` | changes an image (`newName`, `newTag`) by name |
| `replicas` | sets the replica count by resource name |
| `patches` | edits fields (more in [advanced theory](advanced.en.md#patches)) |
| `configMapGenerator`, `secretGenerator` | create ConfigMaps and Secrets |

## A scenario: a complete directory and a configuration change

The complete example directory. `base/deployment.yaml` reads variables from the ConfigMap `app-config`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 1
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
          envFrom:
            - configMapRef: {name: app-config}
```

`base/service.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80}]
```

`base/kustomization.yaml` lists the files and generates the ConfigMap from a literal:

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
resources: [deployment.yaml, service.yaml]
configMapGenerator:
  - name: app-config
    literals: [LOG_LEVEL=info]
```

`overlays/prod/kustomization.yaml` sets the namespace and prefix, specifies 2 replicas, a new image tag and overrides a value in the generated ConfigMap (`behavior: merge`):

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14
namePrefix: prod-
resources: [../../base]
replicas:
  - {name: web, count: 2}
images:
  - {name: nginx, newTag: "1.29"}
configMapGenerator:
  - name: app-config
    behavior: merge
    literals: [LOG_LEVEL=warn]
```

Viewing the result, applying, then changing `LOG_LEVEL=warn` to `error` in the file and applying again (the output of `kubectl kustomize` is filtered with `grep`):

```text
$ kubectl kustomize overlays/prod | grep -E "name:|replicas|image:|LOG_LEVEL|configMapRef"
  LOG_LEVEL: warn
  name: prod-app-config-dfk4bdbtkk
  name: prod-web
  name: prod-web
  replicas: 2
        - configMapRef:
            name: prod-app-config-dfk4bdbtkk
        image: nginx:1.29
        name: web
$ kubectl apply -k overlays/prod
configmap/prod-app-config-dfk4bdbtkk created
service/prod-web created
deployment.apps/prod-web created
$ kubectl -n learn-14 get deploy
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
prod-web   2/2     2            2           12s
$ sed -i 's/LOG_LEVEL=warn/LOG_LEVEL=error/' overlays/prod/kustomization.yaml
$ kubectl apply -k overlays/prod
configmap/prod-app-config-68d5cgcdf4 created
service/prod-web unchanged
deployment.apps/prod-web configured
$ kubectl -n learn-14 get cm,rs
NAME                                   DATA   AGE
configmap/prod-app-config-68d5cgcdf4   1      12s
configmap/prod-app-config-dfk4bdbtkk   1      25s

NAME                                  DESIRED   CURRENT   READY   AGE
replicaset.apps/prod-web-57cd97d57f   0         0         0       25s
replicaset.apps/prod-web-5d57445d84   2         2         2       12s
```

(the service line `configmap/kube-root-ca.crt`, present in every namespace, is omitted from the output.)

### Walkthrough

- In the final manifest the ConfigMap got a name with a suffix (`prod-app-config-dfk4bdbtkk`): it is a hash of the content. Kustomize itself substituted the same name into the Deployment's `configMapRef`, so the reference keeps working although the name changed.
- Value priority: the base set `info`, the overlay overrode it with `warn` (`behavior: merge`), and `warn` ended up in the result.
- After changing the value to `error` the hash became different (`68d5cgcdf4`), so a **new** ConfigMap appeared and the Deployment refers to it. The reference in the Pod template changed, so a new ReplicaSet (`5d57445d84`, 2 Pods) was created and the old one was scaled to 0. This gives a rollout on a configuration change. With an ordinary ConfigMap without a hash the environment variables in running Pods would not have been updated ([module 07](../07-config-and-secrets/basics.en.md)).
- The old ConfigMap `…dfk4bdbtkk` stayed in the cluster: `apply -k` without `--prune` deletes nothing. Such leftovers are cleaned manually or `--prune` with a label is enabled.
- The namespace had to be created beforehand: Kustomize does not create it.

## How Kustomize builds the result

Kustomize works as a pipeline. It reads `kustomization.yaml`, loads the files and directories listed in `resources` (a directory must contain its own `kustomization.yaml`, which is why an overlay includes the base as `../../base`), then applies the transformations in turn and prints the final manifests. The source files are not changed: the result exists only in the output. That is why `kubectl kustomize` is safe and good for checks in CI, and `kubectl diff -k` shows the difference from the cluster.

Two rules follow from this model. First, environment differences must be expressed with transformations, not file copies: if an overlay contains a whole copy of a Deployment, the point of the base disappears, since a fix has to be made in every copy. Second, everything that Kustomize renames (a prefix, a suffix, a generator hash) it updates itself in references inside the set: in `configMapRef`, `secretKeyRef` and `serviceName`. References to objects outside the set are unknown to it and must be written with the prefix in mind by hand.

A typical repository layout: a `base/` directory with the shared service description and an `overlays/` directory with subdirectories `dev`, `staging`, `prod`. Overlays are thin: from a few lines to one or two files with edits. If an overlay grows, this is a signal that some differences should move into the base or become a component ([advanced theory](advanced.en.md)).

## What to check on a failure

If after `kubectl apply -k` the application behaves differently from what is expected, the order of actions is this. First run `kubectl kustomize <directory>` and read the final YAML: the namespace, names, labels and image in it are already final, and a mismatch with expectations is visible at once. Then compare with the cluster through `kubectl diff -k <directory>`. If a Deployment did not roll out after a configuration change, check that the ConfigMap was created by a generator (the name has a hash): an ordinary file in `resources` gets no hash, and Pods will not notice its changes. If a Service does not find Pods, look at the selectors: the `includeSelectors` parameter of `labels` adds the label to selectors too, and such a Service stops matching Pods that did not get the label ([module 06](../06-services/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| own manifests in several environments | Kustomize | plain YAML, differences kept apart |
| values, loops and conditions, a package for others | Helm ([module 13](../13-helm/basics.en.md)) | a template language and chart repositories |
| editing someone else's chart or manifest | Kustomize over the `helm template` output | no need to fork |
| a rollout on a configuration change | `configMapGenerator` | a hash in the name |
| one environment, once | `kubectl apply -f` | enough |

Comparison with Helm: Kustomize has no template language, no concept of a release or rollback history, but the source files stay valid YAML and are checked by ordinary tools. Helm is more convenient as a way of distributing a package, Kustomize as a way of tuning one's own manifests, and the two are often used together. For moving between environments in CI/CD both fit GitOps ([module 20](../20-gitops/basics.en.md)).

## Try it yourself

1. Add `nameSuffix: -v1` to the overlay. How does the ConfigMap name in `configMapRef` change?
2. Remove `behavior: merge` from the overlay's `configMapGenerator`. What will `kubectl kustomize` report?
3. In `images` replace `newTag` with `newName: busybox`. Which image will end up in the Deployment?

<details>
<summary>Answers</summary>

1. The suffix goes before the hash: `prod-app-config-v1-dfk4bdbtkk`, and the same name ends up in `configMapRef`.
2. An error: `id … ConfigMap … Name:"app-config" exists; behavior must be merge or replace`. A generator with the same name in the overlay without `behavior` conflicts with the base one.
3. `busybox:1.28`: `newName` changes only the name, and the tag stays the old one (`1.28` from the base) because `newTag` is not set.

</details>

## Beginner mistakes

- ❌ Copying the base into every overlay → ✅ put only the differences in an overlay.
- ❌ Applying the directory with `kubectl apply -f` → ✅ `kubectl apply -k`.
- ❌ Expecting the namespace to be created by itself → ✅ create it beforehand or include a Namespace in `resources`.
- ❌ Using the deprecated `commonLabels` → ✅ `labels` (Kustomize warns `'commonLabels' is deprecated`).
- ❌ Not looking at the result before applying → ✅ `kubectl kustomize` or `kubectl diff -k`.

## Summary

- Kustomize keeps a base and overlays as plain YAML and applies environment differences as transformations.
- Built-in transformations change the namespace, names, labels, images and replica count.
- `configMapGenerator` adds a hash to the name, and a configuration change triggers a Deployment rollout.
- The result is checked with `kubectl kustomize` before `kubectl apply -k`.
- Old generated objects and the namespace are neither deleted nor created by Kustomize itself.

**Next:** the manifests are described but still applied by hand. [Module 15](../15-autoscaling/basics.en.md) starts the operations topic with autoscaling.

## Related materials

- Next: [advanced theory](advanced.en.md) — patches, generators, replacements, components
- Previous module: [13 · Helm](../13-helm/overview.en.md)
- Deployment and images: [05 · Deployment](../05-deployments/overview.en.md)
- Configuration: [07 · ConfigMap and Secret](../07-config-and-secrets/overview.en.md)

## Sources

- [Kubernetes: Declarative Management using Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [Kustomize: kustomization.yaml reference](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/)
- [Kustomize: labels](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/labels/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Kustomize: replicas](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/replicas/)
