---
title: "Квиз: Canary и blue-green"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Квиз: Canary и blue-green

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему трафик идёт и в стабильные, и в canary-поды?

- A) Из-за одинаковых имён
- B) Селектор Service выбирает общую метку `app`
- C) Deployment делает это сам
- D) Это настраивает Ingress

<details><summary>Ответ</summary>

**B.** Service не знает о Deployment.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как увеличить долю canary в этой схеме?

- A) Переименовать Deployment
- B) Добавить Service
- C) Увеличить реплики canary
- D) Изменить порт

<details><summary>Ответ</summary>

**C.** Доля = доля подов.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает blue-green переключением?

- A) Удаление подов
- B) Рестарт kube-proxy
- C) Смена образа
- D) Изменение селектора Service

<details><summary>Ответ</summary>

**D.** Обе версии уже запущены.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько примерно ответов `v2` при 4 стабильных и 4 canary?

- A) Около половины
- B) Все
- C) Около 4
- D) Ни одного

<details><summary>Ответ</summary>

**A.** Подов поровну.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `sessionAffinity: ClientIP` искажает доли?

- A) Меняет DNS
- B) Все запросы клиента идут в один под
- C) Отключает canary
- D) Удваивает трафик

<details><summary>Ответ</summary>

**B.** Доля зависит от клиентов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как получить 1% трафика на новую версию без сотни подов?

- A) Метка `weight` у пода
- B) `maxSurge: 1%`
- C) Веса в Gateway API или mesh
- D) `replicas: 0.01`

<details><summary>Ответ</summary>

**C.** Service весов не поддерживает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что с уже открытыми соединениями после смены селектора?

- A) Мгновенно переключаются
- B) Сразу рвутся с ошибкой
- C) Дублируются
- D) Продолжают идти в старые поды

<details><summary>Ответ</summary>

**D.** Выбор делается при установке соединения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Кто выбирает под для соединения к Service?

- A) Правила на узле, запрограммированные kube-proxy
- B) API-сервер
- C) Scheduler
- D) Deployment

<details><summary>Ответ</summary>

**A.** API-сервер в пути трафика не участвует.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему доля 200 запросов не ровно 20%?

- A) Из-за probes
- B) Выбор случайный
- C) kube-proxy считает неверно
- D) Из-за DNS

<details><summary>Ответ</summary>

**B.** Выборка мала.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что из перечисленного даёт автоматический анализ метрик и откат?

- A) Service
- B) ConfigMap
- C) Argo Rollouts или Flagger
- D) Deployment

<details><summary>Ответ</summary>

**C.** Встроенный Deployment метрики не анализирует.
→ [Экспертная теория](expert.ru.md)

</details>
