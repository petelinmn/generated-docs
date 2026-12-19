---
title: "kubeconform: basic theory"
lang: en
track: kubernetes
kind: library
doc: basics
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-05
---

# kubeconform: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

For a first acquaintance. The examples were run with kubeconform 0.8.0 (Windows, bash) and kubectl 1.36.1; schemas are downloaded from the network.

## Installation

`kubeconform` is a single static Go binary. Ways to get it: GitHub releases, package managers (`brew install kubeconform`), `go install github.com/yannh/kubeconform/cmd/kubeconform@latest`, the image `ghcr.io/yannh/kubeconform`. A binary built with `go install` reports the version `development` in `-v`, so version 0.8.0 was taken from the build module (`go version -m`).

## Checking a file

`good.yaml`:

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

```console
$ kubeconform good.yaml; echo "exit=$?"
exit=0
$ kubeconform -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -verbose -summary good.yaml
good.yaml - Deployment web is valid
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

With no flags the tool is silent if everything is valid and prints one line per problem. `-summary` adds a final line, `-verbose` adds a line for each checked resource. The line `exit=0` is the exit code that CI reads.

## What counts as an error

A field type that does not match the schema:

```console
$ kubeconform badtype.yaml; echo "exit=$?"
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
exit=1
```

The message names the path `/spec/replicas` and explains: a string instead of an integer. Exit code `1`.

## Directories and several files

An argument may be a directory: all `.yaml`, `.yml` and `.json` files are checked recursively.

```console
$ kubeconform -summary manifests; echo "exit=$?"
manifests/b-bad.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
Summary: 3 resources found in 3 files - Valid: 2, Invalid: 1, Errors: 0, Skipped: 0
exit=1
```

An error in one file does not stop the others; the summary says `Invalid: 1` and the exit code is `1`.

## Input from stdin

A dash `-` reads manifests from standard input. This is how you check the output of generators — `helm template`, `kubectl kustomize`:

```console
$ cat good.yaml | kubeconform -summary -
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl kustomize . | kubeconform -summary -
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## Related materials

- [Advanced theory](advanced.en.md)
- [Local cluster, kubectl and manifests](../../modules/03-local-cluster-and-kubectl/overview.en.md)
- [14 · Kustomize](../../modules/14-kustomize/overview.en.md)

## Sources

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [Kubernetes: Managing resources](https://kubernetes.io/docs/concepts/workloads/management/)
