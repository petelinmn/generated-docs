---
title: "Metrics and troubleshooting: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-04
---

# Metrics and troubleshooting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

Workflow commands:

| Command | Action |
|---|---|
| `::group::{title}` / `::endgroup::` | a collapsible block |
| `::error file=,line=,endLine=,col=,endColumn=,title=::{msg}` | an error annotation; likewise `::warning` and `::notice` |
| `::debug::{msg}` | visible only with `ACTIONS_STEP_DEBUG` |
| `::add-mask::{value}` | mask a value until the end of the job; once per value |
| `::stop-commands::{token}` … `::{token}::` | temporarily stop processing commands (output of foreign files) |
| `$GITHUB_STEP_SUMMARY` | a Markdown summary; up to 1 MiB per step, up to 20 step summaries per job |

`gh run`:

| Command | Key flags |
|---|---|
| `gh run list` | `-w` workflow, `-b` branch, `-s` status, `-e` event, `--created`, `-L` (default 20), `--json` |
| `gh run view` | `--log`, `--log-failed`, `-j/--job`, `-a/--attempt`, `-v`, `--exit-status`, `--json` |
| `gh run rerun` | `--failed`, `-j/--job`, `-d/--debug` |
| `gh run watch` | watch a run until it completes |

REST API:

| Request | Purpose |
|---|---|
| `GET /repos/{o}/{r}/actions/runs` | the list of runs; filters `branch`, `event`, `status`, `created`; up to 1000 results per search with filters |
| `GET …/runs/{id}/jobs` | jobs and steps with times |
| `GET …/runs/{id}/logs` | the log archive (the link is valid for 1 minute) |
| `GET …/jobs/{job_id}/logs` | the log of one job |
| `POST …/runs/{id}/rerun`, `…/rerun-failed-jobs`, `…/jobs/{job_id}/rerun` | reruns, `enable_debug_logging` |
| `POST …/runs/{id}/cancel` | cancellation |

Other: the default job `timeout-minutes` is 360; logs and artifacts are kept for 90 days by default (configurable); a rerun is possible within 30 days of the run, at most 50 times; a job on a GitHub-hosted runner runs for at most 6 hours, on a self-hosted one — 5 days.

## Internals

- The runner parses step stdout line by line: lines like `::command parameters::value` are commands, not output.
- Masking works on the runner side: the value is replaced in the logs before they are sent to GitHub. Secrets from `secrets` are masked automatically.
- A rerun creates a new attempt (`run_attempt` + 1) of the same run: the same `GITHUB_SHA` and `GITHUB_REF`, previous attempts and their logs are kept.
- Annotations are attached to a check run; line links work for files in the PR's changes.

## Gotchas

### A rerun uses the old workflow

You fixed the YAML and clicked "Re-run" — the run fails again: a rerun takes the workflow from the original commit. You need a new commit or a new run.

### A mask after output

`::add-mask::` applies only to lines **after** the command. A value printed earlier is already in the log in plain text. In act: `echo "::add-mask::$API_TOKEN"`, then `token is ***`.

### A job without timeout-minutes

A hung test or waiting for input holds the runner for up to 360 minutes: it burns minutes and blocks the self-hosted runner queue. `timeout-minutes` on every job, for long steps — on the step.

### Debug logs and secrets

Debug logs are more detailed and may contain computed values that were not masked. Enable them for one rerun, not permanently, and check the diagnostic artifacts.

### Annotations from foreign output

If a step prints the contents of files from a PR, an `::error …::` or `::add-mask::` line in them is executed as a command. For such output — `::stop-commands::`.

### A metric as a target

A target of "increase deployment frequency" without controlling the fail rate leads to small meaningless releases; a target of "100% successful runs" — to disabled tests. Metrics are for finding problems, not KPIs for individual people.

## Trade-offs and alternatives

