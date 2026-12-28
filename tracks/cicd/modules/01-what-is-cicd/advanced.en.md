---
title: "What is CI/CD: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# What is CI/CD: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Principles of a good pipeline

| Principle | What it means in practice |
|---|---|
| Reproducibility | pinned versions of tools and dependencies, a clean runner |
| Fast feedback | cheap checks first, parallel jobs, caching |
| Build once | one artifact for all environments |
| Immutable artifacts | version or SHA in the name, the artifact is never rebuilt or edited |
| Everything as code | the pipeline, infrastructure, environment configuration — in the repository |
| A red branch means stop | the main branch is always green, a breakage is fixed first |

## Build once

A common mistake is rebuilding for each environment: then production gets something other than what was checked on staging. The right way is to build the artifact once, pass it on and verify that it has not changed:

```yaml
name: Release
on:
  push:
    branches: [main]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: python3 -m unittest -q
      - run: |
          mkdir -p dist
          tar -czf "dist/calc-${GITHUB_SHA::7}.tar.gz" calc.py
          cd dist && sha256sum *.tar.gz | tee SHA256SUMS
      - uses: actions/upload-artifact@v7
        with:
          name: calc
          path: dist/
  deploy-staging:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to staging"
  deploy-production:
    needs: deploy-staging
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: calc
      - run: sha256sum -c SHA256SUMS && echo "deploying $(ls *.tar.gz) to production"
```

```console
$ act push -W .github/workflows/release.yml --artifact-server-path /tmp/artifacts
[Release/build]   | OK
[Release/build]   | 7cecc1cd…5909e8  calc-a8ffce7.tar.gz
[Release/build] 🏁  Job succeeded
[Release/deploy-staging]   | calc-a8ffce7.tar.gz: OK
[Release/deploy-staging]   | deploying calc-a8ffce7.tar.gz to staging
[Release/deploy-staging] 🏁  Job succeeded
[Release/deploy-production]   | calc-a8ffce7.tar.gz: OK
[Release/deploy-production]   | deploying calc-a8ffce7.tar.gz to production
[Release/deploy-production] 🏁  Job succeeded
```

- `needs` chains the jobs: each waits for the previous one to succeed.
- Jobs run on different machines, so the file is passed through an **artifact** (`upload-artifact` → `download-artifact`).
- The checksum proves that production got the very same archive byte for byte.

> ⚠️ act 0.2.99 does not support the `upload-artifact@v7`/`download-artifact@v8` protocol (the step fails with `Unexpected end of JSON input`). The local run above used `@v4` of these actions; on GitHub use the current versions from the listing.

On the first attempt this workflow failed: `sha256sum dist/*.tar.gz` recorded the path `dist/…`, while in the deploy job the file lies in the root. The fix is to compute the sum inside `dist` (`cd dist && sha256sum *.tar.gz`). Errors of this kind are exactly what a pipeline run at least once before production catches.

## Fast feedback

- Order: syntax and linter → unit tests → integration tests → image build → deployment.
- Independent checks as parallel jobs (see [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#the-job-graph-and-outputs)).
- The goal is a PR result in ~10 minutes; slow suites run nightly or on a schedule.

## Trunk-based development and feature flags

**Trunk-based development** — everyone merges small changes into the main branch at least once a day; there are no long-lived branches. An unfinished feature hides behind a **feature flag**:

```python
import os


def greeting() -> str:
    if os.getenv("FEATURE_NEW_GREETING") == "1":
        return "Hi there!"
    return "Hello"


print(greeting())
```

```console
$ python flags.py
Hello
$ FEATURE_NEW_GREETING=1 python flags.py
Hi there!
```

The code is already in the main branch and passes CI, but it is switched on separately from the release. Branching in detail is in [02 · Git for CI/CD](../02-git-workflows/overview.en.md).

## Environments

| Environment | Purpose | How code gets there |
|---|---|---|
| CI (runner) | build and tests | every commit and PR |
| preview | checking a specific PR | automatically on a PR |
| staging | a copy of production | automatically after merge |
| production | users | automatically (deployment) or on approval (delivery) |

## Best practices

- Workflows are checked by a linter (actionlint) just like code.
- Every build is labeled with the commit SHA; a release version — with a tag.
- Secrets live only in the CI secret store, not in YAML.
- Every step fails with a non-zero code; no `|| true` "for now".
- Pipeline time is measured and does not grow unnoticed.

## Common mistakes

- ❌ Rebuilding for each environment → ✅ promote one artifact.
- ❌ Tests disabled "temporarily" → ✅ fix them or mark them with a ticket and a deadline.
- ❌ Month-long branches → ✅ small PRs and flags.
- ❌ Deploying by hand from a laptop → ✅ only through the pipeline.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Images as artifacts: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)

## Sources

- [GitHub Docs: Store and share data with workflow artifacts](https://docs.github.com/en/actions/tutorials/store-and-share-data)
- [actions/upload-artifact](https://github.com/actions/upload-artifact)
- [trunkbaseddevelopment.com](https://trunkbaseddevelopment.com/)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
