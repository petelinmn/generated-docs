---
title: "GitLab CI/CD: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# GitLab CI/CD: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The reference was checked against the GitLab 19.x documentation.

## Reference

### Keywords

| Key | Values and defaults |
|---|---|
| `stages` | default `.pre`, `build`, `test`, `deploy`, `.post`; a job without `stage` goes to `test` |
| `when` | `on_success` (default), `on_failure`, `always`, `manual`, `delayed` (+ `start_in`), `never` (only in `rules`) |
| `allow_failure` | `true` for `when: manual` at job level; `false` for `manual` inside `rules` and in all other cases |
| `needs` | up to 50 jobs; `[]` — start when the pipeline is created; `artifacts`, `optional` |
| `dependencies` | without the key — artifacts of all previous stages; `[]` — none |
| `artifacts.when` | `on_success` (default), `on_failure`, `always` |
| `artifacts.expire_in` | default — the instance setting; `never` |
| `cache.key` | default `default`; `files` — up to 10 files; `fallback_keys` |
| `cache.policy` | `pull-push` (default), `pull`, `push`; up to 4 caches per job |
| `extends` | up to 11 levels (no more than 3 recommended); a reverse deep merge by keys |
| `!reference` | up to 10 nesting levels in `script`, `before_script`, `after_script` |
| `parallel` | 1–200; `matrix` — at most 200 combinations |
| `retry` | 0 (default), 1, 2; `when` (default `always`), `exit_codes` |
| `interruptible` | `false` by default |
| `resource_group` | the group's jobs run one at a time across all pipelines of the project |
| `environment.action` | `start` (default), `prepare`, `stop`, `verify`, `access` |
| `environment.deployment_tier` | `production`, `staging`, `testing`, `development`, `other` |
| `trigger.strategy` | `mirror` (recommended), `depend` (outdated) |
| `workflow:auto_cancel:on_new_commit` | `conservative` (default), `interruptible`, `none` |
| `include` | `local`, `project`, `remote`, `template`, `component`; up to 150 includes, 30 seconds to resolve |
| `rules:changes` | up to 50 patterns; `compare_to` for tags, schedules, manual pipelines |
| `only` / `except` | deprecated, replaced by `rules` |
| `timeout` | project: 60 minutes by default; a job-level `timeout` overrides the project one; with a runner timeout — the lower value wins |

### Variables: precedence and limits

- Precedence (highest first): pipeline run variables → project → group → instance → `variables` in `.gitlab-ci.yml` → predefined.
- A name uses letters, digits, `_`; a value is up to 10,000 characters in the UI.
- Up to 8,000 variables per project and 30,000 per group.
- Masked — a single line, no spaces, at least 8 characters; new variables are created masked by default.
- Predefined variables are available in different phases: pre-pipeline (`CI_COMMIT_BRANCH`, `CI_COMMIT_TAG`, `CI_DEFAULT_BRANCH`) — usable in `rules` and `workflow`; job-only (`CI_JOB_TOKEN`, `CI_REGISTRY_PASSWORD`, `CI_PROJECT_DIR`) — not.
- `CI_COMMIT_BRANCH` is absent in MR pipelines and tag pipelines; `CI_COMMIT_TAG` exists only in tag pipelines.

### Runner executors

| Executor | Status |
|---|---|
| `docker`, `kubernetes`, `docker-autoscaler`, `instance` | main |
| `shell`, `ssh`, `parallels`, `virtualbox`, `custom` | maintenance mode |
| `docker+machine` | deprecated |

## Internals

1. A push or an MR event → GitLab reads `.gitlab-ci.yml` of the chosen revision, resolves `include` (up to 150, within 30 seconds), applies `extends` and `!reference`.
2. `workflow:rules`: whether to create the pipeline. Then each job's `rules` — which jobs get into the pipeline and with which `when`.
3. The graph is built: stages and `needs` edges. Jobs without unfinished dependencies become `pending`.
4. A runner with matching `tags` polls GitLab, takes the job, gets `CI_JOB_TOKEN`, clones the repository into `CI_PROJECT_DIR` (for example, `/builds/<group>/<project>`), restores the cache, downloads dependency artifacts.
5. `before_script` + `script` in one shell, then `after_script` separately; uploading cache and artifacts; the status goes back to GitLab.

