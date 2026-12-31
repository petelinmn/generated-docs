---
title: "Упражнения: 12 · Поставка и обновление"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Поставка и обновление

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. План обновления

**Задача:** в `v2` поле `image` стало структурой. Составьте план двух выпусков.

<details>
<summary>Подсказка</summary>


Пользователи не должны менять манифесты в день выпуска.


</details>

<details>
<summary>Решение</summary>


Выпуск 1: CRD отдаёт `v1` и `v2`, хранит `v1`, работает вебхук преобразования; `v1` помечена устаревшей. Проверить откат. Выпуск 2: хранимой становится `v2`, оператор перезаписывает объекты и исправляет `storedVersions`. Удалить `v1` — в третьем, когда по журналу аудита её никто не запрашивает.


</details>

## 2. Удаление без остатков

**Задача:** напишите последовательность команд, которая убирает оператор и все его следы.

<details>
<summary>Решение</summary>


```bash
kubectl delete teashops --all --all-namespaces   # the operator still runs and removes its finalizers
helm uninstall teashop -n teashop
kubectl delete crd teashops.shop.example.com
kubectl delete namespace teashop
```

Перед последней командой посмотрите, что ещё лежит в пространстве имён.


</details>

## 3. Поле с ограничением

**Задача:** нужно запретить `replicas` больше 5, а раньше было можно до 10. Как это сделать, не сломав магазины с 8 репликами?

<details>
<summary>Подсказка</summary>


Правило CEL видит прежнее значение.


</details>

<details>
<summary>Решение</summary>


Добавить на `spec` правило, которое срабатывает только при увеличении: `self.replicas <= 5 || (oldSelf.hasValue() && self.replicas <= oldSelf.value().replicas)` с `optionalOldSelf: true`. Новые магазины ограничены пятью, старые могут уменьшать число. Для полного запрета — новая версия и перевод объектов.


</details>
