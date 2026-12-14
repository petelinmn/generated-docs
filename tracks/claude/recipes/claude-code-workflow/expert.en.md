---
title: "Repository automation with Claude Code: expert"
lang: en
track: claude
kind: recipe
doc: expert
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Repository automation with Claude Code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Checking the configuration itself

`claude -p` silently skips an invalid settings file, and a hook with a mistyped path protects nothing. Check this in a separate CI step:

```python
import json
import pathlib
import re
import sys


def problems(root="."):
    root, found = pathlib.Path(root), []
    settings = root / ".claude/settings.json"
    if settings.exists():
        try:
            data = json.loads(settings.read_text(encoding="utf-8"))
        except json.JSONDecodeError as e:
            return [f"settings.json: {e.msg}"]
        for groups in data.get("hooks", {}).values():
            for group in groups:
                for hook in group.get("hooks", []):
                    for name in re.findall(r"\.claude/hooks/[\w.-]+", hook.get("command", "")):
                        if not (root / name).exists():
                            found.append(f"missing hook script {name}")
    for skill in root.glob(".claude/skills/*/SKILL.md"):
        if "description:" not in skill.read_text(encoding="utf-8").split("---")[1]:
            found.append(f"{skill.parent.name}: no description")
    return found
```

```python
import json, pathlib
from check import problems

pathlib.Path(".claude/skills/release").mkdir(parents=True)
pathlib.Path(".claude/skills/release/SKILL.md").write_text("---\nname: release\n---\nSteps...\n")
pathlib.Path(".claude/settings.json").write_text(json.dumps({"hooks": {"Stop": [
    {"hooks": [{"type": "command", "command": 'python "$CLAUDE_PROJECT_DIR/.claude/hooks/test_gate.py"'}]}]}}))
for line in problems():
    print(line)
```

```text
missing hook script .claude/hooks/test_gate.py
release: no description
```

## Layer reference

| File | In git | For |
|---|---|---|
| `CLAUDE.md` | yes | project rules |
| `CLAUDE.local.md` | no | personal project notes |
| `.claude/settings.json` | yes | team permissions and hooks |
| `.claude/settings.local.json` | no | personal |
| `.claude/skills/<name>/SKILL.md` | yes | procedures |
| `.claude/hooks/` | yes | scripts (the directory name is a convention) |
| `.mcp.json` | yes, without secrets | project MCP servers |
| managed settings | outside the repository | organisation policy |

## Limits of protection

| Measure | Protects against | Does not protect against |
|---|---|---|
| `CLAUDE.md` | not knowing | anything by force |
| `deny` for Bash | an exact command match | wrappers such as `sh -c` |
| a hook | the chosen tool | other ways to the same result |
| a sandbox, a container | files and network outside what is allowed | what is allowed inside |
| branch protection and review | direct changes to main | development branches |

Review changes to `.claude/`, `CLAUDE.md` and `.mcp.json` as code: they run with the developer's rights.

## Rolling out in a team

1. Start with `CLAUDE.md` and permissions for reading, tests and lint.
2. Add a hook after a mistake repeats, not in advance.
3. Keep hooks fast: they run on every event.
4. Make sure everyone has the interpreter (`python` is `python3` on some systems).
5. Every few weeks remove stale lines from `CLAUDE.md`.

## Interview questions

<details><summary>1. What goes into `CLAUDE.md`?</summary>

What the code does not show: commands, conventions, prohibitions.

→ [basics](basics.en.md#claudemd)

</details>

<details><summary>2. When do repository `allow` entries apply?</summary>

Once the directory is trusted.

→ [basics](basics.en.md#permissions-and-file-protection)

</details>

<details><summary>3. Which exit code blocks?</summary>

2\.

→ [basics](basics.en.md#the-first-hook-and-testing-it)

</details>

<details><summary>4. Why `stop_hook_active`?</summary>

To avoid looping.

→ [advanced](advanced.en.md#tests-before-finishing)

</details>

<details><summary>5. What does `disable-model-invocation` do?</summary>

Only a person starts the skill.

→ [advanced](advanced.en.md#a-skill-for-a-procedure)

</details>

<details><summary>6. Why skip forks?</summary>

So a stranger's code gets no secrets.

→ [advanced](advanced.en.md#pull-request-review-in-ci)

</details>

<details><summary>7. Why check the configuration in CI?</summary>

Its errors pass silently.

→ [expert](expert.en.md#checking-the-configuration-itself)

</details>

<details><summary>8. Is a Bash `deny` rule a security boundary?</summary>

No, it matches command text.

→ [expert](expert.en.md#limits-of-protection)

</details>

<details><summary>9. Why review `.claude/`?</summary>

It is executable with the developer's rights.

→ [expert](expert.en.md#limits-of-protection)

</details>

<details><summary>10. When to add a hook?</summary>

When a mistake has repeated.

→ [expert](expert.en.md#rolling-out-in-a-team)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
