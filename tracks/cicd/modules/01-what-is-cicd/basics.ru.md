---
title: "Что такое CI/CD: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 01-what-is-cicd
part: 1
tags: [ci-cd,ci,continuous-delivery,continuous-deployment,pipeline,artifact,trunk-based-development]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Что такое CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Зачем нужен CI/CD

Без CI каждый проверяет изменения «у себя», и ошибки всплывают при слиянии или у пользователя. CI запускает одни и те же проверки на чистой машине для каждого изменения, поэтому «у меня работает» перестаёт быть аргументом. CD продолжает ту же цепочку до окружений: staging, production.

| Термин | Что значит |
|---|---|
| Continuous integration | сборка и тесты на каждый коммит и PR, частое слияние в основную ветку |
| Continuous delivery | каждая зелёная сборка готова к выпуску; выпуск — ручное решение |
| Continuous deployment | каждая зелёная сборка выпускается автоматически |
| Конвейер (pipeline) | последовательность шагов от коммита до окружения |
| Артефакт (artifact) | результат сборки: архив, пакет, образ контейнера |
| Раннер (runner) | машина, на которой выполняются шаги |

## Конвейер

```mermaid
flowchart LR
  C[коммит / PR] --> B[сборка]
  B --> T[тесты]
  T --> P[артефакт]
  P --> S[staging]
  S --> PR[production]
```

Каждый шаг — команда с кодом выхода. `0` — успех, всё остальное — провал, и конвейер останавливается.

## Локальный конвейер

Проект из двух файлов — функция и тест:

```python
# calc.py
def add(a, b):
    return a + b
```

```python
# test_calc.py
import unittest
from calc import add


class AddTest(unittest.TestCase):
    def test_add(self):
        self.assertEqual(add(2, 3), 5)


if __name__ == "__main__":
    unittest.main()
```

Конвейер можно описать обычным [bash-скриптом](../../../linux/modules/09-bash-scripting/basics.ru.md); `set -euo pipefail` останавливает его на первой ошибке:

```bash
#!/usr/bin/env bash
set -euo pipefail
echo "== lint";    python -m py_compile calc.py test_calc.py
echo "== test";    python -m unittest -q
echo "== package"; mkdir -p dist; tar -czf "dist/calc-$(git rev-parse --short HEAD).tar.gz" calc.py
ls dist
```

```console
$ bash ci.sh; echo "exit=$?"
== lint
== test
----------------------------------------------------------------------
Ran 1 test in 0.000s

OK
== package
calc-b6d1067.tar.gz
exit=0
```

Имя архива содержит короткий SHA коммита: по нему всегда можно найти исходники.

## Тот же конвейер в GitHub Actions

Файл `.github/workflows/ci.yml`:

```yaml
name: CI
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: python -m py_compile calc.py test_calc.py
      - run: python -m unittest -v
```

- `on` — когда запускать: push в `main` и любой pull request.
- `jobs.test` — задача (job), выполняется на раннере `ubuntu-latest`.
- `steps` — шаги: готовые действия (`uses`) и команды (`run`).

```console
$ act push
[CI/test]   ✅  Success - Main actions/checkout@v7
[CI/test]   | Successfully set up CPython (3.13.18)
[CI/test]   ✅  Success - Main actions/setup-python@v7
[CI/test]   ✅  Success - Main python -m py_compile calc.py test_calc.py
[CI/test]   | test_add (test_calc.AddTest.test_add) ... ok
[CI/test]   | ----------------------------------------------------------------------
[CI/test]   | Ran 1 test in 0.000s
[CI/test]   | OK
[CI/test]   ✅  Success - Main python -m unittest -v
[CI/test] 🏁  Job succeeded
```

Подробно синтаксис разобран в модуле [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md).

## Красная сборка

Внесём ошибку: `return a - b`.

```console
$ act push
[CI/test]   | test_add (test_calc.AddTest.test_add) ... FAIL
[CI/test]   | FAIL: test_add (test_calc.AddTest.test_add)
[CI/test]   | AssertionError: -1 != 5
[CI/test]   | FAILED (failures=1)
[CI/test]   ❌  Failure - Main python -m unittest -v
[CI/test] 🏁  Job failed
$ echo $?
1
```

Шаг с тестами вернул ненулевой код — job провалился, а GitHub пометит коммит или PR красным крестиком. Если на ветку настроены обязательные проверки, такой PR нельзя слить.

## Delivery и deployment

Конвейер может остановиться перед production и ждать решения человека (continuous delivery) или выкатывать сам (continuous deployment). Выбор зависит от рисков и требований, а не от инструмента: технически это одна строка — ручное подтверждение окружения.

## Типичные ошибки новичков

- ❌ Проверять только локально → ✅ одинаковые проверки на чистом раннере для каждого PR.
- ❌ Одна огромная команда без кода выхода → ✅ отдельные шаги, каждый падает сам.
- ❌ Чинить красную сборку «потом» → ✅ красная основная ветка — главный приоритет команды.
- ❌ Ручные шаги «по инструкции» → ✅ всё, что повторяется, — в конвейер.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Синтаксис workflow: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Ветки и PR: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)

## Источники

- [GitHub Docs: Continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Martin Fowler: Continuous Integration](https://martinfowler.com/articles/continuousIntegration.html)
- [act — запуск workflow локально](https://nektosact.com/)
