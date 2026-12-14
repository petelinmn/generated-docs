---
title: "Автоматизация репозитория с Claude Code: базовая теория"
lang: ru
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

# Автоматизация репозитория с Claude Code: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальная настройка: описание проекта, разрешения и одна защита.

## CLAUDE.md

```markdown
# Shop API

- Tests: `npm test`; lint: `npm run lint`. Run both before saying a task is done.
- Money is stored in integer cents.
- Do not edit `migrations/`: add a new migration instead.
```
Пишите то, что нельзя вывести из кода: команды, договорённости, запреты с причиной. Короткий файл соблюдается лучше длинного. Черновик создаёт `/init`.

## Разрешения и защита файлов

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
`allow` из файла репозитория действует только после того, как каталогу доверяют.

## Первый hook и его проверка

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

Пути Windows приходят с обратными слешами — скрипт нормализует их. Hook на `Edit|Write` не мешает изменить файл командой Bash: это защита от ошибки, а не граница безопасности.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · CLAUDE.md и память](../../modules/10-memory/overview.ru.md)
- [11 · Skills и hooks](../../modules/11-skills-and-hooks/overview.ru.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.ru.md)
- [Claude Code как инструмент](../../libraries/claude-code/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [Memory and CLAUDE.md](https://code.claude.com/docs/en/memory)
- [Settings](https://code.claude.com/docs/en/settings)
- [Hooks reference](https://code.claude.com/docs/en/hooks)
- [Skills](https://code.claude.com/docs/en/skills)
- [GitHub Actions](https://code.claude.com/docs/en/github-actions)
