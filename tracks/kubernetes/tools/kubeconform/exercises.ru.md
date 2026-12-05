---
title: "Упражнения: kubeconform"
lang: ru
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

# Упражнения: kubeconform

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Найти ошибку типа

**Задача:** проверьте `app.yaml`, в котором `containerPort` указан строкой, и найдите путь ошибки.

**Ожидаемый результат:** ошибка с путём вида `/spec/template/spec/containers/0/ports/0/containerPort` и `exit=1`.

<details><summary>Подсказка</summary>

`kubeconform file; echo $?`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Опечатка в строгом режиме

**Задача:** проверьте манифест с полем `replica` вместо `replicas` без `-strict` и с ним.

**Ожидаемый результат:** первый запуск молча проходит, второй сообщает о лишнем свойстве.

<details><summary>Подсказка</summary>

`-strict` ищет лишние свойства.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Проверка kustomize с CRD

**Задача:** соберите `kustomization.yaml` из Deployment и Certificate и проверьте через конвейер так, чтобы CRD не ломал проверку, но kind проверялись по схемам.

**Ожидаемый результат:** `Valid: 1, … Skipped: 1`.

<details><summary>Подсказка</summary>

`kubectl kustomize . | kubeconform -ignore-missing-schemas -summary -`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Шлюз для CI

**Задача:** напишите скрипт `check.sh`, который проверяет каталог `k8s/` с `-strict`, версией 1.37.0, кэшем и завершается с кодом проверки; покажите запуск на каталоге с одним невалидным файлом.

**Ожидаемый результат:** сообщение об ошибке и `exit=1`.

<details><summary>Подсказка</summary>

`mkdir -p` для кэша и `set -euo pipefail`.

</details>

<details><summary>Решение</summary>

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
