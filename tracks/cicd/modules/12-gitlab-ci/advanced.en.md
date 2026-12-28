---
title: "GitLab CI/CD: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-28
---

# GitLab CI/CD: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). All snippets were checked with GitLab's JSON schema (`validate.py` from the basic theory; for the component template the part after `---` is checked), they were not run in GitLab.

## A DAG with needs

By default a stage waits for the whole previous one. `needs` lets a job start as soon as exactly its dependencies are ready:

```yaml
stages: [build, test, deploy]

build-api:
  stage: build
  script: [make api]
  artifacts:
    paths: [dist/api]

build-web:
  stage: build
  script: [make web]
  artifacts:
    paths: [dist/web]

test-api:
  stage: test
  needs: [build-api]
  script: [make test-api]

test-web:
  stage: test
  needs: [build-web]
  script: [make test-web]

lint:
  stage: test
  needs: []
  dependencies: []
  script: [make lint]

deploy:
  stage: deploy
  needs:
    - job: test-api
    - job: test-web
    - job: build-api
      artifacts: true
  script: [make deploy]
```

- `test-api` starts right after `build-api`, without waiting for `build-web`.
- `needs: []` — `lint` starts when the pipeline is created; `dependencies: []` — do not download artifacts.
- `needs` holds up to 50 jobs; you can reference jobs of the same stage.
- With `needs`, a job downloads artifacts only from the listed jobs (`artifacts: true` by default), not from all previous stages.

## Matrix

```yaml
test:
  image: python:${PYTHON_VERSION}-slim
  parallel:
    matrix:
      - PYTHON_VERSION: ["3.12", "3.13"]
        DB: [postgres, sqlite]
  script:
    - pytest -q
```

`parallel:matrix` creates a job for each combination (4 here: `test: [3.12, postgres]` and so on), at most 200 combinations. A plain `parallel: N` (1–200) runs N identical copies with `CI_NODE_INDEX` and `CI_NODE_TOTAL` — for splitting tests. Matrix variables are available in `script`, `rules`, `tags` and, as in the documentation example, in `image`.

## Review apps

A temporary environment per merge request:

```yaml
deploy-review:
  stage: deploy
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
      changes: [src/**/*, Dockerfile]
  script: [./deploy.sh "review-$CI_COMMIT_REF_SLUG"]
  environment:
    name: review/$CI_COMMIT_REF_SLUG
    url: https://$CI_COMMIT_REF_SLUG.review.example.com
    on_stop: stop-review
    auto_stop_in: 1 week

stop-review:
  stage: deploy
  rules:
    - if: $CI_PIPELINE_SOURCE == "merge_request_event"
      when: manual
  script: [./teardown.sh "review-$CI_COMMIT_REF_SLUG"]
  environment:
    name: review/$CI_COMMIT_REF_SLUG
    action: stop
```

- `environment.name` with `$CI_COMMIT_REF_SLUG` (the branch name in lowercase, up to 63 bytes, non-alphanumerics replaced with `-`) — an environment per branch.
- `on_stop` names the job that removes the environment; it has `environment.action: stop`. GitLab runs it when the branch is deleted or after `auto_stop_in`.
- `rules:changes` — deploy a review only if code changed. For a new branch without an MR, `changes` is always true.

## Parent-child pipelines

A monorepo: each part has its own file, the parent starts them on changes.

```yaml
api:
  trigger:
    include: api/.gitlab-ci.yml
    strategy: mirror
  rules:
    - changes: [api/**/*]

web:
  trigger:
    include: web/.gitlab-ci.yml
    strategy: mirror
  rules:
    - changes: [web/**/*]
```

- `trigger:include` — a child pipeline from a file of the same project; `trigger:project` — a pipeline of another project (multi-project).
- `strategy: mirror` — the trigger job's status mirrors the child pipeline's status (otherwise it succeeds right after creation). `strategy: depend` is the outdated variant.

## CI/CD components

A component is a reusable configuration unit with input parameters and a version. The template (`templates/pytest.yml` in the components project):

