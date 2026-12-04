---
title: "Quiz: Quality gates"
lang: en
track: cicd
kind: module
doc: quiz
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quiz: Quality gates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The `lint` job is red, but the PR can be merged. Why?

- A) `permissions: checks: write` is needed
- B) The check is not marked as required in branch protection
- C) The linter only works on `main`
- D) `continue-on-error` is needed

<details><summary>Answer</summary>

**B.** A required check blocks.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `--cov-fail-under=90` do?

- A) Shows only 90% of lines
- B) Raises coverage to 90%
- C) A non-zero exit code when coverage is below 90%
- D) Skips tests when coverage is below 90%

<details><summary>Answer</summary>

**C.** `FAIL Required test coverage of 90% not reached`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why does CI run `ruff format --check` rather than `ruff format`?

- A) `--check` is faster
- B) Without `--check` ruff does not work in CI
- C) There is no difference
- D) Without `--check` files are fixed on the runner and the check passes

<details><summary>Answer</summary>

**D.** `--check` shows a diff and fails.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why `--output-format=github` for the linter?

- A) Errors become annotations in the PR diff
- B) The linter publishes results to GitHub Pages
- C) Without it ruff finds no errors
- D) It speeds up the check

<details><summary>Answer</summary>

**A.** The `::error file=…` lines.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is the linter version pinned?

- A) Otherwise the cache does not work
- B) A new version with new rules must not suddenly break CI
- C) Old versions are faster
- D) GitHub requires it

<details><summary>Answer</summary>

**B.** Updates come as separate PRs through Dependabot.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which permission does a CodeQL workflow need to upload results?

- A) `contents: write`
- B) `packages: write`
- C) `security-events: write`
- D) `checks: write`

<details><summary>Answer</summary>

**C.** The results are uploaded to code scanning.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Is a build step needed between CodeQL `init` and `analyze` for Python?

- A) Yes, always
- B) Yes, `pip install`
- C) Only with default setup
- D) No, only for compiled languages

<details><summary>Answer</summary>

**D.** Python is analyzed from the sources.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is the default of `fail-on-severity` in dependency-review-action?

- A) `low`
- B) `critical`
- C) `high`
- D) Never fail

<details><summary>Answer</summary>

**A.** Values: low, moderate, high, critical.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Which `package-ecosystem` updates action versions in workflows?

- A) `docker`
- B) `github-actions`
- C) `actions`
- D) `npm`

<details><summary>Answer</summary>

**B.** The directory is `/`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How does Renovate differ from Dependabot?

- A) Security updates only
- B) It works only in GitLab
- C) A separate tool for many platforms with flexible rules and automerge
- D) It is Dependabot's new name

<details><summary>Answer</summary>

**C.** Configuration is `renovate.json`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 The `test` job was renamed to `tests`, all PRs are blocked. Why?

- A) Job names cannot be changed
- B) The cache was reset
- C) A new token is needed
- D) Branch protection waits for the check with the old name

<details><summary>Answer</summary>

**D.** A required check is set by name.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does 100% coverage not guarantee good tests?

- A) Coverage counts executed lines, not assertions
- B) Coverage is computed inaccurately
- C) Coverage ignores branches
- D) It does guarantee it

<details><summary>Answer</summary>

**A.** A test without `assert` gives the same coverage.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Without a `cooldown` setting, does Dependabot propose a version released an hour ago?

- A) Only for security updates
- B) No: version updates have a 3-day pause by default
- C) Yes, at once
- D) No, a 30-day pause

<details><summary>Answer</summary>

**B.** The pause does not apply to security updates.
→ [Expert theory](expert.en.md)

</details>
