---
title: "ConfigMap and Secret: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 07-config-and-secrets
part: 1
tags: [configmap, secret, environment-variables, volume, base64]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# ConfigMap and Secret: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-07`: `kubectl create namespace learn-07`.

## What this module is about

An image is built once but runs in different environments where database addresses, log levels and passwords differ. [Module 06](../06-services/basics.en.md) gave the application a stable address, and this module decides how to pass it settings without rebuilding the image and without keeping secrets in code.

By the end of the module the reader can:

- create a ConfigMap and a Secret from values, files and manifests;
- pass them into a Pod as environment variables and files;
- explain which methods pick up changes "on the fly" and which do not;
- understand that a Secret protects by access, not by encryption (base64 is not a cipher).

## Why it matters

An image is built once and run in different places: development, tests, production. Database addresses, passwords and flags must not be "baked" into the image. ConfigMap and Secret let you change settings without rebuilding the image and keep them apart from code.

## ConfigMap

### Creation

**Code:** [`examples/01-config.yaml`](code/examples/01-config.yaml), [`examples/02-create-from-sources.sh`](code/examples/02-create-from-sources.sh)

Three ways: from values, from a file, from a variables file.

```text
$ kubectl -n learn-07 create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 --from-file=nginx.conf
configmap/app-config created
$ kubectl -n learn-07 get cm app-config -o jsonpath='{.data}'
{"MODE":"prod","TIMEOUT":"30","nginx.conf":"server { listen 80; }\n"}
```

`--from-file` puts the file content under a key equal to the file name (`nginx.conf`). For an `app.env` file with `KEY=value` pairs:

```text
$ kubectl -n learn-07 create configmap from-env --from-env-file=app.env
$ kubectl -n learn-07 get cm from-env -o jsonpath='{.data}'
{"GREETING":"hello","LOG_LEVEL":"debug"}
```

`--from-env-file` cannot be mixed with `--from-file` and `--from-literal`:

```text
error: from-env-file cannot be combined with from-file or from-literal
```

As a manifest a ConfigMap looks like this:

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: app-config
data:
  MODE: prod
  TIMEOUT: "30"
  nginx.conf: |
    server { listen 80; }
```

Values are always strings: the number `30` must be quoted. Key names are Latin letters, digits, `-`, `_`, `.`:

```text
error: "bad key" is not a valid key name for a ConfigMap: a valid config key must consist of alphanumeric characters, '-', '_' or '.' …
```

## Secret

A Secret is created the same way, but values are stored in base64:

```text
$ kubectl -n learn-07 create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!'
secret/db created
$ kubectl -n learn-07 get secret db -o yaml
data:
  password: UzNjcjN0IQ==
  username: YWRtaW4=
$ kubectl -n learn-07 get secret db -o jsonpath='{.data.password}' | base64 -d
S3cr3t!
```

> ⚠️ base64 is an encoding, not encryption. Anyone who can read a Secret decodes the value with one command.

In a manifest the `stringData` field is more convenient: values are written as plain text, and the API stores them in `data` in base64.

```yaml
apiVersion: v1
kind: Secret
metadata: {name: db2}
stringData:
  token: plain-text-in-manifest
```

```text
$ kubectl -n learn-07 get secret db2 -o jsonpath='{.data.token}'
cGxhaW4tdGV4dC1pbi1tYW5pZmVzdA==
```

`kubectl describe secret` does not show values, only sizes:

```text
$ kubectl -n learn-07 describe secret db
Data
====
password:  7 bytes
username:  5 bytes
```

The default type is `Opaque` (arbitrary data). A manifest with `stringData` cannot be stored in Git safely: the values lie as plain text (see the [expert theory](expert.en.md#external-secret-stores-and-alternatives)).

## How to attach to a pod

**Code:** [`examples/03-app-pod.yaml`](code/examples/03-app-pod.yaml), [`examples/04-inside-the-pod.sh`](code/examples/04-inside-the-pod.sh)

A pod that uses both objects in three ways:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: app}
spec:
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: APP_MODE
          valueFrom: {configMapKeyRef: {name: app-config, key: MODE}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: db, key: password}}
      envFrom:
        - configMapRef: {name: from-env}
      volumeMounts:
        - {name: cfg, mountPath: /etc/cfg}
        - {name: sec, mountPath: /etc/sec, readOnly: true}
  volumes:
    - name: cfg
      configMap: {name: app-config}
    - name: sec
      secret: {secretName: db}
```

- `env` + `valueFrom` — one value under the chosen variable name.
- `envFrom` — all keys of the object at once as variables; a `prefix` can be set.
- `volumes` + `volumeMounts` — every key becomes a file.

### Environment variables

