---
title: "HTTPS: экспертная теория"
lang: ru
track: kubernetes
kind: recipe
doc: expert
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# HTTPS: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

> ⚠️ Проверить: cert-manager в этой сессии не устанавливался. Всё, что относится к `Issuer`, `Certificate`, ACME и аннотациям, взято из официальной документации и не запускалось.

## Справочник cert-manager

| Элемент | Назначение | Значение по умолчанию |
|---|---|---|
| `Issuer` / `ClusterIssuer` | источник сертификатов | — |
| типы issuer | `selfSigned`, `ca`, `acme`, `vault`, `venafi`, внешние | — |
| `spec.secretName` | куда писать ключ и сертификат | обязательно |
| `spec.dnsNames`, `ipAddresses` | SAN | — |
| `spec.duration` | срок действия | 90 дней |
| `spec.renewBefore` / `renewBeforePercentage` | когда продлевать | при 2/3 срока |
| `spec.usages` | назначения ключа | digital signature, key encipherment, server auth |
| `spec.privateKey.rotationPolicy` | новый ключ при выпуске | менялось в v1.18 |
| `spec.isCA` | сертификат CA | `false` |

Минимальный `duration` — 1 час, минимальный `renewBefore` — 5 минут, и `duration` должен быть больше `renewBefore`.

## Внутреннее устройство

cert-manager — набор контроллеров и webhook. Контроллер `Certificate` сравнивает желаемое описание с содержимым Secret; при расхождении или приближении срока создаёт `CertificateRequest`, который обрабатывает контроллер соответствующего issuer. Для ACME дополнительно создаются `Order` и `Challenge`. Готовый сертификат записывается в Secret, а `status.renewalTime` показывает время следующего продления.

## Подвохи

- **Удаление `Certificate` не удаляет Secret** по умолчанию.
- **`renewBefore`, близкий к `duration`,** вызывает цикл перевыпуска.
- **Self-signed не даёт доверия:** клиентам нужно раздать корневой сертификат.
- **Webhook cert-manager должен быть доступен API-серверу** — иначе создание ресурсов падает.
- **Смонтированный Secret обновляется с задержкой,** а `subPath`-монтирование не обновляется вовсе.

## Компромиссы и альтернативы

- **Сертификаты облачного провайдера:** без управления в кластере, но привязка к облаку.
- **Service mesh:** автоматический mTLS между сервисами.
- **Ручное управление:** прозрачно, но легко пропустить срок.

## Вопросы с собеседований

<details><summary>1. Что нужно серверу в Kubernetes для TLS?</summary>

Secret типа `kubernetes.io/tls` с `tls.crt` и `tls.key`.

→ [basics](basics.ru.md#secret)

</details>

<details><summary>2. Почему клиент отклоняет ваш сертификат?</summary>

Он не доверяет выпустившей CA или имя не совпадает с SAN.

→ [basics](basics.ru.md#проверка-клиента)

</details>

<details><summary>3. Что делает cert-manager?</summary>

Выпускает и продлевает сертификаты по ресурсам `Certificate` и пишет их в Secret.

→ [advanced](advanced.ru.md#что-автоматизирует-cert-manager)

</details>

<details><summary>4. Чем `Issuer` отличается от `ClusterIssuer`?</summary>

Областью: пространство имён или весь кластер.

→ [expert](expert.ru.md#справочник-cert-manager)

</details>

<details><summary>5. Как проверяется владение доменом в ACME?</summary>

Через HTTP-01 или DNS-01; wildcard требует DNS-01.

→ [advanced](advanced.ru.md#acme-и-lets-encrypt)

</details>

<details><summary>6. Зачем staging у Let's Encrypt?</summary>

Чтобы не упереться в лимиты боевого сервера.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>7. Где искать причину, если сертификат не выпустился?</summary>

`Certificate`, затем `CertificateRequest`, `Order`, `Challenge` и логи.

→ [advanced](advanced.ru.md#отладка-выпуска)

</details>

<details><summary>8. Сертификат обновился, а клиенты видят старый — почему?</summary>

Сервер не перечитал файлы.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Что будет с Secret при удалении `Certificate`?</summary>

По умолчанию останется.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда по умолчанию продлевается сертификат?</summary>

Когда прошло 2/3 срока действия.

→ [expert](expert.ru.md#справочник-cert-manager)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [19 · CRD и операторы](../../modules/19-crd-and-operators/overview.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [Kubernetes: TLS Secrets](https://kubernetes.io/docs/concepts/configuration/secret/#tls-secrets)