- **Built-in Actions metrics** — no setup; limited to the organization and a set of indicators.
- **Your own scripts on the API** — flexible; history storage and dashboards are your own.
- **Export to an observability system** (OpenTelemetry, Prometheus, Datadog) — pipeline tracing next to service metrics.
- **Ready-made DORA tools** (Four Keys and the like) — a quick start; deployments and incidents must be marked correctly.

## Interview questions

<details><summary>1. Which DORA metrics do you know?</summary>

Five: throughput — deployment frequency, change lead time (from commit to production), failed deployment recovery time; instability — change fail rate and deployment rework rate (unplanned deployments caused by incidents).

→ [basics](basics.en.md#dora-metrics)

</details>

<details><summary>2. Why are DORA metrics looked at together?</summary>

Individually they are easy to improve at a cost: frequent releases without quality control raise the fail rate. Strong teams do well on all five at once.

→ [basics](basics.en.md#dora-metrics)

</details>

<details><summary>3. How do DORA metrics differ from pipeline health metrics?</summary>

DORA measures delivery to production. Pipeline metrics — run success, duration, queue, reruns, the time main is "red" — show where the pipeline gets in the way of delivery.

→ [basics](basics.en.md#pipeline-health)

</details>

<details><summary>4. Why look at the median and p90 rather than the mean?</summary>

Duration distributions are skewed: one stuck run shifts the mean a lot. The median is the typical experience, p90 is the tail that annoys developers.

→ [advanced](advanced.en.md#metrics-from-the-api)

</details>

<details><summary>5. What does a run that turned green after a rerun tell you?</summary>

Most likely a flaky test or an infrastructure failure. Such runs are counted separately: their growth is a signal before people stop trusting the pipeline.

→ [advanced](advanced.en.md#metrics-from-the-api)

</details>

<details><summary>6. Where do you start triaging a failed run?</summary>

With the first error, not the last line; determine the class of cause (test, dependency, network, timeout, configuration), then decide: fix the code or rerun.

→ [advanced](advanced.en.md#triaging-failed-runs)

</details>

<details><summary>7. How do you get detailed logs?</summary>

A secret or variable `ACTIONS_STEP_DEBUG=true` (step debug messages) and `ACTIONS_RUNNER_DEBUG=true` (runner diagnostics); or a rerun with debug logging: `gh run rerun --debug`.

→ [advanced](advanced.en.md#debug-logs)

</details>

<details><summary>8. How do annotations and summaries help?</summary>

`::error file=…,line=…::` shows the error on a file line in the PR; `$GITHUB_STEP_SUMMARY` renders Markdown on the run page. No need to scroll through the log.

→ [basics](basics.en.md#logs-annotations-summaries)

</details>

<details><summary>9. What does `gh run rerun --failed` rerun?</summary>

The failed jobs and those depending on them, on the same commit and with the same ref as the original run.

→ [expert](expert.en.md#reference)

</details>

<details><summary>10. Why does a rerun not fix a broken workflow?</summary>

A rerun takes the same commit and the same workflow file; the fix must be committed and a new run started.

→ [expert](expert.en.md#a-rerun-uses-the-old-workflow)

</details>

<details><summary>11. What to do if a job hangs for hours?</summary>

Set `timeout-minutes` on the job and steps: by default a job can run for 360 minutes. Find what it hung on from the steps and times in the log.

→ [expert](expert.en.md#a-job-without-timeout-minutes)

</details>

<details><summary>12. How do you avoid leaking secrets into logs while debugging?</summary>

Secrets are masked automatically, computed values — with `::add-mask::` before the first output; check debug logs and diagnostic artifacts before publishing.

→ [expert](expert.en.md#a-mask-after-output)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [01 · What is CI/CD](../01-what-is-cicd/expert.en.md)
- [Kubernetes: observability](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Re-running workflows and jobs](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/re-run-workflows-and-jobs)
- [REST API: Workflow runs](https://docs.github.com/en/rest/actions/workflow-runs)
- [GitHub CLI: gh run](https://cli.github.com/manual/gh_run)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
