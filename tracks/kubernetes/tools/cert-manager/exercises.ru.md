---
title: "Упражнения: cert-manager"
lang: ru
track: kubernetes
kind: library
doc: exercises
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# Упражнения: cert-manager

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения не запускались: cert-manager в этой сессии не устанавливался.

## 1. 🟢 Описать сертификат

**Задача:** напишите `Certificate` для `api.learn.test` от `ClusterIssuer` `learn-ca`.

**Ожидаемый результат:** манифест с `secretName`, `dnsNames`, `issuerRef`.

<details><summary>Подсказка</summary>

`kind: ClusterIssuer` в `issuerRef`.

</details>

<details><summary>Решение</summary>

```yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: api}
spec:
  secretName: api-tls
  dnsNames: [api.learn.test]
  issuerRef: {name: learn-ca, kind: ClusterIssuer}
```

</details>

## 2. 🟡 Найти причину

**Задача:** `Certificate` не готов. В каком порядке смотреть ресурсы ACME?

**Ожидаемый результат:** список ресурсов по порядку.

<details><summary>Подсказка</summary>

цепочка начинается с `Certificate`.

</details>

<details><summary>Решение</summary>

`Certificate` → `CertificateRequest` → `Order` → `Challenge`; затем логи `deploy/cert-manager`.

</details>

## 3. 🔴 Продление с запасом

**Задача:** задайте продление, когда останется треть срока, не завися от фактической длительности.

**Ожидаемый результат:** поле в процентах.

<details><summary>Подсказка</summary>

`renewBeforePercentage`.

</details>

<details><summary>Решение</summary>

```yaml
spec:
  renewBeforePercentage: 33
```

</details>
