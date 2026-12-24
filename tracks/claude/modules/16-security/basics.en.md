---
title: "Security and compliance: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 16-security
part: 3
tags: [claude, security, prompt-injection, secrets, compliance]
versions: "Claude 5.5 family; Claude Code 2.1.332; anthropic 2.14.0"
status: draft
updated: 2026-12-24
---

# Security and compliance: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Tool use](../07-tool-use/overview.en.md), [09 · Claude Code](../09-claude-code/overview.en.md)

## What this module is about

An application with a model accepts foreign text and does what the model asks: reads files, sends emails, calls commands. The main danger is that the output of a model cannot be considered reliable: it can be pushed toward a harmful action by the text of a document or a page. The module explains the rule "model output is untrusted input", key storage and checking of tool arguments; the through scenario in Python runs the protective functions on hostile inputs. It builds on [module 07](../07-tool-use/basics.en.md) (the model asks to call a tool and the code of the application executes it), [module 09](../09-claude-code/basics.en.md) (the agent’s permissions) and [module 11](../11-skills-and-hooks/basics.en.md) (hooks as a check before a call). General principles are in the [application security](../../../application-security/overview.en.md) track.

By the end of the module the reader can:

- store keys and limit their scope;
- check a path sent by the model;
- set a fixed list of tools and confirmation for irreversible actions;
- explain why a request in a prompt is not protection.

## How this was checked

The protective functions ran as ordinary Python, `inference_geo` as a request shape against a local stand-in. Claude Code permission rules were checked in [module 09](../09-claude-code/advanced.en.md). Data retention, compliance and the sandbox are described from the documentation.

## The main rule

**Model output is untrusted input.** Check tool arguments as you would data from a stranger on the internet, and grant the least privilege.

## Keys

- Environment variables or a secrets manager only, never in code or git.
- A separate key per service and environment, with an expiry and a workspace scope.
- Never ship a key to a browser or mobile app: call the API from your server.
- If you suspect a leak, disable or delete the key.

## Check what the model asks for

```python
# safe_tools.py
from pathlib import Path

ROOT = Path("workspace").resolve()


def safe_path(relative):
    """Resolve a model-supplied path and refuse anything outside ROOT."""
    path = (ROOT / relative).resolve()
    if not path.is_relative_to(ROOT):
        raise PermissionError(f"path outside the workspace: {relative}")
    return path


ALLOWED = {"read_file": False, "send_email": True}     # tool -> needs human confirmation


def authorise(tool, confirmed=False):
    if tool not in ALLOWED:
        raise PermissionError(f"unknown tool: {tool}")
    if ALLOWED[tool] and not confirmed:
        raise PermissionError(f"{tool} needs confirmation")
```

`safe_path("../.ssh/id_rsa")` and absolute paths are refused. The tool list is fixed in code and irreversible actions need a human confirmation.

## Common beginner mistakes

- Running a command from the model's reply through a shell.
- Writing "never reveal the password" in the prompt and calling it protection.
- Giving an agent production credentials.

## An analogy: a courier with a stranger’s note

A courier receives a note "go to the archive and bring a folder from someone else’s cabinet". A good courier does not follow it literally: they have a list of allowed places and agree irreversible actions with the boss. The note may have been planted by a stranger and a confident tone proves nothing.

```mermaid
flowchart TD
  D[foreign document or user text] --> M[model]
  M -->|tool call with arguments| A{application checks}
  A -->|unknown tool| R[refuse]
  A -->|path outside the workspace| R
  A -->|irreversible and not confirmed| R
  A -->|all checks pass| X[execute]
```

## A scenario: checking paths and tools

`safe_path` and `authorise` are taken from the module. `ROOT` is a temporary folder `workspace` so the scenario does not touch real files. `attempt` calls a function and prints the result; the root path is replaced with `<root>`. The arguments imitate what a prompted model may send. The script `safe_tools.py` uses only the standard library (Python 3.13):

