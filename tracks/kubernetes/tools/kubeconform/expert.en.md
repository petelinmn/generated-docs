---
title: "kubeconform: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubeconform: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basics](basics.en.md) and the [advanced theory](advanced.en.md). kubeconform 0.8.0.

## Flag reference

| Flag | Meaning | Default |
|---|---|---|
| `-strict` | forbid unknown and duplicated fields | off |
| `-kubernetes-version` | schema version (`1.37.0`) | `master` |
| `-schema-location` | schema path template (repeatable; `default` is the Kubernetes schemas) | yannh/kubernetes-json-schema schemas |
| `-ignore-missing-schemas` | skip resources without a schema | off |
| `-skip` | comma-separated kinds or GVKs to skip | — |
| `-reject` | comma-separated kinds or GVKs to prohibit | — |
| `-ignore-filename-pattern` | regular expression of paths to exclude (repeatable) | — |
| `-output` | `text`, `json`, `junit`, `pretty`, `tap` | `text` |
| `-summary` | a final summary line | off |
| `-verbose` | a result for each resource | off |
| `-cache` | an existing schema cache directory | no cache |
| `-n` | number of concurrent checks | 4 |
| `-exit-on-error` | stop at the first error | off |
| `-insecure-skip-tls-verify` | do not verify the TLS certificate when downloading schemas | off |
| `-debug` | debug output | off |

Exit codes, verified by running: `0` — all resources are valid (or skipped), `1` — there is an invalid resource or an error (no schema, a prohibited kind, a parse error).

## Internals

- **Discovery.** Files are read as a stream of YAML documents; `apiVersion` and `kind` are taken from each. A document without `apiVersion` is a parse error (`missing 'apiVersion' key`).
- **Schema.** The default path template is built from the Kubernetes version, the `-strict` suffix and the kind: files like `…/master-standalone-strict/deployment-apps-v1.json` in the yannh/kubernetes-json-schema repository (see the error message above). "Standalone" schemas have no external `$ref`s, so they can be checked without loading dependencies.
- **Validation.** The document is converted to JSON and checked by a JSON Schema library. No cluster is needed, hence no authorization, admission controllers or defaulting.
- **Parallelism.** Resources are checked by several goroutines (`-n`); output order is not guaranteed.
- **Cache.** Downloaded schemas are stored in `-cache` under a hash of the address.

## Gotchas

- **Without `-strict` typos pass** (see above) — and even with `-strict` the meaning of a manifest is not checked:

```console
$ kubeconform -summary mismatch.yaml
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
$ kubectl apply --dry-run=server -f mismatch.yaml; echo "exit=$?"
exit=1
The Deployment "web" is invalid: spec.template.metadata.labels: Invalid value: {"app":"web"}: `selector` does not match template `labels`
```
- **An unknown kind is an error**, not a skip: CRDs always need `-schema-location` or `-ignore-missing-schemas`. But `-ignore-missing-schemas` also hides **typos in kind** (`Deploymnt` is simply skipped), so adding schemas is better.
- **`-cache` does not create the directory**: `failed opening cache folder` if it is missing.
- **The `master` schemas change**: a check today and in a year may differ; pin `-kubernetes-version`.
- **The network.** The first run downloads schemas from GitHub; an air-gapped network needs its own `-schema-location` (a mirror or a local directory).
- **Paths on Windows** are printed with backslashes.
- **An empty document** (`---` with no content) is skipped without an error.

## Trade-offs and alternatives

| Tool | What it does | When to choose |
|---|---|---|
| kubeconform | schema, offline, very fast | a CI and pre-commit gate |
| `kubectl apply --dry-run=server` | a real check by the API server, admission, defaulting | a cluster is available; catches semantic errors |
| `kubectl apply --dry-run=client` | a local check without a server | a quick draft, weaker than the schema |
| kubeval | the predecessor | unmaintained, replace with kubeconform |
| kube-linter, Kyverno CLI, conftest | policies and best practices | security and style requirements |
| Trivy `config` | misconfigurations, including IaC | one scanner for images and manifests |

## Interview questions

<details><summary>1. What does kubeconform check and what does it not?</summary>

That each resource matches the JSON schema of its `apiVersion`/`kind`: types, required fields, and with `-strict` unknown fields. It does not check meaning (selector vs labels), policies, defaulting or admission: use `kubectl apply --dry-run=server` for those.

→ [advanced](advanced.en.md#what-kubeconform-does-not-do)

</details>

<details><summary>2. Why is `-strict` needed?</summary>

Without it the schema allows unknown fields and a typo (`imagePullPolcy`) passes with exit code `0`. With `-strict` unknown and duplicated fields are errors.

→ [advanced](advanced.en.md#strict-mode)

</details>

<details><summary>3. How do you validate manifests with CRDs?</summary>

Add `-schema-location` with a CRD schema catalog (with `default` to keep the Kubernetes schemas) or skip them with `-ignore-missing-schemas`. Otherwise an unknown kind is an error.

→ [advanced](advanced.en.md#resources-with-crds)

</details>

<details><summary>4. How does `-skip` differ from `-reject`?</summary>

`-skip` silently skips a kind (the `Skipped` counter), `-reject` prohibits it: the resource counts as an error.

→ [advanced](advanced.en.md#what-to-skip-and-what-to-forbid)

</details>

<details><summary>5. How do you validate the output of `helm template` or `kustomize`?</summary>

Pipe it through stdin: `kubectl kustomize . | kubeconform -summary -`.

→ [basics](basics.en.md#input-from-stdin)

</details>

<details><summary>6. What exit code does kubeconform return on errors?</summary>

`1` for an invalid resource or an error (no schema, a prohibited kind, a parse error), `0` when everything is valid. CI stops the pipeline on it.

→ [basics](basics.en.md#what-counts-as-an-error)

</details>

<details><summary>7. Why should you set `-kubernetes-version`?</summary>

The default is `master`: the check may change over time and not match your cluster version. A pinned version catches APIs that do not exist in the target version.

→ [advanced](advanced.en.md#the-kubernetes-version)

</details>

<details><summary>8. What does `-cache` do and what is its trap?</summary>

It saves downloaded schemas to a directory for reuse. The directory must exist — otherwise `failed opening cache folder`.

→ [advanced](advanced.en.md#the-schema-cache)

</details>

<details><summary>9. How is kubeconform better than `kubectl apply --dry-run=server`?</summary>

It works offline and without a cluster, is very fast and suits pre-commit. But it is weaker: it knows nothing of admission and the API server's semantic rules.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>10. Why is `-ignore-missing-schemas` dangerous?</summary>

It also hides typos in `kind`: `Deploymnt` is simply skipped. It is better to add CRD schemas.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. Where do the default schemas come from?</summary>

From the yannh/kubernetes-json-schema repository by a template that depends on the version, the `-strict` suffix and the kind; they are downloaded over the network.

→ [expert](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Trivy](../trivy/overview.en.md)
- [CI/CD · Quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [kubeconform: README](https://github.com/yannh/kubeconform#readme)
- [kubernetes-json-schema](https://github.com/yannh/kubernetes-json-schema)
- [kubectl: dry-run](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_apply/)
