---
title: "Модули и пакеты"
lang: ru
track: python
kind: module
doc: overview
slug: 04-modules-and-packages
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-09
---

# Модули и пакеты

🌐 **Русский** · [English](overview.en.md)

> Как Python находит и загружает код из других файлов: модули, пакеты, `import`, запуск через `python -m`, структура проекта.

## Коротко

**Модуль** — это файл `.py`, **пакет** — каталог с модулями (обычно с `__init__.py`). `import` находит модуль по `sys.path`, выполняет его код **один раз** и кэширует в `sys.modules`. Проверка `if __name__ == "__main__":` отделяет код запуска от кода, который можно импортировать. Проект удобно держать в **src-раскладке** и управлять им через **uv**.

## Ключевые идеи

- Модуль выполняется при первом импорте, дальше берётся из кэша `sys.modules`.
- `import m` даёт доступ к актуальным атрибутам; `from m import x` копирует ссылку.
- Первым в `sys.path` стоит каталог скрипта — свой `random.py` закроет стандартный модуль.
- Относительные импорты (`from . import x`) работают только внутри пакета: запускайте через `python -m`.
- `__init__.py` задаёт публичный API пакета, `__all__` — список для `import *`.
- Циклический импорт — признак плохой структуры; разрывайте его.
- Python 3.15 добавил явный `lazy import`.

## Минимальный пример

`tools.py`:

```python
def slugify(text: str) -> str:
    return "-".join(text.lower().split())


print(f"tools: __name__ = {__name__!r}")

if __name__ == "__main__":
    print(slugify("Hello Python World"))
```

```console
$ python tools.py
tools: __name__ = '__main__'
hello-python-world
```

При импорте `tools` строка с `slugify("Hello Python World")` не выполнится. Подробности — в [базовой теории](basics.ru.md#__name__-и-__main__).

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Скрипт вырос больше 200–300 строк | разбить на модули по смыслу |
| Несколько связанных модулей | пакет с `__init__.py` |
| Код, который ставят и запускают другие | src-раскладка, `pyproject.toml`, точка входа |
| Один небольшой скрипт | один файл, без пакетов |
| Модули импортируют друг друга | вынести общее, разорвать цикл |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | формы import, `__name__ == "__main__"`, пакеты, `python -m`, где Python ищет модули |
| [2. Продвинутая теория](advanced.ru.md) | относительные импорты, `__all__`, src-раскладка и uv, точки входа, циклические импорты, namespace-пакеты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [01 · Окружение и инструменты](../01-environment/overview.ru.md), [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md)
- Дальше: [05 · ООП](../05-oop/overview.ru.md)
- Аналоги: [JavaScript: модули](../../../javascript/modules/09-modules/overview.ru.md), [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md) — сборки и пространства имён
- [Пакеты и модули Go](../../../golang/modules/06-packages-and-modules/overview.ru.md)
- [Модули и крейты в Rust](../../../rust/modules/06-modules-and-crates/overview.ru.md)
- [01 · Проект и приложения (Django)](../../../django/modules/01-project-and-apps/overview.ru.md)
