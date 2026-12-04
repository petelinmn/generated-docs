---
title: "Project: a pipeline from commit to production"
lang: en
track: cicd
kind: project
doc: overview
slug: commit-to-production
part: 2
tags: [github-actions, ci, cd, deployment, rollback]
status: draft
updated: 2026-12-04
---

# Project: a pipeline from commit to production

🌐 [Русский](overview.ru.md) · **English**

> We build a full pipeline for a small application: checks on pull requests, an image build, a staging deployment, a manual approval and a production deployment, and a rollback. It reinforces workflows, environments, containers and deployment strategies.

**Uses modules:** [03 · GitHub Actions basics](../../modules/03-github-actions-basics/overview.en.md), [04 · Build and test](../../modules/04-build-and-test/overview.en.md), [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md), [08 · Containers in CI](../../modules/08-containers-in-ci/overview.en.md), [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- Workflow `ci.yml`: on each pull request — a linter, tests and a build; the result is a required check for the `main` branch.
- Workflow `release.yml`: on a push to `main` — an image build and publication to a registry with a commit-based tag.
- The environments `staging` and `production` (GitHub Environments): staging automatically, production after a manual approval.
- Secrets live only in Environments and only in the step that needs them; `GITHUB_TOKEN` permissions are minimal (`permissions:`).
- Rollback: a manually triggered workflow that takes an image tag and deploys the previous version.

### Extra

- A dependency cache and a platform version matrix.
- Scanning the image for vulnerabilities before publishing.
- An automatic smoke test after deployment.

## Architecture

```mermaid
flowchart LR
    PR[Pull request] --> CI[ci.yml: lint, test, build]
    CI --> M[Merge to main]
    M --> R[release.yml: build and push image]
    R --> S[Deploy to staging]
    S --> A{Manual approval}
    A --> P[Deploy to production]
    P --> RB[Rollback workflow]
```

The image is built once and the same image reaches production that was checked in staging.

## Stages

1. A test application (any of your projects will do) and a Dockerfile.
2. `ci.yml` and required branch checks.
3. Publishing the image with a commit-based tag.
4. Environments and manual approval.
5. A deployment step (for learning — to a local cluster or a test VM).
6. The rollback workflow.
7. Extra: scanner, smoke test, cache.
8. A description of the pipeline in the README.

## Definition of done

- `main` cannot be changed without passing checks.
- A production deployment does not start without approval.
- A rollback returns the previous image tag in one operation.
- Workflow logs contain no secret values; `permissions:` are set explicitly.

## Hints

<details><summary>Stuck on approvals</summary>

A manual approval is configured not in the workflow but in the repository's environment settings (Required reviewers); the job only needs `environment: production` ([06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
