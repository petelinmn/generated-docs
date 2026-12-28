---
title: "Скорость и монорепозитории: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Скорость и монорепозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [04 · Сборка и тесты](../04-build-and-test/basics.ru.md) и [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md). Скрипты запускались на Python 3.13.

## О чём этот модуль

Медленный конвейер — это и потерянное время разработчиков, и соблазн обходить проверки. Время складывается из установки зависимостей, сборки, последовательных заданий и тестов всего проекта на любое изменение. Модуль объясняет, где теряется время, что такое критический путь, как работают кэш, фильтры путей и шардирование и как монорепозиторий запускает только затронутое; сквозной сценарий на Python вычисляет затронутые пакеты, балансирует тесты по шардам и показывает отмену устаревших запусков. Опирается на [модуль 04](../04-build-and-test/basics.ru.md) (кэш зависимостей), [модуль 03](../03-github-actions-basics/basics.ru.md) (параллельные задания и `needs`) и [модуль 16](../16-self-hosted-runners/basics.ru.md) (раннеры, на которых идёт параллельная работа).

К концу модуля читатель умеет:

- найти источники потери времени в конвейере;
- вычислить затронутые пакеты монорепозитория по изменённым файлам;
- распределить тесты по шардам так, чтобы самый медленный был короче;
- отменять устаревшие запуски через `concurrency`.

## Где теряется время

| Источник | Что помогает |
|---|---|
| Установка зависимостей | кэш (`cache:` в setup-*, `actions/cache`) |
| Сборка образов | кэш слоёв BuildKit (`type=gha`) |
| Последовательные jobs | параллельные jobs, `needs` только там, где нужен результат |
| Тесты всего проекта на любое изменение | фильтры путей, затронутые пакеты |
| Один долгий тестовый job | шарды |
| Устаревшие запуски на старых коммитах PR | `concurrency` с `cancel-in-progress` |
| Перезапуски из-за нестабильных тестов | исправление тестов |

## Критический путь

Jobs без `needs` идут параллельно, поэтому время конвейера — не сумма, а самая длинная цепочка зависимостей:

```python
# critical_path.py
"""The pipeline's wall-clock time is its longest dependency chain, not the sum of jobs."""
from functools import cache

JOBS = {  # name: (minutes, needs)
    "lint": (2, []),
    "build": (6, []),
    "unit": (8, ["build"]),
    "integration": (14, ["build"]),
    "image": (5, ["build"]),
    "e2e": (10, ["image"]),
    "deploy": (3, ["lint", "unit", "integration", "e2e"]),
}


@cache
def finish(job: str) -> int:
    minutes, needs = JOBS[job]
    return minutes + max((finish(n) for n in needs), default=0)


def path(job: str) -> list[str]:
    needs = JOBS[job][1]
    return (path(max(needs, key=finish)) if needs else []) + [job]


print("sum of all jobs:", sum(m for m, _ in JOBS.values()), "min")
print("wall-clock:", finish("deploy"), "min via", " -> ".join(path("deploy")))
```

```console
$ python critical_path.py
sum of all jobs: 48 min
wall-clock: 24 min via build -> image -> e2e -> deploy
```

Integration длится 14 минут — самый долгий job, но он не на критическом пути: цепочка `build → image → e2e` на минуту длиннее. Ускорив integration вдвое, вы не выиграете ничего. Ускорив e2e на 5 минут, выиграете только 1 минуту: критическим станет путь `build → integration → deploy` (23 минуты). На GitHub длительности jobs видны на графе запуска.

## Кэш

