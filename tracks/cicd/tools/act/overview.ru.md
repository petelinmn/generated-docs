---
title: "act"
lang: ru
track: cicd
kind: library
doc: overview
slug: act
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-07
---

# act

🌐 **Русский** · [English](overview.en.md)

> act запускает workflow GitHub Actions локально в контейнерах Docker, чтобы проверять их без пуша.

## Коротко

act читает `.github/workflows`, строит граф job по `needs` и выполняет шаги в контейнере выбранного образа. Это быстрая обратная связь, но не копия GitHub: образ другой, а части сервисов нет. Все запуски ниже выполнены act 0.2.99 с образом `catthehacker/ubuntu:act-latest`; строки журнала сокращены.

## Ключевые идеи

- Событие — аргумент: `act push`, `act pull_request`.
- `-l` и `-n` показывают план без выполнения.
- Секреты, переменные и входы задаются флагами или файлами.
- `env.ACT` позволяет пропускать опасные шаги локально.
- Зелёный локальный прогон не гарантирует зелёный на GitHub.

## Минимальный пример

```bash
act -l
act push -j test
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Быстро отладить скрипты и порядок шагов | act |
| Только синтаксис и выражения | [actionlint](../actionlint/overview.ru.md) |
| Проверить права, окружения, OIDC, кэш | тестовый репозиторий на GitHub |
| Зайти внутрь упавшего шага | act с `--reuse` и `docker exec` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | список, пробный прогон, запуск job |
| [2. Продвинутая теория](advanced.ru.md) | секреты, события, матрица, образы, отличия от GitHub |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd act level 5` |
| 6. Тесты | пока не создан — `/learn cicd act level 6` |

## Связанные материалы

- [03 · Основы GitHub Actions](../../modules/03-github-actions-basics/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [18 · Метрики и отладка](../../modules/18-metrics-and-troubleshooting/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)
