---
title: "Reuse: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Reuse: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### `on.workflow_call`

| Key | Value |
|---|---|
| `inputs.<id>.type` | `boolean`, `number`, `string` |
| `inputs.<id>.required`, `default`, `description` | required flag, default value, description |
| `secrets.<id>.required` | checks that the secret is passed (not that it is non-empty) |
| `outputs.<id>.value` | an expression from `jobs.<id>.outputs.*` |

### A job that calls a reusable workflow

| Key | Available |
|---|---|
| `name`, `uses`, `with`, `secrets` (`inherit`), `strategy`, `needs`, `if`, `concurrency`, `permissions`, `cache-mode` | yes |
| `runs-on`, `steps`, `env`, `container`, `services`, `timeout-minutes`, `environment` | no |

### `uses` references

| Form | Meaning |
|---|---|
| `owner/repo/.github/workflows/file.yml@ref` | a reusable workflow from another repository |
| `./.github/workflows/file.yml` | the same repository, the same commit |
| `$/.github/workflows/file.yml` | the same repository at the current commit, the recommended form; no `@ref` |
| `owner/repo@ref`, `owner/repo/path@ref` | an action from a repository or its subfolder |
| `./path/to/action` | a local action from the working folder (checkout needed) |
| `$/path/to/action` | an action of the same repository at the current commit, no checkout and no `@ref` |
| `docker://image:tag` | a ready image as a step |

### Limits

| What | Value |
|---|---|
| Workflow nesting levels | up to 10 |
| Unique reusable workflows per file | up to 50, including nested trees |
| Composite action nesting | up to 10 in one workflow |
| Secrets | only to the directly called workflow |
| `GITHUB_TOKEN` permissions | in nested ones — the same or stricter |

### `action.yml`

| Key | Value |
|---|---|
| `name`, `description`, `runs` | required |
| `author`, `inputs`, `outputs`, `branding` | optional; `branding` is the icon and color in the Marketplace |
| `runs.using` | `node20`, `node24`, `composite`, `docker` |
| JavaScript: `main`, `pre`, `post`, `pre-if`, `post-if` | entry points |
| Docker: `image` (`Dockerfile` or `docker://…`), `args`, `env`, `entrypoint`, `pre-entrypoint`, `post-entrypoint` | running the container |
| Composite: `steps` with `run` + `shell` or `uses`; `if`, `continue-on-error`, `env`, `working-directory` | steps |

## Internals

1. A **reusable workflow** is expanded when the run is planned: its jobs join the caller run's graph (`test-1/Reusable tests/test` in the act log), use the `github` context of the calling event and the runners assigned by the caller's context.
2. Actions from another repository called inside a reusable workflow work in the context of the caller repository: `actions/checkout` gets the caller's code, not the template repository's.
3. A **composite action** is inserted into the job as one step; its inner steps run on the same runner and see the same working folder.
4. **A JavaScript action:** the runner downloads the action repository by reference and runs `node <main>` with the built-in Node.js of the right version; `INPUT_*`, `GITHUB_OUTPUT` and the other environment files are shared with the job.
5. **A Docker action:** the runner builds the image from the `Dockerfile` at the start of the job (or pulls a ready one), mounts the working folder at `/github/workspace` and passes the job's environment variables.

## Gotchas

### shell is required in a composite

A composite does not inherit the calling job's `defaults.run`; a `run` step without `shell` is an action metadata error.

### A local action without checkout

`uses: ./.github/actions/greet` before `actions/checkout` fails: the folder is not there yet. The `$/.github/actions/greet` form takes the action from the same repository at the current commit without checkout (the form is new — check support in your tools; act and actionlint may not know it yet).

### A matrix has one output

In the example `summary=python 3.13 ok`, but that is just the last completed call. Logic must not be built on the output of a matrix call.

### `env` does not reach the called workflow

The most common mistake when moving jobs into a template: `APP=''` in the example. The fixes are `inputs` or `vars`.

### Versions of actions and reusable workflows

- A `@main` reference — every run gets new code.
- A tag (`@v1`) is convenient, but it can be moved: the action owner (or an attacker with access) changes the code under your tag.
- A full SHA (`@8f4b7f8…`) is immutable; readability comes back with a `# v7.0.1` comment, and updates come through Dependabot or Renovate ([09 · Quality gates](../09-quality-gates/overview.en.md), [14 · Pipeline security](../14-pipeline-security/overview.en.md)).
- Your own action is published with `v1.2.3` tags and a moving `v1`.

### A Docker action is Linux only

