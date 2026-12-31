---
title: "Стратегии развёртывания"
lang: ru
track: cicd
kind: module
doc: overview
slug: 11-deployment-strategies
part: 2
levels: [1, 2, 3, 4]
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Стратегии развёртывания

🌐 **Русский** · [English](overview.en.md)

> Как выкатить новую версию без простоя и с быстрым откатом: rolling, blue-green, canary, feature flags и совместимые миграции БД.

## Коротко

Стратегия развёртывания решает, **как** новая версия заменяет старую: все копии сразу (recreate), порциями (rolling update), переключением между двумя средами (blue-green) или через малую долю трафика с проверкой метрик (canary). Feature flags отделяют выкладку кода от включения функции. Миграции базы данных делают в несколько шагов (expand/contract), чтобы старая и новая версии работали с одной схемой.

## Ключевые идеи

- Развёртывание (deploy) — поставить код; релиз (release) — включить его пользователям. Их можно разделить.
- Без простоя почти всегда значит: какое-то время работают обе версии.
- Blue-green даёт мгновенный откат ценой двойных ресурсов.
- Канарейка ограничивает ущерб долей трафика, но нужен автоматический анализ метрик.
- Откат должен быть таким же автоматическим, как выкладка.
- Схема БД меняется обратно совместимо: expand → migrate → contract.

## Минимальный пример

Blue-green на nginx: проверить простаивающий цвет и переключить прокси.

```bash
#!/usr/bin/env bash
# Blue-green switch: smoke-test the idle color, then point the proxy at it.
set -euo pipefail
target=$1                                   # blue | green
conf=proxy/default.conf

docker exec learn-proxy wget -qO- "http://learn-app-$target:8000/" >/dev/null \
  || { echo "smoke test failed for $target, proxy unchanged"; exit 1; }

sed -i -E "s/learn-app-(blue|green)/learn-app-$target/" "$conf"
docker exec learn-proxy nginx -t -q
docker exec learn-proxy nginx -s reload
echo "proxy -> $target"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Стратегия | Когда |
|---|---|
| Recreate | простой допустим, версии несовместимы, dev-окружения |
| Rolling update | по умолчанию для stateless-сервисов в Kubernetes |
| Blue-green | нужен мгновенный откат, ресурсов хватает на две среды |
| Canary | большой трафик и хорошие метрики; цена ошибки высока |
| Feature flags | функция готова частично или включается по сегментам пользователей |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | recreate, rolling, blue-green, canary, откат — с запуском на nginx |
| [2. Продвинутая теория](advanced.ru.md) | автоматический анализ канарейки, feature flags, миграции БД expand/contract, продвижение по окружениям, Argo Rollouts |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 11-deployment-strategies level 5` |
| 6. Тесты | пока не создан — `/learn cicd 11-deployment-strategies level 6` |

## Связанные материалы

- Раньше: [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md) (защита окружений), [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)
- Rolling update в Kubernetes: [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)
- Надёжность: [System design: паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- Дальше: [13 · GitOps](../13-gitops/overview.ru.md)
- Окружения и review apps в GitLab: [12 · GitLab CI/CD](../12-gitlab-ci/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Preview-окружение для pull request](../../recipes/preview-environments/overview.ru.md)
- [Облака: основы Azure](../../../cloud/modules/01-cloud-fundamentals/overview.ru.md)
- [Облака: вычисления](../../../cloud/modules/03-compute/overview.ru.md)
- [Облака: мультиоблако и миграция](../../../cloud/modules/17-multicloud-and-migration/overview.ru.md)
- [13 · Развёртывание (Django)](../../../django/modules/13-deployment/overview.ru.md)
