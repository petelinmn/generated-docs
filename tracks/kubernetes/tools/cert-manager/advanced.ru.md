---
title: "cert-manager: продвинутая теория"
lang: ru
track: kubernetes
kind: library
doc: advanced
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Манифесты и команды взяты из официальной документации и не запускались; вывод не приводится.

## Где лежат ключи CA

Для `Issuer` Secret с ключом CA должен быть в том же пространстве имён; для `ClusterIssuer` — в пространстве имён cluster resource namespace (по умолчанию `cert-manager`).

## ACME

ACME-сервер проверяет, что вы управляете доменом:

| Проверка | Как | Когда |
|---|---|---|
| HTTP-01 | ответ по `http://<домен>/.well-known/acme-challenge/…` | публичный Ingress |
| DNS-01 | TXT-запись в DNS через API провайдера | wildcard, закрытые кластеры |

## Ingress и Gateway

Аннотация `cert-manager.io/cluster-issuer` на Ingress с секцией `tls` создаёт `Certificate` автоматически. Аналогичная интеграция есть для Gateway API.

## Продление

`spec.duration` по умолчанию 90 дней; без `renewBefore` продление происходит после 2/3 срока. Рекомендуется `renewBeforePercentage`, чтобы не зациклиться, если выпущенный срок короче ожидаемого. Ручной внеочередной выпуск — `cmctl renew <имя>`.

## Отладка

```bash
kubectl get certificate,certificaterequest,order,challenge -A
kubectl -n cert-manager logs deploy/cert-manager
```

## Частые ошибки

- **Webhook не готов сразу после установки:** создание ресурсов временно падает.
- **Обновление CRD при обновлении Helm-релиза** нужно проверить по заметкам релиза.
- **Не тот namespace для Secret CA.**
- **Удаление CRD удаляет все `Certificate`.**
- **Резервная копия:** ключ своей CA нужно сохранять.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [HTTPS через cert-manager](../../recipes/tls-with-cert-manager/overview.ru.md)

## Источники

- [cert-manager: ACME](https://cert-manager.io/docs/configuration/acme/)
- [cert-manager: Securing Ingress resources](https://cert-manager.io/docs/usage/ingress/)
- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [cert-manager: Troubleshooting](https://cert-manager.io/docs/troubleshooting/)
