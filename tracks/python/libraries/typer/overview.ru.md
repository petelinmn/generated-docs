---
title: "Typer"
lang: ru
track: python
kind: library
doc: overview
slug: typer
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-11
---

# Typer

🌐 **Русский** · [English](overview.en.md)

> Typer — библиотека для командных утилит: аргументы, опции, подкоманды и справка выводятся из аннотаций типов функции.

## Коротко

Обычная функция Python превращается в команду: параметры без значения по умолчанию — аргументы, со значением — опции, типы определяют преобразование и проверку, docstring — справку. Typer вырос из Click (с версии 0.26 включает собственную копию его кода), использует Rich для красивой справки и ошибок и даёт `CliRunner` для тестов.

## Ключевые идеи

- `typer.run(main)` — одна команда; `typer.Typer()` + `@app.command()` — несколько.
- Типы: `int`, `bool` (флаги `--x/--no-x`), `Path`, `Enum`, `list[...]`.
- `Annotated[..., typer.Option(...)]` — короткие имена, справка, ограничения, переменные окружения.
- `typer.Exit(code)`, `typer.Abort()`; ошибки параметров → код 2.
- `@app.callback()` и `ctx.obj` — глобальные опции.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| CLI с подкомандами, типами, справкой | Typer |
| Скрипт без зависимостей | `argparse` |
| Нужны плагины и типы Click | Click напрямую |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | команда из функции, аргументы и опции по аннотациям, значения по умолчанию, справка, коды выхода |
| [2. Продвинутая теория](advanced.ru.md) | подкоманды, `Annotated` с `Argument`/`Option`, перечисления и пути, проверки, общий контекст, подсказки, тесты с `CliRunner` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Рецепт: CLI-приложение
- [16 · Упаковка и публикация](../../modules/16-packaging/overview.ru.md) — точки входа
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)
- [Rich](../rich/overview.ru.md) — вывод в терминал, используется Typer
Аналог в JavaScript: [Commander](../../../javascript/libraries/commander/overview.ru.md)
