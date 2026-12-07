---
title: "Exercises: Trivy"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Exercises: Trivy

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were not run: Trivy is not available in this session.

## 1. 🟢 Critical vulnerabilities

**Task:** write a command that shows only `CRITICAL` in the image `myapp:1`.

**Expected result:** a command with a severity filter.

<details><summary>Hint</summary>

the `--severity` flag.

</details>

<details><summary>Solution</summary>

```bash
trivy image --severity CRITICAL myapp:1
```

</details>

## 2. 🟡 A CI gate

**Task:** write a command that fails the build on fixable `HIGH` and `CRITICAL`.

**Expected result:** exit code 1 on such findings.

<details><summary>Hint</summary>

`--exit-code` and `--ignore-unfixed`.

</details>

<details><summary>Solution</summary>

```bash
trivy image --severity HIGH,CRITICAL --ignore-unfixed --exit-code 1 myapp:1
```

</details>

## 3. 🔴 Record an exception

**Task:** add an exception with a justification and show the hidden findings.

**Expected result:** a `.trivyignore` file and a command with `--show-suppressed`.

<details><summary>Hint</summary>

comments start with `#`.

</details>

<details><summary>Solution</summary>

```text
# not reachable: the affected parser is not used; review in 90 days
CVE-2022-0000
```

```bash
trivy image --show-suppressed myapp:1
```

</details>
