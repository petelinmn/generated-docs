---
title: "What is CI/CD: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# What is CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Why CI/CD

Without CI everyone checks changes "on their machine", and errors surface at merge time or at the user's. CI runs the same checks on a clean machine for every change, so "works on my machine" stops being an argument. CD continues the same chain to environments: staging, production.

| Term | Meaning |
|---|---|
| Continuous integration | build and tests on every commit and PR, frequent merges into the main branch |
| Continuous delivery | every green build is ready for release; the release is a manual decision |
| Continuous deployment | every green build is released automatically |
| Pipeline | a sequence of steps from a commit to an environment |
| Artifact | the build result: an archive, a package, a container image |
| Runner | the machine that executes the steps |

## The pipeline

```mermaid
flowchart LR
  C[commit / PR] --> B[build]
  B --> T[tests]
  T --> P[artifact]
  P --> S[staging]
  S --> PR[production]
```

Each step is a command with an exit code. `0` means success, anything else is a failure, and the pipeline stops.

## A local pipeline

A project of two files — a function and a test:

```python
# calc.py
def add(a, b):
    return a + b
```

```python
# test_calc.py
import unittest
from calc import add


class AddTest(unittest.TestCase):
    def test_add(self):
        self.assertEqual(add(2, 3), 5)


if __name__ == "__main__":
    unittest.main()
```

A pipeline can be described as an ordinary [bash script](../../../linux/modules/09-bash-scripting/basics.en.md); `set -euo pipefail` stops it at the first error:

```bash
#!/usr/bin/env bash
set -euo pipefail
echo "== lint";    python -m py_compile calc.py test_calc.py
echo "== test";    python -m unittest -q
echo "== package"; mkdir -p dist; tar -czf "dist/calc-$(git rev-parse --short HEAD).tar.gz" calc.py
ls dist
```

```console
$ bash ci.sh; echo "exit=$?"
== lint
== test
----------------------------------------------------------------------
Ran 1 test in 0.000s

OK
== package
calc-b6d1067.tar.gz
exit=0
```

The archive name contains the short commit SHA: you can always find the sources by it.

## The same pipeline in GitHub Actions

The file `.github/workflows/ci.yml`:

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

- `on` — when to run: a push to `main` and any pull request.
- `jobs.test` — a job that runs on the `ubuntu-latest` runner.
- `steps` — the steps: ready-made actions (`uses`) and commands (`run`).

```console
$ act push
[CI/test]   ✅  Success - Main actions/checkout@v7
[CI/test]   | Successfully set up CPython (3.13.18)
[CI/test]   ✅  Success - Main actions/setup-python@v7
[CI/test]   ✅  Success - Main python -m py_compile calc.py test_calc.py
[CI/test]   | test_add (test_calc.AddTest.test_add) ... ok
[CI/test]   | ----------------------------------------------------------------------
[CI/test]   | Ran 1 test in 0.000s
[CI/test]   | OK
[CI/test]   ✅  Success - Main python -m unittest -v
[CI/test] 🏁  Job succeeded
```

The syntax is covered in detail in module [03 · GitHub Actions basics](../03-github-actions-basics/basics.en.md).

## A red build

Let us introduce a bug: `return a - b`.

```console
$ act push
[CI/test]   | test_add (test_calc.AddTest.test_add) ... FAIL
[CI/test]   | FAIL: test_add (test_calc.AddTest.test_add)
[CI/test]   | AssertionError: -1 != 5
[CI/test]   | FAILED (failures=1)
[CI/test]   ❌  Failure - Main python -m unittest -v
[CI/test] 🏁  Job failed
$ echo $?
1
```

The test step returned a non-zero code, so the job failed, and GitHub marks the commit or PR with a red cross. If required checks are configured for the branch, such a PR cannot be merged.

## Delivery and deployment

A pipeline can stop before production and wait for a human decision (continuous delivery) or roll out by itself (continuous deployment). The choice depends on risks and requirements, not on the tool: technically it is one line — a manual approval on the environment.

## Common beginner mistakes

- ❌ Checking only locally → ✅ the same checks on a clean runner for every PR.
- ❌ One huge command without an exit code → ✅ separate steps, each fails on its own.
- ❌ Fixing a red build "later" → ✅ a red main branch is the team's top priority.
- ❌ Manual steps "by the instructions" → ✅ everything repeated goes into the pipeline.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Workflow syntax: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Branches and PRs: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)

## Sources

- [GitHub Docs: Continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Martin Fowler: Continuous Integration](https://martinfowler.com/articles/continuousIntegration.html)
- [act — running workflows locally](https://nektosact.com/)