- `actions/setup-python` с `cache: pip` (и аналоги в setup-node, setup-java, setup-go) — кэш зависимостей одной строкой.
- `actions/cache` — для всего остального; ключ включает хэш lock-файла ([04 · Сборка и тесты](../04-build-and-test/advanced.ru.md#actionscache-key-и-restore-keys)).
- Слои Docker — `cache-from/cache-to: type=gha` ([08 · Контейнеры в CI](../08-containers-in-ci/advanced.ru.md#кэш-сборки-typegha)).
- Лимит — 10 ГБ на репозиторий по умолчанию; записи, к которым не обращались больше 7 дней, удаляются.

## Только то, что изменилось

- `on.push.paths` / `on.pull_request.paths` — workflow запускается, только если изменились подходящие файлы.
- Но пропущенный workflow не создаёт проверку, и обязательная проверка зависает в Pending ([05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md#фильтры-путей-и-обязательные-проверки)). Поэтому в больших репозиториях фильтруют на уровне jobs — об этом [продвинутая теория](advanced.ru.md#затронутые-пакеты).
- `concurrency` с `cancel-in-progress: true` отменяет запуск для старого коммита, когда в PR пришёл новый.

## Частые ошибки

- Ускорять самый долгий job, а не критический путь.
- Ключ кэша без хэша lock-файла — устаревшие зависимости.
- `paths` на workflow, который обязателен в защите ветки.
- Включить автоматический перезапуск тестов вместо поиска причины.
- Один job «всё подряд» вместо параллельных.

## Аналогия: дорожная пробка

Время поездки определяется самым медленным участком, а не суммой всех дорог: лишние полосы на быстром участке ничего не дадут (критический путь). Не нужно ехать в город, если груз для соседнего района (только затронутое). Одну большую посылку делят между несколькими курьерами так, чтобы самый нагруженный закончил раньше (шарды). А старый рейс отменяют, если вышел новый (concurrency).

```mermaid
flowchart LR
  C[changed files] --> A[affected packages]
  A --> T[tests only for them]
  T --> S1[shard 1]
  T --> S2[shard 2]
  T --> S3[shard 3]
  S1 --> R[result]
  S2 --> R
  S3 --> R
```

## Сценарий: затронутые пакеты, шарды и отмена запусков

`DEPS` задаёт зависимости пакетов монорепозитория, `affected` по изменённым файлам находит изменённые пакеты и всё, что от них зависит. `shard` делит тесты на три группы по длительности: простым круговым способом и с балансировкой (самые длинные раньше, каждый следующий — в самую короткую группу). `concurrency` показывает, что новый запуск отменяет устаревшие. Расчёт критического пути приведён выше в разделе «Критический путь». Скрипт `monorepo.py` использует только стандартную библиотеку (Python 3.13):

```python
# A monorepo: package -> packages it depends on.
DEPS = {"core": [], "billing": ["core"], "orders": ["core", "billing"], "web": ["orders"], "docs": []}

def affected(changed_files):
    """Packages whose files changed, plus everything that depends on them (transitively)."""
    changed = {f.split("/")[0] for f in changed_files}
    result = set(changed)
    grew = True
    while grew:
        grew = False
        for pkg, deps in DEPS.items():
            if pkg not in result and result & set(deps):
                result.add(pkg); grew = True
    return sorted(result)

print("docs only  :", affected(["docs/index.md"]))
print("billing    :", affected(["billing/tax.py"]))
print("core       :", affected(["core/db.py"]))

# Sharding: split tests into N groups so that the slowest shard is as short as possible.
tests = {"t1": 9, "t2": 8, "t3": 7, "t4": 3, "t5": 2, "t6": 1}      # minutes
def shard(tests, n, balanced):
    order = sorted(tests, key=tests.get, reverse=True) if balanced else list(tests)
    shards = [[] for _ in range(n)]
    for i, t in enumerate(order):
        target = min(shards, key=lambda s: sum(tests[x] for x in s)) if balanced else shards[i % n]
        target.append(t)
    return shards
for balanced in (False, True):
    sh = shard(tests, 3, balanced)
    print("balanced" if balanced else "round-robin", [sum(tests[t] for t in s) for s in sh], "-> wall clock", max(sum(tests[t] for t in s) for s in sh), "min")
print("no sharding:", sum(tests.values()), "min")

# concurrency: a newer push to the same ref cancels the older run.
def concurrency(pushes, cancel_in_progress):
    running, cancelled, finished = {}, [], []
    for ref, sha in pushes:
        if ref in running and cancel_in_progress:
            cancelled.append(running[ref])
        elif ref in running:
            finished.append(running[ref])
        running[ref] = sha
    return cancelled, finished
pushes = [("pr-7", "a1"), ("pr-7", "b2"), ("pr-7", "c3")]
print("cancel-in-progress:", concurrency(pushes, True))
print("without it, stale runs still consume runners:", concurrency(pushes, False))
```

```text
docs only  : ['docs']
billing    : ['billing', 'orders', 'web']
core       : ['billing', 'core', 'orders', 'web']
round-robin [12, 10, 8] -> wall clock 12 min
balanced [10, 10, 10] -> wall clock 10 min
no sharding: 30 min
cancel-in-progress: (['a1', 'b2'], [])
without it, stale runs still consume runners: ([], ['a1', 'b2'])
```

### Разбор

- Затронутое: правка только `docs/` не затрагивает код (`['docs']`), правка `billing` тянет `orders` и `web`, которые зависят от неё, а правка `core` затрагивает почти всё. Граф зависимостей нужно знать, чтобы не пропустить зависимые пакеты и не гонять лишнее.
- Шарды: последовательно тесты занимают 30 минут. Круговое разделение даёт группы по 12, 10 и 8 минут — конвейер ждёт самую длинную (12). Балансировка по убыванию длительности даёт `10, 10, 10`, то есть 10 минут. Время определяет самый медленный шард.
- Отмена: при трёх пушках в один PR два устаревших запуска (`a1`, `b2`) отменены, и раннеры заняты только актуальной проверкой. Без отмены все запуски доходят до конца и занимают раннеры.

## Когда что использовать

| Приём | Подходит | Не подходит, лучше |
|---|---|---|
| кэш зависимостей и слоёв | долгая установка, редкие изменения зависимостей | быстрые установки: кэш усложняет |
| запуск затронутого | монорепозиторий с графом зависимостей | маленький проект: полный прогон проще и надёжнее |
| шардирование | один долгий тест-джоб | быстрые тесты: накладные расходы шардов выше выигрыша |
| `concurrency` + cancel | PR с частыми пушами | выпуск и развёртывание: отмена может прервать их на полпути |

Сравнение: инструменты монорепозиториев (Bazel, Nx, Turborepo) строят граф зависимостей и кэшируют результат задач; встроенные фильтры `paths` проще, но не знают о зависимых пакетах. Метрики времени конвейера и повторных запусков — в [модуле 18](../18-metrics-and-troubleshooting/basics.ru.md).

## Попробуйте сами

1. Измените `changed_files` на `["web/app.py"]`. Какие пакеты затронуты?
2. Увеличьте число шардов до 6. Станет ли время равным 30/6 = 5 минут?
3. Почему отменять запуски выпуска опасно?

<details>
<summary>Ответы</summary>

1. Только `['web']`: от `web` никто не зависит.
2. Нет: самый длинный тест `t1` занимает 9 минут, и время не опустится ниже него. Дальнейшее дробление не поможет, пока не разбит сам длинный тест.
3. Отмена на полпути может оставить выпуск или развёртывание наполовину выполненными (часть артефактов опубликована, часть нет); для них очередь без отмены безопаснее.

</details>

## Итоги

- Время конвейера — самая длинная цепочка зависимых заданий, а не сумма всех.
- Кэш, затронутые пакеты и шарды уменьшают работу и разбивают её на части.
- Время шардирования определяет самый медленный шард, поэтому его балансируют.
- `concurrency` с отменой освобождает раннеры от устаревших запусков.

**Дальше:** оптимизировать нужно по измерениям: как посчитать скорость поставки, надёжность и частоту сбоев и как разбираться с упавшими запусками — в модуле [«Метрики и поиск неисправностей»](../18-metrics-and-troubleshooting/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): монорепозиторий, итоговая проверка, шарды, нестабильные тесты
- [16 · Self-hosted раннеры](../16-self-hosted-runners/basics.ru.md) — больше железа

## Источники

- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [GitHub Docs: Workflow syntax — paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
