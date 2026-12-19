---
title: "kubeconform: advanced theory"
lang: en
track: kubernetes
kind: library
doc: advanced
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubeconform: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basics](basics.en.md). The examples were run with kubeconform 0.8.0; the server is kind, Kubernetes 1.37.0.

## Strict mode

Without `-strict` the schema allows unknown fields and a typo passes silently:

```console
$ kubeconform typo.yaml; echo "exit=$?"
exit=0
$ kubeconform -strict typo.yaml; echo "exit=$?"
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone-strict/deployment-apps-v1.json#' - at '/spec/template/spec/containers/0': additional properties 'imagePullPolcy' not allowed
exit=1
```

The first check ended with `exit=0` even though `imagePullPolcy` is a typo and Kubernetes will ignore such a field (or reject it with `--validate=strict`). `-strict` uses schemas that forbid extra properties and catches the error. In CI almost always enable `-strict`.

## The Kubernetes version

By default the `master` branch of the schemas is used. Pin the check to the version of your cluster:

```console
$ kubeconform -kubernetes-version 1.37.0 -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -kubernetes-version 1.37.0 -strict -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

That way you notice APIs that do not exist in the target version (for example removed `apiVersion`s).

## Resources with CRDs

The default schemas cover only built-in resources. For a `Certificate` from cert-manager:

```console
$ kubeconform cert.yaml; echo "exit=$?"
cert.yaml - Certificate web failed validation: could not find schema for Certificate
exit=1
$ kubeconform -ignore-missing-schemas -summary cert.yaml
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 0, Errors: 0, Skipped: 1
$ kubeconform -summary -schema-location default -schema-location 'https://raw.githubusercontent.com/datreeio/CRDs-catalog/main/{{.Group}}/{{.ResourceKind}}_{{.ResourceAPIVersion}}.json' cert.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Three ways out: skip the unknown (`-ignore-missing-schemas`), add a CRD schema catalog (`-schema-location` — here the datreeio/CRDs-catalog; the `default` keyword keeps the Kubernetes schemas) or generate schemas from the CRD yourself (the `openapi2jsonschema.py` script in the kubeconform repository).

## What to skip and what to forbid

```console
$ kubeconform -skip Certificate -summary mixed.yaml
Summary: 2 resources found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 1
$ kubeconform -reject Deployment -summary mixed.yaml; echo "exit=$?"
mixed.yaml - Deployment web failed validation: prohibited resource kind Deployment
mixed.yaml - Certificate web failed validation: could not find schema for Certificate
Summary: 2 resources found in 1 file - Valid: 0, Invalid: 0, Errors: 2, Skipped: 0
exit=1
```

`-skip` skips a kind (the `Skipped` counter), `-reject` makes a kind prohibited — that is an error (`Errors: 1`). `-ignore-filename-pattern` excludes files by regular expression:

```console
$ kubeconform -ignore-filename-pattern 'legacy' -summary .
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## Output formats

The format is chosen by `-output`: `text` (default), `json`, `junit`, `pretty`, `tap`.

```console
$ kubeconform -output json badtype.yaml; echo "exit=$?"
{
  "resources": [
    {
      "filename": "badtype.yaml",
      "kind": "Deployment",
      "name": "web",
      "version": "apps/v1",
      "status": "statusInvalid",
      "msg": "problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer",
      "validationErrors": [
        {
          "path": "/spec/replicas",
          "msg": "got string, want null or integer"
        }
      ]
    }
  ]
}
exit=1
```

JSON contains `validationErrors` with a path and a message — convenient to parse in a script. `junit` suits CI reports, `tap` is for the Test Anything Protocol:

```console
$ kubeconform -output tap good.yaml
TAP version 13
ok 1 - good.yaml (apps/v1/Deployment//web)
1..1
```

## Stopping at the first error

```console
$ kubeconform -summary badtype.yaml typo.yaml
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubuserc…
Summary: 2 resources found in 2 files - Valid: 1, Invalid: 1, Errors: 0, Skipped: 0
$ kubeconform -strict -exit-on-error -summary badtype.yaml typo.yaml
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercont…
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 1, Errors: 0, Skipped: 0
```

The long messages are truncated here for readability. By default all files are checked; `-exit-on-error` stops at the first error.

## The schema cache

```console
$ mkdir -p cache
$ kubeconform -cache ./cache good.yaml; ls cache | wc -l
1
```

`-cache` takes an **existing** directory: schema files are saved under hash names. In CI cache this directory between runs to speed up the check.

## Use in CI

```yaml
# .github/workflows/manifests.yml (fragment; not executed here)
jobs:
  validate:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Validate manifests
        run: |
          kubeconform -strict -summary \
            -kubernetes-version 1.37.0 \
            -ignore-missing-schemas \
            k8s/
```

The fragment shows only the shape of a step (it was not executed): `kubeconform` must already be installed on the runner.

## What kubeconform does not do

```console
$ kubeconform -summary mismatch.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl apply --dry-run=server -f mismatch.yaml; echo "exit=$?"
exit=1
The Deployment "web" is invalid: spec.template.metadata.labels: Invalid value: {"app":"web"}: `selector` does not match template `labels`
```

The schema does not know that `selector` must match the template labels: kubeconform reported `Valid: 1`. That is a business rule of the API server. It is provided by `kubectl apply --dry-run=server` (a cluster is required).

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [14 · Kustomize](../../modules/14-kustomize/overview.en.md), [13 · Helm](../../modules/13-helm/overview.en.md)
- [cert-manager](../cert-manager/overview.en.md)

## Sources

- [kubeconform: Usage](https://github.com/yannh/kubeconform#usage)
- [kubeconform: Customizing the schema location](https://github.com/yannh/kubeconform#customizing-the-schema-location-with---schema-location)
- [kubectl apply: dry-run](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_apply/)
