---
title: "GitHub CLI (gh)"
lang: en
track: cicd
kind: library
doc: overview
slug: gh
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-07
---

# GitHub CLI (gh)

🌐 [Русский](overview.ru.md) · **English**

> GitHub's official command line client: pull requests, workflow runs, releases, secrets and any API call from a terminal or a script.

## In short

`gh` does what the web interface does, but from scripts: commands have `--json`, `--jq` and exit codes, and `gh api` reaches any REST or GraphQL method. It is preinstalled in GitHub Actions and takes the token from `GH_TOKEN`. The `gh api` examples ran with version 2.106.1 against a local API stand-in, not real GitHub; commands that change a repository were not run.

## Key ideas

- One command per task; the repository comes from the git remote.
- `--json` and `--jq` instead of parsing text.
- `gh api` covers everything without a dedicated command.
- In Actions you need `GH_TOKEN` and minimal `permissions`.
- Exit codes: 0, 1, 2 (cancelled), 4 (sign-in required).

## Minimal example

```bash
gh auth login
gh pr create --fill
gh pr checks --watch
```

## When to use and when not

| Task | Tool |
|---|---|
| GitHub operations from a terminal or script | gh |
| Commits, branches, history | git |
| A deep integration inside an application | an Octokit SDK |
| Check a workflow before pushing | [actionlint](../actionlint/overview.en.md), [act](../act/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | signing in, pull requests, workflow runs |
| [2. Advanced theory](advanced.en.md) | gh api, formatting, scripting and use in Actions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd gh level 5` |
| 6. Tests | not created yet — `/learn cicd gh level 6` |

## Related materials

- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [10 · Releases and versioning](../../modules/10-releases-and-versioning/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [Git: remote repositories](../../../git/modules/03-remotes/overview.en.md)
