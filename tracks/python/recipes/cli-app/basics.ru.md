---
title: "CLI-приложение: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-24
---

# CLI-приложение: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [библиотека Typer](../../libraries/typer/overview.ru.md), [библиотека Rich](../../libraries/rich/overview.ru.md), [модуль 11 · Файлы](../../modules/11-files-and-io/basics.ru.md) · **Время:** ~30 мин.

## О чём этот рецепт

Скрипт, которым пользуется только автор, можно писать как угодно. Утилиту, которую запускают коллеги, скрипты автоматизации и CI, приходится проектировать: у неё есть команды, справка, коды возврата, понятные ошибки и тесты. Рецепт собирает такую утилиту из двух библиотек трека: Typer отвечает за разбор команд, Rich — за вывод.

К концу рецепта читатель умеет:

- построить приложение с несколькими командами и справкой;
- выводить результат для человека (таблица) и для программы (`--json`);
- сообщать об ошибках в `stderr` и завершаться с кодом возврата;
- проверять утилиту автоматическими тестами без касания реальных данных.

## Как устроена утилита

Аналогия: стойка регистрации. Посетитель называет команду («добавить», «отметить», «показать»), стойка принимает аргументы, выполняет действие над общим журналом и отвечает: человеку — оформленной таблицей, другой программе — строкой JSON. При ошибке стойка отказывает с понятным текстом и особым сигналом (код возврата).

```mermaid
flowchart LR
    A["Командная строка"] --> B["Typer: команда и аргументы"]
    B --> C["Логика: load / save"]
    C --> D[("notes.json")]
    B --> E{"Формат вывода"}
    E -->|по умолчанию| F["Rich: таблица в stdout"]
    E -->|--json| G["JSON в stdout"]
    B -->|ошибка| H["Сообщение в stderr + код 1"]
```

Новые термины:

- **Команда** — именованное действие приложения (`add`, `done`, `list`).
- **Код возврата** — число, с которым процесс завершается: `0` успех, `1` ошибка выполнения, `2` неверный вызов.
- **stdout и stderr** — поток результата и поток сообщений об ошибках; их разделяют, чтобы результат можно было передать дальше по конвейеру.
- **Машиночитаемый вывод** — формат (обычно JSON), который разбирает другая программа.

Примеры запускались на Python 3.15.2, Typer 0.29, Rich 15.0 (вывод без цвета, ширина 80).

## Задача

Менеджер заметок для терминала: `add` добавляет заметку, `list` показывает таблицу. Данные хранятся в `notes.json`.

## Минимальное решение

`notes.py`:

```python
import json
from pathlib import Path

import typer
from rich.console import Console
from rich.table import Table

app = typer.Typer(help="A tiny notes manager.", no_args_is_help=True)
console = Console()
STORE = Path("notes.json")


def load() -> list[dict]:
    return json.loads(STORE.read_text()) if STORE.exists() else []


@app.command()
def add(text: str) -> None:
    """Add a note."""
    items = load()
    items.append({"id": len(items) + 1, "text": text, "done": False})
    STORE.write_text(json.dumps(items))
    console.print(f"added [bold]#{len(items)}[/]")


@app.command("list")
def list_() -> None:
    """List notes."""
    table = Table("ID", "Done", "Text")
    for n in load():
        table.add_row(str(n["id"]), "x" if n["done"] else "", n["text"])
    console.print(table)


if __name__ == "__main__":
    app()
```

