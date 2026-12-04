---
title: "Quiz: Secrets and environments"
lang: en
track: cicd
kind: module
doc: quiz
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: Secrets and environments

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `echo "token: $API_TOKEN"` print if `API_TOKEN` is a secret?

- A) The step fails
- B) `token: ***`
- C) The secret value
- D) An empty string

<details><summary>Answer</summary>

**B.** The exact value is masked.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `${{ secrets.NOT_SET }}` return for a non-existent secret?

- A) `null` with a warning
- B) `***`
- C) An empty string
- D) A run error

<details><summary>Answer</summary>

**C.** `missing secret is ''`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where to store the deployment region `eu-west`?

- A) In a secret
- B) Directly in the application code
- C) In `GITHUB_TOKEN`
- D) In a `vars` variable

<details><summary>Answer</summary>

**D.** It is not a secret, and it may be needed in `if`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to pass a secret to a step correctly?

- A) Through the step `env` and `"$TOKEN"` in the script
- B) `${{ secrets.TOKEN }}` straight in `run`
- C) Write it to a file in the repository
- D) Through `vars`

<details><summary>Answer</summary>

**A.** Substitution into `run` inserts the value into the script text.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Which secret name is invalid?

- A) `API_TOKEN`
- B) `GITHUB_DEPLOY_KEY`
- C) `DEPLOY_KEY`
- D) `deploy_key_2`

<details><summary>Answer</summary>

**B.** The `GITHUB_` prefix is forbidden.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A step prints `printf %s "$API_TOKEN" | base64`. What ends up in the log?

- A) An empty string
- B) The step is blocked
- C) The base64 of the secret in the clear
- D) `***`

<details><summary>Answer</summary>

**C.** Only the exact string is masked; `::add-mask::` helps.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to run a step only when a secret is set?

- A) `if: secrets.TOKEN != ''`
- B) `if: vars.TOKEN`
- C) There is no way
- D) A flag in the job `env` and `if: env.HAS_TOKEN == 'true'`

<details><summary>Answer</summary>

**D.** `secrets` is not available in `if`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The workflow sets `permissions: contents: read`. What is the token's `pull-requests` permission?

- A) `none`
- B) `write`
- C) `read`
- D) From the repository settings

<details><summary>Answer</summary>

**A.** A specified permission zeroes the rest.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 An environment with required reviewers. When does the job get the environment secrets?

- A) Never
- B) After approval by one of the reviewers
- C) Immediately at start
- D) After approval by all reviewers

<details><summary>Answer</summary>

**B.** One approval is enough; until then the job does not go to a runner.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Does a PR from a fork get the `API_TOKEN` secret in a `pull_request` event?

- A) Yes, if the author is a fork collaborator
- B) Only in act
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** Secrets are not passed, the token is read-only.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A workflow bumps the version and pushes a commit with `GITHUB_TOKEN`. Does CI run on that commit?

- A) Yes, always
- B) Yes, if `permissions: contents: write` is set
- C) Only on tags
- D) No, except for `workflow_dispatch` and `repository_dispatch` events

<details><summary>Answer</summary>

**D.** Protection against recursion.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 `environment: prodution` (a typo). What happens?

- A) A new environment without protection rules is created
- B) The workflow fails validation
- C) `production` is used
- D) The job waits for approval

<details><summary>Answer</summary>

**A.** A non-existent environment is created automatically.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 A secret larger than 48 KB. What to do?

- A) Increase the limit in settings
- B) Encrypt a file (`gpg`) in the repository, keep the key in a secret
- C) Split it into two secrets and concatenate
- D) Put it in `vars`

<details><summary>Answer</summary>

**B.** The documentation suggests it; the decrypted value is not masked automatically.
→ [Expert theory](expert.en.md)

</details>
