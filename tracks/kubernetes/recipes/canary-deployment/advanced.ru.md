---
title: "Canary и blue-green: продвинутая теория"
lang: ru
track: kubernetes
kind: recipe
doc: advanced
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Canary и blue-green: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Blue-green

Обе версии работают, а селектор Service указывает на одну из них. Переключение меняет только селектор:

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=4
deployment.apps/web-canary scaled
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"stable"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"canary"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v2
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"stable"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

Трафик переходит целиком: смешения версий для новых соединений нет. Нужны ресурсы на две полные копии.

## Что видит Service

EndpointSlice перечисляет поды, попавшие под селектор:

```console
$ kubectl -n learn-rcan get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{range .items[*].endpoints[*]}{.targetRef.name}{"\n"}{end}' | sed 's/-[a-z0-9]*-[a-z0-9]*$//' | sort | uniq -c
      4 web-stable
```

## Привязка клиента

`sessionAffinity: ClientIP` направляет все соединения одного клиента в один под:

```console
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":null}}}'
service/web patched
$ kubectl -n learn-rcan patch service web -p '{"spec":{"sessionAffinity":"ClientIP"}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v2
```

Все запросы одного клиента получают одну и ту же версию, поэтому доля canary перестаёт соответствовать доле реплик: она зависит от числа клиентов.

## Ограничения canary репликами

- Шаг доли равен `1 / число подов`: 1% требует сотни подов.
- Балансировка по соединениям: клиенты с keep-alive «прилипают» к поду.
- Автомасштабирование каждой версии меняет долю.
- Нет маршрутизации по пользователю или заголовку.

## Точное деление трафика

В Gateway API у маршрута задают `backendRefs` с весами:

```yaml
rules:
  - backendRefs:
      - {name: web-stable, port: 80, weight: 99}
      - {name: web-canary, port: 80, weight: 1}
```

> ⚠️ Проверить: взвешенная маршрутизация требует установленного контроллера Gateway API; здесь не запускалась.

## Частые ошибки

- **Метка `track` в селекторе Deployment меняется после создания:** селектор Deployment неизменяем.
- **Общий селектор двух Deployment** (без `track`) — поды перехватываются.
- **Не наблюдать за ошибками canary:** без метрик canary ничего не доказывает.
- **Несовместимая схема БД:** обе версии пишут в одну базу.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)

## Источники

- [Kubernetes: Session affinity](https://kubernetes.io/docs/reference/networking/virtual-ips/#session-affinity)
- [Gateway API: Traffic splitting](https://gateway-api.sigs.k8s.io/guides/traffic-splitting/)
