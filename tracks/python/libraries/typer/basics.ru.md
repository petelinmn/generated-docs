---
title: "Typer: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-24
---

# Typer: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Аннотации типов](../../modules/09-type-hints/basics.ru.md), [11 · Файлы и ввод-вывод](../../modules/11-files-and-io/basics.ru.md) · **Время:** ~1,5 ч

## О чём эта библиотека

Скрипт, которому нужны параметры, обычно начинается с разбора `sys.argv`: проверить число аргументов, преобразовать строки в числа, вывести подсказку. Стандартный `argparse` справляется, но требует много служебного кода. Typer строит интерфейс командной строки по сигнатуре функции: аргументы, типы и значения по умолчанию превращаются в параметры, проверки и справку `--help`. Это та же идея, что в [FastAPI](../../modules/19-web-fastapi/basics.ru.md): типы вместо ручного разбора.

К концу материала читатель умеет:

- превратить функцию в команду с аргументами, опциями и флагами;
- собрать приложение из нескольких подкоманд;
- завершать программу с кодом возврата и писать ошибки в stderr;
- проверять команды тестовым запуском без терминала.

## Как устроен интерфейс командной строки

Аналогия: окно обслуживания с формой. Посетитель называет, что нужно (команда), и заполняет поля формы (аргументы и опции). Сотрудник сверяет поля и отказывает с пояснением, если что-то не так. Typer — этот сотрудник: форму он составляет из аннотаций функции.

```mermaid
flowchart LR
    A["Строка: orders add ann 12.5"] --> B["Typer: найти команду add"]
    B --> C["Преобразовать и проверить аргументы по типам"]
    C -->|ошибка| D["Сообщение и код 2"]
    C -->|успех| E["Вызвать функцию add"]
    E --> F["Код возврата 0"]
```

Новые термины:

- **Аргумент** — обязательное значение по позиции: `orders add ann 12.5`.
- **Опция** — именованный необязательный параметр: `--customer ann`.
- **Флаг** — опция-переключатель без значения: `--yes`.
- **Подкоманда** — отдельное действие внутри одной программы: `add`, `list`, `cancel`, как у `git commit`.
- **Код возврата (exit code)** — число, с которым завершается программа: `0` успех, остальное ошибка; по нему скрипты и CI узнают результат.
- **stdout и stderr** — два потока вывода: результат и сообщения об ошибках.

Установка: `pip install typer`. Примеры запускались на Python 3.15.2, Typer 0.29; вывод — без цвета (`NO_COLOR=1`), ширина терминала 80.

## Первая команда

`app.py`:

```python
import typer


def main(name: str, count: int = 1, shout: bool = False) -> None:
    """Greet NAME several times."""
    for _ in range(count):
        text = f"Hello, {name}!"
        typer.echo(text.upper() if shout else text)


if __name__ == "__main__":
    typer.run(main)
```

```console
$ python app.py Ann
Hello, Ann!
$ python app.py Ann --count 2 --shout
HELLO, ANN!
HELLO, ANN!
$ python app.py --help
                                                                               
 Usage: app.py [OPTIONS] {name}                                                
                                                                               
 Greet NAME several times.                                                     
                                                                               
┌─ Arguments ─────────────────────────────────────────────────────────────────┐
│ *    name      <str>  [required]                                            │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --count                  <int>   [default: 1]                               │
│ --shout    --no-shout    <bool>  [default: no-shout]                        │
│ --help                   <bool>  Show this message and exit.                │
└─────────────────────────────────────────────────────────────────────────────┘
$ python app.py Ann --count two
Usage: app.py [OPTIONS] {name}
Try 'app.py --help' for help.
┌─ Error ─────────────────────────────────────────────────────────────────────┐
│ Invalid value for '--count': Input should be a valid integer, unable to     │
│ parse string as an integer                                                  │
└─────────────────────────────────────────────────────────────────────────────┘
```

- `name: str` без значения по умолчанию — обязательный позиционный **аргумент**.
- `count: int = 1` — **опция** `--count` с проверкой типа.
- `shout: bool = False` — флаг `--shout/--no-shout`.
- Docstring стал описанием в `--help`; неверный тип — понятная ошибка и код выхода 2.

## Коды выхода и ошибки

`app.py`:

```python
from pathlib import Path

import typer


def main(path: Path) -> None:
    if not path.exists():
        typer.echo(f"error: {path} not found", err=True)
        raise typer.Exit(code=2)
    typer.echo(f"{path.name}: {len(path.read_text().splitlines())} lines")


if __name__ == "__main__":
    typer.run(main)
```

`notes.txt`:

```text
a
b
c
```

```console
$ python app.py notes.txt
notes.txt: 3 lines
$ python app.py missing.txt
error: missing.txt not found
```

`typer.echo(..., err=True)` пишет в stderr; `raise typer.Exit(code=2)` завершает программу с кодом. Коды выхода важны для скриптов и CI: 0 — успех, не 0 — ошибка.

## Частые ошибки

- `print` вместо `typer.echo` — работает, но `echo` корректно обрабатывает кодировки и stderr.
- `sys.exit` внутри команды вместо `typer.Exit` — мешает тестам.
- Логика прямо в функции команды — выносите её в обычные функции и вызывайте из команды.

