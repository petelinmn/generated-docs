---
title: "Деплой без простоя: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Деплой без простоя: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник параметров

| Параметр | Назначение | Значение по умолчанию |
|---|---|---|
| `strategy.type` | `RollingUpdate` или `Recreate` | `RollingUpdate` |
| `maxSurge` | сколько подов сверх `replicas` | 25% |
| `maxUnavailable` | сколько подов может быть недоступно | 25% |
| `minReadySeconds` | сколько под должен быть готов, чтобы считаться доступным | 0 |
| `progressDeadlineSeconds` | когда обновление считается зависшим | 600 |
| `revisionHistoryLimit` | сколько старых ReplicaSet хранить | 10 |
| `terminationGracePeriodSeconds` | время до SIGKILL | 30 |
| PDB `minAvailable` / `maxUnavailable` | ограничение добровольных прерываний | — |
| PDB `unhealthyPodEvictionPolicy` | можно ли выселять неготовые поды | `IfHealthyBudget` |

> ⚠️ Проверить: значения по умолчанию взяты из документации Kubernetes и в этих примерах не выводились из API.

## Внутреннее устройство

Deployment создаёт новый ReplicaSet и по шагам увеличивает его, уменьшая старый, соблюдая `maxSurge` и `maxUnavailable`. «Доступным» считается под, готовый не меньше `minReadySeconds`. Service видит поды через EndpointSlice: в него попадают только готовые. Eviction API проверяет PDB и отвечает `429`, если бюджет исчерпан; обычное удаление пода PDB не проверяет.

## Подвохи

- **`maxSurge: 0` и `maxUnavailable: 0` одновременно запрещены:** обновление не смогло бы двигаться.
- **Нужны свободные ресурсы под surge:** иначе новый под `Pending` и обновление стоит.
- **`kubectl rollout status` завершается с ошибкой по тайм-ауту, но обновление продолжается.**
- **Откат не возвращает ConfigMap и миграции БД** — только шаблон подов.
- **Соединения keep-alive** к старому поду переживают его удаление из EndpointSlice.

> ⚠️ Проверить: поведение долгоживущих соединений зависит от клиента и сетевого плагина; не проверялось.

## Компромиссы и альтернативы

- **Recreate:** проще, но простой.
- **Blue-green и canary:** управляемое переключение и проверка на части трафика, больше ресурсов.
- **Argo Rollouts, Flagger:** автоматизация canary по метрикам.

> ⚠️ Проверить: возможности Argo Rollouts и Flagger — по документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Достаточно ли rolling update для обновления без простоя?</summary>

Нет: нужны readiness probe, подходящие `maxUnavailable`/`maxSurge`, пауза перед завершением и обработка SIGTERM.

→ [basics](basics.ru.md#что-здесь-важно)

</details>

<details><summary>2. Что происходит без readiness probe?</summary>

Под считается готовым сразу после старта контейнера и получает трафик раньше, чем слушает порт.

→ [basics](basics.ru.md#наивное-обновление)

</details>

<details><summary>3. Зачем `preStop: sleep`?</summary>

Под убирают из Service параллельно с завершением; пауза даёт правилам обновиться.

→ [advanced](advanced.ru.md#завершение-пода)

</details>

<details><summary>4. Что делает `maxUnavailable: 0`?</summary>

Не даёт удалить старый под, пока новый не станет доступным.

→ [basics](basics.ru.md#что-здесь-важно)

</details>

<details><summary>5. Что защищает PDB?</summary>

От добровольных прерываний (eviction, drain), не от сбоев и не от `delete pod`.

→ [advanced](advanced.ru.md#poddisruptionbudget)

</details>

<details><summary>6. Что ответит eviction API при исчерпанном бюджете?</summary>

Отказ (`429`): выселение нарушило бы PDB.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>7. Что будет при обновлении на несуществующий образ с `maxUnavailable: 0`?</summary>

Новый под не готов, старые продолжают обслуживать; обновление зависает.

→ [advanced](advanced.ru.md#неудачное-обновление-и-откат)

</details>

<details><summary>8. Можно ли `maxSurge: 0` и `maxUnavailable: 0`?</summary>

Нет, API отклоняет такое сочетание.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Откатывает ли `rollout undo` ConfigMap и БД?</summary>

Нет, только шаблон подов.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Почему сигнал может не дойти до приложения?</summary>

Процесс запущен через shell без `exec`, и SIGTERM получает shell.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [20 · GitOps](../../modules/20-gitops/overview.ru.md)
- [21 · Диагностика](../../modules/21-troubleshooting/overview.ru.md)

## Источники

- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kubernetes: Specifying a Disruption Budget](https://kubernetes.io/docs/tasks/run-application/configure-pdb/)
