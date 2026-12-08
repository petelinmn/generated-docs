---
title: "GitHub CLI (gh): advanced"
lang: en
track: cicd
kind: library
doc: advanced
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). `gh api`, formatting and aliases. The responses below came from a local stand-in with three runs, two per page.

## Request and filtering

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --jq '.workflow_runs[] | [.id, .name, .conclusion] | @tsv'
101	ci	success
102	ci	failure
```

`{owner}` and `{repo}` are filled in from the current repository or `GH_REPO`. `--jq` works without `jq` installed.

## Paginated responses

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --jq '.workflow_runs | length'
2
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --jq '.workflow_runs[].id'
101
102
103
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --slurp
[{"total_count": 3, "workflow_runs": [{"id": 101, "name": "ci", "conclusion": "success", "head_branch": "main"}, {"id": 102, "name": "ci", "conclusion": "failure", "head_branch": "feature/x"}]},{"total_count": 3, "workflow_runs": [{"id": 103, "name": "release", "conclusion": "success", "head_branch": "main"}]}]
```

Without `--paginate` only the first page arrives. With it, `--jq` is applied to every page in turn, and `--slurp` collects the pages into one array (it does not combine with `--jq` or `--template`).

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --paginate --jq '.workflow_runs[] | select(.conclusion == "failure") | .head_branch'
feature/x
```

## Go templates

```console
$ gh api 'repos/{owner}/{repo}/actions/runs' --template '{{range .workflow_runs}}{{.id}} {{.head_branch}}{{"\n"}}{{end}}'
101 main
102 feature/x
```

## Fields and methods

```console
$ gh api echo -f count=5 -F total=5 -F draft=true -f tag=true
{"method": "POST", "query": "", "body": {"count": "5", "draft": true, "tag": "true", "total": 5}}
```

`-f` always sends a string. `-F` converts `true`, `false`, `null` and integers, and reads `@file` values from a file. Fields switch the method to POST:

```console
$ gh api echo -X GET -f per_page=50
{"method": "GET", "query": "per_page=50", "body": null}
$ gh api echo -X PATCH -f state=closed
{"method": "PATCH", "query": "", "body": {"state": "closed"}}
```

With `-X GET` the fields go into the query string.

## Errors

```console
$ gh api 'repos/{owner}/{repo}/nothing'
{"message": "Not Found", "status": "404"}gh: Not Found (HTTP 404)
$ echo $?
1
```

GitHub often answers 404 for missing permissions too, so as not to reveal that a private resource exists: check the token's scopes.

## Aliases and settings

```console
$ gh alias set failed 'run list --status failure --limit 5'
$ gh alias set co 'pr checkout'
X Could not create alias co: name already taken, use the --clobber flag to overwrite it
$ gh alias list
co: pr checkout
failed: run list --status failure --limit 5
```

The name `co` is taken by a built-in alias, so setting it again is refused; `--clobber` overwrites it.

```console
$ gh config set git_protocol ssh
$ gh config get git_protocol
ssh
```

## Related materials

- [Expert theory](expert.en.md)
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
