---
title: "What is CI/CD"
lang: en
track: cicd
kind: module
doc: overview
slug: 01-what-is-cicd
part: 1
levels: [1, 2, 3, 4]
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# What is CI/CD

🌐 [Русский](overview.ru.md) · **English**

> CI/CD is the habit of automatically building, checking and delivering every code change, so that errors are found in minutes and a release is a boring routine.

## In short

**Continuous integration** (CI) — every commit and pull request is automatically built and checked by tests. **Continuous delivery** — every successful build is ready for release, a release is one button. **Continuous deployment** — a release without a manual step. The steps are described as a **pipeline** in a file next to the code.

## Key ideas

- **Pipeline as code:** build steps live in the repository (`.github/workflows/*.yml`) and are reviewed like code.
- **Red means stop:** a step with a non-zero exit code stops the pipeline, and the change goes no further.
- **Fast feedback:** cheap checks first, the whole CI in minutes.
- **Build once:** the same artifact goes through staging and production.
- **Small frequent changes** (trunk-based development) are easier to check and roll back.

## Minimal example

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m py_compile calc.py test_calc.py
      - run: python -m unittest -v
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | CI/CD |
|---|---|
| A team, a shared repository | required |
| A library or service that is released | required, together with delivery |
| A one-off personal script | `pre-commit` or a local script is enough |
| A regulated release with manual approval | continuous delivery without automatic deployment |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | CI, delivery and deployment, a pipeline locally and in GitHub Actions |
| [2. Advanced theory](advanced.en.md) | pipeline principles, build once, trunk-based development, environments |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 01-what-is-cicd level 5` |
| 6. Tests | not created yet — `/learn cicd 01-what-is-cicd level 6` |

## Related materials

- Next: [CI/CD track](../../overview.en.md) — modules on Git, GitHub Actions and builds
- Images in CI: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- Delivery to a cluster: [Kubernetes: GitOps and Argo CD](../../../kubernetes/modules/20-gitops/overview.en.md)
- Step scripts: [Linux: Bash scripting](../../../linux/modules/09-bash-scripting/overview.en.md)
- DORA metrics and pipeline troubleshooting: [18 · Metrics and troubleshooting](../18-metrics-and-troubleshooting/overview.en.md)
