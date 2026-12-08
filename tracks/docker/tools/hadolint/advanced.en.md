---
title: "hadolint: advanced"
lang: en
track: docker
kind: library
doc: advanced
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Configuring and applying it in a project. hadolint options follow the documentation.

## Command line options

| Option | Purpose |
|---|---|
| `-f`, `--format` | `tty` (default), `json`, `sarif`, `checkstyle`, `codeclimate`, `gitlab_codeclimate`, `gnu`, `codacy`, `sonarqube`, `junit` |
| `-t`, `--failure-threshold` | `error`, `warning`, `info` (default), `style`, `ignore`, `none` |
| `--no-fail` | always a successful exit code |
| `--ignore CODE` | disable a rule; the config file's ignore list is then not used |
| `--error`, `--warning`, `--info`, `--style` | reassign a rule's severity |
| `--trusted-registry` | allowed image sources |
| `--require-label name:format` | mandatory labels |
| `--strict-labels` | warn about labels not described |
| `--disable-ignore-pragma` | disregard ignore comments |

## Configuration file

```yaml
failure-threshold: warning
ignored:
  - DL3008
override:
  error:
    - DL3007
trustedRegistries:
  - docker.io
  - ghcr.io
label-schema:
  version: semver
  git-revision: hash
```

The first file found is used, starting with `.hadolint.yaml` in the current directory, then user directories. Files are not merged. `--config` gives the path explicitly.

## Inline exceptions

```dockerfile
# hadolint global ignore=DL3059
FROM debian:13
# hadolint ignore=DL3008 # security updates must stay current
RUN apt-get update && apt-get install -y --no-install-recommends curl
```

The comment applies to the next instruction, `global ignore` to the whole file. For PowerShell there is `# hadolint shell=powershell`. State the reason for an exception.

## In CI

```yaml
- uses: actions/checkout@v7
- uses: hadolint/hadolint-action@v3.5.0
  with:
    dockerfile: Dockerfile
    failure-threshold: warning
- run: docker build --check .
```

Pin the action version or hash. Without a third-party action, run the hadolint image with a version tag.

## Related materials

- [Expert theory](expert.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
- [actionlint](../../../cicd/tools/actionlint/overview.en.md)
- [pre-commit](../../../cicd/tools/pre-commit/overview.en.md)

## Sources

- [hadolint README](https://github.com/hadolint/hadolint/blob/v2.16.0/README.md)
- [hadolint-action](https://github.com/hadolint/hadolint-action)
- [Docker build checks](https://docs.docker.com/build/checks/)
- [Dockerfile check directive](https://docs.docker.com/reference/dockerfile/#check)
