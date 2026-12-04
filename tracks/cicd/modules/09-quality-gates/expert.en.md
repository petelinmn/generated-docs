---
title: "Quality gates: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quality gates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

### Kinds of checks

| Check | What it catches | Example tool |
|---|---|---|
| Formatter | how the code looks | `ruff format --check`, `dotnet format --verify-no-changes`, Prettier |
| Linter | errors and bad practices | ruff, ESLint, .NET analyzers |
| Types | type mismatches | mypy, `tsc --noEmit` |
| Tests + coverage | behavior, unchecked code | pytest-cov, coverlet, vitest coverage |
| SAST | vulnerable data flows | CodeQL, Semgrep |
| SCA (composition) | vulnerable and forbidden dependencies | dependency review, pip-audit, `npm audit` |
| Secrets | tokens in code | GitHub push protection, gitleaks |
| Images | vulnerabilities in layers | Trivy, Docker Scout |
| Updates | outdated dependencies | Dependabot, Renovate |

### Dependabot

| Key | Values and defaults |
|---|---|
| `version` | always `2` |
| required in `updates[*]` | `package-ecosystem`, `directory` or `directories`, `schedule.interval` |
| `schedule.interval` | `daily`, `weekly`, `monthly`, `cron` (and rare intervals for GitHub Enterprise Server) |
| `cooldown` | `default-days`, `semver-major-days`, `semver-minor-days`, `semver-patch-days`, `include`, `exclude`; without configuration — 3 days for version updates; does not apply to security updates |
| `groups` | `patterns`, `exclude-patterns`, `dependency-type`, `update-types` |
| `open-pull-requests-limit` | 5 by default for version updates |

### dependency-review-action@v5

| What | Value |
|---|---|
| Runtime | `node24`, runner 2.327.1 or newer |
| Events | designed for PRs; other events need `base-ref` and `head-ref` |
| Availability | public repositories; private ones — with GitHub Advanced Security |

## Internals

1. **Annotations:** the linter prints `::error file=…,line=…::`, the runner turns the line into a check annotation; GitHub shows it on the PR diff line.
2. A **check run** is created for every job; branch protection compares the **names** of required checks with the checks of the PR's last commit.
3. **CodeQL:** `init` intercepts the build (for compiled languages) or reads the sources and builds a relational code database; QL queries look for paths from sources to sinks; the result is SARIF uploaded through the code scanning API.
4. **Dependency review** uses the repository's dependency graph and the GitHub Advisory Database; it compares the manifests and lock files of two commits without installing packages.
5. **Dependabot** is a GitHub service, not a workflow: it reads `dependabot.yml`, checks registries on a schedule and creates PRs as `dependabot[bot]`; CI on those PRs is ordinary workflows with limited secrets.

## Gotchas

### Coverage is not checking

A test `total([(10.0, 2)])` without an `assert` gives the same coverage as a test with a check. A coverage threshold catches deleted tests, but not empty ones. Add mutation testing (mutmut, Stryker) for critical code.

### A linter on old code

The linter was enabled with all rules — thousands of errors, the check was made optional and forgotten. What works is gradual: a basic rule set, fix, widen; check only changed files; for ruff — `--add-noqa` to record existing violations.

### A required check with a path filter

