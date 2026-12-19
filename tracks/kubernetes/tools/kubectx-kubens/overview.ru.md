---
title: "kubectx и kubens: контексты и пространства имён"
lang: ru
track: kubernetes
kind: library
doc: overview
slug: kubectx-kubens
part: 1
levels: [1, 2, 3, 4]
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# kubectx и kubens: контексты и пространства имён

🌐 **Русский** · [English](overview.en.md)

> Инструменты: `kubectx` и `kubens` — быстрое переключение контекстов и пространств имён в kubeconfig.

## Коротко

В `kubectl` контекст (кластер, пользователь и пространство имён) меняется длинной командой `kubectl config use-context …`, а пространство имён — `kubectl config set-context --current --namespace=…`. `kubectx` и `kubens` делают то же самое короткой командой, показывают список и запоминают предыдущее значение (`-`). Оба меняют **файл kubeconfig**, а не сессию терминала. Версия в примерах: kubectx 0.11.0 (собран через `go install`, `--version` печатает `v0.0.0+unknown`), kind, Kubernetes 1.37.0.

## Ключевые идеи

- `kubectx` — контексты, `kubens` — пространства имён текущего контекста.
- Без аргументов — список; `-c` — текущее значение; `-` — предыдущее.
- Переключение записывается в kubeconfig и действует на все терминалы, использующие этот файл.
- `kubectx NEW=OLD` переименовывает, `kubectx -d` удаляет контекст (записи кластера и пользователя остаются).
- `kubens` не даёт выбрать несуществующее пространство имён без `--force`.
- Для одной команды без переключения используйте `kubectl --context` и `-n`.

## Минимальный пример

```console
$ kubectl config set-context learn-dev --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-a
Context "learn-dev" created.
$ kubectl config set-context learn-prod --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-b
Context "learn-prod" created.
```

```console
$ kubectx learn-dev
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
$ kubectx learn-prod
✔ Switched to context "learn-prod".
$ kubectx -
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Часто переключаетесь между кластерами | `kubectx` |
| Одна команда в другом кластере | `kubectl --context … -n …` |
| Скрипт и CI | явные `--context`/`-n`, не переключение |
| Нельзя перепутать продакшен | отдельный kubeconfig или отдельный shell |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | список и переключение контекстов и пространств имён |
| [2. Продвинутая теория](advanced.ru.md) | переименование, удаление, отдельный shell, безопасность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes tools/kubectx-kubens level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes tools/kubectx-kubens level 6` |

## Связанные материалы

- [03 · Локальный кластер и kubectl](../../modules/03-local-cluster-and-kubectl/overview.ru.md)
- [10 · Пространства имён и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md)
- [k9s](../k9s/overview.ru.md)
- [stern](../stern/overview.ru.md)
