---
title: "kubectx и kubens: продвинутая теория"
lang: ru
track: kubernetes
kind: library
doc: advanced
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx и kubens: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую теорию](basics.ru.md).

## Несуществующие значения

```console
$ kubectx nope; echo "exit=$?"
exit=1
error: failed to switch context: no context exists with the name: "nope"
```

```console
$ kubens no-such-ns; echo "exit=$?"
exit=1
error: no namespace exists with name "no-such-ns"
$ kubens no-such-ns --force
✔ Active namespace is "no-such-ns"
$ kubens -c
no-such-ns
$ kubens -u
✔ Active namespace is "default".
$ kubens -c
default
```

`kubens` проверяет, что пространство имён есть в кластере; `--force` записывает имя без проверки — это удобно, когда прав на список пространств имён нет, и опасно опечаткой. `kubens -u` возвращает `default`.

## Переименование

```console
$ kubectx stage=learn-dev
✔ Context learn-dev renamed to stage.
$ kubectx
kind-learn-k8s-1
learn-prod
stage
$ kubectx learn-dev=stage
✔ Context stage renamed to learn-dev.
```

## Удаление

```console
$ kubectl config set-context tmp --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1
Context "tmp" created.
$ kubectx -d tmp
✔ Deleted context tmp.
$ kubectx
kind-learn-k8s-1
learn-dev
learn-prod
$ kubectl config get-users -o name 2>/dev/null || kubectl config view -o jsonpath='{.users[*].name}'; echo
kind-learn-k8s-1
```

`kubectx -d` удаляет только запись контекста: кластер и пользователь остаются в файле.

## Сброс текущего контекста

```console
$ kubectx -u
✔ Active context unset for kubectl.
$ kubectx -c; echo "exit=$?"
exit=1
error: current-context is not set
$ kubectx learn-dev
✔ Switched to context "learn-dev".
```

После `-u` команды `kubectl` не знают, к какому кластеру подключаться, пока вы снова не выберете контекст — это защита от случайной команды.

## То же без kubectx

```console
$ kubectl config use-context learn-dev
Switched to context "learn-dev".
$ kubectl config set-context --current --namespace=learn-ctx-a
Context "learn-dev" modified.
$ kubectl config view --minify -o jsonpath='{.contexts[0].context.namespace}'; echo
learn-ctx-a
```

## Без переключения

Для одной команды переключать контекст не нужно:

```console
$ kubectl --context learn-prod config view --minify -o jsonpath='{.contexts[0].name}'; echo
learn-prod
$ kubectx -c
learn-dev
```

Флаг `--context` действует на один вызов и ничего не записывает.

## Изоляция терминала

Переключение меняет общий файл. Чтобы два терминала смотрели в разные кластеры, дайте каждому свой файл через `KUBECONFIG`:

```console
$ cp "$KUBECONFIG" ./one-off && KUBECONFIG=./one-off kubectx learn-prod && KUBECONFIG=./one-off kubectx -c
learn-prod
✔ Switched to context "learn-prod".
$ kubectx -c
learn-dev
```

Переключение в копии не затронуло основной файл. `kubectx -s <имя>` открывает shell, ограниченный одним контекстом.

> ⚠️ Проверить: `kubectx -s` и `-r` (shell только для чтения) открывают интерактивный shell и здесь не запускались.

## Частые ошибки

- **Считать, что переключение действует только в этом окне:** меняется файл kubeconfig.
- **Переключаться в скриптах:** скрипт зависит от состояния машины; задавайте `--context` явно.
- **Опечатка с `kubens --force`:** команды уйдут в несуществующее пространство имён.
- **Удалить контекст и думать, что удалены учётные данные.**

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [10 · Пространства имён и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [kubectl config](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_config/)
