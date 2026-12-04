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

1. Создайте кластер и приложение.
2. Настройте Gateway API и маршруты.
3. Подключите мониторинг, панель и оповещение.
4. Опишите состояние в Git и подключите GitOps-контроллер.
5. Добавьте RBAC, NetworkPolicy и Pod Security.
6. Проверьте каждую защиту отрицательным тестом.
7. Дополнительно: TLS, автомасштабирование.
8. Удалите кластер `learn-*`.

## Критерии готовности

- Изменение манифеста в Git появляется в кластере без ручного применения.
- Запрещённый трафик между сервисами действительно блокируется (проверено запросом).
- Оповещение срабатывает в проверочном сценарии.
- Затронут только кластер `learn-*`.

## Подсказки

<details><summary>Застрял на NetworkPolicy</summary>

Политики работают только при сетевом плагине, который их поддерживает: убедитесь, что CNI кластера kind это умеет, и проверьте запретом: запрос между сервисами должен завершиться по таймауту ([17 · Безопасность](../../modules/17-security/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
