---
title: "Операции PKI: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Операции PKI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Иерархия и защита ключей

Корневой CA используется редко и хранится офлайн (или в HSM); ежедневно выпускает промежуточный CA с ограничением (`pathlen`, ограничения имён). Компрометация промежуточного не раскрывает корень: её отзывают, а корень остаётся. В примере корневой CA имеет `pathlen:1`: под ним допустим один уровень промежуточных.

## Короткие сроки и автоматизация

Чем короче срок (дни, недели), тем меньше значение отзыва и утечки ключа. Это возможно только с автоматикой: **cert-manager** в Kubernetes выпускает и продлевает сертификаты по описанию (`Certificate`, `Issuer`), **ACME** автоматизирует выпуск для публичных имён ([Kubernetes](../06-kubernetes-security/overview.ru.md)). Продление начинают заранее (`renewBefore`).

## mTLS и идентичность сервисов

Сертификат клиента — идентичность сервиса (имя в SAN или URI): на её основе принимают решения об авторизации ([аутентификация сервисов](../../../identity/modules/10-service-authentication/overview.ru.md), [zero trust](../03-network-security/overview.ru.md)). Service mesh берёт выпуск и ротацию на себя.

## Отзыв

CRL и OCSP сообщают об отзыве, но клиенты применяют их непоследовательно; короткие сроки надёжнее. Для критичных ключей — быстрый путь: отозвать, выпустить новый, обновить доверие.

## Мониторинг и аварии

Следите за сроками всех сертификатов (инвентаризация), оповещайте за недели, проверяйте цепочки (промежуточный тоже истекает), храните запасной план замены CA. Для инцидента с ключом CA — полный план замены доверия ([реагирование](../12-incident-response/overview.ru.md)).

## Секреты PKI

Закрытые ключи сервисов выдают через хранилище секретов или генерируют на месте, а не копируют ([секреты](../04-secrets-management/overview.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [OpenSSL: req, x509, verify, s_server, s_client](https://docs.openssl.org/3.5/man1/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6125: Service Identity in TLS](https://www.rfc-editor.org/rfc/rfc6125)
- [cert-manager documentation](https://cert-manager.io/docs/)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
