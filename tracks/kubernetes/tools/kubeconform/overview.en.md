---
title: "kubeconform: manifest validation"
lang: en
track: kubernetes
kind: library
doc: overview
slug: kubeconform
part: 2
levels: [1, 2, 3, 4]
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# kubeconform: manifest validation

🌐 [Русский](overview.ru.md) · **English**

> Tool: `kubeconform` — a fast offline check of Kubernetes manifests against JSON schemas, with no cluster access.

## In short

`kubeconform` reads YAML files (or stdin), determines the `apiVersion` and `kind` of each resource, downloads (and caches) the matching JSON Schema and validates the manifest against it. It catches misspelled field names, wrong types and non-existent kinds without connecting to a cluster, so it fits pre-commit hooks and CI. It is the successor of `kubeval`. Versions in the examples: kubeconform 0.8.0, Kubernetes 1.37 schemas.

## Key ideas

- Schema-only validation: syntax and types, not meaning (a selector that matches no labels goes unnoticed).
- `-strict` forbids unknown and duplicated fields — it is what catches typos.
- `-kubernetes-version` picks the schema version; the default is `master`.
- CRDs need their own schemas: `-schema-location` or `-ignore-missing-schemas`.
- Exit code `1` on any problem — a ready-made CI gate.
- Schemas are downloaded from the network; CI and offline setups cache them (`-cache`).

## Minimal example

```console
$ kubeconform good.yaml; echo "exit=$?"
exit=0
$ kubeconform -summary good.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubeconform -verbose -summary good.yaml
good.yaml - Deployment web is valid
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Above, `good.yaml` is an ordinary Deployment. Exit code `0` and empty output mean everything is valid.

## When to use

| Situation | Solution |
|---|---|
| Check manifests before commit and in CI | `kubeconform -strict -summary` |
| Check the result of `helm template` or `kubectl kustomize` | `… \| kubeconform -` |
| Check manifests with CRDs | `-schema-location` with a CRD catalog or `-ignore-missing-schemas` |
| Check meaning (policies, best practices) | not kubeconform: kube-linter, Kyverno, OPA/conftest; see Trivy |
| A check that accounts for the real cluster (admission) | `kubectl apply --dry-run=server` |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands in order, with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | installation, checking files and directories, exit codes |
| [2. Advanced theory](advanced.en.md) | strict mode, the Kubernetes version, CRDs, output formats, CI |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/kubeconform level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/kubeconform level 6` |

## Related materials

- [13 · Helm](../../modules/13-helm/overview.en.md) and [14 · Kustomize](../../modules/14-kustomize/overview.en.md) — sources of manifests to validate
- [05 · Deployment and ReplicaSet](../../modules/05-deployments/overview.en.md)
- [Trivy](../trivy/overview.en.md) — scanning manifests for misconfigurations
- [cert-manager](../cert-manager/overview.en.md) — its CRDs need separate schemas
- [CI/CD · Quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [Schemas: yannh/kubernetes-json-schema](https://github.com/yannh/kubernetes-json-schema)
