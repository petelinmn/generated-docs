---
title: "cert-manager: базовая теория"
lang: ru
track: kubernetes
kind: library
doc: basics
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Для первого знакомства.

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Манифесты и команды взяты из официальной документации и не запускались; вывод не приводится.

## Установка

Самый простой способ — статический манифест релиза (номер версии возьмите на странице релизов):

```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/download/<version>/cert-manager.yaml
kubectl -n cert-manager get pods
```

Также поддерживается Helm. Устанавливаются CRD и компоненты: controller, webhook, cainjector.

## Выпуск сертификата

Сначала нужен issuer. Для локальной проверки подходит собственная CA, построенная из self-signed:

```yaml
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata: {name: selfsigned}
spec:
  selfSigned: {}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: learn-ca, namespace: cert-manager}
spec:
  isCA: true
  commonName: learn-ca
  secretName: learn-ca-key
  privateKey: {algorithm: ECDSA, size: 256}
  issuerRef: {name: selfsigned, kind: ClusterIssuer}
---
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata: {name: learn-ca}
spec:
  ca:
    secretName: learn-ca-key    # for ClusterIssuer: a Secret in the cert-manager namespace
```

Затем сам сертификат:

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

## Проверка

```bash
kubectl get clusterissuers
kubectl get certificate web
kubectl describe certificate web
kubectl get secret web-tls
```

Когда условие `Ready` у `Certificate` истинно, Secret заполнен.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [19 · CRD и операторы](../../modules/19-crd-and-operators/overview.ru.md)

## Источники

- [cert-manager: Installation](https://cert-manager.io/docs/installation/)
- [cert-manager: SelfSigned](https://cert-manager.io/docs/configuration/selfsigned/)
- [cert-manager: CA](https://cert-manager.io/docs/configuration/ca/)
