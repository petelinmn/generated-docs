---
title: "Rich: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Rich: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, Rich 15.0.

## Справочник

| Параметр `Console` | Назначение |
|---|---|
| `width`, `height` | размер; по умолчанию — терминала или `COLUMNS`/`LINES`, иначе 80×25 |
| `file`, `stderr` | куда писать |
| `force_terminal`, `force_interactive` | переопределить определение терминала |
| `color_system` | `None`, `"auto"`, `"standard"`, `"256"`, `"truecolor"`, `"windows"` |
| `no_color` | без цвета (по умолчанию из `NO_COLOR`) |
| `theme`, `style`, `highlight`, `markup`, `emoji` | оформление по умолчанию |
| `record` | запоминать вывод для `export_*` |
| `soft_wrap` | не переносить строки |
| `legacy_windows`, `safe_box` | старая консоль Windows и безопасные рамки |

| Метод | Назначение |
|---|---|
| `print`, `log` | вывод; `log` добавляет время и место вызова |
| `rule`, `print_json`, `out` | разделитель, JSON, вывод без обработки |
| `capture()`, `pager()`, `status()`, `screen()` | захват, пейджер, спиннер, альтернативный экран |
| `export_text/html/svg`, `save_*` | экспорт записанного |
| `input` | ввод с разметкой в подсказке; `rich.prompt.Prompt`/`Confirm` — с проверкой |

| Разметка | Значение |
|---|---|
| `[bold red on white]…[/]` | стиль и закрытие последнего |
| `[b]…[/b]` | закрытие по имени |
| `[link=https://…]…[/link]` | ссылка (в поддерживающих терминалах) |
| `:smile:` | эмодзи по коду |
| `\\[` | литеральная скобка |

| Колонка `Table.add_column` | Назначение |
|---|---|
| `justify`, `vertical` | выравнивание |
| `no_wrap`, `overflow` (`fold`, `crop`, `ellipsis`) | поведение длинного текста |
| `width`, `min_width`, `max_width`, `ratio` | размеры |
| `style`, `header_style` | оформление |

## Внутреннее устройство

Всё, что можно напечатать, — renderable: строка (через разметку превращается в `Text`), объект с `__rich__` или `__rich_console__`. Консоль вызывает `__rich_console__(console, options)`, где `ConsoleOptions` несёт ширину и режим переноса; компонент выдаёт другие renderables или `Segment` — кусок текста со стилем. Таблица сначала измеряет колонки (`__rich_measure__`: минимальная и максимальная ширина), распределяет ширину и рендерит ячейки. В конце консоль превращает стили сегментов в ANSI-последовательности для своего `color_system` или пишет простой текст.

### Как Rich определяет терминал

```python
from rich.console import Console

for env in ({}, {"FORCE_COLOR": "1"}, {"FORCE_COLOR": "1", "NO_COLOR": "1"}, {"TTY_COMPATIBLE": "0", "FORCE_COLOR": "1"}):
    c = Console(_environ=env)
    print(env, c.is_terminal, c.no_color)
```

```text
{} False False
{'FORCE_COLOR': '1'} True False
{'FORCE_COLOR': '1', 'NO_COLOR': '1'} True True
{'TTY_COMPATIBLE': '0', 'FORCE_COLOR': '1'} False False
```

Порядок для `is_terminal`: `TTY_COMPATIBLE` (`0`/`1`), затем `FORCE_COLOR` (любое непустое значение — да), затем `isatty()` файла. `NO_COLOR` убирает цвет, но не делает консоль «нетерминалом». Ширина: явный `width`, иначе размер терминала, переменная `COLUMNS` и 80 по умолчанию; на старой консоли Windows — на единицу меньше.

## Подвохи

### Разметка в данных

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

Ошибки нет — текст просто пропадает или меняет стиль. Это касается имён файлов, сообщений исключений, ввода пользователя.

### Непарные теги

```python
from rich.console import Console
from rich.markup import MarkupError

console = Console(width=40)
console.print("[b]unclosed is fine")
try:
    console.print("[/b] stray closing tag")
except MarkupError as e:
    print("MarkupError:", e)
```

```text
unclosed is fine
MarkupError: closing tag '[/b]' at position 0 doesn't match any open tag
```

Незакрытый тег допустим, лишний закрывающий — `MarkupError` во время вывода, то есть падение программы из-за строки сообщения.

### Перенос длинных строк

```python
from rich.console import Console
from rich.table import Table

console = Console(width=30)
console.print("x" * 40)
console.print("x" * 40, soft_wrap=True)
table = Table(width=30)
table.add_column("Name", no_wrap=True, overflow="ellipsis", max_width=8)
table.add_column("Note")
table.add_row("very-long-service-name", "a b c d e f g h i j k l m n")
console.print(table)
```

```text
xxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
xxxxxxxxxx
xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
┌──────────┬─────────────────┐
│ Name     │ Note            │
├──────────┼─────────────────┤
│ very-lo… │ a b c d e f g h │
│          │ i j k l m n     │
└──────────┴─────────────────┘
```

