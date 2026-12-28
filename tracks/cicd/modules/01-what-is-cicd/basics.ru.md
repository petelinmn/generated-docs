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
updated: 2026-12-28
---

# Что такое CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## О чём этот модуль

Проект, который проверяют «на моей машине», ломается на сервере, у коллеги или у пользователя, а ошибка находится через дни после коммита. CI/CD автоматизирует цепочку «сборка → тесты → артефакт → окружение» для каждого изменения. Модуль объясняет непрерывную интеграцию, непрерывную поставку (continuous delivery) и непрерывное развёртывание (continuous deployment), конвейер, артефакт, раннер и сквозное правило «код возврата не ноль — конвейер остановлен»; сквозной сценарий реализует маленький конвейер на Python и сравнивает поставку с развёртыванием. Требуются Git, основы [Linux](../../../linux/overview.ru.md) (оболочка, коды возврата) и [Docker](../../../docker/overview.ru.md) (образы); работа с ветками — в [треке Git](../../../git/overview.ru.md).

К концу модуля читатель умеет:

- объяснить разницу между CI, continuous delivery и continuous deployment;
- описать конвейер как последовательность команд с кодами возврата;
- объяснить, почему конвейер останавливается на первой ошибке;
- назвать, что такое артефакт и раннер.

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

## Аналогия: конвейер на заводе

На сборочной линии деталь проходит станции: сварка, покраска, контроль. Если контроль нашёл брак, линия останавливается, и бракованная деталь не уходит на склад. Так же изменение кода проходит сборку и тесты, и красный шаг не пускает его дальше. Склад готовой продукции — артефакт, а решение «отправить покупателю» человеком или автоматом — разница между поставкой и развёртыванием.

```mermaid
flowchart LR
  C[commit / PR] --> B[build]
  B --> T[tests]
  T --> P[artifact]
  P --> D{mode}
  D -->|delivery| M[ready: manual release]
  D -->|deployment| A[released automatically]
  T -.exit code != 0.-> X[stop: red build]
```

## Сценарий: конвейер из трёх шагов

Функция `run_pipeline` выполняет шаги по очереди как команды ОС, собирает коды возврата и останавливается на первом ненулевом. Проект — файл `calc.py` с функцией `add` и проверка `check.py`. Режим `delivery` заканчивается состоянием «готово к ручному выпуску», режим `deployment` — автоматическим выпуском. Затем в `calc.py` вносится ошибка. Скрипт `pipeline.py` использует только стандартную библиотеку (Python 3.13); реальные конвейеры GitHub Actions устроены так же, а файлы с шагами описаны ниже в модуле:

```python
import subprocess
import sys
import tempfile
from pathlib import Path

def run_pipeline(steps, mode="delivery", cwd=None):
    """Run steps in order; stop at the first non-zero exit code (fail-fast)."""
    log = []
    for name, cmd in steps:
        code = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True).returncode
        log.append((name, code))
        if code != 0:
            return log, "FAILED"
    if mode == "delivery":
        return log, "READY (manual release)"
    return log, "DEPLOYED (automatic)"

with tempfile.TemporaryDirectory() as d:
    Path(d, "calc.py").write_text("def add(a, b):\n    return a + b\n")
    Path(d, "check.py").write_text("from calc import add\nassert add(2, 3) == 5\n")
    py = sys.executable
    steps = [
        ("build", [py, "-m", "py_compile", str(Path(d, "calc.py"))]),
        ("test", [py, str(Path(d, "check.py"))]),
        ("package", [py, "-c", "print('artifact built')"]),
    ]
    print("green delivery:  ", run_pipeline(steps, "delivery", d))
    print("green deployment:", run_pipeline(steps, "deployment", d))
    Path(d, "calc.py").write_text("def add(a, b):\n    return a - b\n")   # a bug is introduced
    print("red build:       ", run_pipeline(steps, cwd=d))
```

```text
green delivery:   ([('build', 0), ('test', 0), ('package', 0)], 'READY (manual release)')
green deployment: ([('build', 0), ('test', 0), ('package', 0)], 'DEPLOYED (automatic)')
red build:        ([('build', 0), ('test', 1)], 'FAILED')
```

### Разбор

- Первые две строки: все три шага вернули `0`. В режиме `delivery` итог — `READY (manual release)`: сборка годна к выпуску, но человек решает, когда выпускать. В режиме `deployment` тот же результат сразу выпускается (`DEPLOYED (automatic)`).
- Третья строка: после замены `a + b` на `a - b` шаг `test` вернул `1` (`assert` не прошёл), список содержит только `build` и `test`, а шаг `package` не выполнялся: конвейер остановился. Дефект не попал в артефакт, и ошибка обнаружена через секунды после изменения, а не при выпуске.
- Весь конвейер держится на соглашении «ноль — успех»: любая команда, вернувшая другой код, останавливает его. Поэтому шаги пишут как команды, возвращающие честный код, а не как сценарии, печатающие «ошибка» и завершающиеся нулём.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| CI на каждый коммит и PR | команда больше одного человека, общая ветка | одиночный эксперимент без тестов |
| continuous delivery | требуется ручное одобрение, регулирование | нужен выпуск несколько раз в день без участия людей |
| continuous deployment | сильные автотесты, быстрый откат, веб-сервис | мобильные приложения с проверкой магазином, жёсткая регуляция |
| ручной выпуск по инструкции | редкие выпуски небольшого проекта | частые изменения: ошибки в шагах накапливаются |

Сравнение: GitHub Actions, GitLab CI/CD ([модуль 12](../12-gitlab-ci/basics.ru.md)), Jenkins и другие системы различаются синтаксисом и размещением раннеров, но идея одна — файл в репозитории описывает шаги. Для проверки работы с ветками перед конвейером см. [Git для CI/CD](../02-git-workflows/basics.ru.md).

## Попробуйте сами

1. Поставьте шаг `test` первым в списке на ошибочном коде. Что окажется в журнале?
2. Запустите ошибочный код в режиме `deployment`. Что получится?
3. Шаг завершается кодом `5` вместо `1`. Остановится ли конвейер?

<details>
<summary>Ответы</summary>

1. `[('test', 1)]`: шаг `build` не выполнялся, потому что `test` остановил конвейер раньше. Порядок шагов определяет, сколько ресурсов тратится до обнаружения ошибки: быстрые проверки ставят раньше.
2. `FAILED`: развёртывание наступает только после зелёных шагов, поэтому автоматический режим не выпускает сломанную сборку.
3. Остановится: проверяется любое ненулевое значение, а не только `1`.

</details>

## Итоги

- CI проверяет каждое изменение на чистой машине, поэтому «работает у меня» перестаёт быть аргументом.
- Continuous delivery оставляет выпуск решением человека, continuous deployment выпускает автоматически.
- Конвейер — последовательность команд; ненулевой код возврата останавливает его.
- Артефакт — результат сборки, который затем переходит между окружениями без пересборки.

**Дальше:** вопрос «как организовать ветки и слияния, чтобы конвейер запускался вовремя» решает следующий модуль — [«Git для CI/CD»](../02-git-workflows/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Синтаксис workflow: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Ветки и PR: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)

## Источники

- [GitHub Docs: Continuous integration](https://docs.github.com/en/actions/get-started/continuous-integration)
- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [Martin Fowler: Continuous Integration](https://martinfowler.com/articles/continuousIntegration.html)
- [act — запуск workflow локально](https://nektosact.com/)
