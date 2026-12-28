---
title: "Practicum: metrics and troubleshooting"
lang: en
track: cicd
kind: module
doc: practice
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-28
---

# Practicum: metrics and troubleshooting

🌐 [Русский](practice.ru.md) · **English**

Computing DORA metrics from a list of deployments and the techniques for a failed pipeline - masking, debug output, diagnostics on failure. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci18 && cd learn-ci18
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig18" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. DORA metrics from a list of deployments

```bash
cat > ../deploys.json <<'EOF'
[
  {"at": "2026-11-02T10:00", "commit": "2026-11-01T15:00", "failed": false},
  {"at": "2026-11-04T16:00", "commit": "2026-11-03T11:00", "failed": true, "recovered": "2026-11-04T17:30"},
  {"at": "2026-11-09T12:00", "commit": "2026-11-05T10:00", "failed": false},
  {"at": "2026-11-12T11:00", "commit": "2026-11-11T16:00", "failed": true, "recovered": "2026-11-12T15:00"},
  {"at": "2026-11-18T10:00", "commit": "2026-11-16T12:00", "failed": false},
  {"at": "2026-11-25T14:00", "commit": "2026-11-24T10:00", "failed": false}
]
EOF
cat > ../dora.py <<'EOF'
import json, sys
from datetime import datetime
from statistics import median

d = json.load(open(sys.argv[1]))
hours = lambda a, b: (datetime.fromisoformat(b) - datetime.fromisoformat(a)).total_seconds() / 3600
days = hours(d[0]["at"], d[-1]["at"]) / 24
failed = [x for x in d if x["failed"]]
print(f"deployments per week: {len(d) / days * 7:.1f}")
print(f"lead time, median:    {median(hours(x['commit'], x['at']) for x in d):.0f} h")
print(f"change failure rate:  {len(failed) / len(d):.0%}")
print(f"recovery, median:     {median(hours(x['at'], x['recovered']) for x in failed):.1f} h")
EOF
python ../dora.py ../deploys.json
```

```text
deployments per week: 1.8
lead time, median:    28 h
change failure rate:  33%
recovery, median:     2.8 h
```

## Part 2. A workflow with diagnostics

```bash
mkdir -p .github/workflows
echo 'assert 2 + 2 == 5, "price mismatch"' > check.py
cat > .github/workflows/diag.yml <<'EOF'
name: Diag
on: push
permissions:
  contents: read
jobs:
  check:
    runs-on: ubuntu-latest
    timeout-minutes: 10
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - name: Mask a value
        env:
          API_TOKEN: s3cr3t-value
        run: |
          echo "::add-mask::$API_TOKEN"
          echo "token is $API_TOKEN"
      - name: Debug line
        run: echo "::debug::visible only with debug logging on"
      - name: Checks
        run: python3 check.py
      - name: Upload logs on failure
        if: failure()
        run: echo "would upload diagnostics here"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add diagnostics"
act push 2>&1 | grep -E 'Job |Failure|\| |debug'
```

```text
workflow is valid
[Diag/check]   | token is ***
[Diag/check]   | Traceback (most recent call last):
[Diag/check]   |   File "/mnt/tmp/tmpi0yjev03/learn-ci18/shop/check.py", line 1, in <module>
[Diag/check]   |     assert 2 + 2 == 5, "price mismatch"
[Diag/check]   |            ^^^^^^^^^^
[Diag/check]   | AssertionError: price mismatch
[Diag/check]   ❌  Failure - Main Checks [472.4965ms]
[Diag/check]   | would upload diagnostics here
[Diag/check] 🏁  Job failed
Error: Job 'check' failed
```

## Part 3. A rerun with debug output

```bash
act push --verbose 2>&1 | grep -c 'level=debug'                 # act's own debug output
echo 'assert 2 + 2 == 4' > check.py && git commit -qam "Fix the check"
act push 2>&1 | grep -E 'Job |Failure|would upload'
```

```text
57
[Diag/check] 🏁  Job succeeded
```

On GitHub debug output is enabled with the repository secret or variable `ACTIONS_STEP_DEBUG=true`, or with "Re-run jobs" and "Enable debug logging".

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci18 gitconfig18
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
