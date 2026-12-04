---
title: "Quiz: Reuse"
lang: en
track: cicd
kind: module
doc: quiz
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: Reuse

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which trigger makes a workflow reusable?

- A) `repository_dispatch`
- B) `workflow_call`
- C) `workflow_dispatch`
- D) `workflow_run`

<details><summary>Answer</summary>

**B.** The others are run events, not calls.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is `uses` set for a reusable workflow?

- A) In `on`
- B) In `env`
- C) At the job level
- D) At the step level

<details><summary>Answer</summary>

**C.** A composite action is called as a step.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which keys are required in `action.yml`?

- A) `name`, `inputs`, `outputs`
- B) `runs` and `branding`
- C) Only `runs`
- D) `name`, `description`, `runs`

<details><summary>Answer</summary>

**D.** The other keys are optional.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is required on a `run` step in a composite action?

- A) `shell`
- B) `id`
- C) `name`
- D) `working-directory`

<details><summary>Answer</summary>

**A.** A composite does not inherit `defaults.run`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Can a composite action take secrets through `secrets:`?

- A) Only with `inherit`
- B) No, only values through `inputs`
- C) Yes
- D) Only `GITHUB_TOKEN`

<details><summary>Answer</summary>

**B.** A reusable workflow takes secrets.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 The caller set `env: APP: shop`. What does a step of the called workflow see in `${{ env.APP }}`?

- A) An error
- B) The value from `vars`
- C) An empty string
- D) `shop`

<details><summary>Answer</summary>

**C.** `APP=''` in the example.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A reusable workflow is called with a two-version matrix. What is in `needs.test.outputs.summary`?

- A) An array of two values
- B) The first call's value
- C) Empty
- D) The value of the last successfully completed call

<details><summary>Answer</summary>

**D.** There is one output for all calls.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Can a called workflow give itself `contents: write` if the caller has `contents: read`?

- A) No, permissions can only be lowered
- B) Yes
- C) Yes, through `secrets: inherit`
- D) Only in the same organization

<details><summary>Answer</summary>

**A.** In nested workflows permissions are the same or stricter.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Where does a JavaScript action without libraries get the `who` input from?

- A) From `with.json`
- B) From the `INPUT_WHO` variable
- C) From command-line arguments
- D) From `$GITHUB_OUTPUT`

<details><summary>Answer</summary>

**B.** The name in upper case with the `INPUT_` prefix.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 A job on `windows-latest` uses a Docker action. What happens?

- A) The step is skipped
- B) It runs in WSL
- C) An error: Docker actions work only on Linux
- D) The image is built for Windows

<details><summary>Answer</summary>

**C.** For cross-platform use JavaScript.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `secrets: inherit` when calling a workflow from another organization's repository. What happens?

- A) All secrets are passed
- B) Only environment secrets are passed
- C) Only `GITHUB_TOKEN` is passed
- D) It does not work: `inherit` is only within an organization or enterprise

<details><summary>Answer</summary>

**D.** A documented limitation.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How many unique reusable workflows can be called from one file?

- A) Up to 50, including nested trees
- B) Up to 10
- C) Up to 20, excluding nested ones
- D) No limit

<details><summary>Answer</summary>

**A.** 10 is the nesting level limit.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why do consumers pin actions by SHA rather than by the `v1` tag?

- A) A SHA is shorter
- B) A tag can be moved to other code, a SHA is immutable
- C) A tag downloads more slowly
- D) Tags are not supported

<details><summary>Answer</summary>

**B.** Protection against code substitution.
→ [Expert theory](expert.en.md)

</details>
