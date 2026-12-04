---
title: "Проект: полноценный кластер"
lang: ru
track: kubernetes
kind: project
doc: overview
slug: full-stack-cluster
part: 3
tags: [kubernetes, gateway-api, observability, gitops, security]
status: draft
updated: 2026-12-04
---

# Проект: полноценный кластер

🌐 **Русский** · [English](overview.en.md)

> Собираем в kind «рабочий» кластер: вход через Gateway API, мониторинг, GitOps и политики безопасности. Закрепляет сетевой вход, наблюдаемость, GitOps и защиту.

**Закрепляет модули:** [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md), [10 · Namespaces и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md), [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md), [17 · Безопасность](../../modules/17-security/overview.ru.md), [20 · GitOps](../../modules/20-gitops/overview.ru.md)  
**Время:** ~10–14 ч

## Требования

### Обязательные

- Кластер kind (имя с префиксом `learn-`) с демонстрационным приложением из двух сервисов.
- Вход через Gateway API: маршрутизация по пути к двум сервисам.
- Мониторинг: метрики кластера и приложения, одна панель и одно правило оповещения.
- GitOps: состояние кластера описано в Git-репозитории; изменение в репозитории применяется контроллером без `kubectl apply`.
- Безопасность: RBAC с минимальными правами, NetworkPolicy «запретить всё, разрешить нужное», Pod Security Standards на namespace.

### Дополнительные

- TLS на входе.
- Автомасштабирование приложения по нагрузке.
- Проверка манифестов политиками (admission) до применения.

## Архитектура

```mermaid
flowchart LR
    U[Client] --> GW[Gateway API]
    GW --> A[service-a]
    GW --> B[service-b]
    G[(Git repo)] --> CD[GitOps controller]
    CD --> K[(Cluster state)]
    M[Metrics] --> D[Dashboard + alert]
    NP[NetworkPolicy + RBAC] -.protect.-> A
```

Всё, кроме самого кластера, ставится из Git: пересоздание кластера сводится к одной команде и ожиданию синхронизации.

## Этапы

1. С
2. о
3. з
4. д
5. а
6. й
7. т
8. е
9.  
10. к
11. л
12. а
13. с
14. т
15. е
16. р
17.  
18. и
19.  
20. п
21. р
22. и
23. л
24. о
25. ж
26. е
27. н
28. и
29. е
30. .

## Критерии готовности

- И
- з
- м
- е
- н
- е
- н
- и
- е
-  
- м
- а
- н
- и
- ф
- е
- с
- т
- а
-  
- в
-  
- G
- i
- t
-  
- п
- о
- я
- в
- л
- я
- е
- т
- с
- я
-  
- в
-  
- к
- л
- а
- с
- т
- е
- р
- е
-  
- б
- е
- з
-  
- р
- у
- ч
- н
- о
- г
- о
-  
- п
- р
- и
- м
- е
- н
- е
- н
- и
- я
- .

## Подсказки

<details><summary>Застрял на NetworkPolicy</summary>

Политики работают только при сетевом плагине, который их поддерживает: убедитесь, что CNI кластера kind это умеет, и проверьте запретом: запрос между сервисами должен завершиться по таймауту ([17 · Безопасность](../../modules/17-security/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
