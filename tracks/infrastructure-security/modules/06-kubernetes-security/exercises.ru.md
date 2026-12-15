---
title: "Упражнения: безопасность Kubernetes"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
status: draft
updated: 2026-12-15
---

# Упражнения: безопасность Kubernetes

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Валидация

Запустите kubeconform на манифестах и объясните, почему «плохой» Pod валиден.

<details><summary>Подсказка</summary>

Схема, а не политика.

</details>

<details><summary>Решение</summary>

`kubeconform -strict -summary *.yaml`: все валидны, т.к. `privileged` — допустимое поле схемы; безопасность проверяют политики.

</details>

## 2. Исправление

Исправьте `pod-bad.yaml` до отсутствия замечаний модели.

<details><summary>Подсказка</summary>

Девять замечаний.

</details>

<details><summary>Решение</summary>

Убрать `hostNetwork`, `hostPath`, `privileged`; добавить `allowPrivilegeEscalation: false`, `runAsNonRoot`, `drop: [ALL]`, seccomp, закреплённый образ и лимиты.

</details>

## 3. RBAC

Напишите Role, дающую только чтение `configmaps` в одном пространстве имён.

<details><summary>Подсказка</summary>

`get`, `list`, `watch`.

</details>

<details><summary>Решение</summary>

`rules: [{apiGroups: [""], resources: [configmaps], verbs: [get, list, watch]}]` в `Role` с нужным namespace.

</details>

## 4. Сеть

Опишите политику, разрешающую входящий трафик на `db` только от `api` на порт 5432.

<details><summary>Подсказка</summary>

По образцу `allow-web-to-app`.

</details>

<details><summary>Решение</summary>

`podSelector: {matchLabels: {app: db}}`, `from: podSelector app=api`, `ports: TCP 5432`, плюс `default-deny`.

</details>
