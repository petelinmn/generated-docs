---
title: "Быстрый цикл разработки"
lang: ru
track: kubernetes
kind: recipe
doc: overview
slug: local-dev-loop
part: 2
levels: [1, 2, 3, 4]
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2027-01-02
---

# Быстрый цикл разработки

🌐 **Русский** · [English](overview.en.md)

> Рецепт: быстрый цикл «изменил код → увидел результат» в локальном кластере kind без реестра образов.

## Коротко

Внутренний цикл разработки в Kubernetes: собрать образ, доставить его в кластер, обновить Deployment, проверить. В kind образ не нужно публиковать в реестр — `kind load docker-image` копирует его прямо на узел. Главная ловушка: повторное использование одного тега (`:dev`) не обновляет работающие поды, потому что шаблон Deployment не изменился. Решение — уникальный тег (например хэш исходников). Skaffold и Tilt автоматизируют тот же цикл. Проверено в kind, Kubernetes 1.37.0.

## Ключевые идеи

- `kind load docker-image` вместо push в реестр.
- `imagePullPolicy: IfNotPresent`, иначе кластер будет искать образ в реестре.
- Тот же тег не вызывает обновления; нужен новый тег или `rollout restart`.
- Скрипт из нескольких команд — уже рабочий цикл.
- `kubectl port-forward` даёт доступ с машины разработчика.
- Skaffold и Tilt добавляют слежение за файлами и синхронизацию.

## Минимальный пример

```console
$ sed -i 's/"v2"/"v3"/' app.py
$ bash dev.sh
deployed dev-<hash>
$ sleep 5
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v3
$ bash dev.sh
deployed dev-<hash>
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Проверить поведение именно в Kubernetes | этот цикл |
| Обычная отладка бизнес-логики | запуск локально или [Compose](../../../docker/recipes/hot-reload-dev/overview.ru.md) |
| Много сервисов и частые правки | Skaffold или Tilt |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сборка, загрузка в kind, перезапуск; скрипт одной командой |
| [2. Продвинутая теория](advanced.ru.md) | уникальные теги, копирование файлов без пересборки, port-forward, Skaffold и Tilt |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes recipes/local-dev-loop level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes recipes/local-dev-loop level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [03 · Локальный кластер и kubectl](../../modules/03-local-cluster-and-kubectl/overview.ru.md)
- [05 · Deployment и ReplicaSet](../../modules/05-deployments/overview.ru.md)
- [Docker: горячая перезагрузка](../../../docker/recipes/hot-reload-dev/overview.ru.md)
