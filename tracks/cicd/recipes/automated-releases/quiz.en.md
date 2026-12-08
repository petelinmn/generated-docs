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
updated: 2026-12-08
---

# Quiz: Automated releases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fix:` after `v1.4.2` gives:

- A) Nothing
- B) 1.4.3
- C) 1.5.0
- D) 2.0.0

<details><summary>Answer</summary>

**B.** A patch.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `feat:` after `v1.4.2` gives:

- A) 2.0.0
- B) 1.4.2
- C) 1.5.0
- D) 1.4.3

<details><summary>Answer</summary>

**C.** A minor resets the patch.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Only `docs:` after a release:

- A) Patch
- B) Minor
- C) Major
- D) No release

<details><summary>Answer</summary>

**D.** The type triggers none.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `--dry-run` do?

- A) Computes and shows without publishing
- B) Publishes a draft
- C) Deletes tags
- D) Runs tests

<details><summary>Answer</summary>

**A.** No tags are created.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How to get a major reliably with the default config?

- A) A `major:` type
- B) A `BREAKING CHANGE:` footer
- C) `feat!:`
- D) Capital letters

<details><summary>Answer</summary>

**B.** Both presets understand the footer.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does the conventionalcommits preset need?

- A) Nothing
- B) Python
- C) A separate npm package
- D) A paid plan

<details><summary>Answer</summary>

**C.** It is not bundled by default.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Squash merging: what is analysed?

- A) All original commits
- B) The branch name
- C) Review comments
- D) The resulting commit message

<details><summary>Answer</summary>

**D.** One commit lands in `main`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Version `1.2.0-beta.1` comes from:

- A) A pre-release branch
- B) Any branch
- C) A pull request
- D) Manual work only

<details><summary>Answer</summary>

**A.** The branch is declared `prerelease`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A release exists but the `on: release` workflow is silent. Why?

- A) A GitHub outage
- B) It was created with `GITHUB_TOKEN`
- C) Releases emit no events
- D) `fetch-depth` is needed

<details><summary>Answer</summary>

**B.** Recursion protection.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A bad version shipped. What now?

- A) Delete history
- B) Nothing
- C) Release a fix
- D) Move the tag

<details><summary>Answer</summary>

**C.** Published releases are immutable.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A shallow clone leads to:

- A) A faster, correct release
- B) Nothing changes
- C) The tag is deleted
- D) The previous tag is not found: a wrong version or a failure

<details><summary>Answer</summary>

**D.** The analysis relies on tags.
→ [Expert theory](expert.en.md)

</details>
