---
title: "Claude Code as a tool: expert"
lang: en
track: claude
kind: library
doc: expert
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code as a tool: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Flags by group

| Group | Flags |
|---|---|
| Output | `-p`, `--output-format`, `--input-format`, `--json-schema`, `--include-partial-messages`, `--include-hook-events` |
| Limits | `--max-budget-usd`, `--max-turns` |
| Permissions | `--permission-mode` (`manual`, `acceptEdits`, `plan`, `auto`, `dontAsk`, `bypassPermissions`), `--allowedTools`, `--disallowedTools`, `--tools`, `--permission-prompts`, `--restricted` |
| Sessions | `-c`, `-r`, `--session-id`, `--fork-session`, `--from-pr`, `-n`, `--no-session-persistence` |
| Model | `--model`, `--effort` (`low` … `max`), `--fallback-model`, `--autocompact` |
| Context | `--system-prompt`, `--append-system-prompt`, `--add-dir`, `--agent`, `--agents` |
| Extensions | `--mcp-config`, `--strict-mcp-config`, `--plugin-dir`, `--plugin-url`, `--disable-slash-commands` |
| Settings | `--settings`, `--setting-sources`, `--bare`, `--safe-mode` |
| Where to run | `--bg`, `--worktree`, `--tmux`, `--cloud`, `--teleport`, `--desktop`, `--ide`, `--chrome` |
| Debugging | `--debug`, `--debug-file`, `--verbose` |

`--max-turns` is not shown in `--help` but is accepted (checked in [module 09](../../modules/09-claude-code/expert.en.md) on 2.1.332).

## Subcommands

| Subcommand | Purpose |
|---|---|
| `auth`, `setup-token` | login and a long-lived token |
| `mcp` | MCP servers |
| `plugin` | plugins |
| `agents`, `attach`, `logs`, `stop`, `respawn`, `rm` | background sessions |
| `install`, `update` | installing and updating |
| `doctor` | diagnostics |
| `purge` | delete Claude Code's local data about a project |
| `import` | import another agent's configuration |
| `auto-mode` | auto mode configuration |
| `ultrareview` | a multi-agent cloud review |
| `gateway` | an enterprise gateway |

## Clean-start modes

| Mode | Turns off | For |
|---|---|---|
| `--bare` | hooks from settings and plugins, `CLAUDE.md` discovery, auto-memory and more; login by API key only | reproducible scripts |
| `--safe-mode` | all customisations except policy-managed ones | finding what broke |
| `--restricted` | code-running tools and WebFetch, settings files | untrusted input |
| `--setting-sources` | keeps only the listed sources | isolation from personal settings |

`--bare` also turns off your guard hooks: do not use it where a hook forbids something.

## Automation gotchas

- `-p` skips the workspace trust dialog. Do not run it in a stranger's repository.
- `-p` **silently ignores** a settings file that fails validation — together with your `deny` rules. Check the JSON in a separate step:

```python
import json
import pathlib

pathlib.Path(".claude").mkdir(exist_ok=True)
pathlib.Path(".claude/settings.json").write_text('{"permissions": {"deny": ["Read(./.env)"],}}')
for path in sorted(pathlib.Path(".claude").glob("settings*.json")):
    try:
        json.loads(path.read_text())
        print(path.name, "ok")
    except json.JSONDecodeError as e:
        print(path.name, "BROKEN:", e.msg)
```

```text
settings.json BROKEN: Illegal trailing comma before end of object
```

- A permission denial gives exit code 0.
- `CLAUDE_*` variables inherited from another session change a child run's behaviour.
- A model alias (`sonnet`) moves to newer models; use the full ID for reproducibility.

## Interview questions

<details><summary>1. Name the surfaces of Claude Code.</summary>

Terminal, VS Code, JetBrains, desktop, cloud, CI.

→ [basics](basics.en.md#where-it-runs)

</details>

<details><summary>2. What does `claude -c` do?</summary>

Continues the latest conversation in this directory.

→ [basics](basics.en.md#first-commands)

</details>

<details><summary>3. What do the surfaces share?</summary>

The project's configuration files in the repository.

→ [basics](basics.en.md#what-the-surfaces-share)

</details>

<details><summary>4. Why is the exit code not enough?</summary>

Permission denials do not make it non-zero.

→ [advanced](advanced.en.md#reading-the-result-in-a-script)

</details>

<details><summary>5. Why `dontAsk` in CI?</summary>

So anything not allowed is refused without a question.

→ [advanced](advanced.en.md#an-unattended-run)

</details>

<details><summary>6. How to keep two sessions apart?</summary>

Run them in separate worktrees.

→ [advanced](advanced.en.md#parallel-work)

</details>

<details><summary>7. What does a cloud session need for a pull request?</summary>

Access to GitHub.

→ [advanced](advanced.en.md#cloud-sessions)

</details>

<details><summary>8. What is the danger of `--bare`?</summary>

It turns off guard hooks too.

→ [expert](expert.en.md#clean-start-modes)

</details>

<details><summary>9. What happens to a broken `settings.json` with `-p`?</summary>

It is silently ignored.

→ [expert](expert.en.md#automation-gotchas)

</details>

<details><summary>10. Why give a full model ID?</summary>

Aliases move over time.

→ [expert](expert.en.md#automation-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
