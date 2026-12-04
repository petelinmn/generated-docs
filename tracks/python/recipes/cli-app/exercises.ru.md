---
title: "Упражнения: CLI-приложение"
lang: ru
track: python
kind: recipe
doc: exercises
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# Упражнения: CLI-приложение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Команда `count`

**Задача:** добавьте команду `count`, выводящую число заметок; проверьте через `CliRunner`.

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

`len(load())`.

</details>

<details><summary>Решение</summary>

```python
import json
import os
from pathlib import Path

import typer
from typer.testing import CliRunner

app = typer.Typer()


def load() -> list[dict]:
    path = Path(os.environ["NOTES_FILE"])
    return json.loads(path.read_text()) if path.exists() else []


@app.command()
def count() -> None:
    """Print the number of notes."""
    typer.echo(len(load()))


@app.command()
def noop() -> None:
    """Keeps the app a group, so `count` stays a subcommand."""


Path("n.json").write_text(json.dumps([{"id": 1}, {"id": 2}]))
os.environ["NOTES_FILE"] = "n.json"
print(CliRunner().invoke(app, ["count"]).output.strip())
```

```text
2
```

</details>

## 2. 🟡 Ошибка в stderr

**Задача:** команда `show ID` печатает заметку в stdout, а если её нет — сообщение в stderr и код 1. Проверьте оба случая; в `CliRunner` разделите потоки (`CliRunner()` в Typer 0.29 отдаёт `result.stdout` и `result.stderr`).

**Ожидаемый результат:** `0 milk` и `1 no note #9`.

<details><summary>Подсказка</summary>

`typer.echo(..., err=True)`, `typer.Exit(code=1)`.

</details>

<details><summary>Решение</summary>

```python
import typer
from typer.testing import CliRunner

NOTES = {1: "milk"}
app = typer.Typer()


@app.command()
def show(id: int) -> None:
    if id not in NOTES:
        typer.echo(f"no note #{id}", err=True)
        raise typer.Exit(code=1)
    typer.echo(NOTES[id])


@app.command()
def noop() -> None:
    """Keeps `show` a subcommand."""


runner = CliRunner()
ok = runner.invoke(app, ["show", "1"])
print(ok.exit_code, ok.stdout.strip())
bad = runner.invoke(app, ["show", "9"])
print(bad.exit_code, bad.stderr.strip(), repr(bad.stdout))
```

```text
0 milk
1 no note #9 ''
```

</details>

## 3. 🔴 Фильтр с форматами

**Задача:** команда `list --format [table|json|ids]`: формат — `Enum`, по умолчанию `table`; `ids` печатает только номера через пробел. Проверьте три формата и ошибку для неверного (код 2).

**Ожидаемый результат:** Три вывода и `2`.

<details><summary>Подсказка</summary>

`class Fmt(str, Enum)`; для таблицы — `rich.Table` с `Console(width=30)`.

</details>

<details><summary>Решение</summary>

```python
import json
from enum import Enum

import typer
from rich.console import Console
from rich.table import Table
from typer.testing import CliRunner

NOTES = [{"id": 1, "text": "milk"}, {"id": 2, "text": "docs"}]


class Fmt(str, Enum):
    table = "table"
    json = "json"
    ids = "ids"


app = typer.Typer()


@app.command("list")
def list_(format: Fmt = Fmt.table) -> None:
    if format is Fmt.json:
        typer.echo(json.dumps(NOTES))
    elif format is Fmt.ids:
        typer.echo(" ".join(str(n["id"]) for n in NOTES))
    else:
        table = Table("ID", "Text")
        for n in NOTES:
            table.add_row(str(n["id"]), n["text"])
        Console(width=30).print(table)


@app.command()
def noop() -> None:
    """Keeps `list` a subcommand."""


runner = CliRunner()
for args in (["list"], ["list", "--format", "json"], ["list", "--format", "ids"]):
    print(runner.invoke(app, args).output.rstrip())
print(runner.invoke(app, ["list", "--format", "xml"]).exit_code)
```

```text
┌────┬──────┐
│ ID │ Text │
├────┼──────┤
│ 1  │ milk │
│ 2  │ docs │
└────┴──────┘
[{"id": 1, "text": "milk"}, {"id": 2, "text": "docs"}]
1 2
2
```

</details>
