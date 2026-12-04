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

1. `
2. c
3. i
4. .
5. y
6. m
7. l
8. `
9.  
10. и
11.  
12. о
13. б
14. я
15. з
16. а
17. т
18. е
19. л
20. ь
21. н
22. ы
23. е
24.  
25. п
26. р
27. о
28. в
29. е
30. р
31. к
32. и
33.  
34. в
35. е
36. т
37. к
38. и
39. .

## Definition of done

- P
- r
- o
- d
- u
- c
- t
- i
- o
- n
- -
- в
- ы
- к
- л
- а
- д
- к
- а
-  
- н
- е
-  
- с
- т
- а
- р
- т
- у
- е
- т
-  
- б
- е
- з
-  
- п
- о
- д
- т
- в
- е
- р
- ж
- д
- е
- н
- и
- я
- .

## Hints

<details><summary>Stuck on approvals</summary>

A manual approval is configured not in the workflow but in the repository's environment settings (Required reviewers); the job only needs `environment: production` ([06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