```text
$ kubectl -n learn-07 exec app -- env | grep -E "^(APP_MODE|DB_PASSWORD|LOG_LEVEL|GREETING)="
GREETING=hello
LOG_LEVEL=debug
APP_MODE=prod
DB_PASSWORD=S3cr3t!
```

The variables from `envFrom` (`GREETING`, `LOG_LEVEL`) came from the ConfigMap `from-env`. A secret in a variable is also visible in `/proc/1/environ`: `cat /proc/1/environ | tr '\0' '\n'` inside the container shows `DB_PASSWORD=S3cr3t!`.

### Files

```text
$ kubectl -n learn-07 exec app -- ls -la /etc/cfg
drwxrwxrwx .
drwxr-xr-x ..
drwxr-xr-x ..2026_11_22_18_24_28.326056211
lrwxrwxrwx ..data -> ..2026_11_22_18_24_28.326056211
lrwxrwxrwx MODE -> ..data/MODE
lrwxrwxrwx TIMEOUT -> ..data/TIMEOUT
lrwxrwxrwx nginx.conf -> ..data/nginx.conf
$ kubectl -n learn-07 exec app -- cat /etc/cfg/MODE
prod
```

Each key is a file (in fact a symbolic link to `..data/<key>`; the trick is needed for atomic updates). In our kind the ConfigMap volume is mounted read-only (`ext4`), while the Secret volume is mounted as `tmpfs` (in memory), so the secret does not reach the node's disk:

```text
/dev/sdd on /etc/cfg type ext4 (ro,relatime)
tmpfs on /etc/sec type tmpfs (ro,relatime,size=32736456k,noswap)
```

## A scenario: the shop's settings and password

The `shop` application needs a log level, a feature-flag file and a database password. The level and the password are passed as environment variables, the flags are mounted as a file. One manifest `cfg.yaml` creates a ConfigMap, a Secret and a Pod (`stringData` allows writing the password in clear text — the API server itself stores it in `data` as base64):

```yaml
apiVersion: v1
kind: ConfigMap
metadata: {name: shop-config}
data:
  LOG_LEVEL: info
  feature.flags: |
    new_checkout=false
---
apiVersion: v1
kind: Secret
metadata: {name: shop-db}
type: Opaque
stringData:
  DB_PASSWORD: s3cret-pass
---
apiVersion: v1
kind: Pod
metadata: {name: shop}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: LOG_LEVEL
          valueFrom: {configMapKeyRef: {name: shop-config, key: LOG_LEVEL}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: shop-db, key: DB_PASSWORD}}
      volumeMounts:
        - {name: cfg, mountPath: /etc/shop}
  volumes:
    - name: cfg
      configMap: {name: shop-config}
```

Then the ConfigMap values are changed in the running Pod and a minute later it is checked what the application saw (`show` prints the variable `LOG_LEVEL`, the file `LOG_LEVEL` and the flags file):

```text
$ kubectl -n learn-s07 apply -f cfg.yaml
configmap/shop-config created
secret/shop-db created
pod/shop created
$ show
env: info | file: info | flags: new_checkout=false
$ kubectl -n learn-s07 patch cm shop-config --type merge -p '{"data":{"LOG_LEVEL":"debug","feature.flags":"new_checkout=true\n"}}'
$ show        # immediately, and after 15, 30 and 45 seconds
env: info | file: info | flags: new_checkout=false
$ show        # after 60 seconds
env: info | file: debug | flags: new_checkout=true
$ kubectl -n learn-s07 get secret shop-db -o jsonpath='{.data.DB_PASSWORD}'
czNjcmV0LXBhc3M=
$ kubectl -n learn-s07 get secret shop-db -o jsonpath='{.data.DB_PASSWORD}' | base64 -d
s3cret-pass
$ kubectl -n learn-s07 describe secret shop-db | tail -3
DB_PASSWORD:  11 bytes
```

### Walkthrough

- The environment variable `LOG_LEVEL` stayed `info` after a minute: a process's environment variables are set **once at container start** and do not change. For the application to see the new value the Pod must be recreated (for a Deployment — `kubectl rollout restart`).
- Files mounted from a ConfigMap were updated: after about a minute `LOG_LEVEL` and `feature.flags` contain the new values. The kubelet periodically syncs mounted volumes, so a delay of up to a minute and more is normal, and the application must be able to re-read the file.
- In the check the values changed within 60 seconds, but there is no guarantee of the term: the delay depends on the kubelet's sync period and cache.
- A Secret does not encrypt: the value in `data` is `base64`, and `base64 -d` returns the password. `describe secret` does not show values (only the size), but anyone with the `get` right on the Secret can read them. Protection is built with access rights ([module 10](../10-namespaces-and-rbac/basics.en.md)), etcd encryption and external secret stores.
- The password in a Pod is available as an environment variable: it is visible through `printenv` to anyone who can run a command in the container and may get into the application's dumps and logs. Mounting a secret as a file is usually safer.

