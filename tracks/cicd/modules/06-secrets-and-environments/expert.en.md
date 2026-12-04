---
title: "Secrets and environments: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Secrets and environments: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### Limits

| What | Secrets | Variables |
|---|---|---|
| Value size | 48 KB | 48 KB |
| Organization | 1,000 | 1,000 |
| Repository | 100 | 500 |
| Environment | 100 | 100 |
| Specifics | from the organization a workflow sees the first 100 alphabetically | the combined size of organization and repository variables is 256 KB per run |
| More than 48 KB | encrypt a file with `gpg`, the key goes in a secret | — |

### Precedence and names

| Rule | Value |
|---|---|
| Name clash | environment > repository > organization |
| Characters | `[a-zA-Z0-9_]`, no spaces |
| Forbidden | the `GITHUB_` prefix, a leading digit |
| Case | does not matter when referenced; secret names are stored in upper case |
| A non-existent secret | an empty string |

### Where `secrets` is available

| Place | `secrets` |
|---|---|
| `env` (workflow, job, step), `with`, `run` | yes |
| `jobs.<id>.if`, `steps.if` | no |
| `concurrency`, `run-name`, `runs-on` | no |

### `GITHUB_TOKEN`

| What | Value |
|---|---|
| Type | a GitHub App installation token |
| Lifetime | until the job ends; at most 6 hours on GitHub runners, refreshable for up to 24 hours on self-hosted |
| Default | permissive — read and write in all scopes; restricted — read for `contents` and `packages`; new organizations — restricted |
| `permissions` | workflow and job levels; any specified permission zeroes the rest |
| Events from the token | do not create new runs, except `workflow_dispatch` and `repository_dispatch` |
| Forks | read-only |

## Internals

1. **Client-side encryption:** the UI and the REST API encrypt a secret with a libsodium sealed box using the repository's public key **before** sending it to GitHub.
2. When a job that references secrets starts, GitHub decrypts only the needed secrets and passes them to the runner with the job; environment secrets — only after the protection rules pass.
3. **Masking** is done by the runner: it knows this job's secret values and replaces their occurrences in the output with `***`. It knows neither transformations nor other jobs' secrets.
4. `::add-mask::` adds a value to the same list at run time.
5. **`GITHUB_TOKEN`** is issued by the GitHub App installed in the repository for the duration of the job, with the permissions from `permissions`, trimmed by the repository settings and the event type (a fork — read-only).
6. A reference to a non-existent environment creates it — without rules or secrets.

## Gotchas

### A transformed secret is not masked

