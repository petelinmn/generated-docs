---
title: "Упражнения: k9s"
lang: ru
track: kubernetes
kind: library
doc: exercises
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Упражнения: k9s

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Описать под

**Задача:** в k9s откройте поды `learn-k9s` и посмотрите описание любого.

**Ожидаемый результат:** в k9s: `:pod learn-k9s` ⏎, `d`. Ниже — проверенный эквивалент `kubectl`.

<details><summary>Подсказка</summary>

команда `:pod` принимает пространство имён.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-k9s describe deploy web | grep -E '^(Name|Replicas|Selector):'
Name:                   web
Selector:               app=web
Replicas:               2 desired | 2 updated | 2 total | 2 available | 0 unavailable
```

</details>

## 2. 🟡 Перезапуск Deployment

**Задача:** перезапустите `web` из вида `:deploy`.

**Ожидаемый результат:** в k9s: `:deploy` ⏎, выберите `web`, `r`. Эквивалент ниже.

<details><summary>Подсказка</summary>

клавиша `r` — restart.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-k9s rollout restart deploy/web
deployment.apps/web restarted
$ kubectl -n learn-k9s rollout status deploy/web --timeout=180s
deployment "web" successfully rolled out
```

</details>

## 3. 🔴 Уборка

**Задача:** удалите пространство имён примера.

**Ожидаемый результат:** в k9s: `:ns` ⏎, выберите `learn-k9s`, `ctrl-d`. Эквивалент ниже.

<details><summary>Подсказка</summary>

`ctrl-d` спрашивает подтверждение.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete ns learn-k9s --wait=true
namespace "learn-k9s" deleted
```

</details>
