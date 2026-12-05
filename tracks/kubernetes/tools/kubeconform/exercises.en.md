---
title: "Exercises: kubeconform"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-05
---

# Exercises: kubeconform

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Find a type error

**Task:** validate `app.yaml` in which `containerPort` is a string and find the error path.

**Expected result:** an error with a path like `/spec/template/spec/containers/0/ports/0/containerPort` and `exit=1`.

<details><summary>Hint</summary>

`kubeconform file; echo $?`.

</details>

<details><summary>Solution</summary>

`app.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          ports:
            - containerPort: "80"
```

```console
$ kubeconform app.yaml; echo "exit=$?"
app.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: … - at '/spec/template/spec/containers/0/ports/0/containerPort': got string, want integer
exit=1
```

</details>

## 2. 🟡 A typo in strict mode

**Task:** check a manifest with `replica` instead of `replicas` without and with `-strict`.

**Expected result:** the first run passes silently, the second reports an additional property.

<details><summary>Hint</summary>

`-strict` looks for additional properties.

</details>

<details><summary>Solution</summary>

`app.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replica: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```console
$ kubeconform -summary app.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -strict -summary app.yaml
app.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: … - at '/spec': additional properties 'replica' not allowed
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 1, Errors: 0, Skipped: 0
```

</details>

## 3. 🟡 Validating kustomize with a CRD

**Task:** build a `kustomization.yaml` from a Deployment and a Certificate and validate it through a pipe so the CRD does not break the check while built-in kinds are validated against schemas.

**Expected result:** `Valid: 1, … Skipped: 1`.

<details><summary>Hint</summary>

`kubectl kustomize . | kubeconform -ignore-missing-schemas -summary -`.

</details>

<details><summary>Solution</summary>

`deploy.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

`cert.yaml`:

```yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata:
  name: web
spec:
  secretName: web-tls
  dnsNames: [web.example.com]
  issuerRef: {name: ca, kind: Issuer}
```

`kustomization.yaml`:

```yaml
resources:
  - deploy.yaml
  - cert.yaml
```

```console
$ kubectl kustomize . | kubeconform -ignore-missing-schemas -summary -
Summary: 2 resources found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 1
```

</details>

## 4. 🔴 A CI gate

**Task:** write a `check.sh` script that validates the `k8s/` directory with `-strict`, version 1.37.0 and a cache and exits with the check's exit code; show a run on a directory with one invalid file.

**Expected result:** an error message and `exit=1`.

<details><summary>Hint</summary>

`mkdir -p` for the cache and `set -euo pipefail`.

</details>

<details><summary>Solution</summary>

`check.sh`:

```text
#!/usr/bin/env bash
set -euo pipefail
mkdir -p .schema-cache
kubeconform -strict -summary -kubernetes-version 1.37.0 -cache .schema-cache k8s/
```

`k8s/a.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

`k8s/b.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: "2"
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```console
$ bash check.sh; echo "exit=$?"
k8s/b.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: … - at '/spec/replicas': got string, want null or integer
Summary: 2 resources found in 2 files - Valid: 1, Invalid: 1, Errors: 0, Skipped: 0
exit=1
```

</details>
