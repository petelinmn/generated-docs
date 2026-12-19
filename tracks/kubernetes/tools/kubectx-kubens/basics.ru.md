---
title: "kubectx и kubens: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx и kubens: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Для первого знакомства. Примеры выполнены с копией kubeconfig, чтобы не менять рабочую конфигурацию; в ней созданы контексты `learn-dev` и `learn-prod` к одному кластеру kind.

## Установка

Это два бинарных файла из одного репозитория: релизы GitHub, `brew install kubectx` (ставит оба), `kubectl krew install ctx ns` (команды `kubectl ctx` и `kubectl ns`). Если установлен `fzf`, запуск без аргументов открывает интерактивный выбор.

> ⚠️ Проверить: интерактивный режим с `fzf` и установка через krew здесь не запускались.

## Подготовка контекстов

```console
$ kubectl config set-context learn-dev --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-a
Context "learn-dev" created.
$ kubectl config set-context learn-prod --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-b
Context "learn-prod" created.
```

## Список и переключение

```console
$ kubectx
kind-learn-k8s-1
learn-dev
learn-prod
$ kubectx -c
kind-learn-k8s-1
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

`kubectx -` возвращает предыдущий контекст.

## Пространства имён

`kubens` меняет пространство имён **в текущем контексте**:

```console
$ kubens | grep learn
learn-ctx-a
learn-ctx-b
```

```console
$ kubens -c
learn-ctx-a
$ kubens learn-ctx-b
✔ Active namespace is "learn-ctx-b"
$ kubens -c
learn-ctx-b
$ kubens -
✔ Active namespace is "learn-ctx-a"
$ kubens -c
learn-ctx-a
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Локальный кластер и kubectl](../../modules/03-local-cluster-and-kubectl/overview.ru.md)

## Источники

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [Kubernetes: Organizing cluster access using kubeconfig](https://kubernetes.io/docs/concepts/configuration/organize-cluster-access-kubeconfig/)
