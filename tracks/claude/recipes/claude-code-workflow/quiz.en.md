---
title: "Quiz: Repository automation with Claude Code"
lang: en
track: claude
kind: recipe
doc: quiz
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: Repository automation with Claude Code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these enforces rather than asks?

- A) a code comment
- B) a hook
- C) `CLAUDE.md`
- D) a skill description

<details><summary>Answer</summary>

**B.** The program runs the hook.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which file is not committed?

- A) `CLAUDE.md`
- B) `SKILL.md`
- C) `.claude/settings.local.json`
- D) `.claude/settings.json`

<details><summary>Answer</summary>

**C.** It is personal.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a hook receive?

- A) the path as command-line arguments
- B) nothing
- C) an HTTP request from the model
- D) JSON on stdin

<details><summary>Answer</summary>

**D.** The event and tool arguments.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where to write why it was blocked?

- A) to stderr
- B) to stdout
- C) to `CLAUDE.md`
- D) into the file name

<details><summary>Answer</summary>

**A.** The model sees it.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A hook exits with 1. What happens to the call?

- A) It is retried
- B) It is not blocked
- C) It is blocked
- D) The session ends

<details><summary>Answer</summary>

**B.** Only 2 blocks.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A Stop hook always returns 2 on failing tests, ignoring the flag. The risk?

- A) None
- B) Skipped tests
- C) An endless loop
- D) File deletion

<details><summary>Answer</summary>

**C.** `stop_hook_active` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A guard hook matches `Edit|Write`. What slips past?

- A) An Edit call
- B) A Write call
- C) Nothing
- D) A change made by a Bash command

<details><summary>Answer</summary>

**D.** The matcher is compared with the tool name.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why `timeout-minutes` on the job?

- A) To bound the cost of a stuck run
- B) To speed up the model
- C) For caching
- D) The action requires it

<details><summary>Answer</summary>

**A.** A safety net.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `settings.json` has a trailing comma. What happens with `claude -p`?

- A) Only `deny` applies
- B) The file is ignored without an error
- C) The run fails
- D) The comma is fixed

<details><summary>Answer</summary>

**B.** Hooks and denials vanish too.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What most reliably prevents changes to main?

- A) A `deny` on `git push`
- B) A skill description
- C) Branch protection on the repository side
- D) A sentence in `CLAUDE.md`

<details><summary>Answer</summary>

**C.** It does not depend on the client.
→ [Expert theory](expert.en.md)

</details>
