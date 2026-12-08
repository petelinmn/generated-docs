---
title: "act: expert"
lang: en
track: cicd
kind: library
doc: expert
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Differences from GitHub and configuration.

## The github context locally

`.github/workflows/ctx.yml`:

```yaml
on: push
jobs:
  info:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "actor=${{ github.actor }}"
          echo "repository=${{ github.repository }}"
          echo "ref=${{ github.ref }}"
          echo "token length=${#TOKEN}"
        env:
          TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

```console
$ act push
[ctx.yml/info] ⭐ Run Set up job
[ctx.yml/info]   ✅  Success - Set up job
[ctx.yml/info] ⭐ Run Main echo "actor=nektos/act"
[ctx.yml/info]   | actor=nektos/act
[ctx.yml/info]   | repository=nektos/act
[ctx.yml/info]   | ref=refs/heads/main
[ctx.yml/info]   | token length=0
[ctx.yml/info]   ✅  Success - Main echo "actor=nektos/act"
[ctx.yml/info] ⭐ Run Complete job
[ctx.yml/info]   ✅  Success - Complete job
[ctx.yml/info] 🏁  Job succeeded
```

Values are derived from the local repository and defaults (`actor` is `nektos/act`), and `GITHUB_TOKEN` is empty unless you pass it. Steps calling the GitHub API will not work without a token.

## Images and .actrc

`.actrc` holds one flag per line:

```text
-P ubuntu-latest=catthehacker/ubuntu:act-latest
--container-architecture linux/amd64
```

| Image | Character |
|---|---|
| `node:*-slim` (micro) | small, many tools missing |
| `catthehacker/ubuntu:act-*` (medium) | the main tools |
| `catthehacker/ubuntu:full-*` | close to the GitHub runner, tens of GB |

The project's own `.actrc` is not fully trusted: flags that reach host resources need `--trust-project-actrc`. A third-party workflow runs arbitrary code in Docker — read it before running, especially when the daemon socket is mounted.

## Flag reference

| Flag | Purpose |
|---|---|
| `-W path` | which workflows to read |
| `-j id` | one job and its dependencies |
| `-P label=image` | image for `runs-on` |
| `-b` | bind-mount the folder instead of copying |
| `-r` | keep containers after success |
| `-p=false` | do not pull the image again (`--pull` is on by default) |
| `--artifact-server-path` | start the artifact server |
| `--action-offline-mode` | use downloaded actions without contacting the network |
| `--validate`, `--strict` | schema check of workflows |
| `-w` | rerun on file changes |

`-b` lets steps write into your working directory.

## What not to expect

- `permissions`, environment protection rules and approvals are not enforced.
- No OIDC token is issued to a cloud.
- The image differs from the GitHub runner in tool versions.
- Windows and macOS runners are not emulated by Linux containers.
- Some new Actions features reach act with a delay.

> ⚠️ Check: artifacts, caching, `-b`, `-r`, `-w`, `.actrc`, image sizes and the list of differences from GitHub were not run.

## Interview questions

<details><summary>1. What does `act -l` do?</summary>

Lists jobs without running them.

→ [basics](basics.en.md#see-what-is-there)

</details>

<details><summary>2. What runs with `-j package`?</summary>

Its dependencies first.

→ [basics](basics.en.md#dry-run-and-real-run)

</details>

<details><summary>3. Where does checkout take files from?</summary>

From the local folder.

→ [basics](basics.en.md#one-matrix-variant)

</details>

<details><summary>4. How to skip a step locally?</summary>

`if: ${{ !env.ACT }}`.

→ [advanced](advanced.en.md#secrets-variables-and-act)

</details>

<details><summary>5. How to supply pull request data?</summary>

JSON and `-e`.

→ [advanced](advanced.en.md#events-and-inputs)

</details>

<details><summary>6. Is there a `GITHUB_TOKEN`?</summary>

Only if you pass it.

→ [expert](expert.en.md#the-github-context-locally)

</details>

<details><summary>7. What does `-b` do?</summary>

Mounts the folder, steps can write to it.

→ [expert](expert.en.md#flag-reference)

</details>

<details><summary>8. Are `permissions` enforced?</summary>

No.

→ [expert](expert.en.md#what-not-to-expect)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · GitHub Actions basics](../../modules/03-github-actions-basics/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [18 · Metrics and troubleshooting](../../modules/18-metrics-and-troubleshooting/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)

## Sources

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
