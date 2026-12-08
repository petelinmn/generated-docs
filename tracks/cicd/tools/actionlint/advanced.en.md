---
title: "actionlint: advanced"
lang: en
track: cicd
kind: library
doc: advanced
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# actionlint: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Relations between jobs, security and configuration.

## needs and outputs

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.v.outputs.version }}
    steps:
      - run: echo "version=1.0" >> "$GITHUB_OUTPUT"
        id: ver
  deploy:
    runs-on: ubuntu-latest
    steps:
      - run: echo "${{ needs.build.outputs.version }}"
```

```console
$ actionlint
.github/workflows/ci.yml:6:20: property "v" is not defined in object type {ver: {conclusion: string; outcome: string; outputs: {string => string}}} [expression]
  |
6 |       version: ${{ steps.v.outputs.version }}
  |                    ^~~~~~~~~~~~~~~~~~~~~~~
.github/workflows/ci.yml:13:24: property "build" is not defined in object type {} [expression]
   |
13 |       - run: echo "${{ needs.build.outputs.version }}"
   |                        ^~~~~~~~~~~~~~~~~~~~~~~~~~~
```

Two related mistakes are found: the step id does not match the one the output refers to, and the `deploy` job declares no `needs`, so it cannot see `build`'s output.

## Script injection

`.github/workflows/ci.yml`:

```yaml
on: issues
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - run: echo "New issue ${{ github.event.issue.title }}"
```

```console
$ actionlint
.github/workflows/ci.yml:6:34: "github.event.issue.title" is potentially untrusted. avoid using it directly in inline scripts. instead, pass it through an environment variable. see https://docs.github.com/en/actions/reference/security/secure-use#good-practices-for-mitigating-script-injection-attacks for more details [expression]
  |
6 |       - run: echo "New issue ${{ github.event.issue.title }}"
  |                                  ^~~~~~~~~~~~~~~~~~~~~~~~
```

The issue title is substituted into the script text before it runs: the issue author could execute commands. The safe variant passes the value through an environment variable:

`.github/workflows/ci.yml`:

```yaml
on: issues
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - run: echo "New issue $TITLE"
        env:
          TITLE: ${{ github.event.issue.title }}
```

```console
$ actionlint
```

## Schedules, inputs and cycles

`.github/workflows/ci.yml`:

```yaml
on:
  schedule:
    - cron: '61 * * * *'
  workflow_dispatch:
    inputs:
      level:
        type: choice
jobs:
  a:
    runs-on: ubuntu-latest
    needs: [b]
    steps:
      - run: echo
  b:
    runs-on: ubuntu-latest
    needs: [a]
    steps:
      - run: echo
```

```console
$ actionlint
.github/workflows/ci.yml:3:13: invalid CRON format "61 * * * *" in schedule event: end of range (61) above maximum (59): 61 [events]
  |
3 |     - cron: '61 * * * *'
  |             ^~~
.github/workflows/ci.yml:6:7: input type of "level" is "choice" but "options" is not set [events]
  |
6 |       level:
  |       ^~~~~~
.github/workflows/ci.yml:9:3: cyclic dependencies in "needs" job configurations are detected. detected cycle is "a" -> "b" -> "a" [job-needs]
  |
9 |   a:
  |   ^~
```

## Output format and suppression

```console
$ actionlint -oneline
.github/workflows/ci.yml:7:24: property "repo" is not defined in object type {action: string; action_path: string; action_ref: string; action_repository: string; action_status: string; actor: string; actor_id: string; api_url: string; artifact_cache_size_limit: number; base_ref: string; env: string; event: object; event_name: string; event_path: string; graphql_url: string; head_ref: string; job: string; output: string; path: string; ref: string; ref_name: string; ref_protected: bool; ref_type: string; repository: string; repository_id: string; repository_owner: string; repository_owner_id: string; repository_visibility: string; repositoryurl: string; retention_days: number; run_attempt: string; run_id: string; run_number: string; secret_source: string; server_url: string; sha: string; state: string; step_summary: string; token: string; triggering_actor: string; workflow: string; workflow_ref: string; workflow_sha: string; workspace: string} [expression]
.github/workflows/ci.yml:8:24: property "os" is not defined in object type {} [expression]
```

```console
$ actionlint -ignore 'property "repo" is not defined' -oneline
.github/workflows/ci.yml:8:24: property "os" is not defined in object type {} [expression]
```

`-ignore` takes a regular expression and may be repeated. A custom format is a Go template:

```console
$ actionlint -format '{{range $e := .}}{{$e.Filepath}}:{{$e.Line}} [{{$e.Kind}}] {{$e.Message | printf "%.60s"}}\n{{end}}'
.github/workflows/ci.yml:6 [expression] property "repo" is not defined in object type {action: strin
```

## Related materials

- [Expert theory](expert.en.md)
- [05 · Workflow syntax](../../modules/05-workflow-syntax/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)

## Sources

- [actionlint checks](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/checks.md)
- [actionlint usage](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/usage.md)
- [actionlint configuration](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/config.md)
