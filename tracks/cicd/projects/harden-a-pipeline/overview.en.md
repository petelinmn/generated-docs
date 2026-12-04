---
title: "Project: harden a pipeline"
lang: en
track: cicd
kind: project
doc: overview
slug: harden-a-pipeline
part: 3
tags: [pipeline-security, supply-chain, github-actions, performance]
status: draft
updated: 2026-12-04
---

# Project: harden a pipeline

🌐 [Русский](overview.ru.md) · **English**

> We take a ready-made "bad" workflow and fix it step by step: permissions, secrets, third-party actions, speed. It reinforces pipeline security, the supply chain and build speed.

**Uses modules:** [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md), [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md), [15 · Supply chain](../../modules/15-supply-chain/overview.en.md), [17 · Performance and monorepos](../../modules/17-performance-and-monorepos/overview.en.md)  
**Time:** ~4–6 h

## Requirements

### Mandatory

- Prepare a "victim" workflow: broad permissions, `pull_request_target` checking out code from a fork, `${{ github.event.* }}` substituted directly into `run:`, actions by floating tags.
- List the problems (a threat model): what an attacker can do through a pull request.
- Fix them: minimal `permissions:`, actions pinned by SHA, data passed through `env:`, untrusted code separated from secrets.
- Measure the time before and after speeding up (a cache, parallel jobs, `concurrency`) and record the result.
- For each fix — a "was → became → why" entry.

### Extra

- Automatic checking of workflows with a static analyzer.
- Updating pinned action versions through Dependabot.
- Signed artifacts and provenance.

## Architecture

```mermaid
flowchart LR
    W[Bad workflow] --> T[Threat model]
    T --> F1[Permissions and secrets]
    T --> F2[Pinned actions]
    T --> F3[Untrusted input]
    W --> B[Baseline timing]
    B --> F4[Cache and parallelism]
    F1 --> G[Hardened workflow]
    F2 --> G
    F3 --> G
    F4 --> G
```

Security and speed are fixed in separate commits so it is clear what gives what.

## Stages

1. С
2. о
3. с
4. т
5. а
6. в
7. ь
8. т
9. е
10.  
11. м
12. о
13. д
14. е
15. л
16. ь
17.  
18. у
19. г
20. р
21. о
22. з
23. .

## Definition of done

- П
- р
- а
- в
- а
-  
- к
- а
- ж
- д
- о
- г
- о
-  
- j
- o
- b
-  
- п
- е
- р
- е
- ч
- и
- с
- л
- е
- н
- ы
-  
- я
- в
- н
- о
- .

## Hints

<details><summary>Stuck on the threat model</summary>

For each `${{ ... }}` value ask who controls it: a pull request author, an issue author, a branch name are all untrusted input ([14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
