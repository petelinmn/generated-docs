---
title: "Квиз: мониторинг Kubernetes"
lang: ru
track: observability
kind: module
doc: quiz
slug: 12-kubernetes-monitoring
part: 3
tags: [observability, kubernetes, service-discovery, relabeling, prometheus-operator]
status: draft
updated: 2026-12-16
---

# Квиз: мониторинг Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько целей осталось?

- A) Три
- B) Одна
- C) Две
- D) Ни одной

<details><summary>Ответ</summary>

**B.** `web` отброшен.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `action: keep`?

- A) Хранит дольше
- B) Дублирует
- C) Оставляет только совпавшие цели
- D) Переименовывает

<details><summary>Ответ</summary>

**C.** Фильтр.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт kube-state-metrics?

- A) Логи
- B) Трассы
- C) Диски узла
- D) Состояние объектов

<details><summary>Ответ</summary>

**D.** Реплики, фазы.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что случается с `__meta_*`?

- A) Удаляются после relabeling
- B) Хранятся во всех рядах
- C) Пишутся в лог
- D) Шифруются

<details><summary>Ответ</summary>

**A.** Служебные.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как получить метку `namespace`?

- A) Из порта
- B) `target_label` из `__meta_kubernetes_namespace`
- C) Сама появится всегда
- D) Из имени job

<details><summary>Ответ</summary>

**B.** Как в примере.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что заменяет ручные конфигурации в Operator?

- A) `Ingress`
- B) `HPA`
- C) `ServiceMonitor` и `PodMonitor`
- D) `ConfigMap` приложения

<details><summary>Ответ</summary>

**C.** CRD.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Для чего `metrics-server`?

- A) Долгое хранение
- B) Алерты
- C) Дашборды
- D) HPA и `kubectl top`

<details><summary>Ответ</summary>

**D.** Не мониторинг.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что применяется после сбора?

- A) `metric_relabel_configs`
- B) `relabel_configs`
- C) `scrape_interval`
- D) `sd_configs`

<details><summary>Ответ</summary>

**A.** К рядам.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем опасен `labelmap` всех меток пода?

- A) Ничем
- B) Рост кардинальности
- C) Потеря целей
- D) Отказ TLS

<details><summary>Ответ</summary>

**B.** Чужие значения.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что нужно Prometheus для discovery?

- A) Доступ к etcd
- B) Ничего
- C) Права RBAC на чтение объектов
- D) Root на узлах

<details><summary>Ответ</summary>

**C.** API сервера.
→ [Экспертная](expert.ru.md)

</details>