A gate with `paths:` in `on` does not run on a PR without matching files, and the required check hangs in Pending ([05 · Workflow syntax](../05-workflow-syntax/advanced.en.md#path-filters-and-required-checks)).

### Renaming a job breaks protection

A required check is set by the job name. You renamed `test` to `tests` — protection waits for the `test` check, which no longer exists, and all PRs are blocked. Change the name in branch protection together with the workflow.

### A floating tool version

`pip install ruff` without a version — on the day a new version with new rules comes out, all PRs turn red without changes in the code. Tool versions are pinned and updated through Dependabot in separate PRs.

### `ruff format` without `--check`

Without `--check` the formatter fixes files in the runner's working folder and exits successfully — CI is green, while the code in the repository is still unformatted.

## Trade-offs and alternatives

- **Blocking or informational gates:** blocking ones keep quality but annoy with false positives; new rules are introduced as warnings and made required later.
- **Everything on PRs or some on a schedule:** fast checks on every PR; CodeQL and a full audit also on `schedule`, to find new CVEs in unchanged code.
- **Dependabot or Renovate:** Dependabot — zero setup on GitHub; Renovate — flexibility, automerge, other platforms.
- **Your own toolset or pre-commit:** the same checks in pre-commit give feedback before a push, CI stays the last line.

## Interview questions

<details><summary>1. What is a quality gate and when does it really block anything?</summary>

An automatic check that a change must pass to be merged. It blocks only together with required checks in branch protection; without them a red job is just a warning.

→ [basics](basics.en.md#what-a-quality-gate-is)

</details>

<details><summary>2. Why are the linter and the formatter separate steps?</summary>

A linter looks for errors and bad practices (an unused import, import order), a formatter checks only how the code looks. Different failure reasons are easier to understand and fix separately.

→ [basics](basics.en.md#a-linter-and-a-formatter)

</details>

<details><summary>3. How to make CI fail on low coverage?</summary>

`pytest --cov=… --cov-fail-under=90` (or `fail_under` in the coverage settings): a non-zero exit code if coverage is below the threshold.

→ [basics](basics.en.md#a-coverage-threshold)

</details>

<details><summary>4. Why is 100% coverage a bad goal?</summary>

Coverage shows executed lines, not checked behavior; chasing a percentage breeds tests without assertions. A threshold protects against a decrease, it does not prove quality.

→ [expert](expert.en.md#coverage-is-not-checking)

</details>

<details><summary>5. What is SAST and how does CodeQL differ from a linter?</summary>

Static application security testing: CodeQL builds a database of the code and looks for data flows from a source (user input) to a dangerous sink (SQL, shell). A linter checks local patterns.

→ [advanced](advanced.en.md#sast-with-codeql)

</details>

<details><summary>6. Which permissions does a CodeQL workflow need?</summary>

`security-events: write` to upload results and `contents: read`.

→ [advanced](advanced.en.md#sast-with-codeql)

</details>

<details><summary>7. What does dependency review check?</summary>

The dependency difference between the PR base and head: new vulnerable versions (`fail-on-severity`) and forbidden licenses (`allow-licenses`). It works on PR events; private repositories need an Advanced Security license.

→ [advanced](advanced.en.md#dependency-review-in-prs)

</details>

<details><summary>8. How does Dependabot differ from Renovate?</summary>

Dependabot is built into GitHub and configured with the `.github/dependabot.yml` file; Renovate is a separate multi-platform tool with flexible grouping and automerge rules.

→ [advanced](advanced.en.md#dependabot-and-renovate)

</details>

<details><summary>9. Why `cooldown` in Dependabot?</summary>

Not to propose a version right after release: fresh releases are more often yanked or compromised. By default version updates have a 3-day pause; it does not apply to security updates.

→ [expert](expert.en.md#reference)

</details>

<details><summary>10. Why should Dependabot also update `github-actions`?</summary>

Actions are pipeline dependencies; versions pinned by SHA get stale, and only automatic updates keep them fresh.

→ [advanced](advanced.en.md#dependabot-and-renovate)

</details>

<details><summary>11. Where to run slow checks (CodeQL, a full audit)?</summary>

On a PR — fast and blocking ones; heavy ones — on `schedule` and on `main`, so they do not slow down every PR but still find new vulnerabilities in old code.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>12. How to introduce a linter into a big old project?</summary>

Check only changed lines or files, keep a baseline of existing findings, widen the rule set gradually; otherwise the very first run gives thousands of errors and the check gets disabled.

→ [expert](expert.en.md#a-linter-on-old-code)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Path filters: [05 · Workflow syntax](../05-workflow-syntax/advanced.en.md#path-filters-and-required-checks)
- Branch protection: [02 · Git for CI/CD](../02-git-workflows/advanced.en.md#branch-protection)

## Sources

- [GitHub Docs: Dependabot options reference](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)
- [actions/dependency-review-action — configuration options](https://github.com/actions/dependency-review-action#configuration-options)
- [GitHub Docs: About code scanning with CodeQL](https://docs.github.com/en/code-security/code-scanning/introduction-to-code-scanning/about-code-scanning-with-codeql)
- [Ruff: Configuring Ruff](https://docs.astral.sh/ruff/configuration/)
- [GitHub Docs: Workflow commands — setting an error message](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands#setting-an-error-message)
