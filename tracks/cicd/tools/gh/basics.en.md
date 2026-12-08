---
title: "GitHub CLI (gh): basics"
lang: en
track: cicd
kind: library
doc: basics
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install from a package manager or the `cli/cli` releases. The version the flags were checked against:

## Signing in

```console
$ gh --version
gh version 2.106.1
https://github.com/cli/cli/releases/tag/v2.106.1
```

`gh auth login` signs in through the browser and stores the token in the system credential store. Scripts and CI set `GH_TOKEN` instead: it takes precedence over stored credentials. Without a sign-in a command exits with code 4:

```console
$ gh pr list -R cli/cli
To get started with GitHub CLI, please run:  gh auth login
Alternatively, populate the GH_TOKEN environment variable with a GitHub API authentication token.
$ echo $?
4
```

## Pull requests

```bash
gh pr create --base main --title "Add export" --body-file pr.md --draft
gh pr view --web
gh pr checkout 42
gh pr checks --watch --fail-fast
gh pr review 42 --approve
gh pr merge 42 --squash --delete-branch --auto
```

`--auto` enables merging once the branch requirements are met. `--dry-run` of `pr create` may still push.

## Workflow runs

```bash
gh workflow run deploy.yml --ref main -f environment=staging
gh run list --workflow=ci.yml --limit 5
gh run watch --exit-status
gh run view 123456 --log-failed
gh run rerun 123456 --failed --debug
```

`gh workflow run` needs a `workflow_dispatch` trigger. Without `--exit-status`, `run watch` does not report a failed run through its exit code — that matters in scripts.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [10 · Releases and versioning](../../modules/10-releases-and-versioning/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [act](../../tools/act/overview.en.md)

## Sources

- [GitHub CLI manual](https://cli.github.com/manual/)
- [gh api](https://cli.github.com/manual/gh_api)
- [Using GitHub CLI in workflows](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-github-cli)
- [Automatic token authentication](https://docs.github.com/en/actions/concepts/security/github_token)
