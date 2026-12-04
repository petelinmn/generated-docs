---
title: "A CLI application: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# A CLI application: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2, Typer 0.29, Rich 15.0.

## Scale: many commands

When there are many commands, they are grouped into sub-applications: `app.add_typer(notes_app, name="notes")` and `app.add_typer(config_app, name="config")`; each group lives in its own module, and shared options (`--verbose`, `--config`) — in `@app.callback()`, passed through `ctx.obj` (see [Typer: subcommands and context](../../libraries/typer/advanced.en.md)). Plug-ins are loaded through entry points (`entry_points(group="notes.plugins")` from `importlib.metadata`).

## Edges and gotchas

- **Startup time.** Every call (even `--help`) runs the top-level imports. Import heavy libraries (pandas, torch) inside the command: startup gets several times faster. Measure with `python -X importtime`.
- **Encoding on Windows.** Output to a file or a pipe uses the system encoding; for Unicode output set `PYTHONUTF8=1` or `sys.stdout.reconfigure(encoding="utf-8")`.
- **Color in CI and pipes.** Rich and Typer turn color off outside a terminal themselves; `NO_COLOR` forces it off, `FORCE_COLOR` turns it on.
- **Concurrent runs.** Two `notes add` processes at once will overwrite each other's file; for shared data use file locking or a database (SQLite).
- **Signals.** `Ctrl+C` in Typer becomes `Abort` (code 1); long operations must clean up (`try`/`finally`).
- **An unstable `--json`.** Renaming fields breaks scripts; version it or only add fields.
- **`pipx` and dependencies.** The application is installed into an isolated environment; take data paths from the environment or user directories (`platformdirs`), not from the install directory.

## Completion and distribution

Typer adds `--install-completion` and `--show-completion` for bash, zsh, fish and PowerShell. Distribution: a package on PyPI and `pipx install notes-cli` / `uv tool install notes-cli`; for users without Python — a single executable (PyInstaller, shiv, zipapp), but it is heavy and platform-dependent.

## Startup time

Measure, do not guess: `python -X importtime -m notes_cli.main --help 2> imports.txt` shows how much each import costs. For a CLI with dozens of commands, lazy loading of subcommands is used.

## Alternatives

- **argparse**: the standard library, zero dependencies.
- **Click**: decorators, a big plug-in ecosystem.
- **cyclopts**, **python-fire**, **docopt-ng**: other approaches to describing the interface.
- **Textual**: when you need a full-screen interface rather than commands.

## Interview questions

<details><summary>1. Why is a CLI built as a package with an entry point rather than a script?</summary>

The `[project.scripts]` entry point creates a real command (`notes`) that works from any folder in any environment; it is installed with `pipx`/`uv tool install`.

→ [advanced](advanced.en.md#package-and-entry-point)

</details>

<details><summary>2. What goes to stdout and what to stderr?</summary>

The program's result (data, JSON) — stdout; error messages, warnings, progress — stderr. Then `notes list --json | jq` does not break.

→ [advanced](advanced.en.md#stdout-and-stderr)

</details>

<details><summary>3. Which exit codes to use?</summary>

0 — success, 1 — an application error, 2 — wrong usage (as Typer does); for different errors you can introduce your own codes and describe them in the help.

→ [advanced](advanced.en.md#exit-codes)

</details>

<details><summary>4. How do you make the output suitable for both people and scripts?</summary>

A table for humans by default, `--json` for machines; color is turned off outside a terminal and by `NO_COLOR`.

→ [advanced](advanced.en.md#json-mode)

</details>

<details><summary>5. How do you test commands?</summary>

`CliRunner().invoke(app, [...])`; settings (the file path) through environment variables and `monkeypatch`, not global paths.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>6. How do you implement `--version`?</summary>

An option with a `callback` and `is_eager=True` that takes the version from `__version__` or `importlib.metadata.version`.

→ [advanced](advanced.en.md#package-and-entry-point)

</details>

<details><summary>7. Why does a CLI start slowly and what to do?</summary>

Top-level imports (heavy libraries) run on any call, even `--help`. Move heavy imports inside the commands.

→ [expert](expert.en.md#startup-time)

</details>

<details><summary>8. How do you provide shell completion?</summary>

Typer: `--install-completion`/`--show-completion`; for your own values — `autocompletion=` on the parameter.

→ [expert](expert.en.md#completion-and-distribution)

</details>

<details><summary>9. How do you distribute a CLI?</summary>

Publish the package and install it with `pipx install`/`uv tool install`; or build a single executable (PyInstaller, shiv) for environments without Python.

→ [expert](expert.en.md#completion-and-distribution)

</details>

<details><summary>10. When is argparse better than Typer?</summary>

When dependencies are not allowed (the standard library), the script is small, or fully predictable parsing without a Pydantic/Rich dependency is needed.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Production](advanced.en.md)
- [Typer](../../libraries/typer/overview.en.md) · [Rich](../../libraries/rich/overview.en.md)
- [18 · Performance](../../modules/18-performance/overview.en.md)

## Sources

- [Typer: SubCommands](https://typer.tiangolo.com/tutorial/subcommands/)
- [Typer: CLI Option autocompletion](https://typer.tiangolo.com/tutorial/options-autocompletion/)
- [Python: -X importtime](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
- [Python Packaging: entry points for plugins](https://packaging.python.org/en/latest/guides/creating-and-discovering-plugins/)
- [platformdirs](https://platformdirs.readthedocs.io/en/latest/)
