---
title: "Trivy: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

> ⚠️ Check: Trivy was not run in this session. Commands and flags were checked against the official documentation (the repository's main branch); no output is shown.

## Reference

| Command or flag | Purpose |
|---|---|
| `trivy image NAME` | an image from the local engine or a registry |
| `trivy fs PATH` | a directory or file |
| `trivy repo URL` | a git repository |
| `trivy config PATH` | IaC and manifests |
| `trivy k8s` | cluster resources |
| `trivy sbom FILE` | an existing SBOM |
| `--scanners vuln,misconfig,secret,license` | which checks to run |
| `--severity` | levels `UNKNOWN`…`CRITICAL` |
| `--ignore-unfixed` | only fixable ones |
| `--exit-code` | the exit code on findings |
| `--format table\|json\|sarif\|cyclonedx\|spdx-json` | the report format |
| `--output FILE` | write the report to a file |
| `--image-src` | where to take the image from (docker, containerd, podman, remote) |
| `--cache-dir`, `--skip-db-update` | the cache and vulnerability database |
| `--ignorefile`, `--show-suppressed` | exceptions |
| `--vex` | take a VEX document into account |

## Internals

For an image Trivy unpacks the layers, finds the OS package databases (apk, dpkg, rpm) and language dependency files, builds a component list and matches it against the vulnerability database. Configuration checks are rules (in Rego) applied to the parsed files. So the result depends on how fresh the databases and rules are: the same image may give different reports today and a month from now.

## Gotchas

- **An unsupported (EOL) distribution:** there will be no fixes and some vulnerabilities may go undetected.
- **Statically built binaries and `scratch`:** there is no package database, less is visible.
- **A distribution version with a backport:** compare using distribution data, not the upstream number.
- **A secret removed in a later layer stays in the earlier one.**
- **The first run downloads the database:** without network and a cache it will not work.

## Trade-offs and alternatives

- **Grype + Syft:** a scanner and an SBOM generator by Anchore.
- **Docker Scout:** integration with Docker.
- **Registry scanners** (Harbor with built-in Trivy): continuous checking of stored images.
- **kube-linter, Kyverno:** rules for manifests and admission control.

## Interview questions

<details><summary>1. What can Trivy check?</summary>

Vulnerabilities, misconfigurations, secrets and licenses in images, files, repositories and clusters.

→ [basics](basics.en.md#scanning-an-image)

</details>

<details><summary>2. Which scanners are on by default for an image?</summary>

`vuln` and `secret`.

→ [basics](basics.en.md#scanning-an-image)

</details>

<details><summary>3. How to make CI fail on critical vulnerabilities?</summary>

`--severity CRITICAL --exit-code 1`.

→ [advanced](advanced.en.md#a-ci-build)

</details>

<details><summary>4. What does `--ignore-unfixed` do?</summary>

It hides vulnerabilities with no fixed version.

→ [advanced](advanced.en.md#filtering)

</details>

<details><summary>5. How to record an accepted risk?</summary>

Write the identifier into `.trivyignore` with a justification and review it.

→ [advanced](advanced.en.md#exceptions)

</details>

<details><summary>6. Why scan already published images?</summary>

New vulnerabilities appear after the build.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>7. Why can a report change with the image unchanged?</summary>

The vulnerability database or rules were updated.

→ [expert](expert.en.md#internals)

</details>

<details><summary>8. Why does a `scratch` image give few findings?</summary>

There is no package database; it does not prove there are no vulnerabilities.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. You removed a secret in a later layer — is it gone?</summary>

No, it stays in the earlier layer.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. How does `config` differ from kubeconform?</summary>

kubeconform checks the schema, Trivy checks unsafe settings.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)
- [Docker: a minimal image](../../../docker/recipes/minimal-image/overview.en.md)

## Sources

- [Trivy: documentation](https://trivy.dev/docs/latest/)
- [Trivy: repository](https://github.com/aquasecurity/trivy)
