---
title: "Развёртывание микросервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 12-deployment
part: 2
levels: [1, 2, 3, 4]
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Развёртывание микросервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Независимое развёртывание — главное обещание микросервисов, и оно же главный источник риска: выпусков много, каждый может сломать систему. Безопасность обеспечивают приёмы постепенного выпуска: плавное обновление с проверкой здоровья, blue-green, канареечный выпуск и выключатели функций. Развёртывание отделяют от включения функции, а состояние кластера описывают в Git и применяют автоматически (GitOps).

## Ключевые идеи

- Каждый сервис собирается, тестируется и выпускается отдельным конвейером.
- Образ контейнера неизменяем: один и тот же образ проходит все среды.
- Плавное обновление заменяет экземпляры по одному и останавливается при плохом здоровье.
- Blue-green держит два комплекта: переключение мгновенное, откат — обратное переключение.
- Канарейка отправляет малую долю трафика на новую версию и сравнивает метрики.
- Выключатель функции отделяет развёртывание кода от включения возможности.
- GitOps: желаемое состояние лежит в Git, оператор приводит кластер в соответствие.

## Минимальный пример

```python
# Rolling update with a health gate vs replacing everything at once.
import random
random.seed(3)

def handle(version):
    return version != "v2-bad" or random.random() > 0.5      # the bad build fails half of the requests

def deploy(gate, instances=10, per_step=20):
    versions = ["v1"] * instances
    failed = total = 0
    for step in range(1, instances + 1):
        # replace one instance per step (all-at-once: all of them in the first step)
        upto = step if gate else instances
        for i in range(upto):
            versions[i] = "v2-bad"
        for _ in range(per_step):
            total += 1
            failed += not handle(random.choice(versions))
        if gate and failed / total > 0.05:
            return f"gated rolling : halted after {step}/{instances} instances, failed {failed}/{total}"
        if not gate and step == 1:
            break
    return f"all at once   : replaced {instances}/{instances}, failed {failed}/{total}"

print(deploy(gate=False))
print(deploy(gate=True))
```

Вывод:

```text
all at once   : replaced 10/10, failed 13/20
gated rolling : halted after 2/10 instances, failed 6/40
```

## Когда применять, а когда нет

- ✅ Много выпусков в день: постепенные стратегии и автоматический откат.
- ✅ Изменение рискованное: канарейка и выключатель функции.
- ❌ Не выкатывать всё сразу на 100 % без проверки здоровья.
- ❌ Не менять схему базы несовместимо с одним действием: нужны безопасные шаги.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | плавное обновление, канарейка, выключатель функции на моделях |
| [2. Продвинутая](advanced.ru.md) | blue-green, миграции базы (expand/contract), GitOps, конвейеры |
| [3. Экспертная](expert.ru.md) | откат и данные, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: тестирование](../11-testing/overview.ru.md)
- Следующий модуль: [13 · Миграция с монолита](../13-migration/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
