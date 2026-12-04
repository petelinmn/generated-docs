---
title: "Quiz: Releases and versioning"
lang: en
track: cicd
kind: module
doc: quiz
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quiz: Releases and versioning

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The current version is `1.4.2`. Since the last release: `fix`, `docs`, `feat(cli)`, `chore`. What is next?

- A) `2.0.0`
- B) `1.5.0`
- C) `1.4.3`
- D) `1.5.3`

<details><summary>Answer</summary>

**B.** There is a `feat` and no MAJOR marker — MINOR, PATCH is reset.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which commit message gives a MAJOR by Conventional Commits?

- A) `feat: drop Python 3.11 (breaking)`
- B) `fix!drop: Python 3.11`
- C) `feat!: drop Python 3.11`
- D) `major: drop Python 3.11`

<details><summary>Answer</summary>

**C.** `!` right before the colon or a `BREAKING CHANGE:` footer.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which of these is a valid semver version?

- A) `01.6.0`
- B) `1.6`
- C) `v1.6.0`
- D) `2.0.0-rc.1`

<details><summary>Answer</summary>

**D.** Leading zeros are forbidden, three parts are needed, `v` is a tag prefix.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why does the release workflow have a "tag matches the version in `pyproject.toml`" step?

- A) To avoid publishing a package with a different number than the tag
- B) GitHub requires it for a Release
- C) Without it the package does not build
- D) It updates the version in the file

<details><summary>Answer</summary>

**A.** The build tool takes the version from the file, not from the tag.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is `contents: write` given only to the `release` job?

- A) Permissions cannot be set on a workflow
- B) Only it creates the Release; the rest need only read access
- C) Otherwise `upload-artifact` does not work
- D) `gh` requires it

<details><summary>Answer</summary>

**B.** Minimal permissions for each job.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does release-please do on a push to `main` if the release PR is not merged yet?

- A) Nothing
- B) Creates a new tag
- C) Updates the release PR: the version and changelog
- D) Publishes a release right away

<details><summary>Answer</summary>

**C.** The release happens after the PR is merged.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is mandatory for trusted publishing to PyPI from GitHub Actions?

- A) A `PYPI_TOKEN` secret
- B) A self-hosted runner
- C) A reusable workflow for publishing
- D) `id-token: write` on the publish job

<details><summary>Answer</summary>

**D.** The workflow exchanges an OIDC token for a short-lived PyPI token. It does not work from a reusable workflow.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you pass `inputs.version` to a `run` script safely?

- A) Through `env:` and `$VERSION` in the script
- B) `${{ inputs.version }}` right in `run`
- C) In quotes `"${{ inputs.version }}"`
- D) Through `toJSON(inputs)`

<details><summary>Answer</summary>

**A.** Substituting an expression into the script text is an injection; quotes do not help.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `"*"` give in `.github/release.yml` categories?

- A) A configuration error
- B) A category for PRs that did not match the previous ones
- C) All PRs in all categories
- D) Excluding all PRs

<details><summary>Answer</summary>

**B.** Categories are checked in order.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does an immutable release forbid?

- A) Creating new releases
- B) Deleting the `main` branch
- C) Moving the tag and changing or deleting release files
- D) Editing the release text

<details><summary>Answer</summary>

**C.** The title and text can be edited.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A job created tag `v1.5.0` with `GITHUB_TOKEN`. The workflow on `push: tags` did not start. Why?

- A) The `v*.*.*` pattern does not match
- B) Tags do not start workflows
- C) `actions: write` is missing
- D) Events from `GITHUB_TOKEN` do not start new workflows

<details><summary>Answer</summary>

**D.** An App token or a PAT is needed, or publishing in the same run.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 `git describe --tags` in CI: `fatal: No names found`. What is the fix?

- A) `fetch-depth: 0` in `actions/checkout`
- B) `git tag -a` before describe
- C) `contents: write` permissions
- D) Run on `windows-latest`

<details><summary>Answer</summary>

**A.** By default checkout takes one commit without tags.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 `git tag --sort=v:refname` printed `v1.0.0`, then `v1.0.0-rc.1`. What is true?

- A) `--sort=-creatordate` is needed
- B) By semver the order is reversed; `versionsort.suffix=-` helps
- C) The order is correct
- D) The tags are corrupted

<details><summary>Answer</summary>

**B.** A pre-release is lower than the release.
→ [Expert theory](expert.en.md)

</details>
