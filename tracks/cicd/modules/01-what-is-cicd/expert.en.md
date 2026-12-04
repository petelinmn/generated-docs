---
title: "What is CI/CD: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# What is CI/CD: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### CI/CD systems

| System | Where the pipeline is described | Traits |
|---|---|---|
| GitHub Actions | `.github/workflows/*.yml` | built into GitHub, an actions marketplace, free for public repositories on standard runners |
| GitLab CI/CD | `.gitlab-ci.yml` | built into GitLab, stages, own runners (module [12](../../overview.en.md)) |
| Jenkins | `Jenkinsfile` (Groovy) | a standalone server, plugins |
| Azure Pipelines | `azure-pipelines.yml` | Azure DevOps |
| CircleCI | `.circleci/config.yml` | a cloud service |
| Tekton, Argo Workflows | Kubernetes resources | pipelines inside a cluster |

### Stages of a typical pipeline

| Stage | Example checks | Fails on |
|---|---|---|
| Static | formatting, linter, workflow check (actionlint) | style, syntax |
| Tests | unit, integration | regressions |
| Security | dependency and image scanning, secrets in code | vulnerabilities |
| Build | a package, a container image | build errors |
| Deployment | staging → production | a failed rollout, health checks |

### DORA metrics

| Metric | What it measures |
|---|---|
| Deployment frequency | how often you release |
| Lead time for changes | time from commit to production |
| Change failure rate | share of releases that caused a failure |
| Time to restore | time to recover from a failure |

These are the classic "four keys"; since 2024 DORA uses five metrics — the deployment rework rate was added. Details are in [18 · Metrics and troubleshooting](../18-metrics-and-troubleshooting/basics.en.md#dora-metrics).

## Internals

1. A push or PR produces an **event** in the version control system.
2. CI finds pipelines subscribed to this event in the version of the files from **that very commit**.
3. The scheduler queues the jobs; a free **runner** picks a job up.
4. The runner prepares a clean environment (a VM or a container), fetches the code and runs the steps in order.
5. Logs and artifacts are sent back; the final status is published as a **check** on the commit — PRs and branch protection rules see it.

## Gotchas

### `|| true` hides failing tests

```yaml
      - run: python -m unittest -v || true
```

```console
[CI/test]   | FAILED (failures=1)
[CI/test]   ✅  Success - Main python -m unittest -v || true
[CI/test] 🏁  Job succeeded
```

A test failed, but the job is green: the exit code is suppressed. `continue-on-error: true` does the same, and so does a pipe without `pipefail` — see [03 · GitHub Actions basics](../03-github-actions-basics/expert.en.md#gotchas).

### File name case

The file is called `data.txt`, but the test opens `Data.txt`:

```python
import unittest


class DataTest(unittest.TestCase):
    def test_answer(self):
        with open("Data.txt") as f:
            self.assertEqual(f.read().strip(), "42")
```

```console
$ python -m unittest -q test_data      # Windows
OK
$ act push                              # Linux runner
[CI/test]   | FileNotFoundError: [Errno 2] No such file or directory: 'Data.txt'
[CI/test]   | FAILED (errors=1)
[CI/test] 🏁  Job failed
```

The Windows file system (and macOS by default) is case-insensitive, Linux is case-sensitive. CI on Linux catches what passes locally.

### act sees uncommitted files

```console
$ git status --short
?? untracked.txt
$ act workflow_dispatch -W .github/workflows/ls.yml    # steps: checkout, ls untracked.txt
[Ls/ls]   | untracked.txt
[Ls/ls] 🏁  Job succeeded
```

In act, `actions/checkout` copies the whole working folder, including untracked files. On GitHub checkout gets only what is committed, and the same step fails. Check `git status` before concluding "it works in CI".

### Rebuilding instead of promoting

If staging and production are built by different runs, dependencies, the base image or build flags may change in between. The sign of the problem is different checksums or digests for "the same version".

## Trade-offs and alternatives

- **Delivery or deployment:** an automatic release is faster, a manual approval gives control and an audit trail.
- **One monolithic pipeline or many small ones:** one file is easier to read, several are faster thanks to path filters.
- **Cloud or own runners:** cloud ones need no maintenance, own ones reach the internal network and are cheaper at large volumes.
- **Local checks (act, pre-commit) or CI only:** locally the loop is faster, but the environment differs from the real one.

## Interview questions

<details><summary>1. How does continuous delivery differ from continuous deployment?</summary>

Delivery — every green build is ready for release, the release is a manual decision; deployment — the release is automatic.

→ [Basics](basics.en.md#delivery-and-deployment)

</details>

<details><summary>2. What is CI in practice, beyond a 'build server'?</summary>

Frequent merging of small changes into the main branch and automatic checking of every change; the server is just a tool.

→ [Basics](basics.en.md#why-cicd)

</details>

<details><summary>3. Why does 'build once' matter?</summary>

Rebuilding for each environment can produce a different artifact (other dependencies, flags); production must get exactly what was checked.

→ [Advanced](advanced.en.md#build-once)

</details>

<details><summary>4. How to make sure production got the same artifact?</summary>

Pass it as an artifact and verify a checksum or the image digest.

→ [Advanced](advanced.en.md#build-once)

</details>

<details><summary>5. What is trunk-based development?</summary>

Short-lived branches (hours, a day), frequent merging into the main branch, unfinished work behind flags.

→ [Advanced](advanced.en.md#trunk-based-development-and-feature-flags)

</details>

<details><summary>6. Why feature flags if there are branches?</summary>

They separate shipping code from enabling a feature: code is merged and checked immediately, switched on when ready and off without a rollback.

→ [Advanced](advanced.en.md#trunk-based-development-and-feature-flags)

</details>

<details><summary>7. Tests in a PR failed but the status is green. Possible causes?</summary>

The exit code is suppressed (`|| true`, `continue-on-error`), a pipe without `pipefail`, the tests did not run.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>8. A test passes locally but fails in CI. What to check first?</summary>

Environment differences: file name case, untracked files, tool versions, environment variables, time zone.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>9. Which DORA metrics do you know?</summary>

Deployment frequency, lead time for changes, change failure rate, time to restore service.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>10. What to do if the main branch is red?</summary>

Stop merging, fix or revert the last change — it is the team's priority.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>11. How does act differ from running on GitHub?</summary>

act runs the steps in Docker locally; checkout copies the working folder with uncommitted files, and some features (newer artifact versions, contexts) are only partly supported.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>12. Where should the pipeline live?</summary>

In the same repository as the code: versioned, reviewed, changed together with the code.

→ [Advanced](advanced.en.md#principles-of-a-good-pipeline)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [02 · Git for CI/CD](../02-git-workflows/overview.en.md), [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)

## Sources

- [GitHub Docs: About continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [DORA: Four keys metrics](https://dora.dev/guides/dora-metrics-four-keys/)
- [act: usage guide](https://nektosact.com/usage/index.html)
- [Martin Fowler: Continuous Delivery](https://martinfowler.com/bliki/ContinuousDelivery.html)
