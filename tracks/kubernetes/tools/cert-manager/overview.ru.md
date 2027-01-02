---
title: "cert-manager: сертификаты в кластере"
lang: ru
track: kubernetes
kind: library
doc: overview
slug: cert-manager
part: 2
levels: [1, 2, 3, 4]
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2027-01-02
---

# cert-manager: сертификаты в кластере

🌐 **Русский** · [English](overview.en.md)

> Инструмент: `cert-manager` — контроллер Kubernetes, который выпускает и продлевает TLS-сертификаты.

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Манифесты и команды взяты из официальной документации и не запускались; вывод не приводится.

## Коротко

cert-manager добавляет в кластер ресурсы `Issuer`, `ClusterIssuer` и `Certificate`. Вы описываете, какой сертификат нужен и кто его выпускает, а контроллер создаёт Secret типа `kubernetes.io/tls` и заранее его продлевает. Источником может быть self-signed, собственная CA, ACME (Let's Encrypt), HashiCorp Vault и другие. Пошаговое применение для сервиса — в рецепте [HTTPS через cert-manager](../../recipes/tls-with-cert-manager/overview.ru.md).

## Ключевые идеи

- Декларативно: `Certificate` — желаемое состояние, Secret — результат.
- `Issuer` — в пространстве имён, `ClusterIssuer` — на весь кластер.
- Продление автоматическое (по умолчанию после 2/3 срока).
- Для публичных сертификатов — ACME с проверкой HTTP-01 или DNS-01.
- Аннотации на Ingress позволяют не писать `Certificate` вручную.
- Отладка идёт по цепочке ресурсов и их условиям.

## Минимальный пример

```yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: web, namespace: default}
spec:
  secretName: web-tls
  dnsNames: [web.default.svc, web.learn.test]
  duration: 2160h
  renewBefore: 360h
  issuerRef: {name: learn-ca, kind: ClusterIssuer}
```

## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| Много сервисов с TLS, нужен автопродлеваемый выпуск | cert-manager |
| TLS завершается на облачном балансировщике | сертификаты провайдера |
| mTLS между всеми сервисами | service mesh |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, Issuer и Certificate, проверка состояния |
| [2. Продвинутая теория](advanced.ru.md) | своя CA, ACME, Ingress, продление и отладка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes tools/cert-manager level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes tools/cert-manager level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [HTTPS через cert-manager](../../recipes/tls-with-cert-manager/overview.ru.md)
- [19 · CRD и операторы](../../modules/19-crd-and-operators/overview.ru.md)
- [09 · Ingress и Gateway API](../../modules/09-ingress-and-gateway-api/overview.ru.md)
- [kubeconform](../kubeconform/overview.ru.md)
- [10 · Вебхуки и версии API (Kubernetes operators)](../../../kubernetes-operators/modules/10-webhooks/overview.ru.md)
