---
title: "GitHub CLI (gh): expert"
lang: en
track: cicd
kind: library
doc: expert
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Use inside Actions, secrets and artifact verification. These commands were not run.

## gh in GitHub Actions

```yaml
permissions:
  contents: read
  pull-requests: write
steps:
  - uses: actions/checkout@v7
  - run: gh pr comment "$PR" --body "Build finished"
    env:
      GH_TOKEN: ${{ github.token }}
      PR: ${{ github.event.pull_request.number }}
```

- `GITHUB_TOKEN` rights come from `permissions`; you get what is listed and everything else becomes `none`.
- Events created with `GITHUB_TOKEN` do not start new workflows (except `workflow_dispatch` and `repository_dispatch`).
- Access to other repositories needs a GitHub App token or a fine-grained token.
- Pass event values through `env`, not by substitution into `run`.

## Secrets and variables

```bash
gh secret set API_KEY < key.txt
gh secret set -f .env.ci --env staging
gh variable set REGION --body eu-west-1
gh secret list
```

Without `--body` the value is read from stdin and stays out of shell history. A secret value cannot be read back.

## Releases and attestations

```bash
gh release create v1.2.0 dist/* --verify-tag --generate-notes
gh release download v1.2.0 --pattern '*.tar.gz'
gh attestation verify app.tar.gz --repo OWNER/REPO
```

`--verify-tag` aborts if the tag is missing in the remote repository; without it the tag may be created automatically. `attestation verify` confirms where an artifact came from; `--signer-workflow` narrows the check to one workflow.

## Environment variables for scripts

| Variable | Purpose |
|---|---|
| `GH_TOKEN`, `GITHUB_TOKEN` | token for github.com, in this order |
| `GH_ENTERPRISE_TOKEN` | token for GitHub Enterprise Server |
| `GH_HOST` | default host |
| `GH_REPO` | repository `[HOST/]OWNER/REPO` |
| `GH_DEBUG=api` | show HTTP traffic |
| `GH_PAGER` | pager program |
| `NO_COLOR` | no color |

`GH_DEBUG` output may contain sensitive data: do not publish it.

> ⚠️ Check: sign-in, the `pr`, `run`, `workflow`, `release`, `secret` and `attestation` commands and the behaviour of real GitHub were not tested; their flags were checked only against the `gh` 2.106.1 help.

## Interview questions

<details><summary>1. What does exit code 4 mean?</summary>

Authentication is required.

→ [basics](basics.en.md#signing-in)

</details>

<details><summary>2. Why `--exit-status`?</summary>

So a failed run yields a non-zero code.

→ [basics](basics.en.md#workflow-runs)

</details>

<details><summary>3. What does a request without `--paginate` return?</summary>

Only the first page.

→ [advanced](advanced.en.md#paginated-responses)

</details>

<details><summary>4. How do `-f` and `-F` differ?</summary>

`-F` converts types and reads files.

→ [advanced](advanced.en.md#fields-and-methods)

</details>

<details><summary>5. What does `gh` need in Actions?</summary>

`GH_TOKEN` and suitable `permissions`.

→ [expert](expert.en.md#gh-in-github-actions)

</details>

<details><summary>6. Does a tag created with `GITHUB_TOKEN` start another workflow?</summary>

No.

→ [expert](expert.en.md#gh-in-github-actions)

</details>

<details><summary>7. Can a secret be read back?</summary>

No.

→ [expert](expert.en.md#secrets-and-variables)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