A pending job is dropped after 24 hours without a runner; a job with no output for an hour is dropped too.

## Gotchas

### Every job is a clean container

The first version of the `shop` pipeline had `lint` inherit the `.python` template, which installs only `requirements-dev.txt`, and ruff is not there:

```console
$ docker run … python:3.12-slim sh -c 'pip install -r requirements-dev.txt && ruff check .; echo "lint exit=$?"'
sh: 1: ruff: not found
lint exit=127
```

What was installed in one job does not carry over to another: every job is a new container from `image`. The fix in the example is `pip install ruff==0.17.6` in `lint` itself; for frequent tools — your own image.

### The schema does not catch everything

```yaml
# bad/workflow-manual.yml
workflow:
  rules:
    - if: $CI_COMMIT_TAG
      when: manual

# bad/typo.yml
test:
  script: [pytest]
  artifact:
    paths: [report.xml]

# bad/retry.yml
test:
  script: [pytest]
  retry: 3
```

```console
$ python validate.py bad/*.yml
bad/only-rules.yml: OK
bad/reference.yml: OK
bad/retry.yml: 1 error(s)
  test/retry: 3 is not valid under any of the given schemas
bad/typo.yml: 1 error(s)
  test: Additional properties are not allowed ('artifact' was unexpected)
bad/workflow-manual.yml: 1 error(s)
  workflow/rules/0/when: 'manual' is not one of ['always', 'never']
```

The schema found the typo, the invalid `when` in `workflow:rules` and `retry` above 2. But it let `only` together with `rules` through:

```yaml
# bad/only-rules.yml
test:
  script: [pytest]
  only: [main]
  rules:
    - if: $CI_COMMIT_BRANCH == "main"
```

> ⚠️ Check: whether GitLab rejects combining `only` and `rules` in one job and with which error — the 19.x documentation does not state it, and GitLab was not run locally. Either way, `only`/`except` are deprecated: use only `rules`.

The final check is CI Lint in GitLab or `glab ci lint` (with `--dry-run` — a simulated pipeline creation).

### `rules:changes` without an MR is always true

For a new branch or a pipeline without a push event (a schedule, a button, a tag) `changes` is always true — the job runs. For such pipelines set `changes:compare_to`.

### A protected variable is not visible in an MR

A variable with the protected flag is available only to pipelines of protected branches and tags. An MR pipeline from a feature branch does not get it, and an MR from a fork gets no protected resources at all. This is protection: code from a fork may try to steal secrets.

### A rule with `when` last creates two pipelines

If the last rule in `rules` has a `when` (other than `never`) and no condition, a push to a branch with an MR runs the job in both the branch and the MR pipeline. The fix is the `workflow:rules` from the basic theory.

### Variables from a script in `rules`

Variables created in a job script (a dotenv artifact) cannot be used in `rules`: rules are evaluated when the pipeline is created, before jobs run.

## Trade-offs and alternatives

- **GitLab CI/CD** — everything in one product (repository, CI, registry, environments, security scanners), strong stages and DAG; fewer ready-made steps than GitHub actions.
- **GitHub Actions** — a huge marketplace and ecosystem; the configuration is split into many workflows.
- **Jenkins** — maximum flexibility and plugins; the cost is your own server and maintenance.
- **Tekton, Argo Workflows** — pipelines as Kubernetes resources; for platform teams.

## Interview questions

<details><summary>1. How does a stage differ from a job in GitLab?</summary>

A job is a unit of work with its own `script`. A stage is a group of jobs: jobs of one stage run in parallel, the next stage starts when the previous one finished successfully.

