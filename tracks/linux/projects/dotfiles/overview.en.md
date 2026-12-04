---
title: "Project: dotfiles"
lang: en
track: linux
kind: project
doc: overview
slug: dotfiles
part: 2
tags: [linux, shell, bash-scripting, dotfiles, automation]
status: draft
updated: 2026-12-04
---

# Project: dotfiles

🌐 [Русский](overview.ru.md) · **English**

> We collect our environment settings into a repository and write an idempotent install script. It reinforces the shell, permissions, bash scripting and file handling.

**Uses modules:** [03 · Shell basics](../../modules/03-shell-basics/overview.en.md), [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md), [05 · Text processing](../../modules/05-text-processing/overview.en.md), [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)  
**Time:** ~3–5 h

## Requirements

### Mandatory

- A repository of settings: `.bashrc` fragments, aliases, `.gitconfig`, `.inputrc` and so on (no secrets or personal data).
- An `install.sh` script with `set -euo pipefail`: creates symbolic links; existing files are saved with a `.bak` suffix rather than overwritten.
- Idempotency: running it again breaks nothing and reports what is already done.
- A `--dry-run` mode that shows actions without changing anything.
- The script passes `shellcheck` with no warnings; bats tests check installation into a temporary directory instead of `$HOME`.

### Extra

- Profiles for different machines (work and home).
- An `uninstall` command that restores the saved files.
- Completion for your own functions.

## Architecture

```mermaid
flowchart LR
    R[(dotfiles repo)] --> I[install.sh]
    I --> L[Symlinks in target dir]
    I --> B[.bak copies of existing files]
    I --> D{--dry-run?}
    D -->|yes| P[Print actions only]
```

The target directory is a parameter (default `$HOME`) so the script can be tested with no risk to real files.

## Stages

1. Choose what to include and remove secrets.
2. The `install.sh` skeleton and a target directory parameter.
3. Creating links and `.bak` copies.
4. Idempotency.
5. `--dry-run`.
6. shellcheck and bats tests.
7. Extra: profiles, uninstall.
8. A README.

## Definition of done

- A rerun does not change the result.
- `shellcheck` has no warnings, bats tests pass.
- The repository contains no passwords, keys or private paths.
- The tests do not touch the real `$HOME`.

## Hints

<details><summary>Stuck on idempotency</summary>

Before creating a link check whether it already points where needed (`readlink`): if so, skip the step and report it ([09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