```console
$ python notes.py add "buy milk"
added #1
$ python notes.py add "write docs"
added #2
$ python notes.py list
┌────┬──────┬────────────┐
│ ID │ Done │ Text       │
├────┼──────┼────────────┤
│ 1  │      │ buy milk   │
│ 2  │      │ write docs │
└────┴──────┴────────────┘
$ python notes.py
                                                                               
 Usage: notes.py [OPTIONS] COMMAND [ARGS]...                                   
                                                                               
 A tiny notes manager.                                                         
                                                                               
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --install-completion        <bool>  Install completion for the current      │
│                                     shell.                                  │
│ --show-completion           <bool>  Show completion for the current shell,  │
│                                     to copy it or customize the             │
│                                     installation.                           │
│ --help                      <bool>  Show this message and exit.             │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Commands ──────────────────────────────────────────────────────────────────┐
│ add   Add a note.                                                           │
│ list  List notes.                                                           │
└─────────────────────────────────────────────────────────────────────────────┘
(exit code 2)
```

- `typer.Typer(no_args_is_help=True)` — без аргументов выводится справка (последний вызов); код выхода при этом 2, как у любой ошибки использования.
- Функция `add` — команда; `text: str` без значения по умолчанию становится обязательным аргументом.
- `@app.command("list")` задаёт имя команды `list`, функция называется `list_`, чтобы не затенять встроенный `list`.
- `Table` и `console.print` дают аккуратный вывод.

## Что здесь ещё нет

Единственный файл и жёстко заданный путь к данным. Нет установки как команды, тестов, версии, `--json`, обработки ошибок («заметки нет») и разделения stdout/stderr — это [уровень 2](advanced.ru.md).

## Ошибки новичка

- Печатать результат и ошибки одним `print`: `notes list | grep` захватит и сообщения об ошибках.
- Хранить путь к данным в коде: тесты начнут портить настоящие данные.
- Называть функцию `list`: затеняется встроенный `list`.
- Нет `if __name__ == "__main__"`: файл при импорте запускает приложение.

## Сценарий: заметки с завершением задач и JSON

Минимальная версия умеет только добавлять и показывать. Расширим её: команда `done` отмечает заметку выполненной, `list --json` выводит данные для программ, ошибка «нет такой заметки» идёт в `stderr` с кодом `1`, а путь к файлу берётся из переменной окружения `NOTES_FILE` — так тесты не трогают настоящие данные.

`notes.py`:

```python
import json
import os
from pathlib import Path
from typing import Annotated

import typer
from rich.console import Console
from rich.table import Table

app = typer.Typer(help="A tiny notes manager.", no_args_is_help=True)
console = Console()
err = Console(stderr=True)


def store() -> Path:
    # path comes from the environment so tests never touch real data
    return Path(os.environ.get("NOTES_FILE", "notes.json"))


def load() -> list[dict]:
    p = store()
    return json.loads(p.read_text()) if p.exists() else []


def save(items: list[dict]) -> None:
    store().write_text(json.dumps(items))


@app.command()
def add(text: str) -> None:
    """Add a note."""
    items = load()
    items.append({"id": len(items) + 1, "text": text, "done": False})
    save(items)
    console.print(f"added [bold]#{len(items)}[/]")


@app.command()
def done(note_id: int) -> None:
    """Mark a note as done."""
    items = load()
    for n in items:
        if n["id"] == note_id:
            n["done"] = True
            save(items)
            console.print(f"done #{note_id}")
            return
    err.print(f"error: no note #{note_id}")
    raise typer.Exit(code=1)


@app.command("list")
def list_(as_json: Annotated[bool, typer.Option("--json", help="Machine-readable output")] = False) -> None:
    """List notes."""
    items = load()
    if as_json:
        typer.echo(json.dumps(items))
        return
    table = Table("ID", "Done", "Text")
    for n in items:
        table.add_row(str(n["id"]), "x" if n["done"] else "", n["text"])
    console.print(table)


if __name__ == "__main__":
    app()
```

Прогон через `CliRunner` (вывод без цвета):