→ [basics](basics.en.md#stages-and-jobs)

</details>

<details><summary>2. Which stages exist by default and where does a job without `stage` go?</summary>

`.pre`, `build`, `test`, `deploy`, `.post`; a job without `stage` goes to `test`.

→ [expert](expert.en.md#keywords)

</details>

<details><summary>3. How do `rules` work?</summary>

Rules are checked in order until the first match; the matching one decides whether to add the job (and with which `when`). If none matches, the job is not added.

→ [basics](basics.en.md#rules)

</details>

<details><summary>4. Why does a push to a branch with an open MR start two pipelines, and how do you fix it?</summary>

One is a branch pipeline, the other a merge request pipeline. In `workflow:rules`, do not create a branch pipeline if the branch has an open MR (`$CI_COMMIT_BRANCH && $CI_OPEN_MERGE_REQUESTS` → `when: never`).

→ [basics](basics.en.md#workflowrules-and-duplicate-pipelines)

</details>

<details><summary>5. How does a cache differ from artifacts?</summary>

A cache is a speed-up (dependencies), not guaranteed, shared between pipelines. Artifacts are job results, guaranteed to be passed to later stages and downloadable.

→ [basics](basics.en.md#cache-and-artifacts)

</details>

<details><summary>6. What does `needs` do?</summary>

It builds a DAG: a job starts as soon as the listed jobs are done, without waiting for the whole previous stage. `needs: []` — start right when the pipeline is created.

→ [advanced](advanced.en.md#a-dag-with-needs)

</details>

<details><summary>7. What are protected and masked variables?</summary>

Protected ones are available only in pipelines of protected branches and tags. Masked ones are hidden in the log; requirements — a single line without spaces, at least 8 characters. Masking is not a guarantee of protection.

→ [basics](basics.en.md#variables)

</details>

<details><summary>8. How do you reuse configuration in GitLab?</summary>

`extends` and hidden jobs (`.name`), `!reference`, `include` (local, project, remote, template), CI/CD components with `spec:inputs` and versions, `trigger` for child pipelines.

→ [advanced](advanced.en.md#cicd-components)

</details>

<details><summary>9. What is a review app?</summary>

A temporary environment per MR: `environment.name: review/$CI_COMMIT_REF_SLUG`, `on_stop` with a stop job and `auto_stop_in`.

→ [advanced](advanced.en.md#review-apps)

</details>

<details><summary>10. How do you forbid parallel deployments to one environment?</summary>

`resource_group: production` — the group's jobs run one at a time across all pipelines of the project.

→ [expert](expert.en.md#keywords)

</details>

<details><summary>11. How does `strategy: mirror` differ from a plain `trigger`?</summary>

Without it, the trigger job succeeds as soon as the child pipeline is created. With `mirror`, the trigger job's status mirrors the child pipeline's status; `depend` is the outdated variant.

→ [advanced](advanced.en.md#parent-child-pipelines)

</details>

<details><summary>12. Why does a job fail with `ruff: not found` although another job had ruff?</summary>

Every job is a fresh container from `image`; what was installed in one job does not carry over to another. Install in each job (or in `before_script`/a `.template`) or build your own image.

→ [expert](expert.en.md#every-job-is-a-clean-container)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Workflow syntax](../05-workflow-syntax/expert.en.md) — expressions and conditions in GitHub Actions
- [06 · Secrets and environments](../06-secrets-and-environments/expert.en.md)

## Sources

- [GitLab Docs: CI/CD YAML syntax reference](https://docs.gitlab.com/ci/yaml/)
- [GitLab Docs: Deprecated keywords](https://docs.gitlab.com/ci/yaml/deprecated_keywords/)
- [GitLab Docs: CI/CD variables](https://docs.gitlab.com/ci/variables/)
- [GitLab Docs: Predefined CI/CD variables](https://docs.gitlab.com/ci/variables/predefined_variables/)
- [GitLab Docs: Merge request pipelines](https://docs.gitlab.com/ci/pipelines/merge_request_pipelines/)
- [GitLab Docs: Pipeline settings (timeout)](https://docs.gitlab.com/ci/pipelines/settings/)
- [GitLab CLI: glab ci lint](https://docs.gitlab.com/cli/ci/lint/)
- [gitlab-org/gitlab: CI JSON schema](https://gitlab.com/gitlab-org/gitlab/-/blob/master/app/assets/javascripts/editor/schema/ci.json)
