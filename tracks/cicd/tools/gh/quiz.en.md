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
updated: 2026-12-07
---

# Quiz: GitHub CLI (gh)

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `gh pr create --fill` do?

- A) Merges the PR
- B) Takes title and body from commits
- C) Fills in reviewers
- D) Creates a draft

<details><summary>Answer</summary>

**B.** Without prompts.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to start a workflow manually?

- A) `gh action start`
- B) Any workflow without a trigger
- C) `gh workflow run` with a `workflow_dispatch` trigger
- D) `gh run create`

<details><summary>Answer</summary>

**C.** That trigger is required.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where do `{owner}/{repo}` come from?

- A) The OS user name
- B) `.env`
- C) They must always be typed
- D) The current repository or `GH_REPO`

<details><summary>Answer</summary>

**D.** Substitution.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `-f count=5` sends:

- A) The string `"5"`
- B) The number 5
- C) A boolean
- D) Nothing

<details><summary>Answer</summary>

**A.** `-F` converts types.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which method do fields imply without `-X`?

- A) PATCH
- B) POST
- C) GET
- D) PUT

<details><summary>Answer</summary>

**B.** Use `-X GET` for query parameters.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `--paginate --jq 'length'` over three pages:

- A) An error
- B) The first length only
- C) Three numbers
- D) One sum

<details><summary>Answer</summary>

**C.** The filter runs per page.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `--jq`?

- A) To speed up the request
- B) To sign in
- C) To compress
- D) To get a stable field from JSON

<details><summary>Answer</summary>

**D.** Do not parse tables.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `GITHUB_TOKEN` rights with only `contents: read`:

- A) Everything else is `none`
- B) Everything else is write
- C) All read
- D) Unchanged

<details><summary>Answer</summary>

**A.** An explicit list.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A 404 for an existing private repository often means:

- A) An old gh
- B) Missing permissions
- C) It was deleted
- D) A DNS failure

<details><summary>Answer</summary>

**B.** Existence is not revealed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `gh attestation verify` check?

- A) Passing tests
- B) The license
- C) The artifact's provenance
- D) Absence of vulnerabilities

<details><summary>Answer</summary>

**C.** It attests the build, it is not a code audit.
→ [Expert theory](expert.en.md)

</details>