```text
$ notes add buy milk -> 0
added #1
$ notes add write docs -> 0
added #2
$ notes done 1 -> 0
done #1
$ notes list -> 0
┌────┬──────┬────────────┐
│ ID │ Done │ Text       │
├────┼──────┼────────────┤
│ 1  │ x    │ buy milk   │
│ 2  │      │ write docs │
└────┴──────┴────────────┘
$ notes list --json -> 0
[{"id": 1, "text": "buy milk", "done": true}, {"id": 2, "text": "write docs", "done": false}]
$ notes done 9 -> 1
error: no note #9
```

Тесты, `test_notes.py`:

```python
import json

import pytest
from typer.testing import CliRunner

from notes import app

runner = CliRunner()


@pytest.fixture(autouse=True)
def isolated(tmp_path, monkeypatch):
    monkeypatch.setenv("NOTES_FILE", str(tmp_path / "notes.json"))


def test_add_and_list_json():
    runner.invoke(app, ["add", "buy milk"])
    runner.invoke(app, ["add", "write docs"])
    result = runner.invoke(app, ["list", "--json"])
    assert result.exit_code == 0
    assert [n["text"] for n in json.loads(result.output)] == ["buy milk", "write docs"]


def test_done_marks_note():
    runner.invoke(app, ["add", "buy milk"])
    assert runner.invoke(app, ["done", "1"]).exit_code == 0
    assert json.loads(runner.invoke(app, ["list", "--json"]).output)[0]["done"] is True


def test_done_unknown_note_fails():
    result = runner.invoke(app, ["done", "42"])
    assert result.exit_code == 1
    assert "no note #42" in result.output
```

Результат запуска `pytest -q`: `3 passed`.

### Разбор

- Команда `done` ищет заметку; найденную отмечает и сохраняет, а при отсутствии пишет в `stderr` и завершается кодом `1` (`raise typer.Exit(code=1)`). Последняя строка прогона показывает `error: no note #9` и код `1`.
- `list` по умолчанию рисует таблицу Rich для человека; с `--json` выводит одну строку JSON через `typer.echo` — без рамок и цвета, чтобы её мог разобрать `jq` или другая программа.
- Две консоли `Console()` и `Console(stderr=True)` разделяют потоки: результат идёт в `stdout`, ошибки — в `stderr`, и `notes list --json | jq` не получит сообщений об ошибках.
- Функция `store()` читает путь из окружения при каждом вызове. Тест с фикстурой `monkeypatch.setenv("NOTES_FILE", ...)` направляет данные во временную папку, поэтому три теста независимы и не портят реальный `notes.json`.
- `autouse=True` у фикстуры применяет изоляцию ко всем тестам файла автоматически: забыть её невозможно.
- Тест «заметки нет» проверяет и код возврата, и текст ошибки: это контракт утилиты для скриптов.

## Для людей и для программ

У утилиты два типа пользователей с противоположными требованиями. Человеку нужны таблицы, цвет, подсказки. Программе нужен стабильный формат без украшений и надёжные коды возврата. Поэтому сразу закладывают оба режима: оформленный вывод по умолчанию и флаг `--json` для автоматизации. Формат JSON после выпуска считают контрактом: переименование полей ломает чужие скрипты так же, как изменение API ломает клиентов.

Коды возврата: `0` — успех, `1` — ошибка выполнения (нет заметки), `2` — неверный вызов (Typer возвращает его сам при неверном типе аргумента или отсутствии обязательного). Проверка: `done abc` даёт код `2` и сообщение `Invalid value for 'note_id'`, `done` без аргумента — код `2` и `Missing argument 'note_id'`, а вызов без команды (из-за `no_args_is_help=True`) показывает справку тоже с кодом `2`.

Хранение в JSON-файле годится для учебной утилиты: оно просто и читаемо. Ограничения нужно знать: два одновременных запуска могут затереть друг друга (чтение, изменение, запись не атомарны), а файл целиком читается в память. Для серьёзных данных используют базу ([модуль 20](../../modules/20-databases/basics.ru.md)), а запись файла делают атомарной ([модуль 11](../../modules/11-files-and-io/basics.ru.md)).

