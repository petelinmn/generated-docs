---
title: "Аутентификация API и сервисов: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# Аутентификация API и сервисов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как выбрать способ

| Ситуация | Способ |
|---|---|
| простая интеграция третьей стороны | ключ API с областью и сроком |
| внутренние сервисы с единым провайдером | client credentials |
| высокие требования, внутренний периметр | mTLS + токены, привязанные к сертификату |
| сервисы в Kubernetes или облаке | идентичность рабочей нагрузки |
| цепочка с контекстом пользователя | обмен токенов |

## Ротация и срок

У каждого секрета есть срок и процедура замены без простоя: два действующих ключа на время перехода, затем отзыв старого. Сертификаты — короткоживущие с автоматическим перевыпуском ([PKI](../../../cryptography/modules/08-pki-and-certificates/advanced.ru.md)). Токены нагрузки платформа обновляет сама.

## Область и получатель

Каждому сервису — отдельная идентичность и минимальный набор прав ([модели авторизации](../05-authorization-models/advanced.ru.md)). Токен проверяют по `aud` и `scope`; общий «суперключ» не позволяет ни отозвать доступ у одного сервиса, ни понять, кто обращался.

## Обмен токенов и делегирование

При вызове цепочки (A → B → C) возможны два подхода: **передать** исходный токен дальше (опасно: он шире нужного, получатели могут использовать его не по назначению) или **обменять** на токен для C. Обмен сохраняет субъекта (пользователь), а `actor_token` указывает, кто действует от его имени. Политика обмена ограничивает, кто и на что может обменивать.

## Журналирование

Фиксируйте, какой сервис, каким ключом/токеном, к чему обращался и результат; не пишите в журнал сами секреты. Это основа расследования и обнаружения злоупотреблений.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · секреты](../../../application-security/modules/09-secrets-and-configuration/basics.ru.md).

## Источники

- [RFC 8693: OAuth 2.0 Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [RFC 8705: OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://www.rfc-editor.org/rfc/rfc8705)
- [Kubernetes: Projected Volumes, serviceAccountToken](https://kubernetes.io/docs/concepts/storage/projected-volumes/#serviceaccounttoken)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749, раздел 4.4 / section 4.4: Client Credentials Grant](https://www.rfc-editor.org/rfc/rfc6749#section-4.4)
