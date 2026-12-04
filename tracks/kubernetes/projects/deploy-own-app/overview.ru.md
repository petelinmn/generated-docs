---
title: "Проект: деплой своего приложения"
lang: ru
track: kubernetes
kind: project
doc: overview
slug: deploy-own-app
part: 2
tags: [kubernetes, helm, deployment, kind, probes]
status: draft
updated: 2026-12-04
---

# Проект: деплой своего приложения

🌐 **Русский** · [English](overview.en.md)

> Берём приложение из других треков — например, [REST-сервис на FastAPI](../../../python/projects/fastapi-service/overview.ru.md) — и доводим его до Helm-чарта в локальном кластере kind. Закрепляет Deployment, Service, конфигурацию, пробы и Helm.

**Закрепляет модули:** [05 · Deployments](../../modules/05-deployments/overview.ru.md), [06 · Services](../../modules/06-services/overview.ru.md), [07 · Конфигурация и секреты](../../modules/07-config-and-secrets/overview.ru.md), [11 · Пробы и ресурсы](../../modules/11-probes-and-resources/overview.ru.md), [13 · Helm](../../modules/13-helm/overview.ru.md)  
**Время:** ~6–8 ч

## Требования

### Обязательные

- Приложение собрано в образ и загружено в кластер kind (образ с префиксом `learn/`, namespace `learn-proj`).
- Манифесты: Deployment (2 реплики), Service, ConfigMap для настроек и Secret для ключа (значение — не в репозитории).
- Пробы startup, readiness и liveness; requests и limits ресурсов.
- Те же манифесты оформлены как Helm-чарт с `values.yaml` для образа, числа реплик и ресурсов.
- Проверка: `helm lint`, `helm template | kubeconform`, доступ к приложению через `kubectl port-forward` на свободный порт.

### Дополнительные

- Обновление без простоя (`maxUnavailable: 0`) и проверка при выкладке новой версии.
- Ingress или Gateway API на локальном домене.
- PodDisruptionBudget.

## Архитектура

```mermaid
flowchart LR
    I[Image in kind] --> D[Deployment x2]
    C[ConfigMap] --> D
    S[Secret] --> D
    D --> SV[Service]
    H[Helm chart] -.renders.-> D
    SV --> PF[port-forward]
```

Чарт не содержит секретов: значение ключа передаётся при установке и не хранится в `values.yaml` репозитория.

## Этапы

1. С
2. о
3. б
4. е
5. р
6. и
7. т
8. е
9.  
10. о
11. б
12. р
13. а
14. з
15.  
16. и
17.  
18. з
19. а
20. г
21. р
22. у
23. з
24. и
25. т
26. е
27.  
28. е
29. г
30. о
31.  
32. в
33.  
34. k
35. i
36. n
37. d
38. .

## Критерии готовности

- П
- о
- д
-  
- г
- о
- т
- о
- в
-  
- т
- о
- л
- ь
- к
- о
-  
- п
- о
- с
- л
- е
-  
- п
- р
- о
- х
- о
- ж
- д
- е
- н
- и
- я
-  
- r
- e
- a
- d
- i
- n
- e
- s
- s
- -
- п
- р
- о
- б
- ы
- .

## Подсказки

<details><summary>Застрял на образе в kind</summary>

Образ из локального Docker не виден кластеру сам: загрузите его командой `kind load docker-image` и укажите `imagePullPolicy: IfNotPresent` ([03 · Локальный кластер](../../modules/03-local-cluster-and-kubectl/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