## Куда расти дальше

Минимальная утилита — стартовая точка, и у неё есть естественный путь развития. Первое — установка как команды: пакет с точкой входа ([модуль 16](../../modules/16-packaging/basics.ru.md)) позволяет вызывать `notes add ...` из любого каталога без `python notes.py`. Второе — вынесение логики в отдельный модуль без Typer и Rich: функции `add_note`, `mark_done` принимают и возвращают обычные данные, а команды лишь связывают их с командной строкой. Тогда логика тестируется без `CliRunner`, а смена интерфейса (например, добавление веб-API) не требует переписывания.

Третье — внимание к совместимости. Когда у утилиты появляются пользователи, имена команд, флаги и формат `--json` перестают быть деталью реализации. Переименование флага без периода предупреждения ломает чужие скрипты, поэтому старое имя оставляют работающим и помечают устаревшим. Четвёртое — версия: флаг `--version` помогает при разборе обращений («какая у вас версия?») и берётся из метаданных пакета, а не из ещё одной константы в коде.

Наконец, документация. Справка `--help` строится из docstring и `help=`, поэтому описание команд пишут сразу при создании функции. Добавьте в описание пример вызова: часто он объясняет назначение быстрее абзаца текста. Обновлять справку и README вручную по отдельности не нужно: единственный источник — код.

Проверяя утилиту, полезно мысленно пройти сценарий нового пользователя: что он увидит, набрав только имя команды, как узнает о доступных действиях, что произойдёт при опечатке в аргументе. Если на каждый из этих вопросов утилита отвечает понятным сообщением и правильным кодом возврата, она готова к использованию другими людьми.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| утилита для коллег и автоматизации | Typer + тесты `CliRunner` | команды, справка, проверка типов |
| разовый скрипт для себя | `sys.argv`, `argparse` | без зависимостей |
| оформленный вывод для человека | Rich | таблицы, цвет |
| результат для других программ | `--json` или построчный текст | стабильный формат |
| данные растут, нужны запросы | база ([модуль 20](../../modules/20-databases/basics.ru.md)) | JSON-файл не масштабируется |
| утилита как сервис по сети | [FastAPI](../../modules/19-web-fastapi/basics.ru.md) | сетевой интерфейс |

## Попробуйте сами

1. Выполните `done abc`. Какой код возврата и какое сообщение?
2. Что произойдёт, если вызвать `done` без аргумента?
3. Уберите фикстуру `isolated`. Что будет с тестами?
4. Как сделать так, чтобы `list --json` на пустом файле выводил `[]`?

<details>
<summary>Ответы</summary>

1. Код `2`, сообщение `Invalid value for 'note_id': Input should be a valid integer…`: функция `done` не вызывается.
2. Код `2` и `Missing argument 'note_id'.`
3. Тесты начнут читать и писать общий `notes.json` в текущей папке: заметки из одного теста попадут в другой, а второй запуск набора увидит данные первого. Изоляция обязательна.
4. Ничего менять не нужно: `load()` возвращает пустой список, если файла нет, и `json.dumps([])` даёт `[]`.

</details>

## Итоги

- Приложение собирается из команд Typer; Rich отвечает за оформление вывода для человека.
- Для программ нужен отдельный формат (`--json`), а для сценариев — коды возврата: `0` успех, `1` ошибка, `2` неверный вызов.
- Ошибки идут в `stderr`, результат — в `stdout`.
- Путь к данным берут из окружения, чтобы тесты работали во временной папке.
- Утилиту проверяют `CliRunner` и pytest: код возврата и текст вывода — часть контракта.

**Дальше:** [производственный уровень](advanced.ru.md) добавляет установку утилиты как команды, версию и обработку ошибок.

## Связанные материалы

- [Production](advanced.ru.md)
- [Typer](../../libraries/typer/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)

## Источники

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: Commands](https://typer.tiangolo.com/tutorial/commands/)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
