---
title: "Project: a CLI utility as a package"
lang: en
track: python
kind: project
doc: overview
slug: cli-tool
part: 2
tags: [cli, typer, packaging, testing, json]
status: draft
updated: 2026-12-04
---

# Project: a CLI utility as a package

🌐 [Русский](overview.ru.md) · **English**

> We build a `notes` utility (terminal notes) and package it as an installable package: commands, configuration from the environment, table and JSON output, tests. It reinforces functions, exceptions, files, testing and packaging.

**Uses modules:** [03 · Control flow and functions](../../modules/03-control-flow-and-functions/overview.en.md), [06 · Exceptions and context managers](../../modules/06-exceptions-and-context-managers/overview.en.md), [11 · Files and I/O](../../modules/11-files-and-io/overview.en.md), [12 · Testing with pytest](../../modules/12-testing-pytest/overview.en.md), [16 · Packaging and publishing](../../modules/16-packaging/overview.en.md)  
**Helpful materials:** [Typer](../../libraries/typer/overview.en.md), [Rich](../../libraries/rich/overview.en.md), [Recipe: a CLI application](../../recipes/cli-app/overview.en.md), [Recipe: configuration management](../../recipes/config-management/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- Notes commands: `notes add "text" [--tag t]`, `notes list [--tag t] [--json]`, `notes done <id>`, `notes remove <id>`.
- Notes stored in a JSON file; the path comes from the `NOTES_FILE` environment variable, by default in the user's data directory.
- Errors — a clear message on stderr and a non-zero exit code (no such note, a corrupt file); no traceback for the user.
- The notes logic is separated from I/O and covered by `pytest` tests (storage replaced in memory).
- A package with a `notes` entry point in `pyproject.toml`, a `--version` option.

### Extra

- A colored table in the terminal and plain text when redirected (Rich).
- A subcommand `notes export --format json|csv`.
- A `due` field and highlighting of overdue notes.
- Installation with `uv tool install .`.

## Architecture

```mermaid
flowchart LR
    U[Arguments] --> C[Typer commands]
    C --> S[NoteService]
    S --> R[(Repository: JSON file)]
    C --> O[Table / JSON output]
    E[NOTES_FILE] --> R
```

The repository is a separate class with a common interface: tests replace it with an in-memory store.

## Stages

1. The package skeleton (`src/` layout, `pyproject.toml`, an entry point).
2. A `Note` model (a dataclass) and `NoteService`: add, list, mark, remove.
3. A JSON-file repository; a missing and a corrupt file.
4. Typer commands and exit codes; table and `--json` output.
5. Configuration from the environment.
6. Tests of the service (an in-memory repository) and of commands (`CliRunner`).
7. Extra: export, `due`, installation through `uv tool`.
8. A README with examples.

## Definition of done

- `uv run pytest` passes; the service is tested without the file system.
- Errors — a message on stderr and a code `≠ 0`, no traceback.
- `notes list --json | python -m json.tool` works (a clean stdout).
- `.venv/`, `__pycache__/`, `dist/` are not in the repository.

## Hints

<details><summary>Stuck on stage 3</summary>

Write to a temporary file next to it and replace the main one with `os.replace`: an interrupted write will not corrupt the data ([11 · Files](../../modules/11-files-and-io/overview.en.md)). Corrupt JSON is a `json.JSONDecodeError`: turn it into a clear application error ([06 · Exceptions](../../modules/06-exceptions-and-context-managers/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
