---
title: "hadolint: basics"
lang: en
track: docker
kind: library
doc: basics
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install from a package manager, a release binary or the `hadolint/hadolint` image, which reads the Dockerfile from stdin: `docker run --rm -i hadolint/hadolint < Dockerfile`.

## What is wrong with this file

```dockerfile
FROM python:latest
WORKDIR app
ADD app.py .
RUN cd /tmp && pip install requests
CMD python app/app.py
```

According to the hadolint rule table these are expected here:

| Rule | Severity | Meaning |
|---|---|---|
| `DL3007` | warning | the `latest` tag changes over time |
| `DL3000` | error | `WORKDIR` must be absolute |
| `DL3020` | error | use `COPY`, not `ADD`, for files |
| `DL3003` | warning | use `WORKDIR` instead of `cd` |
| `DL3013` | warning | the pip package version is not pinned |
| `DL3042` | warning | do not keep the pip cache (`--no-cache-dir`) |
| `DL3025` | warning | `CMD` in JSON form |

The corrected version:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY app.py .
RUN pip install --no-cache-dir requests==2.32.5
USER 10001
CMD ["python", "app.py"]
```

## Docker's built-in check

For the same bad file:

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete|Dockerfile:|[0-9]+ warning)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 2 warnings have been found!
WARNING: WorkdirRelativePath - https://docs.docker.com/go/dockerfile/rule/workdir-relative-path/
Dockerfile:2
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
Dockerfile:5
exit=1
```

For the corrected one:

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, no warnings found.
exit=0
```

`--check` found far fewer problems: its rules concern the correctness of the build, not every practice. The tools complement each other.

## Related materials

- [Advanced theory](advanced.en.md)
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
