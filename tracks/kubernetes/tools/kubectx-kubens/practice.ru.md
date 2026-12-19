---
title: "Практикум: kubectx и kubens"
lang: ru
track: kubernetes
kind: library
doc: practice
slug: kubectx-kubens
part: 1
tags: [kubectx, kubens, kubeconfig, context, namespace, practice]
versions: "kubectx 0.11.0, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: kubectx и kubens

🌐 **Русский** · [English](practice.en.md)

Здесь все команды материала идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён. Весь практикум работает с отдельной копией kubeconfig в `/tmp/kx`: ваш `~/.kube/config` не меняется, даже если что-то пойдёт не так.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md). Утилиты кладём во временную папку `/tmp/kx/bin` (одна из двух команд):

```bash
mkdir -p /tmp/kx/bin && cd /tmp/kx
# Linux / WSL
for t in kubectx kubens; do curl -sSL https://github.com/ahmetb/kubectx/releases/download/v0.11.0/${t}_v0.11.0_linux_x86_64.tar.gz | tar -xz -C /tmp/kx/bin $t; done
# Git Bash on Windows
for t in kubectx kubens; do curl -sSL -o $t.zip https://github.com/ahmetb/kubectx/releases/download/v0.11.0/${t}_v0.11.0_windows_x86_64.zip && unzip -o -q $t.zip $t.exe -d /tmp/kx/bin; done
```

```bash
export PATH=/tmp/kx/bin:$PATH                  # only for this terminal
kind get kubeconfig --name learn > config      # a separate kubeconfig with one context
export KUBECONFIG=/tmp/kx/config               # kubectl, kubectx and kubens now use only this file
kubectx --version
kubens --version
kubectx
```

```text
0.11.0
0.11.0
kind-learn
```

Два контекста к тому же кластеру с разными namespace по умолчанию:

```bash
kubectl create namespace learn-ctx-a
kubectl create namespace learn-ctx-b
kubectl config set-context learn-dev --cluster=kind-learn --user=kind-learn --namespace=learn-ctx-a
kubectl config set-context learn-prod --cluster=kind-learn --user=kind-learn --namespace=learn-ctx-b
```

```text
namespace/learn-ctx-a created
namespace/learn-ctx-b created
Context "learn-dev" created.
Context "learn-prod" created.
```

## Часть 1. Контексты

```bash
kubectx                  # list
kubectx -c               # current
kubectx learn-dev
kubectx -c
kubectx learn-prod
kubectx -                # back to the previous one
kubectx -c
```

```text
kind-learn
learn-dev
learn-prod
kind-learn
✔ Switched to context "learn-dev".
learn-dev
✔ Switched to context "learn-prod".
✔ Switched to context "learn-dev".
learn-dev
```

## Часть 2. Пространства имён

`kubens` меняет namespace по умолчанию текущего контекста:

```bash
kubens | grep learn-ctx
kubens -c
kubectl run probe -n learn-ctx-a --image=busybox:1.37 -- sleep 600
kubectl get pods                     # no -n: the context namespace learn-ctx-a
kubens learn-ctx-b
kubens -c
kubectl get pods
kubens -                             # back to learn-ctx-a
kubens -c
```

```text
learn-ctx-a
learn-ctx-b
learn-ctx-a
pod/probe created
NAME    READY   STATUS              RESTARTS   AGE
probe   0/1     ContainerCreating   0          0s
✔ Active namespace is "learn-ctx-b"
learn-ctx-b
No resources found in learn-ctx-b namespace.
✔ Active namespace is "learn-ctx-a"
learn-ctx-a
```

Сообщения `✔ …` печатаются в stderr: `> /dev/null` их не скрывает, нужен `2>&1`.

## Часть 3. Несуществующие значения

```bash
kubectx nope; echo "exit=$?"
kubens no-such-ns; echo "exit=$?"
kubens no-such-ns --force            # no check, the namespace is simply written
kubens -c
kubectl get pods
kubens -u                            # unset: back to default
kubens -c
kubens learn-ctx-a
```

