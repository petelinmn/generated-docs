---
title: "cert-manager: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Манифесты и команды взяты из официальной документации и не запускались; вывод не приводится.

## Справочник ресурсов

| Ресурс | Группа | Назначение |
|---|---|---|
| `Issuer`, `ClusterIssuer` | `cert-manager.io/v1` | кто выпускает |
| `Certificate` | `cert-manager.io/v1` | что нужно получить |
| `CertificateRequest` | `cert-manager.io/v1` | конкретный запрос на подпись |
| `Order`, `Challenge` | `acme.cert-manager.io/v1` | шаги ACME |

| Поле `Certificate` | Назначение |
|---|---|
| `secretName` | Secret результата |
| `dnsNames`, `ipAddresses`, `uris`, `emailAddresses` | SAN |
| `commonName`, `subject` | поля субъекта |
| `duration`, `renewBefore`, `renewBeforePercentage` | сроки |
| `privateKey.algorithm`, `size`, `rotationPolicy` | ключ |
| `usages`, `isCA` | назначение |
| `issuerRef` | ссылка на issuer |
| `secretTemplate` | метки и аннотации Secret |

## Внутреннее устройство

Три компонента: **controller** (все контроллеры ресурсов), **webhook** (валидация и преобразование версий API) и **cainjector** (вставляет CA в конфигурации webhook и CRD). Контроллер `Certificate` генерирует ключ, создаёт `CertificateRequest`; контроллер issuer подписывает его; результат кладётся в Secret.

## Подвохи

- **Self-signed не равно доверию:** корневой сертификат надо раздать клиентам.
- **Ротация корня** требует периода, когда клиенты доверяют и старому, и новому.
- **Удаление `Certificate` оставляет Secret.**
- **`rotationPolicy` изменился по умолчанию в v1.18** — проверьте при обновлении.
- **Лимиты Let's Encrypt** действуют на домен и аккаунт.

## Компромиссы и альтернативы

- **Vault PKI:** мощнее, требует эксплуатации Vault.
- **Сертификаты облака:** проще, но не переносимы.
- **Встроенный CSR API Kubernetes:** для сертификатов самого кластера, без автоматического продления приложений.

## Вопросы с собеседований

<details><summary>1. Что такое cert-manager?</summary>

Контроллер, выпускающий и продлевающий сертификаты по ресурсам Kubernetes.

→ [basics](basics.ru.md#выпуск-сертификата)

</details>

<details><summary>2. Из каких компонентов состоит cert-manager?</summary>

controller, webhook и cainjector.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>3. Как построить внутреннюю CA?</summary>

Self-signed issuer → сертификат с `isCA: true` → `CA`-issuer на его Secret.

→ [basics](basics.ru.md#выпуск-сертификата)

</details>

<details><summary>4. Где должен лежать ключ CA для `ClusterIssuer`?</summary>

В cluster resource namespace, по умолчанию `cert-manager`.

→ [advanced](advanced.ru.md#где-лежат-ключи-ca)

</details>

<details><summary>5. Когда нужна DNS-01?</summary>

Для wildcard и когда кластер недоступен из интернета.

→ [advanced](advanced.ru.md#acme)

</details>

<details><summary>6. Как автоматически получить сертификат для Ingress?</summary>

Аннотацией `cert-manager.io/cluster-issuer` и секцией `tls`.

→ [advanced](advanced.ru.md#ingress-и-gateway)

</details>

<details><summary>7. Когда происходит продление по умолчанию?</summary>

После 2/3 срока действия.

→ [advanced](advanced.ru.md#продление)

</details>

<details><summary>8. Что случится при удалении CRD?</summary>

Будут удалены все ресурсы этих типов, включая `Certificate`.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Что остаётся после удаления `Certificate`?</summary>

Secret с ключом и сертификатом.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Какую роль играет `CertificateRequest`?</summary>

Это конкретный запрос на подпись, который обрабатывает issuer.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [19 · CRD и операторы](../../modules/19-crd-and-operators/overview.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [cert-manager: Concepts](https://cert-manager.io/docs/concepts/)
- [cert-manager: API reference](https://cert-manager.io/docs/reference/api-docs/)
