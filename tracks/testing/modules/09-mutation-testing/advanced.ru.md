---
title: "Мутационное тестирование: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Мутационное тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Stryker.NET

Та же функция на C#: `total >= 100 ? total * 0.9m : total` с тестами для 200 и 50.

```bash
dotnet tool install dotnet-stryker
cd Tests
dotnet stryker
```

```text
[19:20:04 INF] 5 mutants created
[19:20:05 INF] 5     total mutants will be tested

Killed:   4
Survived: 1
Timeout:  0
Errors:  0

[19:20:17 INF] The final mutation score is 80.00 %
```

Выжил тот же мутант: `total > 100`. Отчёт в HTML показывает каждый мутант прямо в коде.

## mutmut

```bash
pip install mutmut
mutmut run
mutmut browse
```

> ⚠️ Проверить: mutmut требует `fork`, поэтому на Windows запускается в WSL; здесь не запускался.

## Где применять

Мутационный прогон медленный. Запускают на изменённых файлах (`--since` у Stryker) и на важной бизнес-логике, не на всём репозитории в каждом коммите.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Stryker.NET: Introduction](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [Stryker: Mutant states and metrics](https://stryker-mutator.io/docs/mutation-testing-elements/mutant-states-and-metrics/)
- [mutmut documentation](https://mutmut.readthedocs.io/en/latest/)
