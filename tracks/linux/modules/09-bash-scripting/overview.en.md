---
title: "Bash scripting"
lang: en
track: linux
kind: module
doc: overview
slug: 09-bash-scripting
part: 2
levels: [1, 2, 3, 4]
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Bash scripting

🌐 [Русский](overview.ru.md) · **English**

> A script is commands written to a file: a way to turn manual work into repeatable and checkable work.

## In short

A Bash script is a text file with `#!/usr/bin/env bash` on the first line. It has variables, conditions, loops, functions and command-line arguments. Reliable scripts start with `set -euo pipefail`, always quote expansions, clean up through `trap` and are checked with `shellcheck`.

## Key ideas

- **Quotes solve a lot:** `"$var"` does not split into words and does not expand patterns.
- **`[[ … ]]` instead of `[ … ]`** in Bash: fewer surprises with empty values and patterns.
- **`set -euo pipefail`:** exit on error, an error on an unset variable, a pipeline error. `set -e` has exceptions you must know.
- **Functions** return an exit code; pass values through `echo` and `$(…)`.
- **`trap … EXIT`** cleans up after the script on any exit.
- **`getopts`** parses flags.
- **`shellcheck`** finds common mistakes before the run.

## Minimal example

```bash
#!/usr/bin/env bash
set -euo pipefail
name="${1:-world}"
echo "hello, $name"
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Choice |
|---|---|
| Glue several commands, automate administration | Bash |
| Complex logic, data structures, JSON/HTTP, tests | Python or another language |
| Portability to minimal systems (Alpine, BusyBox) | POSIX `sh`, without bashisms |

- ❌ If a script has outgrown ~100 lines and branches, consider another language.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | variables, conditions, loops, functions, arguments |
| [2. Advanced theory](advanced.en.md) | `set -euo pipefail`, `trap`, `getopts`, shellcheck |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 09-bash-scripting level 5` |
| 6. Tests | not created yet — `/learn linux 09-bash-scripting level 6` |

## Related materials

- Before: [03 · Shell basics](../03-shell-basics/overview.en.md), [05 · Text processing](../05-text-processing/overview.en.md), [06 · Processes and signals](../06-processes/overview.en.md)
- Next: [10 · Networking](../10-networking/overview.en.md)
- Containers: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md) (`RUN` and `ENTRYPOINT` with scripts)
- Scripts as services and on a timer: [11 · systemd](../11-systemd/overview.en.md)
- Scripts in pipelines: [CI/CD: what is CI/CD](../../../cicd/modules/01-what-is-cicd/overview.en.md), [GitHub Actions basics](../../../cicd/modules/03-github-actions-basics/overview.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [Tool: jq](../../tools/jq/overview.en.md)
- [Recipe: a backup script](../../recipes/backup-script/overview.en.md)
