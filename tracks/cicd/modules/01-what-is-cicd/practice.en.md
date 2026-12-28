---
title: "Practicum: the first pipeline"
lang: en
track: cicd
kind: module
doc: practice
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: the first pipeline

🌐 [Русский](practice.ru.md) · **English**

A pipeline as a plain script, the same pipeline in GitHub Actions and a red build after a bug in the code. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci01 && cd learn-ci01
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig01" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A project and a pipeline script

```bash
cat > calc.py <<'EOF'
def add(a, b):
    return a + b
EOF
cat > test_calc.py <<'EOF'
import unittest
from calc import add


class AddTest(unittest.TestCase):
    def test_add(self):
        self.assertEqual(add(2, 3), 5)


if __name__ == "__main__":
    unittest.main()
EOF
cat > ci.sh <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
echo "== test";    python -m unittest -q
echo "== package"; mkdir -p dist; tar -czf "dist/calc-$(git rev-parse --short HEAD).tar.gz" calc.py
ls dist
EOF
printf 'dist/\n__pycache__/\n' > .gitignore
git add . && git commit -qm "Add calc"
bash ci.sh; echo "exit=$?"                       # where there is no `python`, use `python3`
```

```text
== test
----------------------------------------------------------------------
Ran 1 test in 0.000s

OK
== package
calc-e755775.tar.gz
exit=0
```

## Part 2. The same pipeline in GitHub Actions

```bash
mkdir -p .github/workflows
cat > .github/workflows/ci.yml <<'EOF'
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
      - run: python -m unittest -v
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add CI workflow"
act push 2>&1 | grep -E 'Success|Failure|Job |\| '
```

```text
workflow is valid
[CI/test]   ✅  Success - Set up job
[CI/test]   ✅  Success - Main actions/checkout@v7 [418.3552ms]
[CI/test]   | Successfully set up CPython (3.13.18)
[CI/test]   ✅  Success - Main actions/setup-python@v7 [5.5649082s]
[CI/test]   | test_add (test_calc.AddTest.test_add) ... ok
[CI/test]   |
[CI/test]   | ----------------------------------------------------------------------
[CI/test]   | Ran 1 test in 0.000s
[CI/test]   |
[CI/test]   | OK
[CI/test]   ✅  Success - Main python -m unittest -v [706.6187ms]
[CI/test]   ✅  Success - Post actions/setup-python@v7 [488.4094ms]
[CI/test]   ✅  Success - Complete job
[CI/test] 🏁  Job succeeded
```

## Part 3. A red build

```bash
sed -i 's/a + b/a - b/' calc.py && git commit -qam "Break add"
bash ci.sh; echo "exit=$?"                       # the script stops at the first failing step
act push 2>&1 | grep -E 'Failure|Job |AssertionError'
git revert --no-edit HEAD > /dev/null && act push 2>&1 | grep -E 'Job '
```

```text
== test
======================================================================
FAIL: test_add (test_calc.AddTest.test_add)
----------------------------------------------------------------------
Traceback (most recent call last):
  File "/tmp\tmpy8p_94ve\learn-ci01\shop\test_calc.py", line 7, in test_add
    self.assertEqual(add(2, 3), 5)
    ~~~~~~~~~~~~~~~~^^^^^^^^^^^^^^
AssertionError: -1 != 5

----------------------------------------------------------------------
Ran 1 test in 0.002s

FAILED (failures=1)
exit=1
[CI/test]   | AssertionError: -1 != 5
[CI/test]   ❌  Failure - Main python -m unittest -v [697.9749ms]
[CI/test] 🏁  Job failed
Error: Job 'test' failed
[CI/test] 🏁  Job succeeded
```

**Check:** after reverting the bad commit the job is green again.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci01 gitconfig01
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
