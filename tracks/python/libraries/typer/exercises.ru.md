---
title: "Упражнения: Typer"
lang: ru
track: python
kind: library
doc: exercises
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Typer

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Конвертер температур

**Задача:** команда `convert VALUE --to [c|f]` переводит градусы; `--to` — `Enum`, по умолчанию `c`; результат с 1 знаком.

**Ожидаемый результат:** `100.0 F -> 37.8 C`, `0.0 C -> 32.0 F`, код 2 для `--to k`.

<details><summary>Подсказка</summary>

`class Unit(str, Enum)`.

</details>

<details><summary>Решение</summary>

```python
from enum import Enum

import typer
from typer.testing import CliRunner


class Unit(str, Enum):
    c = "c"
    f = "f"


app = typer.Typer()


@app.command()
def convert(value: float, to: Unit = Unit.c) -> None:
    if to is Unit.c:
        typer.echo(f"{value} F -> {(value - 32) * 5 / 9:.1f} C")
    else:
        typer.echo(f"{value} C -> {value * 9 / 5 + 32:.1f} F")


r = CliRunner()
print(r.invoke(app, ["100"]).output.strip())
print(r.invoke(app, ["0", "--to", "f"]).output.strip())
print(r.invoke(app, ["0", "--to", "k"]).exit_code)
```

```text
100.0 F -> 37.8 C
0.0 C -> 32.0 F
2
```

</details>

## 2. 🟡 Утилита для файлов

**Задача:** приложение с подкомандами `stats FILE` (строки, слова) и `grep PATTERN FILE... [--ignore-case]`; несуществующий файл — ошибка Typer до вызова функции.

**Ожидаемый результат:** `2 lines, 5 words`, `a.txt:1: Hello world`, код 2.

<details><summary>Подсказка</summary>

`Annotated[Path, typer.Argument(exists=True, dir_okay=False)]`, `list[Path]`.

</details>

<details><summary>Решение</summary>

```python
from pathlib import Path
from typing import Annotated

import typer
from typer.testing import CliRunner

app = typer.Typer()
File = Annotated[Path, typer.Argument(exists=True, dir_okay=False)]


@app.command()
def stats(file: File) -> None:
    text = file.read_text()
    typer.echo(f"{len(text.splitlines())} lines, {len(text.split())} words")


@app.command()
def grep(pattern: str, files: Annotated[list[Path], typer.Argument(exists=True, dir_okay=False)],
         ignore_case: bool = False) -> None:
    needle = pattern.lower() if ignore_case else pattern
    for f in files:
        for i, line in enumerate(f.read_text().splitlines(), 1):
            if needle in (line.lower() if ignore_case else line):
                typer.echo(f"{f}:{i}: {line}")


Path("a.txt").write_text("Hello world\nbye for now\n")
r = CliRunner()
print(r.invoke(app, ["stats", "a.txt"]).output.strip())
print(r.invoke(app, ["grep", "hello", "a.txt", "--ignore-case"]).output.strip())
print(r.invoke(app, ["stats", "nope.txt"]).exit_code)
```

```text
2 lines, 5 words
a.txt:1: Hello world
2
```

</details>

## 3. 🔴 Конфигурация с подтверждением

**Задача:** группа `config` с подкомандами `set KEY VALUE` и `reset`; глобальная опция `--file` (по умолчанию `config.json`, переменная `APP_CONFIG`) через callback и `ctx.obj`; `reset` спрашивает подтверждение (`typer.confirm`), при отказе — `Abort`.

**Ожидаемый результат:** `{'theme': 'dark'}`, код 1 и файл на месте, затем `reset done`.

<details><summary>Подсказка</summary>

`app.add_typer(config_app, name="config")`; в тесте `input="n\n"` и `input="y\n"`.

</details>

<details><summary>Решение</summary>

```python
import json
from pathlib import Path
from typing import Annotated

import typer
from typer.testing import CliRunner

app = typer.Typer()
config_app = typer.Typer()
app.add_typer(config_app, name="config")


@app.callback()
def main(ctx: typer.Context,
         file: Annotated[Path, typer.Option(envvar="APP_CONFIG")] = Path("config.json")) -> None:
    ctx.obj = file


@config_app.command("set")
def set_(ctx: typer.Context, key: str, value: str) -> None:
    path: Path = ctx.obj
    data = json.loads(path.read_text()) if path.exists() else {}
    data[key] = value
    path.write_text(json.dumps(data))


@config_app.command()
def reset(ctx: typer.Context) -> None:
    if not typer.confirm("Delete the config?"):
        raise typer.Abort()
    ctx.obj.unlink(missing_ok=True)
    typer.echo("reset done")


r = CliRunner()
r.invoke(app, ["config", "set", "theme", "dark"])
print(json.loads(Path("config.json").read_text()))
print(r.invoke(app, ["config", "reset"], input="n\n").exit_code, Path("config.json").exists())
print(r.invoke(app, ["config", "reset"], input="y\n").output.strip().splitlines()[-1])
```

```text
{'theme': 'dark'}
1 True
reset done
```

</details>
