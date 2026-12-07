---
title: "Quiz: Automated releases"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Quiz: Automated releases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `feat:` after `v1.4.2` gives:

- A) 1.4.2
- B) 1.5.0
- C) 1.4.3
- D) 2.0.0

<details><summary>Answer</summary>

**B.** A minor resets the patch.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Only `docs:` after a release:

- A) Minor
- B) Major
- C) No release
- D) Patch

<details><summary>Answer</summary>

**C.** The type triggers none.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `--dry-run` do?

- A) Publishes a draft
- B) Deletes tags
- C) Runs tests
- D) Computes and shows without publishing

<details><summary>Answer</summary>

**D.** No tags are created.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 How to get a major reliably with the default config?

- A) A `BREAKING CHANGE:` footer
- B) `feat!:`
- C) Capital letters
- D) A `major:` type

<details><summary>Answer</summary>

**A.** Both presets understand the footer.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does the conventionalcommits preset need?

- A) Python
- B) A separate npm package
- C) A paid plan
- D) Nothing

<details><summary>Answer</summary>

**B.** It is not bundled by default.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Squash merging: what is analysed?

- A) The branch name
- B) Review comments
- C) The resulting commit message
- D) All original commits

<details><summary>Answer</summary>

**C.** One commit lands in `main`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Version `1.2.0-beta.1` comes from:

- A) Any branch
- B) A pull request
- C) Manual work only
- D) A pre-release branch

<details><summary>Answer</summary>

**D.** The branch is declared `prerelease`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A release exists but the `on: release` workflow is silent. Why?

- A) It was created with `GITHUB_TOKEN`
- B) Releases emit no events
- C) `fetch-depth` is needed
- D) A GitHub outage

<details><summary>Answer</summary>

**A.** Recursion protection.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A bad version shipped. What now?

- A) Nothing
- B) Release a fix
- C) Move the tag
- D) Delete history

<details><summary>Answer</summary>

**B.** Published releases are immutable.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A shallow clone leads to:

- A) Nothing changes
- B) The tag is deleted
- C) The previous tag is not found: a wrong version or a failure
- D) A faster, correct release

<details><summary>Answer</summary>

**C.** The analysis relies on tags.
→ [Expert theory](expert.en.md)

</details>
