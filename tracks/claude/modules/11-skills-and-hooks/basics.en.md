---
title: "Skills and hooks: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 11-skills-and-hooks
part: 2
tags: [claude, claude-code, skills, hooks, automation]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Skills and hooks: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Claude Code](../09-claude-code/overview.en.md), [10 · CLAUDE.md](../10-memory/overview.en.md)

## What this module is about

Claude Code can be extended in two ways: a skill is an instruction the model reads and a hook is a command that the program itself runs on an event. The module explains the difference, shows a first skill and a first hook forbidding `rm -rf` and the limits of such protection. The through scenario in Python runs the real hook script the way the program does: JSON on stdin, an exit code in reply. It builds on [module 09](../09-claude-code/basics.en.md) (the agent’s tools and permissions) and [module 10](../10-memory/basics.en.md): `CLAUDE.md` is a request while a prohibition needs a hook or permissions.

By the end of the module the reader can:

- write a skill with a description and arguments;
- write a `PreToolUse` hook that blocks a call;
- choose between a skill and a hook;
- name the limits of protection by a hook.

## How this was checked

Skills, hooks and their exit codes ran in Claude Code 2.1.332 in a separate directory; a local stand-in answered instead of the API and requested tools by script. So the program's behaviour was checked, not when a real model decides to use a skill.

## Two ways to extend Claude Code

| | Skill | Hook |
|---|---|---|
| What it is | instructions the model reads | your command the program runs |
| When it runs | when the model decides, or on `/name` | always, on its event |
| For | repeatable procedures and knowledge | checks, prohibitions, automation |

## A first skill

The file `.claude/skills/greet/SKILL.md` (`~/.claude/skills/` for all projects):

```markdown
---
description: Greet a person by name. Use when the user asks for a greeting.
---

Greet $0 politely. Mention the current branch: !`git branch --show-current`
```

- The directory name becomes the command: `/greet Ann`.
- `description` goes into the list of available skills: the model decides by it.
- The body loads only on invocation, so a long procedure does not sit in context.
- `$0` is the first argument; a `` !`command` `` line is replaced by the command's output before the model sees it.

## A first hook

Let us forbid `rm -rf` whatever the model decides. `.claude/settings.json`:

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [{"type": "command", "command": "python \"$CLAUDE_PROJECT_DIR/.claude/hooks/guard.py\""}]
      }
    ]
  }
}
```

```python
# .claude/hooks/guard.py
import json
import sys

data = json.load(sys.stdin)
command = data.get("tool_input", {}).get("command", "")

if "rm -rf" in command:
    print("rm -rf is blocked in this project; delete specific files instead", file=sys.stderr)
    sys.exit(2)          # 2 blocks the call; stderr goes to Claude
```

The hook receives JSON on stdin: the event, the tool name and its arguments. Exit code 2 blocks the call and the model sees the stderr text.

This guards against accidents, it is not a security boundary: the same operation can be written differently.

## Common beginner mistakes

- Exiting with 1 to forbid: that does not block.
- A vague skill `description`.
- Running a stranger's hooks and skills unread: it is code with your rights.

## An analogy: a recipe and a guard

A skill is a recipe in the cooks’ book: the cook takes it out when deciding that the dish needs it. A hook is a guard at the pantry: they check everyone who goes for a knife whatever the cook thinks. The guard stops by a list of signs so a cleverly disguised violator may pass.

```mermaid
flowchart TD
  M[model chooses a tool call] --> E[event PreToolUse]
  E --> X{matcher equals tool name?}
  X -->|no| RUN[run the tool]
  X -->|yes| H[run hook command with JSON on stdin]
  H --> C{exit code}
  C -->|2| BL[call blocked, stderr goes to Claude]
  C -->|0| RUN
  C -->|1| RUN
```

## A scenario: a guard hook and substitution in a skill

`GUARD` is the hook script from the module. `dispatch` repeats the work of the program: finds entries with a matching tool name (`matcher`), passes the event as JSON on stdin and by the exit code decides the fate of the call. `render_skill` substitutes `$0` in the body of a skill. The scenario is a model: the real dispatching is done by Claude Code. The script `hooks.py` uses only the standard library (Python 3.13):

```python
"""Run the guard hook from the module the way the program does: JSON on stdin, exit code back."""
import json
import subprocess
import sys
import tempfile
from pathlib import Path

