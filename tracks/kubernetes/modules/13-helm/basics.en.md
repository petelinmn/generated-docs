---
title: "Helm: basic theory"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 13-helm
part: 2
tags: [helm, chart, values, release, templates]
versions: "Helm 4.3, Kubernetes 1.37.0 (kind v0.34)"
status: draft
updated: 2026-11-23
---

# Helm: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Deployment](../05-deployments/overview.en.md), [06 · Service](../06-services/overview.en.md) · **Time:** ~3 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0) with Helm 4.3, namespace `learn-13`. Helm is a separate program, not part of kubectl; installation: [documentation](https://helm.sh/docs/intro/install/).

## What this module is about

After modules 05–12 a service consists of dozens of manifests: Deployment, Service, ConfigMap, Secret, Ingress. For each environment they have to be copied and edited by hand. The module shows Helm, a Kubernetes package manager that describes a service once with templates and remembers the installation history.

By the end of the module the reader can:

- explain the concepts chart (a package), release (an installation of a package) and values (parameters);
- write a minimal chart and see the result of substitution without installing;
- install, upgrade and roll back a release;
- get an automatic rollback of a failed upgrade and understand what remains in the history.

## Why this is needed

The same service lives in different environments: the number of replicas, the image and the resources change. Copying manifests and editing them by hand is inconvenient and risky. Helm describes the service once with templates and substitutes parameters at install time; it also remembers the install history and can roll back.

## Chart structure

The minimal chart `mini`:

```text
mini/
├── Chart.yaml            chart metadata
├── values.yaml           default values
└── templates/
    ├── _helpers.tpl      named templates (produces no manifest)
    ├── deployment.yaml
    ├── service.yaml
    ├── NOTES.txt         text after installation
    └── tests/test.yaml   release test
```

`Chart.yaml`:

```yaml
apiVersion: v2
name: mini
description: Minimal web chart
type: application
version: 0.1.0        # chart version
appVersion: "1.29"    # application version (informational)
```

`values.yaml`:

```yaml
replicaCount: 2
image:
  repository: nginx
  tag: ""
  pullPolicy: IfNotPresent
service:
  type: ClusterIP
  port: 80
env: {}
resources: {}
```

The command `helm create <name>` creates a chart skeleton with typical templates (Deployment, Service, ServiceAccount, Ingress, HPA, HTTPRoute, a test).

## Templates

Files in `templates/` are Go templates. Actions are written in `{{ … }}`:

```yaml
# templates/deployment.yaml (fragment)
spec:
  replicas: {{ .Values.replicaCount }}
  template:
    spec:
      containers:
        - name: web
          image: "{{ .Values.image.repository }}:{{ .Values.image.tag | default .Chart.AppVersion }}"
          {{- with .Values.env }}
          env:
            {{- range $k, $v := . }}
            - name: {{ $k }}
              value: {{ $v | quote }}
            {{- end }}
          {{- end }}
```

The essentials:

| Construct | Meaning |
|---|---|
| `.Values.x` | a value from `values.yaml`, `-f` and `--set` |
| `.Release.Name`, `.Release.Namespace` | release name and namespace |
| `.Chart.Name`, `.Chart.AppVersion` | `Chart.yaml` fields |
| `\| default X` | a default if empty |
| `\| quote` | wrap in quotes |
| `with`, `range`, `if` | scope, loop, condition |
| `include "name" .` | call a named template from `_helpers.tpl` |
| `nindent N` | a newline and an indent of N spaces |
| `toYaml` | turn a structure into YAML |
| `{{-` and `-}}` | trim whitespace and newlines on the left or right |

A named template in `_helpers.tpl`:

```yaml
{{- define "mini.fullname" -}}
{{- printf "%s-%s" .Release.Name .Chart.Name | trunc 63 | trimSuffix "-" -}}
{{- end -}}
```

## Viewing the result without installing

`helm template` renders manifests locally, without a cluster; `helm lint` checks the chart:

```text
$ helm lint mini
==> Linting mini
[INFO] Chart.yaml: icon is recommended
1 chart(s) linted, 0 chart(s) failed
$ helm template rel mini --set env.A=1 --set resources.limits.cpu=100m
---
# Source: mini/templates/service.yaml
apiVersion: v1
kind: Service
metadata:
  name: rel-mini
…
          image: "nginx:1.29"
          env:
            - name: A
              value: "1"
          resources:
            limits:
              cpu: 100m
```

The image comes from `appVersion` (`1.29`) because `image.tag` is empty; the resource name is `<release>-<chart>`.

## Release lifecycle

