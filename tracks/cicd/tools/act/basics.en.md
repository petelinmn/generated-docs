---
title: "act: basics"
lang: en
track: cicd
kind: library
doc: basics
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

You need Docker and act itself (package managers, releases or a source build). The first run needs an image for `ubuntu-latest`; set it with `-P` or in `.actrc`.

## See what is there

`.github/workflows/ci.yml`:

```yaml
name: ci
on: [push, workflow_dispatch]
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        part: [unit, integration]
    steps:
      - uses: actions/checkout@v7
      - name: Run tests
        run: echo "tests ${{ matrix.part }} on $(cat version.txt)"
  package:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "package"
```

```console
$ act -l
Stage  Job ID   Job name  Workflow name  Workflow file  Events
0      test     test      ci             ci.yml         push,workflow_dispatch
1      package  package   ci             ci.yml         push,workflow_dispatch
```

```console
$ act -g
  ╭──────╮
  │ test │
  ╰──────╯
     ⬇
 ╭─────────╮
 │ package │
 ╰─────────╯
```

`Stage` is the wave number: jobs in one wave are independent. `act -l` and `act -g` execute nothing.

## Dry run and real run

```console
$ act push -n -j package
*DRYRUN* [ci/test-2] ⭐ Run Set up job
*DRYRUN* [ci/test-1] ⭐ Run Set up job
*DRYRUN* [ci/test-2]   ✅  Success - Set up job
*DRYRUN* [ci/test-1]   ✅  Success - Set up job
*DRYRUN* [ci/test-2] ⭐ Run Main actions/checkout@v7
*DRYRUN* [ci/test-1] ⭐ Run Main actions/checkout@v7
*DRYRUN* [ci/test-2]   ✅  Success - Main actions/checkout@v7 [24.1611ms]
*DRYRUN* [ci/test-1]   ✅  Success - Main actions/checkout@v7 [22.9216ms]
*DRYRUN* [ci/test-2] ⭐ Run Main Run tests
*DRYRUN* [ci/test-1] ⭐ Run Main Run tests
*DRYRUN* [ci/test-2]   ✅  Success - Main Run tests [54.0008ms]
*DRYRUN* [ci/test-2] ⭐ Run Complete job
*DRYRUN* [ci/test-1]   ✅  Success - Main Run tests [68.5939ms]
*DRYRUN* [ci/test-1] ⭐ Run Complete job
*DRYRUN* [ci/test-2]   ✅  Success - Complete job
*DRYRUN* [ci/test-2] 🏁  Job succeeded
*DRYRUN* [ci/test-1]   ✅  Success - Complete job
*DRYRUN* [ci/test-1] 🏁  Job succeeded
*DRYRUN* [ci/package] ⭐ Run Set up job
*DRYRUN* [ci/package]   ✅  Success - Set up job
*DRYRUN* [ci/package] ⭐ Run Main echo "package"
*DRYRUN* [ci/package]   ✅  Success - Main echo "package" [56.2986ms]
*DRYRUN* [ci/package] ⭐ Run Complete job
*DRYRUN* [ci/package]   ✅  Success - Complete job
*DRYRUN* [ci/package] 🏁  Job succeeded
```

`-n` walks the steps without executing them. A real run of the `package` job first runs what it depends on:

```console
$ act push -j package
[ci/test-2] ⭐ Run Set up job
[ci/test-1] ⭐ Run Set up job
[ci/test-2]   ✅  Success - Set up job
[ci/test-1]   ✅  Success - Set up job
[ci/test-1] ⭐ Run Main actions/checkout@v7
[ci/test-2] ⭐ Run Main actions/checkout@v7
[ci/test-1]   ✅  Success - Main actions/checkout@v7 [242.9537ms]
[ci/test-2]   ✅  Success - Main actions/checkout@v7 [244.5512ms]
[ci/test-1] ⭐ Run Main Run tests
[ci/test-2] ⭐ Run Main Run tests
[ci/test-2]   | tests integration on v1.0
[ci/test-2]   ✅  Success - Main Run tests [155.6407ms]
[ci/test-1]   | tests unit on v1.0
[ci/test-1]   ✅  Success - Main Run tests [166.3159ms]
[ci/test-2] ⭐ Run Complete job
[ci/test-1] ⭐ Run Complete job
[ci/test-1]   ✅  Success - Complete job
[ci/test-1] 🏁  Job succeeded
[ci/test-2]   ✅  Success - Complete job
[ci/test-2] 🏁  Job succeeded
[ci/package] ⭐ Run Set up job
[ci/package]   ✅  Success - Set up job
[ci/package] ⭐ Run Main echo "package"
[ci/package]   | package
[ci/package]   ✅  Success - Main echo "package" [135.5508ms]
[ci/package] ⭐ Run Complete job
[ci/package]   ✅  Success - Complete job
[ci/package] 🏁  Job succeeded
```

## One matrix variant

```console
$ act push -j test --matrix part:unit
[ci/test] ⭐ Run Set up job
[ci/test]   ✅  Success - Set up job
[ci/test] ⭐ Run Main actions/checkout@v7
[ci/test]   ✅  Success - Main actions/checkout@v7 [96.9676ms]
[ci/test] ⭐ Run Main Run tests
[ci/test]   | tests unit on v1.0
[ci/test]   ✅  Success - Main Run tests [158.129ms]
[ci/test] ⭐ Run Complete job
[ci/test]   ✅  Success - Complete job
[ci/test] 🏁  Job succeeded
```

The working directory is copied into the container, so `actions/checkout` takes your local files, uncommitted ones included.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · GitHub Actions basics](../../modules/03-github-actions-basics/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [18 · Metrics and troubleshooting](../../modules/18-metrics-and-troubleshooting/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)

## Sources

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
