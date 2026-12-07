---
title: "Claude Code as a tool: advanced"
lang: en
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

# Claude Code as a tool: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Automation and several sessions.

## Reading the result in a script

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

The data is made up; check your own output for the full set of fields. The main rule: a permission denial does not change the exit code, so checking `$?` alone is not enough.

## An unattended run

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

An argument list without a shell keeps the task text from turning into commands. `dontAsk` refuses anything that would prompt, so what is allowed is listed explicitly.

## Parallel work

```bash
claude --worktree fix-login          # a session in its own git worktree
claude --bg "update the changelog"   # start in the background, prints an id
claude agents                        # list background sessions
claude logs <id>                     # recent output
claude attach <id>                   # open it in this terminal
claude stop <id>                     # stop, the conversation is kept
```
Two sessions in one directory edit the same files — separate them with worktrees.

> ⚠️ Check: background and worktree sessions were not run; the commands come from `--help`.

## Cloud sessions

```bash
claude --cloud "fix the flaky test"   # create a cloud session
claude --teleport                     # resume a cloud session locally
```
Cloning the repository and opening a pull request need GitHub: through the Claude GitHub App or the `/web-setup` command, which sends your `gh` token to your Claude account. Consider which repositories that token reaches. Organisations with Zero Data Retention cannot use cloud features.

> ⚠️ Check: from the documentation; cloud sessions were not run, and the list of plans and restrictions changes.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.en.md)
- [10 · CLAUDE.md and memory](../../modules/10-memory/overview.en.md)
- [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)
- Repository automation

## Sources

- [CLI reference](https://code.claude.com/docs/en/cli-reference)
- [Run Claude Code programmatically](https://code.claude.com/docs/en/headless)
- [Desktop application](https://code.claude.com/docs/en/desktop)
- [Claude Code in the cloud](https://code.claude.com/docs/en/claude-code-on-the-web)
- [Platforms and integrations](https://code.claude.com/docs/en/platforms)
