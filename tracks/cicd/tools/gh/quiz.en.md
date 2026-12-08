---
title: "Quiz: GitHub CLI (gh)"
lang: en
track: cicd
kind: library
doc: quiz
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# Quiz: GitHub CLI (gh)

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which variable signs `gh` in on CI?

- A) `GH_USER`
- B) `GH_TOKEN`
- C) `GH_PASSWORD`
- D) `GITHUB_ACTOR`

<details><summary>Answer</summary>

**B.** The token comes from the environment.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `gh pr create --fill` do?

- A) Creates a draft
- B) Merges the PR
- C) Takes title and body from commits
- D) Fills in reviewers

<details><summary>Answer</summary>

**C.** Without prompts.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to start a workflow manually?

- A) `gh run create`
- B) `gh action start`
- C) Any workflow without a trigger
- D) `gh workflow run` with a `workflow_dispatch` trigger

<details><summary>Answer</summary>

**D.** That trigger is required.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where do `{owner}/{repo}` come from?

- A) The current repository or `GH_REPO`
- B) The OS user name
- C) `.env`
- D) They must always be typed

<details><summary>Answer</summary>

**A.** Substitution.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `-f count=5` sends:

- A) Nothing
- B) The string `"5"`
- C) The number 5
- D) A boolean

<details><summary>Answer</summary>

**B.** `-F` converts types.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which method do fields imply without `-X`?

- A) PUT
- B) PATCH
- C) POST
- D) GET

<details><summary>Answer</summary>

**C.** Use `-X GET` for query parameters.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `--paginate --jq 'length'` over three pages:

- A) One sum
- B) An error
- C) The first length only
- D) Three numbers

<details><summary>Answer</summary>

**D.** The filter runs per page.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `--jq`?

- A) To get a stable field from JSON
- B) To speed up the request
- C) To sign in
- D) To compress

<details><summary>Answer</summary>

**A.** Do not parse tables.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `GITHUB_TOKEN` rights with only `contents: read`:

- A) Unchanged
- B) Everything else is `none`
- C) Everything else is write
- D) All read

<details><summary>Answer</summary>

**B.** An explicit list.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A 404 for an existing private repository often means:

- A) A DNS failure
- B) An old gh
- C) Missing permissions
- D) It was deleted

<details><summary>Answer</summary>

**C.** Existence is not revealed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does `gh attestation verify` check?

- A) Absence of vulnerabilities
- B) Passing tests
- C) The license
- D) The artifact's provenance

<details><summary>Answer</summary>

**D.** It attests the build, it is not a code audit.
→ [Expert theory](expert.en.md)

</details>
