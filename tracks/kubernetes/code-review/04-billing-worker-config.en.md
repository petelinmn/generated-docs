---
title: "04 · Configuration and a password for billing-worker"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 04-billing-worker-config
part: 1
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 04 · Configuration and a password for billing-worker 🟢

🌐 [Русский](04-billing-worker-config.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A background payment processor, `billing-worker` version `2.4.0`. It needs two ordinary settings, `LOG_LEVEL` and `QUEUE_URL`, and a database password.

Requirements:

- The ordinary settings live in the ConfigMap `billing-config` and reach the container as environment variables.
- The database password lives in the Secret `billing-db`. **The repository must not contain the password**: the Secret is created separately (by hand or by an external system) and the manifest only refers to it.
- The application reads the password from the file `/etc/billing/secret/password`, not from an environment variable: variables show up in dumps and child processes.
- The password file is readable only by its owner.

## Code

`manifest.yaml`:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: billing-config
data:
  LOG_LEVEL: info
  QUEUE_URL: amqp://rabbitmq.shop.svc:5672
---
apiVersion: v1
kind: Secret
metadata:
  name: billing-db
type: Opaque
stringData:
  password: hunter2-prod
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: billing-worker
spec:
  replicas: 1
  selector:
    matchLabels:
      app: billing-worker
  template:
    metadata:
      labels:
        app: billing-worker
    spec:
      containers:
        - name: worker
          image: registry.example.com/billing-worker:2.4.0
          env:
            - name: LOG_LEVEL
              valueFrom:
                configMapKeyRef:
                  name: billing-config
                  key: LOGLEVEL
            - name: QUEUE_URL
              valueFrom:
                configMapKeyRef:
                  name: billing-config
                  key: QUEUE_URL
            - name: DB_PASSWORD
              valueFrom:
                secretKeyRef:
                  name: billing-db
                  key: password
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 15 · blocker · a plaintext password in the repository**

The password sits in `stringData` in plain text and, together with the manifest, ends up in git, in its history, in CI logs and in the copies of everyone who cloned the repository. Base64 in `data` is not encryption, so replacing `stringData` with `data` changes nothing. By the requirements the Secret is created separately (`kubectl create secret`, an external secret system, encryption such as SOPS or Sealed Secrets) and the manifest keeps only a reference. Once the password has reached the history, it must be rotated.

**PR comment:** "Blocker: remove the Secret with the password from the repository and rotate the password"

</details>

<details><summary>Problem 2</summary>

**Line 33 · important · no secret volume and no `0400` permissions**

The password file must be readable only by its owner. A Secret volume defaults to `0644`: any process in the container and any user who gets at the filesystem can read the password. It needs a `secret` volume with `defaultMode: 0400` and a mount with `readOnly: true`; to run as non-root, also add an `fsGroup` or a `runAsUser` that matches the file owner.

**PR comment:** "Add a `secret` volume with `defaultMode: 0400`"

</details>

<details><summary>Problem 3</summary>

**Line 39 · blocker · the ConfigMap key is misspelled**

The ConfigMap key is `LOG_LEVEL` while the reference asks for `LOGLEVEL`. The manifest passes validation and applies, but the pod gets stuck in `CreateContainerConfigError` with the event `couldn't find key LOGLEVEL in ConfigMap`. Run `kubectl describe pod` after applying; a reference has `optional: true` to let the pod start without the key, but here the key is mandatory.

**PR comment:** "Fix the key to `LOG_LEVEL`"

</details>

<details><summary>Problem 4</summary>

**Line 45 · important · the password is passed as an environment variable**

The requirement is to read the password from a file. An environment variable is visible through `/proc/<pid>/environ`, ends up in crash dumps, is inherited by every child process and is often printed in logs when the environment is dumped. The Secret is mounted as a volume and the application receives only the file path (`DB_PASSWORD_FILE`).

**PR comment:** "Mount the Secret as a file and pass its path"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** The queue URL in the ConfigMap looks suspicious, but it has no login and no password, only an address inside the cluster. It is an ordinary setting and belongs in a ConfigMap. It would become a secret if it contained `user:password@`.

</details>

<details><summary>Comments that do not count</summary>

The application does not learn about a ConfigMap change until the pod restarts: environment variables are read once at start. For an automatic rollout use a configuration hash in a pod template annotation (Helm, Kustomize `configMapGenerator`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/billing-worker-config/manifest.yaml](code/fixed/billing-worker-config/manifest.yaml), [code/tests/billing-worker-config.bats](code/tests/billing-worker-config.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/billing-worker-config.bats
```

</details>

<details><summary>Related materials</summary>

- [ConfigMap and Secret](../modules/07-config-and-secrets/overview.en.md)
- [Pod and network security](../modules/17-security/overview.en.md)
- [Deployment and ReplicaSet](../modules/05-deployments/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [Kubernetes: Good practices for Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [Kubernetes: Distribute credentials using Secrets](https://kubernetes.io/docs/tasks/inject-data-application/distribute-credentials-secure/)

</details>
