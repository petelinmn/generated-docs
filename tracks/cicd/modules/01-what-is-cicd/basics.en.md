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
updated: 2026-12-28
---

# What is CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## What this module is about

A project checked "on my machine" breaks on a server, at a colleague's or at a user's and the error is found days after the commit. CI/CD automates the chain "build → tests → artifact → environment" for every change. The module explains continuous integration, continuous delivery and continuous deployment, a pipeline, an artifact, a runner and the through rule "a non-zero exit code stops the pipeline"; the through scenario implements a small pipeline in Python and compares delivery with deployment. Git, the basics of [Linux](../../../linux/overview.en.md) (shell, exit codes) and [Docker](../../../docker/overview.en.md) (images) are required; working with branches is in the [Git track](../../../git/overview.en.md).

By the end of the module the reader can:

- explain the difference between CI, continuous delivery and continuous deployment;
- describe a pipeline as a sequence of commands with exit codes;
- explain why a pipeline stops on the first error;
- name what an artifact and a runner are.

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

## An analogy: a factory assembly line

On an assembly line a part passes stations: welding, painting, inspection. If inspection finds a defect the line stops and the defective part does not go to the warehouse. In the same way a code change passes the build and tests and a red step does not let it go further. The warehouse of finished goods is an artifact and the decision "send to the customer" by a person or automatically is the difference between delivery and deployment.

```mermaid
flowchart LR
  C[commit / PR] --> B[build]
  B --> T[tests]
  T --> P[artifact]
  P --> D{mode}
  D -->|delivery| M[ready: manual release]
  D -->|deployment| A[released automatically]
  T -.exit code != 0.-> X[stop: red build]
```

## A scenario: a three-step pipeline

The function `run_pipeline` runs the steps in turn as OS commands, collects exit codes and stops at the first non-zero one. The project is the file `calc.py` with the function `add` and the check `check.py`. The `delivery` mode ends in the state "ready for a manual release" and the `deployment` mode in an automatic release. Then an error is introduced into `calc.py`. The script `pipeline.py` uses only the standard library (Python 3.13); real GitHub Actions pipelines are built the same way and the files with steps are described below in the module:

```python
import subprocess
import sys
import tempfile
from pathlib import Path

def run_pipeline(steps, mode="delivery", cwd=None):
    """Run steps in order; stop at the first non-zero exit code (fail-fast)."""
    log = []
    for name, cmd in steps:
        code = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True).returncode
        log.append((name, code))
        if code != 0:
            return log, "FAILED"
    if mode == "delivery":
        return log, "READY (manual release)"
    return log, "DEPLOYED (automatic)"

with tempfile.TemporaryDirectory() as d:
    Path(d, "calc.py").write_text("def add(a, b):\n    return a + b\n")
    Path(d, "check.py").write_text("from calc import add\nassert add(2, 3) == 5\n")
    py = sys.executable
    steps = [
        ("build", [py, "-m", "py_compile", str(Path(d, "calc.py"))]),
        ("test", [py, str(Path(d, "check.py"))]),
        ("package", [py, "-c", "print('artifact built')"]),
    ]
    print("green delivery:  ", run_pipeline(steps, "delivery", d))
    print("green deployment:", run_pipeline(steps, "deployment", d))
    Path(d, "calc.py").write_text("def add(a, b):\n    return a - b\n")   # a bug is introduced
    print("red build:       ", run_pipeline(steps, cwd=d))
```

```text
green delivery:   ([('build', 0), ('test', 0), ('package', 0)], 'READY (manual release)')
green deployment: ([('build', 0), ('test', 0), ('package', 0)], 'DEPLOYED (automatic)')
red build:        ([('build', 0), ('test', 1)], 'FAILED')
```

### Walkthrough

- The first two lines: all three steps returned `0`. In the `delivery` mode the result is `READY (manual release)`: the build is fit for release but a person decides when to release. In the `deployment` mode the same result is released at once (`DEPLOYED (automatic)`).
- The third line: after replacing `a + b` with `a - b` the step `test` returned `1` (`assert` failed), the list contains only `build` and `test` and the step `package` was not run: the pipeline stopped. The defect did not get into the artifact and the error was found seconds after the change and not at release.
- The whole pipeline rests on the convention "zero is success": any command that returned another code stops it. That is why steps are written as commands that return an honest code and not as scripts printing "error" and finishing with zero.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| CI on every commit and PR | a team of more than one person, a shared branch | a solitary experiment without tests |
| continuous delivery | manual approval or regulation is required | releases several times a day without people are needed |
| continuous deployment | strong autotests, quick rollback, a web service | mobile apps checked by a store, strict regulation |
| a manual release by instruction | rare releases of a small project | frequent changes: errors in steps accumulate |

Comparison: GitHub Actions, GitLab CI/CD ([module 12](../12-gitlab-ci/basics.en.md)), Jenkins and other systems differ in syntax and the placement of runners but the idea is one — a file in the repository describes the steps. For working with branches before the pipeline see [Git for CI/CD](../02-git-workflows/basics.en.md).

## Try it yourself

1. Put the `test` step first in the list on the broken code. What will be in the log?
2. Run the broken code in the `deployment` mode. What results?
3. A step finishes with code `5` instead of `1`. Will the pipeline stop?

<details>
<summary>Answers</summary>

1. `[('test', 1)]`: the step `build` was not run because `test` stopped the pipeline earlier. The order of steps determines how many resources are spent before an error is found: quick checks are put earlier.
2. `FAILED`: deployment happens only after green steps so the automatic mode does not release a broken build.
3. It will stop: any non-zero value is checked and not only `1`.

</details>

## Summary

- CI checks each change on a clean machine so "works on my machine" stops being an argument.
- Continuous delivery leaves the release as a person's decision and continuous deployment releases automatically.
- A pipeline is a sequence of commands; a non-zero exit code stops it.
- An artifact is the build result that then moves between environments without rebuilding.

**Next:** the question "how to organize branches and merges so that the pipeline starts on time" is solved by the next module — [Git for CI/CD](../02-git-workflows/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Workflow syntax: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Branches and PRs: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)

## Sources

- [GitHub Docs: Continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Martin Fowler: Continuous Integration](https://martinfowler.com/articles/continuousIntegration.html)
- [act — running workflows locally](https://nektosact.com/)