## Сценарий: утилита учёта заказов

Утилита `orders` хранит заказы в JSON-файле и имеет три подкоманды: `add` (добавить), `list` (показать, с фильтром) и `cancel` (отменить с подтверждением). Файл `orders.py`:

```python
import json
from pathlib import Path
from typing import Annotated

import typer

app = typer.Typer(help="Manage orders stored in a JSON file.")
DB = Path("orders.json")


def load() -> list[dict]:
    return json.loads(DB.read_text()) if DB.exists() else []


@app.command()
def add(customer: str, total: Annotated[float, typer.Argument(min=0.01)]) -> None:
    """Add an order for CUSTOMER with the given TOTAL."""
    orders = load()
    orders.append({"id": len(orders) + 1, "customer": customer, "total": total})
    DB.write_text(json.dumps(orders))
    typer.echo(f"added order {len(orders)}")


@app.command("list")
def list_orders(customer: Annotated[str | None, typer.Option(help="Filter by customer")] = None) -> None:
    """Show orders."""
    for o in load():
        if customer is None or o["customer"] == customer:
            typer.echo(f"{o['id']:>3}  {o['customer']:<6} {o['total']:>8.2f}")


@app.command()
def cancel(order_id: int, yes: Annotated[bool, typer.Option("--yes", help="Do not ask")] = False) -> None:
    """Cancel order ORDER_ID."""
    if not yes:
        typer.confirm(f"Cancel order {order_id}?", abort=True)
    orders = [o for o in load() if o["id"] != order_id]
    DB.write_text(json.dumps(orders))
    typer.echo(f"cancelled {order_id}")


if __name__ == "__main__":
    app()
```

Чтобы проверять команды без терминала, используют `CliRunner`: он вызывает приложение в процессе и возвращает код возврата и вывод. Файл `run.py`:

```python
import os
os.environ["NO_COLOR"] = "1"
from typer.testing import CliRunner
from orders import app
r = CliRunner()
def show(args, **kw):
    res = r.invoke(app, args, **kw)
    print("$ orders", " ".join(args), "->", res.exit_code)
    print(res.output.rstrip())
import pathlib; pathlib.Path("orders.json").unlink(missing_ok=True)
show(["add", "ann", "12.5"])
show(["add", "bob", "3"])
show(["add", "ann", "0"])
show(["list"])
show(["list", "--customer", "ann"])
show(["cancel", "1"], input="n\n")
show(["cancel", "1", "--yes"])
show(["list"])
```

Вывод (`root` — имя программы, которое подставляет `CliRunner`):

```text
$ orders add ann 12.5 -> 0
added order 1
$ orders add bob 3 -> 0
added order 2
$ orders add ann 0 -> 2
Usage: root add [OPTIONS] {customer} {total}
Try 'root add --help' for help.
┌─ Error ─────────────────────────────────────────────────────────────────────┐
│ Invalid value for 'total': Input should be greater than or equal to 0.01    │
└─────────────────────────────────────────────────────────────────────────────┘
$ orders list -> 0
  1  ann       12.50
  2  bob        3.00
$ orders list --customer ann -> 0
  1  ann       12.50
$ orders cancel 1 -> 1
Cancel order 1? [y/N]: n
Aborted.
$ orders cancel 1 --yes -> 0
cancelled 1
$ orders list -> 0
  2  bob        3.00
```

### Разбор

- `Typer()` собирает приложение; каждая функция с `@app.command()` становится подкомандой. Имя берётся из имени функции, а `@app.command("list")` задаёт другое (функцию нельзя назвать `list` без затенения встроенного имени).
- `add ann 12.5` завершилась кодом `0`. Строка `"12.5"` превратилась в `float`: преобразование выполнил Typer по аннотации.
- `add ann 0` нарушила `min=0.01`: код `2`, сообщение об ошибке с указанием параметра, а функция `add` не вызывалась, и файл не изменился.
- `list --customer ann` показал одну запись: параметр `customer` с `| None` — необязательная опция, фильтр применяется при её наличии.
- `cancel 1` без `--yes` спросил подтверждение; ответ `n` дал `Aborted.` и код `1` (`typer.confirm(..., abort=True)`). С `--yes` вопроса нет, заказ удалён.
- Последний `list` подтверждает результат: остался только заказ `2`.

## Как проектировать командную строку

Команда — это тонкая оболочка над обычными функциями. В сценарии `load()` и запись в файл можно вынести в отдельный модуль, который ничего не знает о командной строке: тогда его проверяют обычными тестами, а Typer остаётся слоем разбора аргументов. Это то же разделение, что между обработчиком запроса и бизнес-логикой в веб-сервисе.

Выбор между аргументом и опцией определяется смыслом. То, без чего команда не имеет смысла (кому добавить заказ, какой номер отменить), делают аргументом. То, что уточняет поведение (фильтр, подтверждение, формат), — опцией со значением по умолчанию. Опасные действия защищают подтверждением и флагом `--yes` для автоматических запусков: так команду можно безопасно вызывать вручную и без человека, из скрипта.

