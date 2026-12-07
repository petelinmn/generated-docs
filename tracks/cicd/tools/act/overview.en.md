---
title: "act"
lang: en
track: cicd
kind: library
doc: overview
slug: act
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-07
---

# act

🌐 [Русский](overview.ru.md) · **English**

> act runs GitHub Actions workflows locally in Docker containers, so you can test them without pushing.

## In short

act reads `.github/workflows`, builds the job graph from `needs` and runs the steps in a container of the chosen image. It gives fast feedback but is not a copy of GitHub: the image differs and some services are absent. Every run below used act 0.2.99 with the `catthehacker/ubuntu:act-latest` image; log lines are trimmed.

## Key ideas

- The event is the argument: `act push`, `act pull_request`.
- `-l` and `-n` show the plan without running it.
- Secrets, variables and inputs come from flags or files.
- `env.ACT` lets you skip dangerous steps locally.
- A green local run does not guarantee a green run on GitHub.

## Minimal example

```bash
act -l
act push -j test
```

## When to use and when not

| Task | Tool |
|---|---|
| Debug scripts and step order quickly | act |
| Syntax and expressions only | [actionlint](../actionlint/overview.en.md) |
| Check permissions, environments, OIDC, caching | a test repository on GitHub |
| Get inside a failed step | act with `--reuse` and `docker exec` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | listing, dry run, running a job |
| [2. Advanced theory](advanced.en.md) | secrets, events, matrix, images, differences from GitHub |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd act level 5` |
| 6. Tests | not created yet — `/learn cicd act level 6` |

## Related materials

- [03 · GitHub Actions basics](../../modules/03-github-actions-basics/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [18 · Metrics and troubleshooting](../../modules/18-metrics-and-troubleshooting/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)
