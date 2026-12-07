---
title: "Repository automation with Claude Code: advanced"
lang: en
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

# Repository automation with Claude Code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Checks before finishing, procedures and CI.

## Tests before finishing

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

Exit 2 on `Stop` makes Claude continue, and stderr says what to fix. The `stop_hook_active` check prevents an endless loop: after one attempt the hook lets go even if the tests still fail, so the final check belongs to CI.

## A skill for a procedure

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
`disable-model-invocation: true` leaves starting it to a person (`/release 1.4.0`). `allowed-tools` widens rights for the invocation — list them narrowly.

> ⚠️ Check: this skill was not run (skill mechanics are verified in module 11); its command assumes the repository has at least one tag.

## Pull request review in CI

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
The `if` condition skips pull requests from forks: a stranger's code and your secrets must not meet. Permissions are minimal: read the code and comment.

> ⚠️ Check: the workflow was not run; check the action's inputs and the required permissions in its documentation. Posting comments may need extra tool permissions.

## Related materials

- [Expert theory](expert.en.md)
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