Коды возврата — часть интерфейса. Успех — `0`, ошибки использования — `2` (так делает сам Typer), прочие сбои — другие ненулевые коды через `raise typer.Exit(code=...)`. Сообщения об ошибках пишут в `stderr` (`typer.echo(..., err=True)`), чтобы конвейер `orders list | sort` не смешивал результат с диагностикой. Красивое оформление таблиц и цвет даёт библиотека [Rich](../rich/overview.ru.md); Typer использует её для вывода справки и ошибок, если она установлена.

## Тестирование и сопровождение

Утилита живёт дольше, чем кажется при написании: её вызывают из скриптов, расписаний и конвейеров CI, поэтому изменение формата вывода или кода возврата ломает чужие процессы. Поэтому интерфейс командной строки считают публичным контрактом: имена команд, опций и коды возврата меняют осознанно. `CliRunner` из сценария позволяет зафиксировать этот контракт тестами: проверяется и код возврата, и текст вывода, а файловую систему изолируют временной папкой (`tmp_path` из pytest, [модуль 12](../../modules/12-testing-pytest/basics.ru.md)).

Справка `--help` тоже документация, и она всегда актуальна, потому что строится из кода. Поэтому описание команды пишут в docstring, а описание опций — в `help=`; отдельный файл с описанием параметров не нужен. Если у утилиты появляются десятки команд, их группируют во вложенные приложения (`app.add_typer(...)`), как `git remote add`.

Наконец, распространение. Утилиту оформляют как пакет с точкой входа (`[project.scripts]` в `pyproject.toml`, [модуль 16](../../modules/16-packaging/basics.ru.md)): после установки пользователь запускает `orders add ann 12.5`, а не `python orders.py ...`. Так команда доступна из любого каталога, а версия и зависимости описаны явно.

Типичный путь развития утилиты такой: сначала один скрипт с `typer.run(main)`, затем несколько команд в одном `Typer()`, потом вынос логики в отдельные модули и тесты, наконец — пакет с точкой входа. Переходить к следующему шагу стоит, когда предыдущий начинает мешать: у скрипта появилась вторая задача, у команды — логика, которую нужно проверить, у утилиты — пользователи на других машинах.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| утилита с командами и типизированными параметрами | Typer | параметры из аннотаций, справка бесплатно |
| одноразовый скрипт с одним-двумя параметрами | `sys.argv` или `argparse` | без зависимостей |
| библиотека-основа Typer | Click | больше контроля, но больше кода |
| конфигурация из файла и окружения | [pydantic](../pydantic/overview.ru.md) settings | не параметры командной строки |
| интерактивный полноэкранный интерфейс | Textual | отдельная библиотека |
| сервис, а не утилита | [FastAPI](../../modules/19-web-fastapi/basics.ru.md) | сетевой интерфейс вместо терминала |

Сравнение: в C# похожую роль играют `System.CommandLine` и Spectre.Console.Cli; в Go — `cobra`. Все они строят справку и разбор из описания команд, Typer отличается тем, что описание — это обычная сигнатура функции.

## Попробуйте сами

1. Выполните `orders --help`. Что в списке команд и откуда берутся их описания?
2. Выполните `orders add ann abc`. Каков код возврата?
3. Выполните несуществующую команду `orders remove`. Что вернётся?
4. Ответьте `y` на вопрос `cancel 5`. Что произойдёт, если заказа 5 нет?

<details>
<summary>Ответы</summary>

1. Список содержит `add`, `list`, `cancel`; описание каждой — первая строка docstring функции, а заголовок приложения — аргумент `help=` в `Typer(...)`. Справка также показывает служебные опции `--install-completion`, `--show-completion` и `--help`.
2. Код `2`: сообщение «Input should be a valid number…» — ввод не прошёл преобразование в `float`, функция не вызвана.
3. Код `2` и сообщение `No such command 'remove'.`
4. Ничего не сломается: код `0`, вывод `cancelled 5`. Функция не проверяет, существует ли заказ, — это пробел сценария, который стоило бы закрыть кодом возврата `1` и сообщением в `stderr`.

</details>

## Итоги

- Typer строит командную строку из сигнатуры функции: аргумент — параметр без значения по умолчанию, опция — с ним, флаг — `bool`.
- Типы и ограничения проверяются автоматически: при ошибке код `2` и понятное сообщение, функция не вызывается.
- Несколько команд собираются в `Typer()` декораторами `@app.command()`.
- Код возврата и `stderr` — часть интерфейса; опасные действия защищают подтверждением и флагом `--yes`.
- Команды проверяются `CliRunner` без терминала; логику выносят из команд в обычные функции.

**Дальше:** [продвинутый уровень](advanced.ru.md) разбирает вложенные группы команд, контекст и тесты; оформление вывода даёт [Rich](../rich/overview.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): подкоманды, контекст, тесты

## Источники

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: CLI Arguments](https://typer.tiangolo.com/tutorial/arguments/)
- [Typer: CLI Options](https://typer.tiangolo.com/tutorial/options/)
- [Typer: Terminating](https://typer.tiangolo.com/tutorial/terminating/)
