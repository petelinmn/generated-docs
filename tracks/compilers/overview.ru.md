---
title: "Компиляторы и языки программирования"
lang: ru
track: compilers
kind: track
doc: overview
slug: compilers
tags: [computer-science, compiler, parsing, interpreter]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Компиляторы и языки программирования

🌐 **Русский** · [English](overview.en.md)

## Коротко

Компилятор переводит программу с одного языка на другой, интерпретатор — сразу выполняет. Внутри у обоих похожий конвейер: разбор текста, построение дерева, проверка смысла, преобразования и генерация кода. Трек проводит по этому конвейеру на маленьком учебном языке и объясняет, как это устроено в настоящих средах выполнения.

**Пререквизиты:** уверенное программирование и рекурсия; полезны [алгоритмы](../algorithms/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.12+ |
| Менеджер проектов | [uv](https://docs.astral.sh/uv/) |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |
| Запустить один пример | `uv run python examples/ex01_name.py` |

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Конвейер компилятора и интерпретатора](modules/01-pipeline-and-interpreters/overview.ru.md) — этапы, компиляция и интерпретация, AOT и JIT
- [02 · Лексический анализ](modules/02-lexing/overview.ru.md) — токены, регулярные выражения, позиции и ошибки
- [03 · Синтаксический анализ](modules/03-parsing/overview.ru.md) — грамматики, рекурсивный спуск, парсер Пратта, AST
- [04 · Интерпретатор по дереву](modules/04-tree-walking-interpreter/overview.ru.md) — окружения, области видимости, замыкания

### Часть 2. Продвинутые темы

- [05 · Семантический анализ и типы](modules/05-semantic-analysis-and-types/overview.ru.md) — таблицы символов, проверка типов, вывод типов
- [06 · Байт-код и виртуальные машины](modules/06-bytecode-and-vm/overview.ru.md) — стековые и регистровые машины, цикл диспетчеризации
- [07 · Промежуточное представление и оптимизации](modules/07-intermediate-representation/overview.ru.md) — граф потока управления, SSA, свёртка констант, инлайнинг

### Часть 3. Темы для опытных

- [08 · Генерация кода](modules/08-code-generation/overview.ru.md) — выбор инструкций, распределение регистров, LLVM
- [09 · Среда выполнения и сборка мусора](modules/09-runtime-and-gc/overview.ru.md) — раскладка объектов, подсчёт ссылок, трассирующие сборщики
- [10 · JIT-компиляция](modules/10-jit/overview.ru.md) — многоуровневая компиляция, спекуляции, деоптимизация

## Связанные треки

- [Теория вычислений](../theory-of-computation/overview.ru.md) — автоматы и грамматики, на которых стоит разбор
- [Архитектура компьютера](../computer-architecture/overview.ru.md) — целевая машина генератора кода
- [C# / .NET](../csharp/overview.ru.md) — Roslyn, IL и JIT на практике
- [Unity](../unity/overview.ru.md)
- [02 · Синтаксические деревья (Roslyn)](../roslyn/modules/02-syntax-trees/overview.ru.md)

## Источники

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [LLVM Language Reference](https://llvm.org/docs/LangRef.html)
- [Python: ast](https://docs.python.org/3/library/ast.html)