```text
error: failed to switch context: no context exists with the name: "nope"
exit=1
error: no namespace exists with name "no-such-ns"
exit=1
✔ Active namespace is "no-such-ns"
no-such-ns
No resources found in no-such-ns namespace.
✔ Active namespace is "default".
default
✔ Active namespace is "learn-ctx-a"
```

С `--force` опечатка не видна: `kubectl` просто показывает пустой namespace.

## Часть 4. Переименование, удаление, сброс

```bash
kubectx stage=learn-dev              # new=old
kubectx
kubectx learn-dev=stage
kubectl config set-context tmp --cluster=kind-learn --user=kind-learn
kubectx -d tmp
kubectx
kubectl config get-users             # the user stays: -d deletes only the context
```

```text
✔ Context learn-dev renamed to stage.
kind-learn
learn-prod
stage
✔ Context stage renamed to learn-dev.
Context "tmp" created.
✔ Deleted context tmp.
kind-learn
learn-dev
learn-prod
NAME
kind-learn
```

Без текущего контекста `kubectl` идёт на `localhost:8080`:

```bash
kubectx -u
kubectx -c; echo "exit=$?"
kubectl get pods 2>&1 | tail -1
kubectx learn-dev
```

```text
✔ Active context unset for kubectl.
error: current-context is not set
exit=1
Unable to connect to the server: dial tcp [::1]:8080: connectex: No connection could be made because the target machine actively refused it.
✔ Switched to context "learn-dev".
```

В Linux последняя строка выглядит как `… dial tcp 127.0.0.1:8080: connect: connection refused`.

## Часть 5. То же без kubectx и без переключения

```bash
kubens -c
kubectl config use-context learn-prod
kubectl config set-context --current --namespace=learn-ctx-a
kubectl config view --minify -o jsonpath='{.contexts[0].context.namespace}'; echo
kubectl config set-context --current --namespace=learn-ctx-b   # put it back
kubectx learn-dev
kubectl --context learn-prod get pods            # one command in another context
kubectl -n learn-ctx-a get pods --no-headers     # one command in another namespace
kubectx -c
```

```text
learn-ctx-a
Switched to context "learn-prod".
Context "learn-prod" modified.
learn-ctx-a
Context "learn-prod" modified.
✔ Switched to context "learn-dev".
No resources found in learn-ctx-b namespace.
probe   1/1   Running   0     12s
learn-dev
```

`kubens` меняет namespace только текущего контекста, а имя контекста ничего не говорит о кластере — смотрите колонки:

```bash
kubens default
kubectl config get-contexts
kubectx learn-prod 2>&1 && kubens -c
kubectx learn-dev
```

```text
✔ Active namespace is "default"
CURRENT   NAME         CLUSTER      AUTHINFO     NAMESPACE
          kind-learn   kind-learn   kind-learn
*         learn-dev    kind-learn   kind-learn   default
          learn-prod   kind-learn   kind-learn   learn-ctx-b
✔ Switched to context "learn-prod".
learn-ctx-b
✔ Switched to context "learn-dev".
```

## Часть 6. Изоляция терминала

Выбор контекста хранится в файле и общий для всех терминалов с тем же `KUBECONFIG`. Копия файла даёт независимый выбор:

```bash
cp "$KUBECONFIG" ./one-off
KUBECONFIG=./one-off kubectx learn-prod && KUBECONFIG=./one-off kubectx -c
kubectx -c                                       # the main file is unchanged
grep current-context config one-off
```

```text
✔ Switched to context "learn-prod".
learn-prod
learn-dev
config:current-context: learn-dev
one-off:current-context: learn-prod
```

Копия содержит те же учётные данные, что и исходный файл: храните и удаляйте её так же бережно.

## Убрать за собой

```bash
kubectl --context kind-learn delete namespace learn-ctx-a learn-ctx-b
unset KUBECONFIG                                 # back to ~/.kube/config
cd ~ && rm -rf /tmp/kx                           # the tools, config and one-off
kubectl config current-context                   # your usual context, untouched
```

```text
namespace "learn-ctx-a" deleted
namespace "learn-ctx-b" deleted
kind-learn
```

Новый терминал вернёт и прежний `PATH`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- kubeconfig и контексты: [практикум модуля 03](../../modules/03-local-cluster-and-kubectl/practice.ru.md)
