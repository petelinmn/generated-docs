---
title: "Trivy: advanced theory"
lang: en
track: kubernetes
kind: library
doc: advanced
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basics](basics.en.md).

> ⚠️ Check: Trivy was not run in this session. Commands and flags were checked against the official documentation (the repository's main branch); no output is shown.

## Filtering

```bash
trivy image --severity HIGH,CRITICAL --ignore-unfixed IMAGE
```

`--ignore-unfixed` removes vulnerabilities that have no fixed version: there is nothing to act on, but the risk remains.

## Exceptions

The `.trivyignore` file holds one identifier per line; a comment explains why the risk is accepted:

```text
# not exploitable: the vulnerable function is not called
CVE-2022-0000
```

The extended `.trivyignore.yaml` (experimental) is set with `--ignorefile` and allows limiting an exception by paths and an expiry date. `--show-suppressed` shows the hidden findings.

## A CI build

To make the build fail on findings, set the exit code:

```bash
trivy image --severity CRITICAL --ignore-unfixed --exit-code 1 IMAGE
```

By default findings do not change the exit code.

## Scanning a cluster

```bash
trivy k8s --report summary
trivy k8s --report summary --skip-images
trivy k8s --kubeconfig ./learn.kubeconfig --report all
```

`--include-namespaces` and `--include-kinds` narrow the scope. To check nodes Trivy runs a `node-collector` job in the cluster; `--disable-node-collector` turns it off.

## Checking an image as configuration

`--scanners misconfig` looks for configuration files inside the image, while `--image-config-scanners misconfig,secret` checks the configuration of the image itself (build instructions, environment variables).

## Common mistakes

- **No `--exit-code`:** the pipeline is green with critical vulnerabilities.
- **Ignoring without a reason and a deadline.**
- **Scanning only at build time:** new vulnerabilities appear in old images too.
- **Scanning a tag instead of a digest:** the tag may have moved.
- **Relying on the scanner as the only protection.**

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [CI/CD: quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [Trivy: Filtering](https://trivy.dev/docs/latest/guide/configuration/filtering/)
- [Trivy: Kubernetes](https://trivy.dev/docs/latest/guide/target/kubernetes/)
- [Trivy: Container image](https://trivy.dev/docs/latest/guide/target/container_image/)
