---
title: "Упражнения: kubectx и kubens"
lang: ru
track: kubernetes
kind: library
doc: exercises
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Упражнения: kubectx и kubens

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Переключение туда и обратно

**Задача:** переключитесь на `learn-prod` и вернитесь одной командой.

**Ожидаемый результат:** текущим снова становится предыдущий контекст.

<details><summary>Подсказка</summary>

`kubectx -`.

</details>

<details><summary>Решение</summary>

```console
$ kubectx learn-dev
✔ Switched to context "learn-dev".
$ kubectx learn-prod
✔ Switched to context "learn-prod".
$ kubectx -
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
```

</details>

## 2. 🟡 Проверка без переключения

**Задача:** узнайте пространство имён контекста `learn-prod`, не переключаясь.

**Ожидаемый результат:** `learn-ctx-b`, текущий контекст не изменился.

<details><summary>Подсказка</summary>

`kubectl config view --minify --context`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl config view --minify --context learn-prod -o jsonpath='{.contexts[0].context.namespace}'; echo
learn-ctx-b
$ kubectx -c
learn-dev
```

</details>

## 3. 🔴 Изолированный терминал

**Задача:** сделайте копию kubeconfig и переключите пространство имён только в ней.

**Ожидаемый результат:** в основном файле значение не меняется.

<details><summary>Подсказка</summary>

`KUBECONFIG=./copy kubens …`.

</details>

<details><summary>Решение</summary>

```console
$ cp "$KUBECONFIG" ./copy
$ KUBECONFIG=./copy kubens learn-ctx-b
✔ Active namespace is "learn-ctx-b"
$ KUBECONFIG=./copy kubens -c
learn-ctx-b
$ kubens -c
learn-ctx-a
```

</details>
