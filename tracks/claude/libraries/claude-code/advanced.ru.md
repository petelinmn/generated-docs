---
title: "Claude Code как инструмент: продвинутая теория"
lang: ru
track: claude
kind: library
doc: advanced
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code как инструмент: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Разбор результата в скрипте

```python
import json


def interpret(stdout, exit_code):
    """Turn the output of `claude -p --output-format json` into a verdict."""
    try:
        result = json.loads(stdout)
    except json.JSONDecodeError:
        return "failed", "no JSON in the output"
    if exit_code != 0:
        return "failed", result.get("subtype", "unknown")
    if result.get("permission_denials"):
        tools = sorted({d["tool_name"] for d in result["permission_denials"]})
        return "incomplete", "denied: " + ", ".join(tools)
    return "ok", result["result"]
```

```python
import json
from parse import interpret

ok = {"subtype": "success", "result": "3 TODOs", "permission_denials": []}
denied = {"subtype": "success", "result": "I could not run the tests", "permission_denials": [{"tool_name": "Bash"}]}
turns = {"subtype": "error_max_turns"}
for payload, code in ((ok, 0), (denied, 0), (turns, 1)):
    print(interpret(json.dumps(payload), code))
print(interpret("Error: not logged in", 1))
```

```text
('ok', '3 TODOs')
('incomplete', 'denied: Bash')
('failed', 'error_max_turns')
('failed', 'no JSON in the output')
```

Данные здесь примерные; набор полей настоящего ответа смотрите в своём выводе. Главное правило: отказ в разрешении не меняет код выхода, поэтому проверять только `$?` мало.

## Запуск без присмотра

```python
def ci_command(prompt, allowed, max_turns=10, budget_usd=1.0):
    """An argv list for an unattended run: no shell, explicit permissions, hard limits."""
    return ["claude", "-p", prompt,
            "--output-format", "json",
            "--permission-mode", "dontAsk",
            "--allowedTools", *allowed,
            "--max-turns", str(max_turns),
            "--max-budget-usd", str(budget_usd),
            "--no-session-persistence"]

for part in ci_command("Run the tests and explain failures", ["Read", "Bash(npm test)"]):
    print(repr(part))
```

```text
'claude'
'-p'
'Run the tests and explain failures'
'--output-format'
'json'
'--permission-mode'
'dontAsk'
'--allowedTools'
'Read'
'Bash(npm test)'
'--max-turns'
'10'
'--max-budget-usd'
'1.0'
'--no-session-persistence'
```

Список аргументов без shell не даёт тексту задачи превратиться в команды. `dontAsk` отклоняет всё, что потребовало бы вопроса, поэтому разрешённое перечисляется явно.

## Параллельная работа

```bash
claude --worktree fix-login          # a session in its own git worktree
claude --bg "update the changelog"   # start in the background, prints an id
claude agents                        # list background sessions
claude logs <id>                     # recent output
claude attach <id>                   # open it in this terminal
claude stop <id>                     # stop, the conversation is kept
```
Две сессии в одном каталоге правят одни и те же файлы — разводите их по worktree.

> ⚠️ Проверить: фоновые сессии и worktree-сессии не запускались; команды взяты из `--help`.

## Облачные сессии

```bash
claude --cloud "fix the flaky test"   # create a cloud session
claude --teleport                     # resume a cloud session locally
```
Для клонирования репозитория и создания pull request нужен GitHub: через Claude GitHub App или команду `/web-setup`, которая передаёт токен `gh` в ваш аккаунт Claude. Подумайте, какие репозитории доступны этому токену. У организаций с Zero Data Retention облачные функции недоступны.

> ⚠️ Проверить: по документации; облачные сессии не запускались, список тарифов и ограничений меняется.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.ru.md)
- [10 · CLAUDE.md и память](../../modules/10-memory/overview.ru.md)
- [11 · Skills и hooks](../../modules/11-skills-and-hooks/overview.ru.md)
- Автоматизация репозитория

## Источники

- [CLI reference](https://code.claude.com/docs/en/cli-reference)
- [Run Claude Code programmatically](https://code.claude.com/docs/en/headless)
- [Desktop application](https://code.claude.com/docs/en/desktop)
- [Claude Code in the cloud](https://code.claude.com/docs/en/claude-code-on-the-web)
- [Platforms and integrations](https://code.claude.com/docs/en/platforms)
