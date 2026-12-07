---
title: "Упражнения: Автоматизация репозитория с Claude Code"
lang: ru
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

# Упражнения: Автоматизация репозитория с Claude Code

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Запрет force push

**Задача:** напишите проверку команды Bash на `git push` с `--force` или `-f`.

**Ожидаемый результат:** `[True, True, False]`.

<details><summary>Подсказка</summary>

`shlex.split`.

</details>

<details><summary>Решение</summary>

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

## 2. Ответ JSON вместо кода выхода

**Задача:** сформируйте решение `deny` с причиной для `PreToolUse`.

**Ожидаемый результат:** JSON с `permissionDecision`.

<details><summary>Подсказка</summary>

объект `hookSpecificOutput`.

</details>

<details><summary>Решение</summary>

```python
import json

print(json.dumps({"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny",
                                         "permissionDecisionReason": "use the deploy script"}}))
```

```text
{"hookSpecificOutput": {"hookEventName": "PreToolUse", "permissionDecision": "deny", "permissionDecisionReason": "use the deploy script"}}
```

</details>

## 3. Слишком длинный CLAUDE.md

**Задача:** напишите проверку, предупреждающую при длине свыше 200 строк (это ваш порог, а не предел программы).

**Ожидаемый результат:** `warn: 250 lines`.

<details><summary>Подсказка</summary>

`splitlines`.

</details>

<details><summary>Решение</summary>

```python
text = "line\n" * 250
n = len(text.splitlines())
print(f"warn: {n} lines" if n > 200 else "ok")
```

```text
warn: 250 lines
```

</details>
