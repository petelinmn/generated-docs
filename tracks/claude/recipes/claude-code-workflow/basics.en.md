---
title: "Repository automation with Claude Code: basics"
lang: en
track: claude
kind: recipe
doc: basics
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Repository automation with Claude Code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimum setup: a project description, permissions and one guard.

## CLAUDE.md

```markdown
# Shop API

- Tests: `npm test`; lint: `npm run lint`. Run both before saying a task is done.
- Money is stored in integer cents.
- Do not edit `migrations/`: add a new migration instead.
```
Write what cannot be derived from the code: commands, conventions, prohibitions with a reason. A short file is followed better than a long one. `/init` drafts it.

## Permissions and file protection

```json
{
  "permissions": {
    "allow": ["Bash(npm test)", "Bash(npm run lint)", "Bash(git diff *)"],
    "ask": ["Bash(git push *)"],
    "deny": ["Read(./.env)"]
  },
  "hooks": {
    "PreToolUse": [
      {"matcher": "Edit|Write",
       "hooks": [{"type": "command", "command": "python \"$CLAUDE_PROJECT_DIR/.claude/hooks/protect.py\""}]}
    ],
    "Stop": [
      {"hooks": [{"type": "command", "command": "python \"$CLAUDE_PROJECT_DIR/.claude/hooks/test_gate.py\""}]}
    ]
  }
}
```
`allow` entries from a file in the repository take effect only once the directory is trusted.

## The first hook and testing it

```python
# .claude/hooks/protect.py
import json
import sys

PROTECTED = (".env", "migrations/", "package-lock.json")

data = json.load(sys.stdin)
path = data.get("tool_input", {}).get("file_path", "").replace("\\", "/")
if any(part in path for part in PROTECTED):
    print(f"{path} is protected: ask the user to change it", file=sys.stderr)
    sys.exit(2)
```

```python
import json, subprocess, sys

for path in ("src/app.py", "config/.env", "db\\migrations\\001.sql"):
    event = {"hook_event_name": "PreToolUse", "tool_name": "Edit", "tool_input": {"file_path": path}}
    run = subprocess.run([sys.executable, "protect.py"], input=json.dumps(event), capture_output=True, text=True)
    print(run.returncode, run.stderr.strip() or path)
```

```text
0 src/app.py
2 config/.env is protected: ask the user to change it
2 db/migrations/001.sql is protected: ask the user to change it
```

Windows paths arrive with backslashes — the script normalises them. A hook on `Edit|Write` does not stop a Bash command from changing the file: it guards against mistakes and is not a security boundary.

## Related materials

- [Advanced theory](advanced.en.md)
- [10 · CLAUDE.md and memory](../../modules/10-memory/overview.en.md)
- [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.en.md)
- [Claude Code as a tool](../../libraries/claude-code/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)

## Sources

- [Memory and CLAUDE.md](https://code.claude.com/docs/en/memory)
- [Settings](https://code.claude.com/docs/en/settings)
- [Hooks reference](https://code.claude.com/docs/en/hooks)
- [Skills](https://code.claude.com/docs/en/skills)
- [GitHub Actions](https://code.claude.com/docs/en/github-actions)
