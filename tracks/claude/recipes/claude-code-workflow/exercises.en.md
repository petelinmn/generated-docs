---
title: "Exercises: Repository automation with Claude Code"
lang: en
track: claude
kind: recipe
doc: exercises
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: Repository automation with Claude Code

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Block force push

**Task:** write a check of a Bash command for `git push` with `--force` or `-f`.

**Expected result:** `[True, True, False]`.

<details><summary>Hint</summary>

`shlex.split`.

</details>

<details><summary>Solution</summary>

```python
import shlex

def forced(command):
    words = shlex.split(command)
    return words[:2] == ["git", "push"] and bool({"--force", "-f"} & set(words))

print([forced(c) for c in ("git push --force", "git push -f origin x", "git push origin main")])
```

```text
[True, True, False]
```

</details>

## 2. A JSON answer instead of an exit code

**Task:** build a `deny` decision with a reason for `PreToolUse`.

**Expected result:** JSON with `permissionDecision`.

<details><summary>Hint</summary>

the `hookSpecificOutput` object.

</details>

<details><summary>Solution</summary>

```python
import json

print(json.dumps({"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny",
                                         "permissionDecisionReason": "use the deploy script"}}))
```

```text
{"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny", "permissionDecisionReason": "use the deploy script"}}
```

</details>

## 3. A CLAUDE.md that is too long

**Task:** write a check warning above 200 lines (your threshold, not a program limit).

**Expected result:** `warn: 250 lines`.

<details><summary>Hint</summary>

`splitlines`.

</details>

<details><summary>Solution</summary>

```python
text = "line\n" * 250
n = len(text.splitlines())
print(f"warn: {n} lines" if n > 200 else "ok")
```

```text
warn: 250 lines
```

</details>
