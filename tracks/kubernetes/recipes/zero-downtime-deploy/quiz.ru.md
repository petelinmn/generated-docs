---
title: "Квиз: Деплой без простоя"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Квиз: Деплой без простоя

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что в первую очередь не даёт слать трафик на неготовый под?

- A) `replicas`
- B) Readiness probe
- C) Liveness probe
- D) PDB

<details><summary>Ответ</summary>

**B.** Liveness перезапускает, PDB ограничивает выселения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает `maxUnavailable: 0`?

- A) Новые поды не создаются
- B) Старые не удаляются никогда
- C) Все желаемые поды остаются доступными во время обновления
- D) Обновление запрещено

<details><summary>Ответ</summary>

**C.** Новые создаются сверх нормы (`maxSurge`).
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой командой откатить Deployment?

- A) `kubectl rollback`
- B) `kubectl delete rs`
- C) `kubectl set image --previous`
- D) `kubectl rollout undo`

<details><summary>Ответ</summary>

**D.** История — `kubectl rollout history`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем в примере `sleep 5` перед nginx?

- A) Имитация медленного старта
- B) Требование nginx
- C) Для PDB
- D) Для логов

<details><summary>Ответ</summary>

**A.** Это показывает, зачем readiness.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем пауза `preStop`?

- A) Её требует PDB
- B) Под убирают из Service одновременно с завершением
- C) Чтобы быстрее стартовать
- D) Чтобы сохранить логи

<details><summary>Ответ</summary>

**B.** Пока правила не обновились, запросы идут в под.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что ограничивает PDB?

- A) `kubectl delete pod`
- B) Число реплик
- C) Добровольные выселения
- D) Падения узлов

<details><summary>Ответ</summary>

**C.** Eviction API проверяет бюджет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Образ не существует, `maxUnavailable: 0`. Что увидят пользователи?

- A) Полный простой
- B) Половину ошибок
- C) Новую версию
- D) Работающую старую версию

<details><summary>Ответ</summary>

**D.** Старые поды не удаляются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем плох PDB `minAvailable` равный числу реплик?

- A) Блокирует выселение и обслуживание узлов
- B) Удваивает поды
- C) Отключает probes
- D) Ничем

<details><summary>Ответ</summary>

**A.** Eviction всегда отклоняется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Когда пошлют SIGKILL?

- A) Никогда
- B) По истечении `terminationGracePeriodSeconds`
- C) Сразу вместе с SIGTERM
- D) После `minReadySeconds`

<details><summary>Ответ</summary>

**B.** Пауза `preStop` входит в этот срок.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что откатывает `rollout undo`?

- A) Данные базы
- B) ConfigMap
- C) Шаблон подов из прежней ревизии
- D) Все объекты в namespace

<details><summary>Ответ</summary>

**C.** Внешнее состояние не откатывается.
→ [Экспертная теория](expert.ru.md)

</details>
