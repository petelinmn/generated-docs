---
title: "Rich: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-24
---

# Rich: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Окружение](../../modules/01-environment/basics.ru.md), [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~1 ч

## О чём эта библиотека

Скрипты и утилиты командной строки общаются с человеком через терминал. Обычный `print` выводит сплошной текст: важное не отличить от второстепенного, таблицу приходится выравнивать пробелами вручную, а длинная операция выглядит как зависшая. Rich решает это: цвета и стили, таблицы, панели, красивый вывод структур, индикаторы прогресса и подсветку журнала, при этом корректно работает и без терминала (вывод в файл, конвейер).

К концу материала читатель умеет:

- выводить стилизованный текст через разметку `[bold red]…[/]`;
- строить таблицы и панели;
- безопасно выводить данные, содержащие квадратные скобки;
- подключить Rich к `logging` и показывать прогресс.

## Как устроена библиотека

Аналогия: оформитель витрины. Содержимое (текст, данные) готово; оформитель решает, как его показать: рамка, цвет, колонки. Если «витрина» не поддерживает цвет (вывод в файл), оформитель молча упрощает оформление, а содержимое остаётся.

```mermaid
flowchart LR
    A["Данные: строки, словари, списки"] --> B["Console.print"]
    B --> C["Разметка и стили"]
    B --> D["Renderable: Table, Panel, Progress"]
    C --> E{"Терминал с цветом?"}
    D --> E
    E -->|да| F["Цветной вывод с рамками"]
    E -->|нет| G["Простой текст"]
```

Новые термины:

- **Консоль (`Console`)** — объект вывода: знает ширину терминала и возможности цвета.
- **Разметка (markup)** — теги в квадратных скобках внутри строки: `[bold]текст[/bold]`.
- **Renderable** — любой объект, который Rich умеет нарисовать: таблица, панель, дерево, текст со стилем.
- **Обработчик журнала (`RichHandler`)** — подключаемый к `logging` вывод с цветом по уровням.

Подробнее о журналах — в [рецепте настройки логирования](../../recipes/logging-setup/overview.ru.md).