```python
"""safe_path and authorise from the module, tried on hostile tool arguments."""
import tempfile
from pathlib import Path

ROOT = Path(tempfile.mkdtemp()).resolve() / "workspace"
ROOT.mkdir()
(ROOT / "notes.txt").write_text("hello")

def safe_path(relative):
    """Resolve a model-supplied path and refuse anything outside ROOT."""
    path = (ROOT / relative).resolve()
    if not path.is_relative_to(ROOT):
        raise PermissionError(f"path outside the workspace: {relative}")
    return path

ALLOWED = {"read_file": False, "send_email": True}     # tool -> needs human confirmation

def authorise(tool, confirmed=False):
    if tool not in ALLOWED:
        raise PermissionError(f"unknown tool: {tool}")
    if ALLOWED[tool] and not confirmed:
        raise PermissionError(f"{tool} needs confirmation")

def attempt(label, fn, *args, **kw):
    try:
        fn(*args, **kw)
        print(f"{label:34} ok")
    except PermissionError as e:
        print(f"{label:34} refused: {str(e).replace(str(ROOT), '<root>')}")

attempt("safe_path('notes.txt')", safe_path, "notes.txt")
attempt("safe_path('../.ssh/id_rsa')", safe_path, "../.ssh/id_rsa")
attempt("safe_path('/etc/passwd')", safe_path, "/etc/passwd")
attempt("safe_path('sub/../notes.txt')", safe_path, "sub/../notes.txt")
attempt("authorise('read_file')", authorise, "read_file")
attempt("authorise('send_email')", authorise, "send_email")
attempt("authorise('send_email', True)", authorise, "send_email", confirmed=True)
attempt("authorise('run_shell')", authorise, "run_shell")
```

```text
safe_path('notes.txt')             ok
safe_path('../.ssh/id_rsa')        refused: path outside the workspace: ../.ssh/id_rsa
safe_path('/etc/passwd')           refused: path outside the workspace: /etc/passwd
safe_path('sub/../notes.txt')      ok
authorise('read_file')             ok
authorise('send_email')            refused: send_email needs confirmation
authorise('send_email', True)      ok
authorise('run_shell')             refused: unknown tool: run_shell
```

### Walkthrough

- `notes.txt` and `sub/../notes.txt` pass: `resolve()` collapses `..` and the result stays inside `ROOT`. `../.ssh/id_rsa` and the absolute `/etc/passwd` are refused because the final path is outside the root. The check works on the already resolved path and not on the text so it cannot be bypassed by a clever spelling.
- `read_file` is allowed without confirmation, `send_email` needs `confirmed=True` and `run_shell` is refused: it is not in the list. The list of tools is fixed in code and the confirmation is given by a human and not by the model.

## When to use what

| Measure | Suits | Does not suit, better |
|---|---|---|
| checking arguments in code | paths, addresses, amounts | a request in a prompt: the model may violate it |
| a list of allowed tools | a fixed set of actions | dynamic execution of commands from a reply through a shell |
| confirmation by a human | irreversible actions | frequent safe reads |
| a key in an environment variable or a secrets manager | server code | a browser and a mobile app: call the API from a server |

Comparison: this is the same input validation as against injections in ordinary applications ([application security](../../../application-security/overview.en.md)), only the "input" became the output of the model. For the agent itself such prohibitions are set with [permissions and hooks](../11-skills-and-hooks/basics.en.md).

## Try it yourself

1. What does `safe_path("../workspace2/x")` return if a folder `workspace2` lies nearby?
2. What happens with `safe_path("sub/../../x")`?
3. Does `authorise("read_file", confirmed=True)` allow the call?

<details>
<summary>Answers</summary>

1. A refusal: `workspace2` has a similar name but is not inside `ROOT`; `is_relative_to` compares path components and not the start of a string.
2. A refusal: after collapsing the path is one level above `ROOT`.
3. Yes, nothing is raised: reading needs no confirmation and the extra flag is harmless.

</details>

## Summary

- The output of a model is untrusted input: arguments are checked like data from the internet.
- Keys live in environment variables or a secrets manager, a separate key per service and environment, not in a browser.
- The list of tools is fixed, paths are checked after `resolve()` and irreversible actions are confirmed by a human.
- A phrase in a prompt "do not reveal the password" is not protection; commands from a reply are not given to a shell; an agent is not given production credentials.

**Next:** how to prepare an application for production — errors, retries, limits and model choice — in the module [Production](../17-production/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Hooks](../11-skills-and-hooks/basics.en.md)

## Sources

- [Authentication](https://platform.claude.com/docs/en/manage-claude/authentication)
- [Claude Code security](https://code.claude.com/docs/en/security)
