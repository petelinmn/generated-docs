---
title: "Self-hosted раннеры"
lang: ru
track: cicd
kind: module
doc: overview
slug: 16-self-hosted-runners
part: 3
levels: [1, 2, 3, 4]
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Self-hosted раннеры

🌐 **Русский** · [English](overview.en.md)

> Свои машины для GitHub Actions: когда они нужны, как их регистрировать и выбирать через `runs-on`, почему раннер должен быть эфемерным и как масштабировать раннеры в Kubernetes через Actions Runner Controller.

## Коротко

**Self-hosted раннер** — ваша машина (VM, сервер, под), на которой работает приложение `actions/runner`: оно само подключается к GitHub по HTTPS и забирает задания. Нужен для особого железа, доступа во внутреннюю сеть и больших объёмов. Главный риск — состояние, остающееся между заданиями. Решение — **эфемерные** раннеры (одно задание — одна чистая машина), в Kubernetes их автоматически создаёт **Actions Runner Controller (ARC)**.

## Ключевые идеи

- Раннер сам ходит к GitHub (исходящий HTTPS 443) — входящие порты не нужны.
- `runs-on` выбирает раннер, у которого есть **все** указанные метки.
- Постоянный раннер копит состояние: файлы, кэши, подменённые инструменты.
- Self-hosted — только для доверенного кода; для публичных репозиториев опасно.
- `--ephemeral` и JIT: раннер выполняет одно задание и исчезает.
- ARC: поды-раннеры по требованию, от `minRunners` до `maxRunners`.
- Минуты бесплатны, машины и администрирование — нет.

## Минимальный пример

```yaml
jobs:
  train:
    runs-on: [self-hosted, linux, gpu]
```

Задание попадёт только на раннер с метками `self-hosted`, `linux` и `gpu`. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что выбрать |
|---|---|
| Обычные сборки и тесты | GitHub-hosted |
| GPU, особая архитектура, большие машины | self-hosted или larger runners |
| Доступ к внутренним системам без публикации наружу | self-hosted во внутренней сети |
| Публичный репозиторий с PR из форков | GitHub-hosted |
| Kubernetes уже есть, нужен автоскейлинг | ARC |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | зачем свои раннеры, регистрация, метки и runs-on, опасность постоянных раннеров |
| [2. Продвинутая теория](advanced.ru.md) | эфемерные и JIT-раннеры, Actions Runner Controller в Kubernetes, группы, стоимость |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 16-self-hosted-runners level 5` |
| 6. Тесты | пока не создан — `/learn cicd 16-self-hosted-runners level 6` |

## Связанные материалы

- Основы: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Раньше: [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md), [15 · Цепочка поставок](../15-supply-chain/overview.ru.md)
- Kubernetes: [Helm](../../../kubernetes/modules/13-helm/overview.ru.md), [Автомасштабирование](../../../kubernetes/modules/15-autoscaling/overview.ru.md)
- Дальше: [17 · Скорость и монорепозитории](../17-performance-and-monorepos/overview.ru.md)