Rich переносит по ширине консоли; `soft_wrap=True` оставляет перенос терминалу (полезно для путей и URL, которые копируют). В таблицах `no_wrap`/`overflow` управляют длинными значениями.

### Рамки на Windows

```python
from rich.console import Console
from rich.table import Table

table = Table()
table.add_column("A")
table.add_row("1")
for legacy in (True, False):
    console = Console(width=20, legacy_windows=legacy)
    print("legacy_windows =", legacy, "safe_box =", console.safe_box)
    console.print(table)
```

```text
legacy_windows = True safe_box = True
┌───┐
│ A │
├───┤
│ 1 │
└───┘
legacy_windows = False safe_box = True
┏━━━┓
┃ A ┃
┡━━━┩
│ 1 │
└───┘
```

Если Rich считает консоль старой консолью Windows (`legacy_windows`) — в том числе при выводе в файл или пайп на Windows, — рамки заменяются на совместимые (параметр `safe_box`, по умолчанию `True`, действует только вместе с `legacy_windows`). Поэтому вывод одного кода на Windows и Linux может отличаться символами.

### Ещё

- Время в `console.log` и `RichHandler` делает вывод недетерминированным: в тестах отключайте `show_time`/`log_time` и `show_path`/`log_path`.
- Прогресс-бары и `status` в CI без терминала не анимируются; для логов CI отключайте их или используйте `transient=True`.
- Один `Console` на приложение: несколько консолей, пишущих в один поток во время `Live`, ломают перерисовку.

## Компромиссы и альтернативы

- **print + f-строки**: ноль зависимостей, предсказуемый текст.
- **colorama/termcolor**: только цвет.
- **Textual**: полноэкранные TUI-приложения на основе Rich.
- **tqdm**: только прогресс, очень лёгкий.
- **Rich**: всё оформление вывода в одной библиотеке ценой зависимости (и Pygments для подсветки).

## Вопросы с собеседований

<details><summary>1. Что такое Rich?</summary>

Библиотека форматированного вывода в терминал: разметка стилей, таблицы, панели, деревья, прогресс-бары, подсветка кода, трейсбэки, логирование. Сам определяет возможности терминала.

→ [basics](basics.ru.md#console-и-разметка)

</details>

<details><summary>2. Чем `console.print` отличается от `print`?</summary>

Разбирает разметку `[bold]…[/]`, подсвечивает данные, переносит по ширине, умеет печатать renderable-объекты (таблицы, панели) и выключает цвет вне терминала.

→ [basics](basics.ru.md#console-и-разметка)

</details>

<details><summary>3. Почему пропадает часть строки с пользовательскими данными?</summary>

Текст в квадратных скобках принят за тег разметки: неизвестные теги молча удаляются. Нужно `escape(value)` или `markup=False`.

→ [basics](basics.ru.md#экранирование)

</details>

<details><summary>4. Как протестировать вывод Rich?</summary>

`Console(file=io.StringIO(), width=N)` или `console.capture()`; без терминала цвета нет, ширина фиксирована — вывод детерминирован.

→ [advanced](advanced.ru.md#захват-и-экспорт-вывода)

</details>

<details><summary>5. Как сделать свой объект печатаемым в Rich?</summary>

`__rich__` возвращает строку разметки или renderable; `__rich_console__(console, options)` выдаёт части и знает доступную ширину.

→ [advanced](advanced.ru.md#свои-объекты)

</details>

<details><summary>6. Как Rich решает, выводить ли цвет?</summary>

`is_terminal` (`isatty`, переопределяется `FORCE_COLOR`, `TTY_COMPATIBLE`) и `NO_COLOR`; без терминала escape-последовательностей нет.

→ [expert](expert.ru.md#как-rich-определяет-терминал)

</details>

<details><summary>7. Как устроен рендеринг?</summary>

Каждый renderable превращается в последовательность `Segment` (текст + стиль) с учётом `ConsoleOptions` (ширина, перенос); консоль склеивает сегменты и кодирует стили в ANSI.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>8. Как вывести прогресс нескольких задач?</summary>

`Progress` как контекстный менеджер, `add_task`, `advance`/`update`; для одной коллекции хватит `track`.

→ [advanced](advanced.ru.md#progress)

</details>

<details><summary>9. Как подключить Rich к logging?</summary>

`RichHandler` в `handlers` у `logging.basicConfig` с `format="%(message)s"` — уровень и время Rich выводит сам.

→ [basics](basics.ru.md#логирование)

</details>

<details><summary>10. Когда Rich не нужен?</summary>

Машинно-читаемый вывод (JSON, CSV), минимум зависимостей, логи для агрегатора — там нужен простой текст или структурные логи.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Typer](../typer/overview.ru.md)
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)

## Источники

- [Rich: Console API (environment variables)](https://rich.readthedocs.io/en/stable/console.html)
- [Rich: Console Protocol](https://rich.readthedocs.io/en/stable/protocol.html)
- [Rich: Console Markup (escaping)](https://rich.readthedocs.io/en/stable/markup.html)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
- [Rich: rich.console reference](https://rich.readthedocs.io/en/stable/reference/console.html)
- [NO_COLOR](https://no-color.org/)
