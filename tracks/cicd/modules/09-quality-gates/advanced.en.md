---
title: "Quality gates: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Quality gates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows below were checked with actionlint 1.7.12; CodeQL, dependency review and Dependabot work only on GitHub and were not run in act — check them in your own test repository.

## SAST with CodeQL

```yaml
name: CodeQL
on:
  push:
    branches: [main]
  pull_request:
  schedule:
    - cron: "0 4 * * 1"
jobs:
  analyze:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      security-events: write
    steps:
      - uses: actions/checkout@v7
      - uses: github/codeql-action/init@v4
        with:
          languages: python
      - uses: github/codeql-action/analyze@v4
```

- `init` creates a CodeQL database for the language, `analyze` runs the queries and uploads the results (SARIF) to the Security → Code scanning tab.
- `security-events: write` is needed to upload results.
- For compiled languages a build goes between `init` and `analyze` (`autobuild` or your own commands); Python, JavaScript/TypeScript and Ruby need no build.
- Supported languages: C/C++, C#, Go, Java/Kotlin, JavaScript/TypeScript, Python, Ruby, Rust, Swift and GitHub Actions workflows themselves (`actions`). The identifiers are `java-kotlin`, `javascript-typescript`.
- **Default setup** is enabled in the repository settings without YAML; **advanced setup** is your own workflow, as above, with a choice of languages, queries and schedule.

## Dependency review in PRs

```yaml
name: Dependency review
on: pull_request
permissions:
  contents: read
  pull-requests: write
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/dependency-review-action@v5
        with:
          fail-on-severity: high
          allow-licenses: MIT, Apache-2.0, BSD-3-Clause
          comment-summary-in-pr: on-failure
```

| Input | Meaning |
|---|---|
| `fail-on-severity` | `low` (default), `moderate`, `high`, `critical` — the minimum vulnerability severity to fail |
| `allow-licenses` | allowed SPDX licenses; incompatible with `deny-licenses` (which is deprecated) |
| `comment-summary-in-pr` | `always`, `on-failure`, `never` (default); needs `pull-requests: write` |
| `warn-only`, `deny-packages`, `show-openssf-scorecard` | only warn, forbid packages, show the OpenSSF Scorecard |

The action compares the dependency graphs of the PR base and head and fails if the PR **adds** a vulnerable version or a forbidden license. It is available for public repositories and for private ones with a GitHub Advanced Security license.

Without Advanced Security the audit is done with an ecosystem tool — for example, for Python:

```yaml
- run: pip install pip-audit==2.10.1
- run: pip-audit -r requirements.txt
```

`pip-audit` checks dependencies against a vulnerability database and exits with a non-zero code on findings.

## Dependabot and Renovate

`.github/dependabot.yml`:

```yaml
version: 2
updates:
  - package-ecosystem: pip
    directory: "/"
    schedule:
      interval: weekly
    groups:
      dev-tools:
        patterns: ["pytest*", "ruff"]
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
    cooldown:
      default-days: 7
```

| Key | Meaning |
|---|---|
| `version: 2` | required |
| `package-ecosystem` | `pip`, `npm`, `nuget`, `docker`, `github-actions`, … |
| `directory` / `directories` | where to look for manifests |
| `schedule.interval` | `daily`, `weekly`, `monthly`, `cron`, … |
| `groups` | combine updates into one PR |
| `cooldown` | do not propose versions younger than N days |
| `open-pull-requests-limit` | the maximum of open update PRs |

- `github-actions` updates keep action versions fresh — including those pinned by SHA.
- A Dependabot PR runs CI like a normal PR, but without access to the regular secrets (Dependabot has its own).
- **Renovate** is a separate tool (a GitHub app or self-hosted) configured with `renovate.json`: many platforms (GitLab, Bitbucket), flexible grouping and rule-based automerge.

## Related materials

- Next: [expert theory](expert.en.md)
- The `security-events`, `pull-requests` permissions: [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md#github_token-permissions)
- Image scanning: [Docker: image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)

## Sources

- [GitHub Docs: About code scanning with CodeQL](https://docs.github.com/en/code-security/code-scanning/introduction-to-code-scanning/about-code-scanning-with-codeql)
- [github/codeql-action](https://github.com/github/codeql-action)
- [actions/dependency-review-action](https://github.com/actions/dependency-review-action)
- [GitHub Docs: Dependabot options reference](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)
- [pip-audit](https://pypi.org/project/pip-audit/), [Renovate docs](https://docs.renovatebot.com/)