```text
$ helm install web mini -n learn-13 --wait --timeout 90s
NAME: web
STATUS: deployed
REVISION: 1
NOTES:
Release web installed in learn-13.
Service: web-mini:80
$ helm list -n learn-13
NAME  NAMESPACE  REVISION  STATUS    CHART       APP VERSION
web   learn-13   1         deployed  mini-0.1.0  1.29
$ helm upgrade web mini -n learn-13 --set replicaCount=3 --set image.tag=1.28 --wait
Release "web" has been upgraded. Happy Helming!
$ helm history web -n learn-13
1  superseded  mini-0.1.0  1.29  Install complete
2  deployed    mini-0.1.0  1.29  Upgrade complete
$ helm rollback web 1 -n learn-13 --wait
Rollback was a success! Happy Helming!
$ helm history web -n learn-13
1  superseded  Install complete
2  superseded  Upgrade complete
3  deployed    Rollback to 1
$ kubectl -n learn-13 get deploy web-mini -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}'
2 nginx:1.29
```

A rollback creates a **new** revision (3) and does not erase the second one. What was actually passed:

```text
$ helm get values web -n learn-13          # only what the user supplied
USER-SUPPLIED VALUES:
image:
  tag: "1.28"
replicaCount: 3
$ helm get values web -n learn-13 -a       # the final values
COMPUTED VALUES:
env: {}
image:
  pullPolicy: IfNotPresent
  repository: nginx
  tag: "1.28"
…
```

Removal: `helm uninstall web -n learn-13` removes the release objects and its history (with `--keep-history` the history stays with the status `uninstalled`).

## Release test

A Pod with the annotation `"helm.sh/hook": test` is started by `helm test`:

```text
$ helm test web -n learn-13
NAME: web
STATUS: deployed
REVISION: 3
TEST SUITE:     web-mini-test
Phase:          Succeeded
```

## A scenario: the prod environment and a failed upgrade

The chart `shop` consists of four files: the description `Chart.yaml`, the default values `values.yaml`, the template `templates/deployment.yaml` and the values file for the production environment `prod.yaml`. The environments differ only in values.

`Chart.yaml`:

```yaml
apiVersion: v2
name: shop
version: 0.1.0
appVersion: "1.29"
```

`values.yaml`:

```yaml
replicaCount: 1
image:
  repository: nginx
  tag: "1.29"
```

`templates/deployment.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: {{ .Release.Name }}-shop
spec:
  replicas: {{ .Values.replicaCount }}
  selector:
    matchLabels: {app: {{ .Release.Name }}-shop}
  template:
    metadata:
      labels: {app: {{ .Release.Name }}-shop}
    spec:
      containers:
        - name: web
          image: "{{ .Values.image.repository }}:{{ .Values.image.tag }}"
          imagePullPolicy: IfNotPresent
```

`prod.yaml`:

```yaml
replicaCount: 2
```

Installation with a values file, then an upgrade to a non-existent image tag waiting for readiness for 25 seconds (`--wait --timeout 25s`), then the same upgrade with `--rollback-on-failure` (in Helm 3 the flag is called `--atomic`). The output is shortened:

```text
$ helm -n learn-13 install web shop -f shop/prod.yaml --wait --timeout 60s
NAME: web
STATUS: deployed
REVISION: 1
$ helm -n learn-13 upgrade web shop -f shop/prod.yaml --set image.tag=9.99.99 --wait --timeout 25s
Error: UPGRADE FAILED: resource not ready, name: web-shop, kind: Deployment, status: InProgress
context deadline exceeded
$ helm -n learn-13 history web
REVISION  STATUS    DESCRIPTION
1         deployed  Install complete
2         failed    Upgrade "web" failed: resource not ready, name: web-shop, kind: Deployment, status: InProgr...
$ kubectl -n learn-13 get pods
NAME                       READY   STATUS             RESTARTS   AGE
web-shop-67d7bd998-4jwx5   0/1     ImagePullBackOff   0          26s
web-shop-f84f4d667-dcbtz   1/1     Running            0          27s
web-shop-f84f4d667-vg8ww   1/1     Running            0          27s
$ helm -n learn-13 upgrade web shop -f shop/prod.yaml --set image.tag=9.99.99 --rollback-on-failure --wait --timeout 25s
Error: UPGRADE FAILED: release web failed, and has been rolled back due to rollback-on-failure being set: resource not ready, ...
$ helm -n learn-13 history web
REVISION  STATUS      DESCRIPTION
1         superseded  Install complete
2         failed      Upgrade "web" failed: resource not ready, ...
3         failed      Upgrade "web" failed: resource not ready, ...
4         deployed    Rollback to 1
$ kubectl -n learn-13 get deploy web-shop -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}'
2 nginx:1.29
```

### Walkthrough

- `-f prod.yaml` overrode `replicaCount: 1` from `values.yaml` with 2, while `image.tag` stayed from the defaults. One chart serves different environments with a set of values files; `--set` takes priority over `-f`.
- The first upgrade did not roll back by itself: Helm waited 25 seconds for readiness, did not get it and declared revision 2 `failed`. But Kubernetes continued the rollout by the Deployment rules ([module 05](../05-deployments/basics.en.md)): two old replicas stayed `Running`, the new one hung in `ImagePullBackOff`. The service did not go down, but the release stayed in the `failed` state and a half-rolled-out Deployment got stuck in the cluster.
- With `--rollback-on-failure` Helm rolled back itself after the timeout: revision 4 `Rollback to 1` with the status `deployed` appeared. A rollback creates a new revision rather than erasing failed ones: 2 and 3 stay in the history.
- After the rollback the Deployment returned to `nginx:1.29` with two replicas, i.e. to the values of revision 1, including `prod.yaml`: Helm stores the values of every revision.
- Diagnosing a failure starts with `kubectl get pods` and `describe`, not with Helm: it only reports that a resource did not become ready.

