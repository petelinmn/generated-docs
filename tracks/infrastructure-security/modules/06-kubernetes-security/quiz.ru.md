---
title: "Квиз: безопасность Kubernetes"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
status: draft
updated: 2026-12-15
---

# Квиз: безопасность Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что связывает RoleBinding?

- A) Pod и образ
- B) субъект и роль
- C) сеть и порт
- D) узел и диск

<details><summary>Ответ</summary>

**B.** Субъект получает права роли.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой профиль Pod Security самый строгий?

- A) privileged
- B) baseline
- C) default
- D) restricted

<details><summary>Ответ</summary>

**D.** Цель — restricted.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Зачем `runAsNonRoot: true`?

- A) процесс не запустится от root
- B) включает root
- C) включает сеть
- D) отключает seccomp

<details><summary>Ответ</summary>

**A.** Минимум прав.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает политика default-deny?

- A) открывает всё
- B) шифрует
- C) закрывает трафик по умолчанию
- D) удаляет Pod

<details><summary>Ответ</summary>

**C.** Затем явные разрешения.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что проверил kubeconform?

- A) безопасность
- B) соответствие схеме
- C) права RBAC
- D) сеть

<details><summary>Ответ</summary>

**B.** 7 из 7 валидны, включая опасный Pod.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какой порядок внедрения Pod Security Admission?

- A) сразу enforce
- B) сразу privileged
- C) warn/audit, затем enforce
- D) только audit

<details><summary>Ответ</summary>

**C.** Исправить нарушения до запрета.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какое право в RBAC особенно опасно?

- A) чтение `secrets` и wildcard
- B) чтение `configmaps`
- C) `get` для namespaces
- D) `list` для events

<details><summary>Ответ</summary>

**A.** Модель находит оба.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Для чего Kyverno/Gatekeeper?

- A) сеть
- B) хранение
- C) журналы
- D) политики допуска как код

<details><summary>Ответ</summary>

**D.** Те же правила в CI.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Где не должно быть токена ServiceAccount?

- A) у всех
- B) в Pod'е, которому API не нужен
- C) у API-сервера
- D) в etcd

<details><summary>Ответ</summary>

**B.** `automountServiceAccountToken: false`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что произойдёт с NetworkPolicy при CNI без её поддержки?

- A) будет ошибка
- B) применится частично
- C) принимается, но не действует
- D) удалится

<details><summary>Ответ</summary>

**C.** Нужен поддерживающий плагин.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что стоит между авторизацией и записью в etcd?

- A) сеть
- B) журнал
- C) планировщик
- D) admission-контроллеры

<details><summary>Ответ</summary>

**D.** Мутирующие, затем проверяющие.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что включает `allowPrivilegeEscalation: false` на уровне ядра?

- A) `no_new_privs`
- B) seccomp
- C) namespaces
- D) cgroups

<details><summary>Ответ</summary>

**A.** Связь с безопасностью контейнеров.
→ [Экспертная](expert.ru.md)

</details>
