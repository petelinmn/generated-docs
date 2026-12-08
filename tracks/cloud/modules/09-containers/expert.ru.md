---
title: "09 · Контейнеры в Azure: экспертная теория"
lang: ru
track: cloud
kind: module
doc: expert
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Контейнеры в Azure: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что управляет Azure в AKS

Control plane (API server, etcd, scheduler, контроллеры) управляется Azure. Узлы — это виртуальные машины, за которые вы платите.

| Уровень | Особенность |
|---|---|
| Free | все возможности, без финансово гарантированного SLA |
| Standard | uptime SLA, до 5000 узлов |
| Premium | плюс долгосрочная поддержка версий |

**System node pool** держит системные поды (например, CoreDNS), **user node pool** — ваши приложения. Обновления версий Kubernetes и образов узлов — ваша ответственность, даже если Azure автоматизирует их.

## Workload identity

Под получает токен Entra ID через федерацию: кластер выступает поставщиком OIDC, а managed identity доверяет конкретной service account.

```yaml
apiVersion: v1
kind: ServiceAccount
metadata:
  name: api
  annotations:
    azure.workload.identity/client-id: "<client-id of the managed identity>"
---
# in the pod template of the Deployment
metadata:
  labels:
    azure.workload.identity/use: "true"
spec:
  serviceAccountName: api
```

Метка пода обязательна: по ней webhook добавляет токен и переменные окружения, а `DefaultAzureCredential` подхватывает их как workload identity. Это заменяет секреты в кластере и прежний механизм pod-managed identity.

> ⚠️ Проверить: 

## Поставка и соответствия

- Приложению и кластеру давайте права на pull ролью, а не паролем реестра.
- Сканируйте образы и обновляйте базовые.
- Собирайте один раз и продвигайте тот же digest по средам.

| Azure | AWS | Google Cloud |
|---|---|---|
| Container Registry | ECR | Artifact Registry |
| Container Apps | Fargate, App Runner | Cloud Run |
| AKS | EKS | GKE |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем тег отличается от digest?</summary>

Тег можно переназначить, digest определяется содержимым.

→ [основы](basics.ru.md#теги-и-digest)

</details>

<details><summary>2. Можно ли собрать образ без локального Docker?</summary>

Да, `az acr build`.

→ [основы](basics.ru.md#container-registry)

</details>

<details><summary>3. Когда AKS, а не Container Apps?</summary>

Когда нужен Kubernetes API.

→ [основы](basics.ru.md#где-запускать)

</details>

<details><summary>4. Что создаёт новую ревизию?</summary>

Изменение шаблона приложения.

→ [продвинутая](advanced.ru.md#ревизии-container-apps)

</details>

<details><summary>5. Что происходит при неудачном обновлении в Single?</summary>

Трафик остаётся на старой ревизии.

→ [продвинутая](advanced.ru.md#ревизии-container-apps)

</details>

<details><summary>6. Почему не проверять базу в liveness?</summary>

Сбой базы перезапустит всё.

→ [продвинутая](advanced.ru.md#проверки-здоровья)

</details>

<details><summary>7. Что делает неудачная readiness?</summary>

Убирает из балансировки.

→ [продвинутая](advanced.ru.md#проверки-здоровья)

</details>

<details><summary>8. Кто управляет control plane AKS?</summary>

Azure.

→ [эксперт](expert.ru.md#что-управляет-azure-в-aks)

</details>

<details><summary>9. Как под получает доступ к Azure без секрета?</summary>

Workload identity с федерацией.

→ [эксперт](expert.ru.md#workload-identity)

</details>

<details><summary>10. Что значит «собрать один раз»?</summary>

Продвигать тот же digest по средам.

→ [эксперт](expert.ru.md#поставка-и-соответствия)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [Образы и registry в Docker](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Публикация образа в CI](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [Registry SKUs](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus)
- [ACR Tasks](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-tasks-overview)
- [Container Apps revisions](https://learn.microsoft.com/en-us/azure/container-apps/revisions)
- [Container options comparison](https://learn.microsoft.com/en-us/azure/container-apps/compare-options)
- [AKS core concepts](https://learn.microsoft.com/en-us/azure/aks/core-aks-concepts)
- [AKS workload identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)
