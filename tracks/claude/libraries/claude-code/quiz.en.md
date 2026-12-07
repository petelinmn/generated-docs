---
title: "Quiz: Claude Code as a tool"
lang: en
track: claude
kind: library
doc: quiz
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Quiz: Claude Code as a tool

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to get one answer and exit?

- A) `claude --once`
- B) `claude -p "..."`
- C) `claude -c "..."`
- D) `claude -r "..."`

<details><summary>Answer</summary>

**B.** `-p` is `--print`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where are team-wide settings kept?

- A) Only in the cloud
- B) In an environment variable
- C) In the repository, `.claude/settings.json`
- D) In the home directory

<details><summary>Answer</summary>

**C.** Home settings are personal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which format suits a script?

- A) `text` with a regex
- B) `--verbose`
- C) `--debug`
- D) `--output-format json`

<details><summary>Answer</summary>

**D.** A structured result.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is the Agent SDK for?

- A) To embed the agent in your program
- B) To install an extension
- C) To store settings
- D) To count tokens

<details><summary>Answer</summary>

**A.** The CLI is for people and scripts.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `-p` exited 0 but the tests never ran. How is that possible?

- A) Wrong model
- B) The tool was refused by permissions
- C) It is impossible
- D) The budget ran out

<details><summary>Answer</summary>

**B.** Check `permission_denials`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `--max-budget-usd` do?

- A) Limits time
- B) Limits file size
- C) Caps API spending with `-p`
- D) Picks a plan

<details><summary>Answer</summary>

**C.** It only works with `--print`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Two parallel tasks in one repository. What to do?

- A) Run both in one directory
- B) Use `--bare`
- C) Raise the effort
- D) Give each its own worktree

<details><summary>Answer</summary>

**D.** Otherwise edits collide.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `/web-setup` do?

- A) Sends your `gh` token to your Claude account
- B) Builds a website
- C) Installs a browser extension
- D) Clones the repository locally

<details><summary>Answer</summary>

**A.** Consider the token's reach.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 You need to find which customisation breaks a session.

- A) `--ide`
- B) `--safe-mode`
- C) `--bg`
- D) `--fork-session`

<details><summary>Answer</summary>

**B.** It disables customisations.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 In CI a `settings.json` deny rule did not apply. A likely cause?

- A) `--verbose` is needed
- B) JSON is whitespace-sensitive
- C) The file failed validation and was silently skipped
- D) `deny` does not work in CI

<details><summary>Answer</summary>

**C.** Validate the file separately.
→ [Expert theory](expert.en.md)

</details>