Примеры запускались на Python 3.15.2, Rich 15.0 с выводом в файл на Windows: поэтому цвета нет, а рамки простые (`┌─┐`) — см. [подвох с рамками](expert.ru.md#рамки-на-windows). В терминале виден цвет и, например, жирная рамка заголовка таблицы.

## Установка

```console
uv add rich
```

## Console и разметка

```python
from rich.console import Console
from rich.table import Table

console = Console(width=40)
console.print("[bold red]Error:[/] file [i]a.txt[/i] not found")

table = Table(title="Services")
table.add_column("Name")
table.add_column("Port", justify="right")
table.add_column("Status")
table.add_row("api", "8000", "[green]up[/]")
table.add_row("worker", "-", "[red]down[/]")
console.print(table)
```

```text
Error: file a.txt not found
         Services
┌────────┬──────┬────────┐
│ Name   │ Port │ Status │
├────────┼──────┼────────┤
│ api    │ 8000 │ up     │
│ worker │    - │ down   │
└────────┴──────┴────────┘
```

- `Console(width=40)` — ширина задана явно, чтобы вывод был одинаковым; без неё Rich берёт ширину терминала.
- Разметка: `[bold red]…[/]` — открыть стиль и закрыть последний; `[i]…[/i]` — закрыть по имени. Стили: `bold`, `italic` (`i`), `underline`, цвета (`red`, `#ff8800`, `rgb(…)`), фон — `on white`.
- `Table`: `add_column` (выравнивание `justify`), `add_row`; в ячейках тоже работает разметка.

## Панели и разделители

```python
from rich.console import Console
from rich.panel import Panel

console = Console(width=40)
console.rule("Deploy")
console.print(Panel("All services are up", title="prod", expand=False))
console.print("a", "b", sep="-", end="!\n")
console.print("centered", justify="center")
```

```text
──────────────── Deploy ────────────────
┌─────── prod ────────┐
│ All services are up │
└─────────────────────┘
a-b!
                centered
```

`rule` рисует разделитель с заголовком, `Panel` обводит содержимое рамкой (`expand=False` — по размеру текста). `print` принимает `sep`, `end`, `justify`, `style` — как встроенный `print`, но с оформлением.

## Красивый вывод данных

```python
from rich.console import Console

console = Console(width=40)
console.print({"name": "api", "replicas": 3, "ports": [80, 443], "debug": False})
console.print_json('{"name": "api", "ports": [80, 443]}')
```

```text
{
    'name': 'api',
    'replicas': 3,
    'ports': [80, 443],
    'debug': False
}
{
  "name": "api",
  "ports": [
    80,
    443
  ]
}
```

Словари, списки и другие объекты выводятся с переносами и (в терминале) подсветкой. `print_json` форматирует строку JSON.

## Экранирование

```python
from rich.console import Console
from rich.markup import escape

console = Console(width=50)
user = "[bold]admin[/bold]"
console.print(f"user: {user}")
console.print(f"user: {escape(user)}")
console.print("user:", user, markup=False)
console.print("[bogus]unknown tags vanish too")
```

```text
user: admin
user: [bold]admin[/bold]
user: [bold]admin[/bold]
unknown tags vanish too
```

Квадратные скобки в данных Rich принимает за теги: неизвестный тег молча исчезает, известный — меняет стиль. Данные от пользователя, из файлов и сети выводят через `escape(...)` или с `markup=False`.

## Логирование

```python
import logging

from rich.console import Console
from rich.logging import RichHandler

console = Console(width=50)
logging.basicConfig(level="INFO", format="%(message)s",
                    handlers=[RichHandler(console=console, show_time=False, show_path=False)])
log = logging.getLogger("app")
log.info("started on port %d", 8000)
log.warning("disk %s", "low")
```

```text
INFO     started on port 8000
WARNING  disk low
```

`RichHandler` выводит уровень, время и путь к строке кода (здесь время и путь отключены ради стабильного вывода). Подробно о логировании — в рецепте настройки логирования.

## Прогресс

```python
from rich.console import Console
from rich.progress import track

console = Console(width=50)
total = 0
for i in track(range(3), description="work", console=console):
    total += i
print("total", total)
```

```text
work -------------------------------- 100% 0:00:00
total 3
```

`track` оборачивает итерируемый объект и рисует полосу прогресса; в терминале она обновляется на месте.

## Сценарий: отчёт о развёртывании

Утилита развёртывания должна показать, какие сервисы поднялись, выделить проблемные цветом и вынести сводку об ошибках в панель. В примечаниях встречаются квадратные скобки (`[crashloop]`) — типичный источник ошибок: Rich принимает их за теги.

```python
from rich.console import Console
from rich.markup import escape
from rich.panel import Panel
from rich.table import Table

console = Console(width=56)

services = [
    {"name": "api", "replicas": 3, "ready": 3, "note": "ok"},
    {"name": "worker", "replicas": 2, "ready": 0, "note": "[crashloop] image pull failed"},
    {"name": "cache", "replicas": 1, "ready": 1, "note": "ok"},
]

table = Table(title="Deploy report")
table.add_column("Service")
table.add_column("Ready", justify="right")
table.add_column("Note")
for s in services:
    healthy = s["ready"] == s["replicas"]
    status = "[green]" if healthy else "[red]"
    table.add_row(s["name"], f"{status}{s['ready']}/{s['replicas']}[/]", escape(s["note"]))
console.print(table)

failed = [s["name"] for s in services if s["ready"] < s["replicas"]]
if failed:
    console.print(Panel(f"Failed: {', '.join(failed)}", title="attention", expand=False))
console.print(f"note without escape: {services[1]['note']}")
```

Вывод (в файл, поэтому без цвета; в терминале строки с `0/2` красные, а `3/3` зелёные):

```text
                   Deploy report
┌─────────┬───────┬───────────────────────────────┐
│ Service │ Ready │ Note                          │
├─────────┼───────┼───────────────────────────────┤
│ api     │   3/3 │ ok                            │
│ worker  │   0/2 │ [crashloop] image pull failed │
│ cache   │   1/1 │ ok                            │
└─────────┴───────┴───────────────────────────────┘
┌── attention ───┐
│ Failed: worker │
└────────────────┘
note without escape:  image pull failed
```

### Разбор

- Цвет выбран по условию (`ready == replicas`): теги `[green]`/`[red]` подставляются в f-строку, а закрывающий `[/]` завершает последний открытый стиль.
- Примечание `[crashloop] image pull failed` в таблице выведено полностью, потому что прошло через `escape(...)`: скобки превратились в обычный текст.
- Последняя строка показывает, что бывает без `escape`: тег `[crashloop]` Rich принял за стиль, молча убрал, и из примечания осталось ` image pull failed`. Данных стало меньше, и ни одной ошибки не показано.
- `Panel(..., expand=False)` обрамляет сводку и подгоняет рамку по размеру текста.
- `Console(width=56)` фиксирует ширину; без неё Rich возьмёт ширину терминала, и вывод будет зависеть от окна.

## Вывод для людей и вывод для программ

Rich предназначен для человека. Если вывод утилиты читает другая программа (конвейер `| grep`, файл, CI), цвет и рамки мешают. Поэтому Rich сам определяет, подключён ли терминал: при выводе в файл или конвейер цвет отключается, рамки упрощаются. Полезное правило: человеку — Rich в `stdout` для отчётов и в `stderr` (`Console(stderr=True)`) для сообщений; машине — отдельный формат (`--json`), который выводится без разметки через обычный `print` или `print_json`.

Ширина важна для таблиц. Узкая консоль не обрезает данные, а переносит их по строкам внутри ячеек; проверка с `Console(width=30)` показала, что `image pull failed for registry` разбивается на три строки внутри столбца. Таблицу не нужно считать вручную: Rich распределяет ширину колонок сам.

Для тестов консоль можно направить в строку: `Console(file=io.StringIO())` собирает вывод без терминала, и его легко сравнить с ожидаемым. При `force_terminal=True` в такой буфер попадают управляющие последовательности цвета (`\x1b[31m…\x1b[0m`).

## Журнал и прогресс: когда они нужны

Таблица и панель подходят для итогового отчёта, но у утилиты есть ещё два режима общения с человеком: пока она работает и когда что-то идёт не так. Для первого служит индикатор прогресса: цикл по сотням файлов без вывода выглядит зависшим, а `track(...)` показывает долю выполненного и оставшееся время. Индикатор обновляется на месте, поэтому в файле или в CI он выглядит как обычная строка, и это нормально.

Для второго режима служит журнал. `RichHandler` не заменяет `logging`, а лишь меняет оформление: уровень окрашивается, а исключения печатаются с подсветкой кода. Сообщения по-прежнему создаются через `log.info("...", значение)`, и их можно перенаправить в файл или на сервер журналов без изменения кода. Правило выбора простое: отчёт, который пользователь запросил, выводится через `console.print`; диагностика о ходе работы — через `logging`.

Ещё одно соображение — переносимость. Рамки и цвет зависят от терминала: старые консоли Windows, терминалы CI и редакторы кода показывают их по-разному, а в файле они исчезают. Поэтому логика программы не должна зависеть от оформления: информация, которую человек обязан увидеть (ошибка, итог), должна быть выражена словами, а цвет и рамка лишь подчёркивают её. Так вывод остаётся понятным и в простейшем терминале.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| отчёт или таблица в терминале | Rich | рамки, выравнивание, цвет |
| приложение с командами и параметрами | [Typer](../typer/overview.ru.md) + Rich | разбор аргументов и красивый вывод |
| журнал приложения | `logging` + `RichHandler` | цвет по уровням, трассировки |
| структурированные журналы для сервера | [structlog](../structlog/overview.ru.md) | машиночитаемый JSON, не цвет |
| длинная операция с известным числом шагов | `track` / `Progress` | видно, что программа работает |
| вывод для другой программы | обычный `print`, JSON | без оформления |
| полноэкранное интерактивное приложение | Textual | отдельная библиотека на основе Rich |

Сравнение: в C# аналог — Spectre.Console ([материал](../../../csharp/libraries/spectre-console/overview.ru.md)): та же идея разметки, таблиц и индикаторов прогресса.

## Попробуйте сами

1. Выведите таблицу из сценария с `Console(width=30)`. Что произойдёт с длинным примечанием?
2. Направьте консоль в `io.StringIO` и выведите `[bold]hi[/bold]`. Что окажется в буфере?
3. Что вызовет `console.print("[red]x[/blue]")`?
4. Как вывести строку со скобками без `escape`?

<details>
<summary>Ответы</summary>

1. Текст переносится внутри ячейки: `image pull / failed for / registry` — три строки, строка таблицы стала выше; данные не потеряны.
2. `'hi\n'`: в буфере нет цвета и тегов, потому что это не терминал.
3. `MarkupError`: `closing tag '[/blue]' at position 6 doesn't match any open tag`. Закрыть можно только открытый тег или использовать `[/]`.
4. Передать `markup=False`: `console.print(text, markup=False)`; либо вывести через `print`.

</details>

## Частые ошибки

- Вывод данных пользователей и файлов без `escape(...)`: скобки в них молча меняют или удаляют текст.
- Ожидание цвета в файле или CI: при выводе без терминала цвет отключается.
- Разбор вывода Rich другой программой вместо отдельного машинного формата.
- Много отдельных `Console()` вместо одного общего: у каждого своя ширина и настройки.

## Итоги

- `Console.print` выводит текст с разметкой `[стиль]…[/]`; таблицы, панели, деревья и прогресс — renderable-объекты.
- Данные с квадратными скобками выводят через `escape(...)` или `markup=False`.
- Rich сам определяет, есть ли терминал, и отключает цвет в файле и конвейере.
- `RichHandler` подключает Rich к `logging`; `track` показывает прогресс цикла.
- Для машин нужен отдельный формат без оформления.

**Дальше:** [продвинутый уровень](advanced.ru.md) показывает составные макеты, живое обновление и деревья; Rich вместе с [Typer](../typer/overview.ru.md) собирает полноценное приложение командной строки.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Typer](../typer/overview.ru.md)
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)

## Источники

- [Rich: Introduction](https://rich.readthedocs.io/en/stable/introduction.html)
- [Rich: Console API](https://rich.readthedocs.io/en/stable/console.html)
- [Rich: Console Markup](https://rich.readthedocs.io/en/stable/markup.html)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
- [Rich: Logging Handler](https://rich.readthedocs.io/en/stable/logging.html)
- [Rich: Progress Display](https://rich.readthedocs.io/en/stable/progress.html)