GUARD = '''
import json
import sys

data = json.load(sys.stdin)
command = data.get("tool_input", {}).get("command", "")

if "rm -rf" in command:
    print("rm -rf is blocked in this project; delete specific files instead", file=sys.stderr)
    sys.exit(2)
'''

SETTINGS = {"PreToolUse": [{"matcher": "Bash", "hooks": ["guard.py"]}]}

def dispatch(tool, tool_input, guard_path):
    """Run every hook whose matcher equals the tool name; exit code 2 blocks."""
    for entry in SETTINGS["PreToolUse"]:
        if entry["matcher"] != tool:
            continue
        event = json.dumps({"hook_event_name": "PreToolUse", "tool_name": tool, "tool_input": tool_input})
        done = subprocess.run([sys.executable, str(guard_path)], input=event, capture_output=True, text=True)
        if done.returncode == 2:
            return f"BLOCKED ({done.stderr.strip()})"
        if done.returncode != 0:
            return f"hook failed with {done.returncode}: the call is NOT blocked"
    return "allowed"

def render_skill(body, args):
    """Substitute $0, $1 like the skill file does."""
    for i, a in enumerate(args):
        body = body.replace(f"${i}", a)
    return body

with tempfile.TemporaryDirectory() as tmp:
    guard = Path(tmp) / "guard.py"
    guard.write_text(GUARD)
    for tool, cmd in [("Bash", "ls -la"), ("Bash", "rm -rf build"), ("Bash", "rm -fr build"),
                      ("Read", "rm -rf build")]:
        print(f"{tool:5} {cmd!r:16} -> {dispatch(tool, {'command': cmd}, guard)}")
print(render_skill("Greet $0 politely.", ["Ann"]))
```

```text
Bash  'ls -la'         -> allowed
Bash  'rm -rf build'   -> BLOCKED (rm -rf is blocked in this project; delete specific files instead)
Bash  'rm -fr build'   -> allowed
Read  'rm -rf build'   -> allowed
Greet Ann politely.
```

### Walkthrough

- `ls -la` passes. `rm -rf build` is blocked: the hook exited with code 2 and the text from stderr goes to the model which can choose another way.
- `rm -fr build` passes: the hook searches for the substring `rm -rf` while the same operation is written differently. That is why a hook guards against accidents and is not a security boundary.
- `Read` with the same string passes: the `matcher` equals `Bash` so the hook is not run for other tools. The last line shows how `$0` is replaced by the argument `Ann`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a repeatable procedure ("prepare a release") | skill | hook: it does not decide what to do |
| forbid or check an action always | hook | skill: the model may not call it |
| a style rule | `CLAUDE.md` | hook: excessive |
| a hard security boundary | permissions and environment isolation | a hook searching a substring |

Comparison: a hook resembles a pre-commit check in Git ([CI/CD](../../../cicd/overview.en.md)) — also a command that blocks an action by its exit code. Extending with tools through MCP ([module 08](../08-mcp/basics.en.md)) adds abilities while a hook restricts existing ones.

## Try it yourself

1. What happens if the hook exits with code 1 instead of 2?
2. How can the hook be bypassed other than by swapping flags?
3. Is the hook needed for `Read`?

<details>
<summary>Answers</summary>

1. The call is not blocked: in the scenario it is the branch "hook failed … NOT blocked", the same as in the module: code 1 does not forbid.
2. For example, write the deletion through a variable or a script: the substring `rm -rf` does not occur in the command text. Permissions and isolation are more reliable.
3. Not for this goal: the `matcher` equals `Bash` and other tools are not affected by the hook.

</details>

## Summary

- A skill is instructions read by the model; a hook is a command run by the program.
- A skill is loaded by its description or by `/name` and the body is read only when called.
- A hook gets JSON on stdin; code 2 blocks the call, other nonzero codes do not.
- A hook guards against accidents; other people’s hooks and skills are code with your rights.

**Next:** when one agent cannot cope with a big task the work is divided among several — in the module [Agents](../12-agents/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Claude Code](../09-claude-code/advanced.en.md)

## Sources

- [Skills](https://code.claude.com/docs/en/skills)
- [Hooks guide](https://code.claude.com/docs/en/hooks-guide)
