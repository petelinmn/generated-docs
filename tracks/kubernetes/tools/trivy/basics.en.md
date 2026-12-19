---
title: "Trivy: basic theory"
lang: en
track: kubernetes
kind: library
doc: basics
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Trivy: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

For a first acquaintance.

> ⚠️ Check: Trivy was not run in this session. Commands and flags were checked against the official documentation (the repository's main branch); no output is shown.

## Installation

GitHub releases, `brew install trivy`, package repositories, the `aquasec/trivy` image.

## Scanning an image

```bash
trivy image python:3.12-alpine
trivy image --scanners vuln python:3.12-alpine     # vulnerabilities only
```

The vulnerability and secret scanners are enabled by default. The report contains the library, the vulnerability identifier, severity, installed and fixed versions.

## Scanning a project directory

```bash
trivy fs .                                          # lock files and secrets
trivy fs --scanners vuln,misconfig,secret .
```

`fs` reads dependency lock files (for example `requirements.txt`, `package-lock.json`).

## Misconfigurations

```bash
trivy config ./k8s
```

Dockerfiles, Kubernetes manifests, Helm charts and Terraform are checked. Typical findings for a Deployment: a container running as root, no resource limits, privilege escalation allowed.

## Severity levels

`UNKNOWN`, `LOW`, `MEDIUM`, `HIGH`, `CRITICAL`:

```bash
trivy image --severity HIGH,CRITICAL nginx:1.29
```

## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [Trivy: Container image](https://trivy.dev/docs/latest/guide/target/container_image/)
- [Trivy: Filesystem](https://trivy.dev/docs/latest/guide/target/filesystem/)
- [Trivy: Misconfiguration scanning](https://trivy.dev/docs/latest/guide/scanner/misconfiguration/)
