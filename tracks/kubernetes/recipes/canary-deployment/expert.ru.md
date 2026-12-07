---
title: "Canary и blue-green: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Canary и blue-green: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Сравнение стратегий

| Стратегия | Как делится трафик | Ресурсы | Откат | Проверено |
|---|---|---|---|---|
| RollingUpdate | по мере замены подов | +`maxSurge` | `rollout undo` | [отдельный рецепт](../zero-downtime-deploy/overview.ru.md) |
| Recreate | всё сразу после простоя | 1× | повторный деплой | не запускалась |
| Canary репликами | по доле подов | +canary | `scale 0` | да |
| Blue-green | 100% переключением | 2× | вернуть селектор | да |
| Canary по весам (Gateway API, mesh) | точные проценты | +canary | изменить веса | нет |
| Argo Rollouts, Flagger | шаги и анализ метрик | +canary | автоматический | нет |

> ⚠️ Проверить: строки со статусом «нет» — по документации; не запускались.

## Внутреннее устройство

Контроллер EndpointSlice складывает в срезы адреса готовых подов, подходящих под селектор Service. kube-proxy программирует на узлах правила, выбирающие один из этих адресов для **нового соединения** (в режиме iptables — случайно с равной вероятностью). Поэтому доля трафика определяется числом подов и числом соединений, а не объёмом запросов.

> ⚠️ Проверить: поведение режимов IPVS и nftables и eBPF-реализаций отличается; здесь проверялся только кластер kind с настройками по умолчанию.

## Подвохи

- **Селектор Deployment неизменяем:** для blue-green меняют селектор Service, а не Deployment.
- **Уже открытые соединения не переключаются:** после смены селектора они продолжают идти в старые поды.
- **ConfigMap обновляется в поде с задержкой** и не перезапускает его.
- **200 запросов — малая выборка:** разброс долей нормален.
- **Метки должны различаться:** иначе два ReplicaSet конкурируют за поды.

> ⚠️ Проверить: поведение долгоживущих соединений при переключении — по документации; не проверялось.

## Компромиссы и альтернативы

- **Feature flags:** новое поведение включается в коде, без второго Deployment.
- **Теневой трафик (mirroring):** новая версия получает копию запросов без ответа пользователю.
- **Service mesh:** точное деление и метрики ценой сложности.

> ⚠️ Проверить: mirroring и service mesh — по документации; не запускались.

## Вопросы с собеседований

<details><summary>1. Как сделать canary без дополнительных инструментов?</summary>

Два Deployment с общей меткой, Service выбирает обе версии, доля задаётся числом реплик.

→ [basics](basics.ru.md#canary)

</details>

<details><summary>2. Чем canary отличается от blue-green?</summary>

Canary даёт часть трафика новой версии; blue-green переключает весь трафик разом.

→ [advanced](advanced.ru.md#blue-green)

</details>

<details><summary>3. Какая доля у 1 canary при 4 стабильных?</summary>

Около 20% в среднем, с разбросом.

→ [basics](basics.ru.md#canary)

</details>

<details><summary>4. Почему 1% репликами делать неудобно?</summary>

Нужно около сотни подов.

→ [advanced](advanced.ru.md#ограничения-canary-репликами)

</details>

<details><summary>5. Что делает `sessionAffinity: ClientIP`?</summary>

Привязывает клиента к одному поду, и доля версии зависит от числа клиентов.

→ [advanced](advanced.ru.md#привязка-клиента)

</details>

<details><summary>6. Переключаются ли открытые соединения при смене селектора?</summary>

Нет: правило выбирает под только для новых соединений.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>7. Можно ли поменять селектор Deployment?</summary>

Нет, он неизменяем; меняют селектор Service.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>8. Как получить точные проценты трафика?</summary>

Веса в Gateway API, Ingress-контроллере или service mesh.

→ [advanced](advanced.ru.md#точное-деление-трафика)

</details>

<details><summary>9. Как откатить canary?</summary>

Масштабировать canary до 0.

→ [basics](basics.ru.md#отмена)

</details>

<details><summary>10. Что нужно кроме самого canary?</summary>

Метрики и критерий успеха, иначе проверять нечего.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [20 · GitOps](../../modules/20-gitops/overview.ru.md)
- [06 · Services](../../modules/06-services/overview.ru.md)

## Источники

- [Kubernetes: Managing workloads](https://kubernetes.io/docs/concepts/workloads/management/)
- [Kubernetes: Virtual IPs and service proxies](https://kubernetes.io/docs/reference/networking/virtual-ips/)
- [Argo Rollouts: Concepts](https://argo-rollouts.readthedocs.io/en/stable/concepts/)
