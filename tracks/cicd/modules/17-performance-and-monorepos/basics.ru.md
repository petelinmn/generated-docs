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
updated: 2026-12-04
---

# Скорость и монорепозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [04 · Сборка и тесты](../04-build-and-test/basics.ru.md) и [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md). Скрипты запускались на Python 3.13.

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): монорепозиторий, итоговая проверка, шарды, нестабильные тесты
- [16 · Self-hosted раннеры](../16-self-hosted-runners/basics.ru.md) — больше железа

## Источники

- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [GitHub Docs: Workflow syntax — paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
