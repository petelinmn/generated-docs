---
title: "CI/CD"
lang: en
track: cicd
kind: track
doc: overview
slug: cicd
tags: [ci-cd, ci, continuous-delivery, github-actions, pipeline, deployment]
versions: "GitHub Actions, GitLab CI/CD, actionlint, act"
default_level: 4
status: draft
updated: 2026-12-28
---

# CI/CD

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

CI/CD is the practice of automatically building, checking and delivering every code change to an environment. **Continuous integration** (CI) runs the build and tests on every commit and pull request. **Continuous delivery** keeps every build ready for release, and **continuous deployment** rolls it out without a manual step. All of this is described as a **pipeline** in a file next to the code and runs on **runners**. The main tool of the track is GitHub Actions; GitLab CI/CD is covered for comparison.

**Prerequisites:** Git, the basics of [Linux](../linux/overview.en.md) (shell, bash scripting) and [Docker](../docker/overview.en.md) (images, Dockerfile).

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Where to run | a repository on GitHub (free runners for public repositories) |
| CLI | `git`, `gh` (GitHub CLI) |
| Workflow checking | actionlint — static analysis of `.github/workflows/*.yml` files |
| Local runs | act — runs workflows locally in Docker containers |
| Module code | `code/` — `examples/NN-name/.github/workflows/*.yml` with the project sources, `solutions/`, `tests/*.bats` |
| Run all module tests | `bats tests` in the `code/` folder: actionlint for all workflows; runs through act are marked as integration and skipped without Docker |

> ⚠️ Run workflows with publishing, deployment and secrets only in your own test repository. Do not keep secrets in YAML — only in repository or environment Secrets.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check, no code), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · What is CI/CD](modules/01-what-is-cicd/overview.en.md) — CI, delivery and deployment, the pipeline, artifacts, feedback, trunk-based development
- [02 · Git for CI/CD](modules/02-git-workflows/overview.en.md) — branching strategies, pull requests, protected branches, required checks, tags
- [03 · GitHub Actions basics](modules/03-github-actions-basics/overview.en.md) — workflows, events, jobs and steps, runners, ready-made actions, logs
- [04 · Build and test in CI](modules/04-build-and-test/overview.en.md) — a version matrix, dependency caching, test reports, artifacts
- [05 · Workflow syntax](modules/05-workflow-syntax/overview.en.md) — expressions and contexts, conditions, job outputs, `needs`, `concurrency`, path filters
- [06 · Secrets and environments](modules/06-secrets-and-environments/overview.en.md) — secrets and variables, environments, manual approval, `GITHUB_TOKEN` permissions

### Part 2. Advanced topics

- [07 · Reuse](modules/07-reusable-workflows-and-actions/overview.en.md) — reusable workflows, composite actions, your own JavaScript and Docker actions
- [08 · Containers in CI](modules/08-containers-in-ci/overview.en.md) — building images, buildx cache, publishing to GHCR, service containers for tests
- [09 · Quality gates](modules/09-quality-gates/overview.en.md) — linters, coverage, SAST, dependency scanning, Dependabot and Renovate
- [10 · Releases and versioning](modules/10-releases-and-versioning/overview.en.md) — semver, Conventional Commits, changelog, release automation, publishing packages
- [11 · Deployment strategies](modules/11-deployment-strategies/overview.en.md) — rolling, blue-green, canary, feature flags, rollback, DB migrations
- [12 · GitLab CI/CD](modules/12-gitlab-ci/overview.en.md) — `.gitlab-ci.yml`, stages, rules, runners, comparison with GitHub Actions

### Part 3. Expert topics

- [13 · GitOps](modules/13-gitops/overview.en.md) — the pull-based deployment model, Argo CD and Flux, promotion between environments
- [14 · Pipeline security](modules/14-pipeline-security/overview.en.md) — OIDC instead of long-lived keys, pinning actions by SHA, script injection, `pull_request_target`
- [15 · Supply chain](modules/15-supply-chain/overview.en.md) — SLSA, provenance and attestations, signing artifacts, SBOM
- [16 · Self-hosted runners](modules/16-self-hosted-runners/overview.en.md) — your own runners, ephemeral runners, Actions Runner Controller in Kubernetes, cost
- [17 · Speed and monorepos](modules/17-performance-and-monorepos/overview.en.md) — caching, building only what changed, test splitting, flaky tests
- [18 · Metrics and troubleshooting](modules/18-metrics-and-troubleshooting/overview.en.md) — DORA metrics, pipeline observability, analyzing failed runs

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Tools

- [actionlint](tools/actionlint/overview.en.md) — static checking of GitHub Actions workflows
- [act](tools/act/overview.en.md) — running workflows locally
- [GitHub CLI](tools/gh/overview.en.md) — running and viewing workflows from the terminal
- [pre-commit](tools/pre-commit/overview.en.md) — checks before a commit, the same as in CI

## Recipes

- [CI for a .NET app](recipes/ci-for-dotnet-app/overview.en.md) — build, tests, coverage, NuGet cache
- [CI for a Python project](recipes/ci-for-python-app/overview.en.md) — uv, a Python version matrix, pytest, linters
- [A Docker image to GHCR](recipes/docker-image-to-ghcr/overview.en.md) — build, tags, cache and publishing on a release tag
- [Deploying to Kubernetes](recipes/deploy-to-kubernetes/overview.en.md) — rolling an image out to a cluster with environments and rollback
- [Automated releases](recipes/automated-releases/overview.en.md) — version and changelog from Conventional Commits
- [A preview environment per pull request](recipes/preview-environments/overview.en.md) — a temporary environment for every PR

## Projects

- [A pipeline from commit to production](projects/commit-to-production/overview.en.md) — CI, an image, staging and production with approval, rollback
- [Harden a pipeline](projects/harden-a-pipeline/overview.en.md) — find and fix security and speed problems in an existing workflow

## Related tracks

- [Microservices](../microservices/modules/12-deployment/overview.en.md) — independent pipelines, safe releases, GitOps
- [Docker](../docker/overview.en.md) — the images the pipeline builds; see [Docker: registries and CI](../docker/modules/11-registries-and-ci/overview.en.md)
- [Kubernetes](../kubernetes/overview.en.md) — where things are deployed; see [Kubernetes: GitOps and Argo CD](../kubernetes/modules/20-gitops/overview.en.md)
- [Linux](../linux/overview.en.md) — shell and bash scripts in pipeline steps
- [C# / .NET](../csharp/overview.en.md), [Python](../python/overview.en.md) — applications that CI builds and tests
- [Infrastructure security: IaC security and supply chain](../infrastructure-security/modules/09-supply-chain-and-artifacts/overview.en.md)
- [Testing](../testing/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Observability](../observability/overview.en.md)
- [Unity](../unity/overview.en.md)
- [11 · Distribution (Rust CLI)](../rust-cli/modules/11-distribution/overview.en.md)

## Sources

- [GitHub Actions documentation](https://docs.github.com/en/actions)
- [GitHub Actions workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitLab CI/CD documentation](https://docs.gitlab.com/ci/)
- [actionlint](https://github.com/rhysd/actionlint)
- [act](https://github.com/nektos/act)