In the [basics](basics.en.md#secrets-and-variables) the `base64` of the secret was printed in the clear. Similar leaks: `echo "$TOKEN" | rev`, `set -x` with string concatenation, tool error messages with a URL `https://user:token@…` in URL encoding. The fix is `::add-mask::` for derived values ([advanced theory](advanced.en.md#the-limits-of-masking)) and not printing secrets at all.

### A push with GITHUB_TOKEN does not trigger CI

A workflow that commits formatting or bumps a version through `GITHUB_TOKEN` will not trigger CI on the new commit — this is how GitHub protects against endless recursion. If a run is needed — `workflow_dispatch`/`repository_dispatch`, a GitHub App token or a deploy key (carefully).

### A typo in the environment name

`environment: prodution` does not fail: GitHub creates a new environment without protection rules or secrets. The job runs without approval — and fails only if it needs production secrets. Environment names are checked in review; actionlint does not see such a typo.

### Command-line arguments

`curl -u "user:$TOKEN"` or `tool --password "$TOKEN"` put the secret into process arguments, visible through `ps` and in audit events. Use environment variables, stdin or a config file with `600` permissions.

### Structured secrets

A JSON secret `{"user":"a","password":"p"}` is masked only as a whole. `jq -r .password` prints the password in the clear unless it is masked with `::add-mask::`. It is better to keep each value in a separate secret.

### Workflow-level `permissions` narrows all jobs

You added `permissions: contents: read` to the workflow — a job that publishes a release or comments on a PR suddenly gets `403`. Write permissions are granted at the level of that job.

## Trade-offs and alternatives

- **Repository or environment secrets:** environments give different values and protection, but for private repositories they need a plan that supports environments.
- **Long-lived keys or OIDC:** a key in a secret is simpler, but it must be rotated and leaks forever; OIDC issues short-lived cloud credentials per run (module 14).
- **`GITHUB_TOKEN` or a GitHub App token / PAT:** `GITHUB_TOKEN` is limited to the repository and the job and does not trigger other workflows; an App token is broader and does trigger them, but it is a long-lived credential that needs control.
- **GitHub secrets or an external store (Vault, cloud secret managers):** the built-in ones are simpler; an external store gives auditing, rotation and a single source for CI and applications.

## Interview questions

<details><summary>1. How is a secret different from a `vars` variable?</summary>

A secret is encrypted, masked in logs and not available in `if`; a variable is plain configuration (a region, a URL), visible in logs and available in conditions.

→ [basics](basics.en.md#secrets-and-variables)

</details>

<details><summary>2. What does `${{ secrets.NOT_SET }}` return?</summary>

An empty string, with no error. That is why the presence of a required secret is checked explicitly.

→ [basics](basics.en.md#secrets-and-variables)

</details>

<details><summary>3. Why can you not write `if: secrets.X != ''` and how to work around it?</summary>

The `secrets` context is not available in `if`. The comparison value goes into the job `env` (`HAS_TOKEN: ${{ secrets.X != '' }}`) and `env.HAS_TOKEN == 'true'` is checked.

→ [advanced](advanced.en.md#secrets-in-conditions)

</details>

<details><summary>4. Does masking guarantee that a secret does not leak into the log?</summary>

No. The exact string is masked; a transformed value (base64, URL encoding, a substring) is printed as is. Derived values are masked with `::add-mask::`, structured data (JSON) is not stored in secrets.

→ [advanced](advanced.en.md#the-limits-of-masking)

</details>

<details><summary>5. Which level wins if a secret with the same name exists in the organization, repository and environment?</summary>

The lowest one: the environment, then the repository, then the organization.

→ [expert](expert.en.md#reference)

</details>

<details><summary>6. What does `permissions` do and what happens to unspecified permissions?</summary>

It sets the `GITHUB_TOKEN` permissions at the workflow or job level. If at least one permission is specified, all unspecified ones become `none`.

→ [advanced](advanced.en.md#github_token-permissions)

</details>

<details><summary>7. What are the default `GITHUB_TOKEN` permissions?</summary>

It depends on the setting: permissive — read and write in all scopes, restricted — only read for `contents` and `packages`. New organizations get restricted by default. It is safer to set `permissions` explicitly in the workflow.

→ [expert](expert.en.md#reference)

</details>

<details><summary>8. When does `GITHUB_TOKEN` expire?</summary>

When the job finishes, or after the maximum lifetime: up to 6 hours on GitHub runners, refreshable for up to 24 hours on self-hosted. It is a GitHub App installation token.

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. Does a push made with `GITHUB_TOKEN` trigger another workflow?</summary>

No — events from `GITHUB_TOKEN` do not create new runs (protection against recursion). The exceptions are `workflow_dispatch` and `repository_dispatch`.

→ [expert](expert.en.md#a-push-with-github_token-does-not-trigger-ci)

</details>

<details><summary>10. How do required reviewers on an environment work?</summary>

A job that references the environment waits for approval; up to 6 users or teams can be listed, one approval is enough. Until approval the environment secrets are not available.

→ [advanced](advanced.en.md#environment-protection)

</details>

<details><summary>11. Do PRs from forks get secrets?</summary>

No: in a `pull_request` event from a fork secrets are not passed (except `GITHUB_TOKEN`), and the token is read-only. The same applies to Dependabot events.

→ [advanced](advanced.en.md#forks-dependabot-and-reusable-workflows)

</details>

<details><summary>12. What happens if a workflow references a non-existent environment?</summary>

GitHub creates an environment with that name without protection rules or secrets. A typo in the name silently bypasses protection.

→ [expert](expert.en.md#a-typo-in-the-environment-name)

</details>

<details><summary>13. Why not pass a secret as a command-line argument?</summary>

Process arguments are visible to other users (`ps`) and in audit events. An environment variable or stdin is better.

→ [expert](expert.en.md#command-line-arguments)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Secrets in Kubernetes: [ConfigMap and Secret](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)
- Token permissions in fork PRs: [03 · GitHub Actions basics](../03-github-actions-basics/expert.en.md#internals)

## Sources

- [GitHub Docs: Secrets reference](https://docs.github.com/en/actions/reference/security/secrets)
- [GitHub Docs: Secrets concepts](https://docs.github.com/en/actions/concepts/security/secrets)
- [GitHub Docs: Variables reference — limits](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
- [GitHub Docs: Managing environments for deployment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
- [GitHub Docs: Disabling or limiting GitHub Actions for your organization — GITHUB_TOKEN permissions](https://docs.github.com/en/organizations/managing-organization-settings/disabling-or-limiting-github-actions-for-your-organization)
