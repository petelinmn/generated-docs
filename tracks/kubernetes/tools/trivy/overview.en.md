---
title: "Trivy: a vulnerability scanner"
lang: en
track: kubernetes
kind: library
doc: overview
slug: trivy
part: 2
levels: [1, 2, 3, 4]
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-19
---

# Trivy: a vulnerability scanner

🌐 [Русский](overview.ru.md) · **English**

> Tool: `Trivy` — a scanner of vulnerabilities, secrets and misconfigurations in images, files, repositories and Kubernetes clusters.

> ⚠️ Check: Trivy was not run in this session. Commands and flags were checked against the official documentation (the repository's main branch); no output is shown.

## In short

Trivy is a single binary by Aqua Security. It takes a target (an image, directory, repository, configuration, cluster) and checks it with **scanners**: `vuln` (known package vulnerabilities), `misconfig` (errors in Dockerfiles, manifests, Terraform), `secret` (secrets in files), `license`. For images `vuln` and `secret` are enabled by default. It is put into CI so that images with critical vulnerabilities do not reach production.

## Key ideas

- The subcommand sets the target: `image`, `fs`, `config`, `repo`, `k8s`.
- The set of checks is the `--scanners` flag.
- `--severity HIGH,CRITICAL` cuts the noise, `--ignore-unfixed` removes vulnerabilities with no fix.
- Exceptions go into `.trivyignore` with a justification.
- Vulnerability databases are downloaded and updated; CI caches them.
- A scanner finds what is known: no findings does not mean safe.

## Minimal example

```bash
trivy image --severity HIGH,CRITICAL nginx:1.29
trivy config ./k8s
```

## When to use and when not

| Situation | Tool |
|---|---|
| Vulnerabilities of an image and dependencies | `trivy image`, `trivy fs` |
| Errors in manifests | `trivy config` (and [kubeconform](../kubeconform/overview.en.md) for the schema) |
| Policies inside the cluster | admission controllers (Kyverno, Gatekeeper) |
| Behaviour at run time | runtime protection (Falco), not a scanner |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands in order, with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | scanning images, directories and manifests, severity levels |
| [2. Advanced theory](advanced.en.md) | filtering, ignoring, CI, scanning a cluster |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/trivy level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/trivy level 6` |

## Related materials

- [17 · Security](../../modules/17-security/overview.en.md)
- [kubeconform](../kubeconform/overview.en.md)
- [Docker: a minimal image](../../../docker/recipes/minimal-image/overview.en.md)
- [CI/CD: quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)
- Application security: [Dependencies and supply chain](../../../application-security/modules/10-supply-chain/overview.en.md)