## How Helm builds the final manifest

The result of an installation is produced in three steps. First Helm merges the values: it takes `values.yaml` from the chart, overlays the `-f` files on it (in the given order, the last one wins) and, on top of everything, `--set`. Then it substitutes the final values into the templates, which gives ordinary Kubernetes manifests, exactly the same as could be written by hand. Finally Helm sends them to the API server and records a revision with the used values in the namespace's Secrets. Because of the last step a rollback returns not only the manifests but also the parameters they were produced with.

Practical rules follow from this model. The defaults in `values.yaml` should give a working minimal installation, and environment files (`prod.yaml`) contain only the differences. Passwords and other secrets are not put into values files in the repository, because values are shown by `helm get values` and are stored in the revision's Secret. Before a rollout it is useful to run `helm lint` and `helm template`: the first catches chart structure errors, the second shows the final manifests, which can be passed to kubeconform or compared with what runs in the cluster.

Helm does not replace understanding the manifests themselves: if a template generated a wrong Deployment, the error shows up in Kubernetes, not in Helm. That is why a chart is first debugged as ordinary manifests and only then turned into a template.

## When to use what

| Task | Solution | Why |
|---|---|---|
| the same service in several environments | a Helm chart and values files | one template, values differ |
| install third-party software (an ingress controller, a database) | a ready chart | version, values and rollback out of the box |
| a few simple manifests for one environment | `kubectl apply` | no templates needed |
| edits over others' manifests without templates | Kustomize ([module 14](../14-kustomize/basics.en.md)) | no template language |
| automatic deployment from Git | Helm + GitOps ([module 20](../20-gitops/basics.en.md)) | the state is described in the repository |

Comparison: in Linux the analogue is a package manager (`apt`, `dnf`): a chart corresponds to a package, a release to an installed package and a chart repository to a package repository ([Linux](../../../linux/overview.en.md)). Unlike OS packages, Helm installs objects into the cluster and keeps the release history in the cluster itself (in Secrets).

## Try it yourself

1. Run `helm template web shop -f shop/prod.yaml` and find the `replicas` value. Is a cluster needed for it?
2. Override the replica count with `--set replicaCount=3` together with `-f prod.yaml`. Which value wins?
3. Upgrade the release to the tag `9.99.99` without `--wait`. What status will `helm list` show and why?

<details>
<summary>Answers</summary>

1. `replicas: 2`; no cluster is needed: `template` only substitutes values and prints the manifests.
2. 3: `--set` takes priority over `-f`, and the file over the defaults.
3. `deployed`: without waiting Helm considers the operation successful right after sending the manifests, and the image problem appears later in the Pods.

</details>

## Beginner mistakes

- ❌ Editing release objects with `kubectl edit` → ✅ change values or templates and run `helm upgrade`.
- ❌ Omitting `--wait` and assuming the application is ready → ✅ `--wait` waits for resource readiness.
- ❌ Forgetting `-n` and installing a release into the wrong namespace → ✅ always specify the namespace.
- ❌ Expecting `helm template` to have checked cluster constraints → ✅ it only renders YAML; for a server check use `--dry-run=server`.
- ❌ Mixing up `version` and `appVersion` → ✅ the first is the chart version, the second is an informational application version.

## Summary

- A chart is a package of templates, a release is its installation in the cluster, values are parameters; a revision stores its own values.
- `helm template` and `helm lint` check the result without installing.
- Environments are told apart by values files (`-f`) and `--set`; `--set` has priority.
- Without `--wait` Helm does not notice startup problems; with `--wait` a failure leaves the release in the `failed` state.
- `--rollback-on-failure` automatically rolls back a failed upgrade with a new revision.

**Next:** Helm solves the task with templates, but not everyone likes them. [Module 14](../14-kustomize/basics.en.md) shows Kustomize, editing manifests without a template language.

## Related materials

- Next: [advanced theory](advanced.en.md) — values precedence, rolling back failed upgrades, hooks, dependencies
- Previous module: [12 · Other workloads](../12-workloads/overview.en.md)
- Configuration: [07 · ConfigMap and Secret](../07-config-and-secrets/overview.en.md)
- A template-free alternative: [14 · Kustomize](../14-kustomize/overview.en.md)

## Sources

- [Helm: Using Helm](https://helm.sh/docs/intro/using_helm/)
- [Helm: Chart Template Guide](https://helm.sh/docs/chart_template_guide/)
- [Helm: Charts](https://helm.sh/docs/topics/charts/)
- [Helm: Chart Tests](https://helm.sh/docs/topics/chart_tests/)
- [Helm CLI: helm install](https://helm.sh/docs/helm/helm_install/)