## How to choose a way of passing

Environment variables are simple and supported by any application but are not updated without recreating the Pod and get into an environment dump. Files are updated on the fly, suit large configurations (nginx, flag files) and applications that can re-read configuration on a signal or timer. In practice small values and "startup passwords" are passed as variables, bulky and changeable configurations as files. If an application reads configuration only at startup, a ConfigMap change requires a restart, and the Deployment must be restarted together with the change (for example, with a configuration hash in the Pod template's annotation).

A separate question is what to keep in the cluster at all. ConfigMap and Secret suit environment settings. Application data (orders, users) is kept in a database or volumes ([module 08](../08-storage/basics.en.md)), not in a ConfigMap, whose size is limited to 1 MiB.

## When to use what

| Data | Object | Method | Why |
|---|---|---|---|
| a log level, a mode | ConfigMap | an environment variable | simple |
| a configuration file (nginx.conf) | ConfigMap | a volume file | updated without recreation |
| a password, token, key | Secret | a file or variable | access is limited by rights |
| secrets in Git without disclosure | Sealed Secrets, SOPS, External Secrets | an encrypted manifest | no clear text in the repository |
| secrets with rotation and audit | Vault, a cloud store | an external operator | centralised control |
| application data | a database or a volume | — | a ConfigMap is limited to 1 MiB |

Comparison: in Docker the analogues are `--env`, `--env-file` and Docker secrets; in the twelve-factor approach configuration lives in the environment ([the configuration recipe in Python](../../../python/recipes/config-management/overview.en.md)). Kubernetes adds separate storage of settings and access rights to them.

## Try it yourself

1. Change `LOG_LEVEL` in the ConfigMap. What value will the environment variable see in the running Pod and when?
2. After how long will the file in the volume show the new value? Is the term guaranteed?
3. Decode the Secret's value with a one-line command.
4. How to make a Pod pick up the new value of a variable?

<details>
<summary>Answers</summary>

1. The former (`info`), and never, until the Pod is recreated: environment variables are set at container start.
2. In the check — about a minute (at 45 seconds still the old value, at 60 the new one). The term is not guaranteed: it depends on the kubelet's sync period.
3. `kubectl get secret shop-db -o jsonpath='{.data.DB_PASSWORD}' | base64 -d` prints `s3cret-pass`.
4. Recreate the Pod: for a single Pod delete and apply again, for a Deployment `kubectl rollout restart deploy/<name>`.

</details>

## Beginner mistakes

- ❌ Considering a Secret encrypted → ✅ it is base64; restrict access with RBAC and encrypt etcd ([expert theory](expert.en.md#encrypting-secrets-in-etcd)).
- ❌ Writing a number in a ConfigMap without quotes (`TIMEOUT: 30`) → ✅ values are strings: `"30"`.
- ❌ Storing passwords in a ConfigMap → ✅ passwords and tokens go in a Secret.
- ❌ Expecting environment variables to update after editing a ConfigMap → ✅ variables are fixed at container start ([advanced](advanced.en.md#updating-values)).
- ❌ Committing a Secret manifest with `stringData` to Git → ✅ use an external secret store or encryption (Sealed Secrets, SOPS).

## Summary

- A ConfigMap stores non-secret settings, a Secret stores secret ones; both separate configuration from the image.
- Values get into a Pod as environment variables (fixed at start) or as files (updated in about a minute).
- A Secret encodes values in base64 but does not encrypt: protection is access rights, etcd encryption and external stores.
- For applications that read configuration only at startup, a change requires restarting Pods.
- Large and changeable data is not kept in a ConfigMap: the limit is 1 MiB.

**Next:** Pods are disposable, and data inside them disappears with them. [Module 08](../08-storage/basics.en.md) shows volumes and PersistentVolumeClaim for persistent storage.

## Related materials

- Next: [advanced](advanced.en.md) — updating, `subPath`, `immutable`, missing references
- Next module: [08 · Storage](../08-storage/overview.en.md)
- Previous module: [06 · Service and networking](../06-services/overview.en.md)
- In other tracks: [DI, configuration and logging in C#](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/)
- [Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [Configure a Pod to Use a ConfigMap](https://kubernetes.io/docs/tasks/configure-pod-container/configure-pod-configmap/)
- [Distribute Credentials Securely Using Secrets](https://kubernetes.io/docs/tasks/inject-data-application/distribute-credentials-secure/)
- [Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
