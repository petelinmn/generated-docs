---
title: "Glossary: CI/CD"
lang: en
track: cicd
kind: track
doc: glossary
slug: cicd
tags: [cicd, glossary]
versions: "GitHub Actions, GitLab CI/CD, actionlint, act"
status: draft
updated: 2026-12-09
---

# Glossary: CI/CD

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## CI/CD

<!-- match: =CI/CD, =CI, =CD -->

Continuous integration (build and test on every change) and continuous delivery or deployment. [More](modules/01-what-is-cicd/basics.en.md)

## Pipeline

<!-- match: pipeline, pipelines -->

A sequence of stages from commit to deployment. [More](modules/01-what-is-cicd/basics.en.md)

## Workflow

<!-- match: workflow, workflows -->

A YAML file in `.github/workflows` that describes an automated GitHub Actions process. [More](modules/03-github-actions-basics/basics.en.md)

## Job

<!-- match: =Job, =Jobs, `job`, `jobs` -->

A set of steps run on one runner; jobs run in parallel by default. [More](modules/05-workflow-syntax/basics.en.md)

## Step

<!-- match: ~step, ~steps -->

One command (`run`) or action (`uses`) inside a job. [More](modules/05-workflow-syntax/basics.en.md)

## Runner

<!-- match: runner, runners -->

The machine that runs a workflow's jobs. [More](modules/03-github-actions-basics/basics.en.md)

## Action

<!-- match: =Action, =Actions, `uses` -->

A ready-made reusable step used with `uses:`. [More](modules/07-reusable-workflows-and-actions/basics.en.md)

## Trigger

<!-- match: ~trigger, ~triggers, `on:` -->

An event that starts a workflow: push, pull request, schedule, manual run. [More](modules/05-workflow-syntax/basics.en.md)

## Matrix

<!-- match: `matrix`, build matrix -->

Running one job as parallel copies across a set of parameters (versions, OS). [More](modules/05-workflow-syntax/basics.en.md)

## Artifact

<!-- match: artifact, artifacts -->

A file produced by a build or tests and kept between jobs. [More](modules/04-build-and-test/basics.en.md)

## Cache

<!-- match: ~cache, ~caching -->

Saving dependencies and intermediate results between runs to speed up builds. [More](modules/17-performance-and-monorepos/basics.en.md)

## Secret

<!-- match: secret, secrets -->

A confidential value (token, password) stored encrypted and masked in logs. [More](modules/06-secrets-and-environments/basics.en.md)

## Environment

<!-- match: =Environment, =Environments, `environment` -->

A named deployment target (staging, production) with its own secrets and approval rules. [More](modules/06-secrets-and-environments/basics.en.md)

## OIDC

<!-- match: =OIDC -->

Signing in to a cloud with a short-lived workflow token instead of a long-lived secret. [More](modules/06-secrets-and-environments/basics.en.md)

## Reusable workflow

<!-- match: reusable workflow, reusable workflows, `workflow_call` -->

A workflow that another workflow can call through `workflow_call`. [More](modules/07-reusable-workflows-and-actions/basics.en.md)

## Container image

<!-- match: container image, container images, docker image -->

An immutable template for running a container; built and pushed to a registry in CI. [More](modules/08-containers-in-ci/basics.en.md)

## Registry

<!-- match: registry, registries -->

A store for container images (GHCR, Docker Hub). [More](modules/08-containers-in-ci/basics.en.md)

## Quality gate

<!-- match: quality gate, quality gates, `required status checks` -->

A condition without which a change cannot be merged: tests, coverage, linters, review. [More](modules/09-quality-gates/basics.en.md)

## Branch protection

<!-- match: branch protection, branch protection rules -->

Rules that forbid direct pushes and require checks and review before merging. [More](modules/09-quality-gates/basics.en.md)

## Semantic versioning

<!-- match: semver, semantic versioning -->

A `MAJOR.MINOR.PATCH` version: breaking change, new feature, fix. [More](modules/10-releases-and-versioning/basics.en.md)

## Conventional Commits

<!-- match: conventional commits, conventional commit -->

A commit message format (`feat:`, `fix:`) from which version and changelog are derived automatically. [More](modules/10-releases-and-versioning/basics.en.md)

## Blue-green

<!-- match: blue-green, blue/green -->

Two identical environments: traffic switches to the new version at once and can switch back. [More](modules/11-deployment-strategies/basics.en.md)

## Canary

<!-- match: canary -->

The new version first gets a small share of traffic and expands as confidence grows. [More](modules/11-deployment-strategies/basics.en.md)

## Rolling update

<!-- match: rolling update, rolling deployment -->

Instances are replaced a few at a time, with no downtime. [More](modules/11-deployment-strategies/basics.en.md)

## Feature flag

<!-- match: feature flag, feature flags, feature toggle -->

A switch that turns a feature on without a new deployment. [More](modules/11-deployment-strategies/basics.en.md)

## GitLab CI

<!-- match: gitlab ci, `.gitlab-ci.yml` -->

GitLab's built-in CI/CD system, configured with `.gitlab-ci.yml`. [More](modules/12-gitlab-ci/basics.en.md)

## GitOps

<!-- match: gitops, argo cd, argocd -->

Desired infrastructure state lives in Git and an in-cluster agent reconciles reality to it. [More](modules/13-gitops/basics.en.md)

## Supply chain

<!-- match: supply chain, sbom, slsa, provenance -->

Everything software is built from: dependencies, build environment, artifacts; an SBOM lists them and SLSA defines protection levels. [More](modules/15-supply-chain/basics.en.md)

## Signing

<!-- match: cosign, sigstore, artifact signing -->

A cryptographic signature that proves an artifact's origin and integrity. [More](modules/15-supply-chain/basics.en.md)

## Self-hosted runner

<!-- match: self-hosted runner, self-hosted runners, self-hosted -->

A runner on your own infrastructure; it gives control but needs hardening and maintenance. [More](modules/16-self-hosted-runners/basics.en.md)

## Monorepo

<!-- match: monorepo, monorepos -->

One repository for many projects; CI runs only the parts affected by a change. [More](modules/17-performance-and-monorepos/basics.en.md)

## DORA

<!-- match: =DORA, deployment frequency -->

Four delivery metrics: deployment frequency, lead time, change failure rate and time to restore. [More](modules/18-metrics-and-troubleshooting/basics.en.md)

## Trunk-based development

<!-- match: trunk-based, trunk-based development, gitflow, git flow -->

Working in short branches off the main one; Gitflow is a model with long-lived branches. [More](modules/02-git-workflows/basics.en.md)

## Pull request

<!-- match: pull request, pull requests, merge request, merge requests -->

A request to merge a branch, with review and automated checks. [More](modules/02-git-workflows/basics.en.md)

## Pinning

<!-- match: pinned, sha pinning -->

Fixing a dependency or action to an immutable identifier (SHA) so it cannot be swapped. [More](modules/14-pipeline-security/basics.en.md)

## Token permissions

<!-- match: `permissions`, `github_token` -->

The minimal rights of the automatic token; set explicitly following least privilege. [More](modules/14-pipeline-security/basics.en.md)
