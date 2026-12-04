---
title: "Quiz: Pipeline security"
lang: en
track: cicd
kind: module
doc: quiz
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quiz: Pipeline security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is `run: echo "${{ github.event.pull_request.title }}"` dangerous?

- A) Expressions are forbidden in `run`
- B) The title is substituted into the script text and can close the quote and add commands
- C) The title may be empty
- D) `echo` does not work with Unicode

<details><summary>Answer</summary>

**B.** In act the `vulnerable` job ran `INJECTED…`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you pass a PR title to a script correctly?

- A) Through `toJSON()`
- B) Escape `\"`
- C) `env: TITLE: ${{ … }}` and `"$TITLE"` in the script
- D) In single quotes

<details><summary>Answer</summary>

**C.** An environment variable is data, not code.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why `permissions: {}` at workflow level?

- A) Grant all permissions
- B) Disable secrets
- C) Forbid running from forks
- D) Remove all default permissions; jobs get what they need explicitly

<details><summary>Answer</summary>

**D.** Permissions not named become `none`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why is `actions/checkout@3d3c42e…` better than `actions/checkout@v7`?

- A) A full SHA cannot be moved to another commit
- B) It downloads faster
- C) v7 is outdated
- D) A tag does not work in act

<details><summary>Answer</summary>

**A.** A tag is a mutable reference.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Does `pull_request` from a fork get repository secrets?

- A) Yes, if the PR is approved
- B) No, and `GITHUB_TOKEN` is read-only
- C) Yes, all of them
- D) Only with `permissions: write-all`

<details><summary>Answer</summary>

**B.** Unlike `pull_request_target`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does a job need to get a GitHub OIDC token?

- A) `contents: write`
- B) A self-hosted runner
- C) `permissions: id-token: write`
- D) An `OIDC_TOKEN` secret

<details><summary>Answer</summary>

**C.** The issuer is `token.actions.githubusercontent.com`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which `sub` condition in a trust policy is the safest?

- A) `repo:acme/shop:*`
- B) `repo:acme/*`
- C) `repo:acme*`
- D) `repo:acme/shop:environment:production`

<details><summary>Answer</summary>

**D.** `repo:acme*` admits even `acme-evil`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `pull_request_target` for?

- A) Actions on PR metadata (labels, comments) without running PR code
- B) Building fork PRs with secrets
- C) Speeding up PR checks
- D) Replacing `pull_request` everywhere

<details><summary>Answer</summary>

**A.** It gives secrets and a write token.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you safely comment on a PR with the results of building fork code?

- A) Disable the checkout protection
- B) `pull_request` builds into an artifact, `workflow_run` reads the artifact as data and comments
- C) `pull_request_target` with a checkout of the PR code
- D) Pass a secret to the fork

<details><summary>Answer</summary>

**B.** Permissions and foreign code are in different workflows.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why `persist-credentials: false` in checkout?

- A) To forbid reading the repository
- B) It is the default
- C) Not to keep the token if the job does not push
- D) To speed up checkout

<details><summary>Answer</summary>

**C.** The default is `true`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `run: echo '${{ github.head_ref }}'` in single quotes. Is it safe?

- A) Yes: the shell does not expand `$()` in single quotes
- B) Yes: branch names contain no special characters
- C) Only on Windows
- D) No: the value can close the quote

<details><summary>Answer</summary>

**D.** Substitution happens before the shell.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 actionlint found nothing in a `pull_request_target` workflow with a PR code checkout. Does that mean it is safe?

- A) No: zizmor or a review looks for such combinations
- B) Yes
- C) Yes, if there is `permissions`
- D) Yes, if it is checkout v7

<details><summary>Answer</summary>

**A.** `exit=0` on the dangerous example.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 A deploy job without `environment` gets a role via OIDC with `sub` `…:ref:refs/heads/main`. The risk?

- A) The role will be available to forks
- B) Any workflow from `main` gets the role without manual approval
- C) None
- D) The token will not be issued

<details><summary>Answer</summary>

**B.** An environment adds reviewers.
→ [Expert theory](expert.en.md)

</details>