```yaml
spec:
  inputs:
    stage:
      default: test
    python_version:
      default: "3.13"
---
pytest:
  stage: $[[ inputs.stage ]]
  image: python:$[[ inputs.python_version ]]-slim
  script:
    - pip install -r requirements-dev.txt
    - pytest -q
```

Usage:

```yaml
include:
  - component: $CI_SERVER_FQDN/my-org/ci-components/pytest@1.2.0
    inputs:
      stage: test
      python_version: "3.12"
```

- `spec:inputs` — parameters with `default`; in the configuration — `$[[ inputs.name ]]`.
- The version after `@`: a commit SHA, a tag (semver recommended), a branch, `~latest` or a partial version (`1`, `1.2`).
- Components are published in the CI/CD Catalog — the counterpart of the actions Marketplace; up to 100 components per project.
- Simpler: `include: local/project/remote/template` + `extends`; `!reference [.setup, script]` inserts a piece of another job:

```yaml
.setup:
  script:
    - pip install -r requirements-dev.txt
test:
  script:
    - !reference [.setup, script]
    - pytest -q
```

## OIDC

Like `id-token: write` in GitHub (details are in [14 · Pipeline security](../14-pipeline-security/advanced.en.md#oidc-instead-of-keys)), GitLab gives a job a signed JWT:

```yaml
deploy:
  id_tokens:
    CLOUD_ID_TOKEN:
      aud: https://iam.example.com
  script:
    - ./login-with-oidc.sh "$CLOUD_ID_TOKEN"
```

`aud` is required — the cloud checks that the token was issued for it. Long-lived cloud keys in variables are no longer needed.

## Comparison with GitHub Actions

| GitHub Actions | GitLab CI/CD |
|---|---|
| `.github/workflows/*.yml` (many files) | one `.gitlab-ci.yml` (+ `include`) |
| workflow run | pipeline |
| job, `runs-on` | job, `image` + runner `tags` |
| step `uses:` / `run:` | only `script:` (+ `before_script`, `after_script`); reuse — `include`, `extends`, components |
| `needs` | `stages` by default; `needs` for a DAG |
| `on:` | `workflow:rules` and `rules` with `$CI_PIPELINE_SOURCE` |
| job `if:` | `rules: - if:` |
| `strategy.matrix` | `parallel:matrix` |
| `actions/cache` | `cache:` |
| `upload-artifact` / `download-artifact` | `artifacts:`; later stages download them automatically |
| `services:` | `services:` (+ `alias`) |
| `secrets.*`, `vars.*` | CI/CD variables (masked, protected, hidden) |
| `environment:` | `environment:` (+ `on_stop`, `auto_stop_in`) |
| `concurrency` | `resource_group`, `interruptible` |
| reusable workflow, composite action | `include`, CI/CD components, `trigger` |
| `GITHUB_TOKEN` | `CI_JOB_TOKEN` |
| OIDC `id-token: write` | `id_tokens:` with `aud` |

## Best practices

- `workflow:rules` in every project — no duplicate pipelines.
- Shared templates go into versioned components, not copies.
- `needs` for independent pipeline branches; `interruptible` to cancel outdated ones.
- Secrets are protected and masked; deployments use `resource_group` and protected environments.
- `rules` instead of the deprecated `only`/`except`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [07 · Reuse](../07-reusable-workflows-and-actions/overview.en.md) — reusable workflows and actions in GitHub
- [11 · Deployment strategies](../11-deployment-strategies/advanced.en.md) — review apps as temporary environments

## Sources

- [GitLab Docs: needs](https://docs.gitlab.com/ci/yaml/#needs)
- [GitLab Docs: parallel:matrix](https://docs.gitlab.com/ci/yaml/#parallelmatrix)
- [GitLab Docs: environment](https://docs.gitlab.com/ci/yaml/#environment)
- [GitLab Docs: trigger](https://docs.gitlab.com/ci/yaml/#trigger)
- [GitLab Docs: CI/CD components](https://docs.gitlab.com/ci/components/)
- [GitLab Docs: Optimize GitLab CI/CD configuration files (!reference)](https://docs.gitlab.com/ci/yaml/yaml_optimization/)
- [GitLab Docs: id_tokens](https://docs.gitlab.com/ci/yaml/#id_tokens)
