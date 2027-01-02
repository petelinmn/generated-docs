---
title: "hadolint"
lang: en
track: docker
kind: library
doc: overview
slug: hadolint
part: 2
levels: [1, 2, 3, 4]
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# hadolint

🌐 [Русский](overview.ru.md) · **English**

> A Dockerfile linter: it finds risky and wasteful instructions before the build.

## In short

hadolint parses a Dockerfile, checks it against `DLxxxx` rules and passes the commands in `RUN` to ShellCheck (`SCxxxx` rules). Everything about hadolint itself comes from its documentation: it was not run. For comparison the built-in `docker build --check` of Docker 29.6.1 was run — a different tool with different rules.

## Key ideas

- The check is static: no image is built.
- Every rule has a code and a severity.
- `--failure-threshold` affects only the exit code.
- Exceptions come from a comment or a configuration file.
- A linter does not replace a vulnerability scanner.

## Minimal example

```bash
hadolint Dockerfile
```

## When to use and when not

| Task | Tool |
|---|---|
| Dockerfile practices and shell inside `RUN` | hadolint |
| BuildKit's own checks | `docker build --check` |
| Vulnerabilities in image packages | a scanner (Docker Scout, Trivy) |
| Wasted space in layers | [dive](../dive/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what it checks and how to read the rules |
| [2. Advanced theory](advanced.en.md) | configuration, exceptions, CI, comparison with docker build --check |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker hadolint level 5` |
| 6. Tests | not created yet — `/learn docker hadolint level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
- [actionlint](../../../cicd/tools/actionlint/overview.en.md)
- [pre-commit](../../../cicd/tools/pre-commit/overview.en.md)