A job on `windows-latest` or `macos-latest` with a Docker action fails. For cross-platform actions choose JavaScript.

## Trade-offs and alternatives

- **A reusable workflow or a composite:** a reusable one standardizes the whole pipeline (organization templates), but the caller loses flexibility over steps; a composite is more flexible but holds no secrets or runners.
- **A composite or a JavaScript action:** a composite is easier to write, JavaScript gives testable code, proper error handling, the GitHub API.
- **Docker or JavaScript:** Docker gives any tools, but a slow start and Linux only.
- **Your own action or a script in the repository:** a script (`scripts/deploy.sh`) also runs locally; an action is more convenient for reuse across repositories.

## Interview questions

<details><summary>1. How is a reusable workflow different from a composite action?</summary>

A reusable workflow is whole jobs with their own runners, called at the job level (`jobs.<id>.uses`), it can take secrets, each step is logged separately. A composite action is a set of steps inside someone else's job, called as a step (`steps[*].uses`), shown as one step in the log, secrets only through inputs.

→ [basics](basics.en.md#two-ways-to-reuse)

</details>

<details><summary>2. Which keys are available on a job that calls a reusable workflow?</summary>

`name`, `uses`, `with`, `secrets`, `strategy`, `needs`, `if`, `concurrency`, `permissions`, `cache-mode`. `runs-on`, `steps`, `env` — no.

→ [expert](expert.en.md#reference)

</details>

<details><summary>3. Does the caller workflow's `env` reach the called one?</summary>

No: workflow-level `env` is not passed (`APP=''` in the example). Values are passed through `inputs` or taken from `vars`.

→ [advanced](advanced.en.md#the-boundaries-of-a-reusable-workflow)

</details>

<details><summary>4. How to pass secrets to a reusable workflow?</summary>

Explicitly by name in `secrets:` or `secrets: inherit` (within an organization or enterprise). Secrets are passed only to the directly called workflow — a nested one must get them again.

→ [advanced](advanced.en.md#secrets-and-permissions)

</details>

<details><summary>5. Can a called workflow raise the `GITHUB_TOKEN` permissions?</summary>

No, only lower them: permissions in nested workflows are the same or stricter.

→ [advanced](advanced.en.md#secrets-and-permissions)

</details>

<details><summary>6. What does an output of a reusable workflow called with a matrix return?</summary>

The value from the last successfully completed call that set it; an empty string does not overwrite an earlier value.

→ [advanced](advanced.en.md#outputs-and-a-matrix)

</details>

<details><summary>7. What are the limits of reusable workflows?</summary>

Up to 10 nesting levels and up to 50 unique reusable workflows per file, including nested trees; input types are only `boolean`, `number`, `string`.

→ [expert](expert.en.md#reference)

</details>

<details><summary>8. What kinds of actions are there and how do they differ?</summary>

JavaScript (`node20`/`node24`) — fast, on all OSes; Docker — any environment, but Linux runners only and time to build the image; composite — YAML steps, the simplest.

→ [advanced](advanced.en.md#javascript-and-docker-actions)

</details>

<details><summary>9. How does a JavaScript action get inputs without libraries?</summary>

From the `INPUT_<NAME>` variables (the name in upper case); it writes outputs to the `$GITHUB_OUTPUT` file. Usually `@actions/core` is used.

→ [advanced](advanced.en.md#javascript-and-docker-actions)

</details>

<details><summary>10. Why is `shell` required for `run` in a composite action?</summary>

A composite has no `defaults.run` of the calling job; `shell` is required for every step with `run`.

→ [expert](expert.en.md#shell-is-required-in-a-composite)

</details>

<details><summary>11. How to version your own action?</summary>

semver tags (`v1.2.3`) and a moving major tag (`v1`) moved to the latest compatible release; consumers with strict requirements pin the full SHA.

→ [expert](expert.en.md#versions-of-actions-and-reusable-workflows)

</details>

<details><summary>12. Is checkout needed for a local action `./…`?</summary>

Yes: the `./` path is read from the working folder, so `actions/checkout` comes first. The new `$/…` syntax points to the same repository at the current commit and does not need a checkout.

→ [expert](expert.en.md#a-local-action-without-checkout)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Permissions and secrets: [06 · Secrets and environments](../06-secrets-and-environments/expert.en.md)
- The matrix and artifacts: [04 · Build and test in CI](../04-build-and-test/expert.en.md)

## Sources

- [GitHub Docs: Reusing workflow configurations — limitations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
- [GitHub Docs: Workflow syntax — `jobs.<job_id>.uses`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_iduses)
