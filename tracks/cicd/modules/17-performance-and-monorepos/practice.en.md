---
title: "Practicum: speed and monorepos"
lang: en
track: cicd
kind: module
doc: practice
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Practicum: speed and monorepos

🌐 [Русский](practice.ru.md) · **English**

Running only the affected packages of a monorepo through a matrix built by the first job, and parallel test shards. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci17 && cd learn-ci17
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig17" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A monorepo

```bash
mkdir -p core billing orders docs .github/workflows
for p in core billing orders docs; do echo "# $p" > $p/README; done
cat > affected.sh <<'EOF'
#!/usr/bin/env bash
# Print the JSON list of packages to test: billing and orders depend on core.
set -euo pipefail
changed=$(git diff --name-only HEAD~1 | cut -d/ -f1 | sort -u)
grep -qx core <<< "$changed" && changed=$(printf 'core\nbilling\norders\n%s' "$changed")
list=$(grep -xE 'core|billing|orders' <<< "$changed" | sort -u | sed 's/.*/"&"/' | paste -sd, -)
echo "[$list]"
EOF
git add . && git commit -qm "Initial"
```

## Part 2. What is affected

```bash
echo x >> billing/README && git commit -qam "billing change" && bash affected.sh
echo x >> core/README && git commit -qam "core change" && bash affected.sh
echo x >> docs/README && git commit -qam "docs change" && bash affected.sh
```

```text
["billing"]
["billing","core","orders"]
```

## Part 3. A matrix from the first job

```bash
cat > .github/workflows/mono.yml <<'EOF'
name: Monorepo
on: push
jobs:
  changes:
    runs-on: ubuntu-latest
    outputs:
      packages: ${{ steps.affected.outputs.packages }}
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 2
      - id: affected
        run: echo "packages=$(bash affected.sh)" >> "$GITHUB_OUTPUT"
  test:
    needs: changes
    if: needs.changes.outputs.packages != '[]'
    strategy:
      matrix:
        package: ${{ fromJSON(needs.changes.outputs.packages) }}
    runs-on: ubuntu-latest
    steps:
      - run: echo "testing ${{ matrix.package }}"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "ci: monorepo workflow"
echo y >> core/README && git commit -qam "core change" && act push 2>&1 | grep -E 'Job |\| '
echo y >> docs/README && git commit -qam "docs change" && act push 2>&1 | grep -E 'Job |\| '
```

```text
workflow is valid
[Monorepo/changes] 🏁  Job succeeded
[Monorepo/test-2 ]   | testing core
[Monorepo/test-2 ] 🏁  Job succeeded
[Monorepo/test-3 ]   | testing orders
[Monorepo/test-1 ]   | testing billing
[Monorepo/test-3 ] 🏁  Job succeeded
[Monorepo/test-1 ] 🏁  Job succeeded
[Monorepo/changes] 🏁  Job succeeded
```

**Check:** after a change in `docs` only the job `test` does not start.

## Part 4. Shards and cancelling outdated runs

```bash
cat > .github/workflows/shards.yml <<'EOF'
name: Shards
on: push
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: true
jobs:
  test:
    strategy:
      matrix:
        shard: [1, 2, 3]
    runs-on: ubuntu-latest
    steps:
      - run: seq 1 9 | awk -v s=${{ matrix.shard }} '(NR - 1) % 3 == s - 1' | paste -sd' ' -
EOF
actionlint && echo "valid"
git add . && git commit -qm "ci: shards"
act push -W .github/workflows/shards.yml 2>&1 | grep -E 'Job |\| '
```

```text
valid
[Shards/test-1] ⭐ Run Main seq 1 9 | awk -v s=1 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-2] ⭐ Run Main seq 1 9 | awk -v s=2 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-3] ⭐ Run Main seq 1 9 | awk -v s=3 '(NR - 1) % 3 == s - 1' | paste -sd' ' -
[Shards/test-1]   | 1 4 7
[Shards/test-1]   ✅  Success - Main seq 1 9 | awk -v s=1 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [501.9657ms]
[Shards/test-2]   | 2 5 8
[Shards/test-3]   | 3 6 9
[Shards/test-2]   ✅  Success - Main seq 1 9 | awk -v s=2 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [500.2809ms]
[Shards/test-3]   ✅  Success - Main seq 1 9 | awk -v s=3 '(NR - 1) % 3 == s - 1' | paste -sd' ' - [492.178ms]
[Shards/test-1] 🏁  Job succeeded
[Shards/test-3] 🏁  Job succeeded
[Shards/test-2] 🏁  Job succeeded
```

`concurrency` cancels the previous run on GitHub; act runs only one and does not show it.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci17 gitconfig17
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
