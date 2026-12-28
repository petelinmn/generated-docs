---
title: "GitLab CI/CD"
lang: en
track: cicd
kind: module
doc: overview
slug: 12-gitlab-ci
part: 2
levels: [1, 2, 3, 4]
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-28
---

# GitLab CI/CD

🌐 [Русский](overview.ru.md) · **English**

> A pipeline in GitLab: one `.gitlab-ci.yml` file, stages and jobs, `rules`, variables, cache and artifacts — and how all of this differs from GitHub Actions.

## In short

GitLab CI/CD is built into GitLab: the pipeline is described in `.gitlab-ci.yml` at the repository root, jobs are run by GitLab Runner (on GitLab.com — shared runners, you can add your own). Jobs are grouped into **stages**: stages run one after another, jobs inside a stage — in parallel. **rules** decide when a job gets into the pipeline; reuse is `extends`, `include` and CI/CD components.

## Key ideas

- One `.gitlab-ci.yml` file; splitting into parts is done with `include`.
- Stages set the default order; `needs` builds a dependency graph (DAG).
- A job has no steps or actions: only a shell script in the `image` container.
- `rules` are checked in order until the first match; `workflow:rules` decide whether to create the pipeline at all.
- Artifacts are passed to later stages automatically; the cache is only a speed-up.
- Secrets are CI/CD variables with the masked, protected, hidden flags.

## Minimal example

```yaml
stages: [test]

test:
  image: python:3.12-slim
  script:
    - pip install -r requirements-dev.txt
    - pytest -q
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | Choice |
|---|---|
| Code in GitLab (gitlab.com or your own instance) | GitLab CI/CD |
| Code on GitHub | GitHub Actions ([03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)) |
| Your own server, a closed network, everything in one product (repositories, CI, registry) | self-managed GitLab |
| You need a marketplace of ready-made steps | GitHub has more ready actions; GitLab has the CI/CD Catalog |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | `.gitlab-ci.yml`, stages, jobs, rules, variables, cache and artifacts, comparison with GitHub Actions |
| [2. Advanced theory](advanced.en.md) | a DAG with `needs`, `parallel:matrix`, review apps and environments, parent-child pipelines, CI/CD components, OIDC |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 12-gitlab-ci level 5` |
| 6. Tests | not created yet — `/learn cicd 12-gitlab-ci level 6` |

## Related materials

- Counterpart: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md), [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md), [11 · Deployment strategies](../11-deployment-strategies/overview.en.md)
- Images in CI: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
