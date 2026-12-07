---
title: "Упражнения: Preview-окружение для pull request"
lang: ru
track: cicd
kind: recipe
doc: exercises
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Упражнения: Preview-окружение для pull request

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Проверить уборку

**Задача:** есть окружения 21 и 22, открыт только 22.

**Ожидаемый результат:** удаляется только `pr-21`.

<details><summary>Подсказка</summary>

переменная `OPEN_PRS`.

</details>

<details><summary>Решение</summary>

```console
$ OPEN_PRS='22' bash preview-sweep.sh
delete pr-21
namespace "pr-21" deleted
keep pr-22
```

</details>

## 2. Метки окружения

**Задача:** покажите метки namespace окружения 31.

**Ожидаемый результат:** `preview=true` и `pr=31`.

<details><summary>Подсказка</summary>

`--show-labels`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl get namespace pr-31 --show-labels
NAME    STATUS   AGE   LABELS
pr-31   Active   2s    kubernetes.io/metadata.name=pr-31,pr=31,preview=true
```

</details>

## 3. Удаление при закрытии

**Задача:** отдельный workflow только для `closed`.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`types: [closed]`.

</details>

<details><summary>Решение</summary>

`.github/workflows/preview.yml`:

```yaml
on:
  pull_request:
    types: [closed]
jobs:
  down:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: bash preview-down.sh "$PR"
        env:
          PR: ${{ github.event.pull_request.number }}
```

</details>
