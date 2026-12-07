---
title: "Автоматизация репозитория с Claude Code: продвинутая теория"
lang: ru
track: claude
kind: recipe
doc: advanced
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Автоматизация репозитория с Claude Code: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Тесты перед завершением

```python
# .claude/hooks/test_gate.py
import json
import os
import subprocess
import sys

data = json.load(sys.stdin)
if data.get("stop_hook_active"):
    sys.exit(0)  # already continued once because of us: never loop

command = json.loads(os.environ.get("TEST_COMMAND", '["npm", "test"]'))
run = subprocess.run(command, capture_output=True, text=True)
if run.returncode != 0:
    tail = (run.stdout + run.stderr).strip().splitlines()[-5:]
    print("Tests fail, fix them before finishing:", *tail, sep="\n", file=sys.stderr)
    sys.exit(2)
```

```python
import json, os, subprocess, sys

failing = [sys.executable, "-c", "print('1 test failed: test_total'); raise SystemExit(1)"]
passing = [sys.executable, "-c", "pass"]
for command, active in ((failing, False), (failing, True), (passing, False)):
    env = dict(os.environ, TEST_COMMAND=json.dumps(command))
    run = subprocess.run([sys.executable, "test_gate.py"], input=json.dumps({"stop_hook_active": active}),
                         capture_output=True, text=True, env=env)
    print(f"stop_hook_active={active} exit={run.returncode}")
    print(run.stderr, end="")
```

```text
stop_hook_active=False exit=2
Tests fail, fix them before finishing:
1 test failed: test_total
stop_hook_active=True exit=0
stop_hook_active=False exit=0
```

Код 2 в `Stop` заставляет Claude продолжить, а stderr объясняет, что чинить. Проверка `stop_hook_active` защищает от бесконечного цикла: после одной попытки hook отпускает, даже если тесты всё ещё красные, поэтому окончательную проверку делает CI.

## Skill для процедуры

```markdown
---
description: Prepare a release. Use only when the user asks to release.
disable-model-invocation: true
allowed-tools: Bash(git log *)
---
Prepare release $0.

Commits since the last tag: !`git log --oneline $(git describe --tags --abbrev=0)..HEAD`

1. Update `CHANGELOG.md` from the commits above.
2. Run `npm test`.
3. Show the diff and stop. Do not tag or push.
```
`disable-model-invocation: true` оставляет запуск только за человеком (`/release 1.4.0`). `allowed-tools` расширяет права на время вызова — перечисляйте узко.

> ⚠️ Проверить: этот skill не запускался (механика skills проверена в модуле 11); команда внутри предполагает, что в репозитории есть хотя бы один тег.

## Ревью pull request в CI

```yaml
name: Claude review
on:
  pull_request:
    types: [opened, synchronize]
jobs:
  review:
    if: github.event.pull_request.head.repo.full_name == github.repository
    runs-on: ubuntu-latest
    timeout-minutes: 15
    permissions:
      contents: read
      pull-requests: write
      id-token: write
    steps:
      - uses: actions/checkout@v6
        with:
          fetch-depth: 0
      - uses: anthropics/claude-code-action@v1
        with:
          anthropic_api_key: ${{ secrets.ANTHROPIC_API_KEY }}
          prompt: Review this pull request for bugs. Do not modify files.
```
Условие `if` пропускает pull request из форков: чужой код и секреты не должны встречаться. Права минимальны: чтение кода и комментарии.

> ⚠️ Проверить: workflow не запускался; входные параметры action и нужные права сверьте с его документацией. Публикация комментариев может требовать дополнительного разрешения инструментов.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
