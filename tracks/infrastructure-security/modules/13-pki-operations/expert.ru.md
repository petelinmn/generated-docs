---
title: "Операции PKI: экспертная теория"
lang: ru
track: infrastructure-security
kind: module
doc: expert
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Операции PKI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Проверка цепочки.** Клиент строит путь от листа к доверенному корню, проверяя подписи, сроки, `basicConstraints` (кто может быть CA), `keyUsage`/`extendedKeyUsage` (назначение) и имя узла по SAN (RFC 6125; CN для имён не используется). Каждая из этих проверок дала свой отказ в запуске: `hostname mismatch`, `unable to get local issuer certificate`, `certificate has expired`.

**Время.** `-attime` задаёт момент проверки: сертификат на 30 дней в момент +31 день истёк (проверено). Часы клиента и сервера влияют на проверку; рассинхронизация — частая причина ошибок.

**mTLS.** В TLS 1.3 сервер запрашивает сертификат клиента (CertificateRequest); `-Verify 1` на сервере делает его обязательным: без сертификата — оповещение `certificate required` (alert 116, проверено), с ним — `Verification: OK` и TLS 1.3.

**Назначение ключа.** `serverAuth` и `clientAuth` разделяют роли: сертификат клиента нельзя предъявить как серверный и наоборот при строгой проверке.

**Алгоритмы.** Ключи ECDSA P-256 — компактные и быстрые; сроки и алгоритмы задаются политикой выпуска.

> ⚠️ Проверить: cert-manager, ACME (Let's Encrypt), HSM и службы PKI облака не запускались: нет кластера и сети. Проверены только команды OpenSSL 3.5.6 (CA, выпуск, проверка, mTLS по loopback). Учебный корневой ключ лежит в файле без защиты: в реальности корневой CA хранят офлайн или в HSM. Параметры cert-manager (`Certificate`, `Issuer`, `renewBefore`) сверьте с его документацией.

## Справочник

| Элемент | Назначение | Значение в примере |
|---|---|---|
| корневой CA | якорь доверия | `CA:TRUE`, `pathlen:1`, 10 лет |
| лист сервера | идентичность сервера | SAN `svc.internal`, 30 дней |
| `extendedKeyUsage` | назначение | `serverAuth` / `clientAuth` |
| SAN | допустимые имена | DNS-имена |
| `-checkend` | проверка срока | код выхода |
| `-Verify 1` | обязательный клиентский сертификат | mTLS |
| `-attime` | проверка на момент | имитация истечения |
| cert-manager | автоматизация | `Certificate`, `Issuer` |

## Подвохи

### Подвох 1. Имя только в SAN

`other.internal` отвергнут: `hostname mismatch` (проверено); CN не спасает.

### Подвох 2. Истёкший сертификат

Самая частая авария: проверка падает со `certificate has expired` (проверено через `-attime`).

### Подвох 3. Чужой CA

`unable to get local issuer certificate`: клиент не знает издателя (проверено).

### Подвох 4. Корневой ключ в файле

В примере ключ без защиты; в реальности офлайн/HSM.

### Подвох 5. Рассинхронизация часов

Сертификат «ещё не действителен» или «уже истёк» из-за часов.

### Подвох 6. Отзыв не применяется

Клиенты проверяют CRL/OCSP непоследовательно; короткие сроки надёжнее.

## Чек-лист code review

- [ ] Корневой CA офлайн/в HSM; выпускает промежуточный с ограничениями.
- [ ] Сертификаты короткоживущие, выпуск и продление автоматические.
- [ ] В SAN все нужные имена; назначение (EKU) задано.
- [ ] mTLS между сервисами; идентичность берётся из сертификата.
- [ ] Есть инвентаризация и мониторинг сроков с оповещением заранее.
- [ ] Есть план отзыва и замены CA.
- [ ] Закрытые ключи не копируются между системами.

## Вопросы с собеседований

**1. Что проверяет `openssl verify` кроме подписи?**

<details><summary>Ответ</summary>

Срок действия, цепочку до доверенного корня и (с `-verify_hostname`) имя.

</details>

**2. (Подвох) (Подвох) Сертификат с CN=svc.internal, но без SAN. Подойдёт ли для имени?**

<details><summary>Ответ</summary>

Нет: современные клиенты проверяют имя по SAN, CN не используется.

</details>

**3. Что такое mTLS?**

<details><summary>Ответ</summary>

Обе стороны предъявляют сертификаты; сервер требует клиентский.

</details>

**4. Что произошло без клиентского сертификата?**

<details><summary>Ответ</summary>

Оповещение `certificate required`: соединение отклонено (проверено).

</details>

**5. Зачем короткие сроки сертификатов?**

<details><summary>Ответ</summary>

Утечка ключа и отзыв теряют значение; нужна автоматизация.

</details>

**6. (Подвох) (Подвох) Сертификат на 30 дней проверяют через 31 день. Результат?**

<details><summary>Ответ</summary>

`certificate has expired` (проверено через `-attime`).

</details>

**7. Для чего cert-manager?**

<details><summary>Ответ</summary>

Автоматический выпуск и продление сертификатов в Kubernetes.

</details>

**8. Где хранить корневой ключ CA?**

<details><summary>Ответ</summary>

Офлайн или в HSM, с разделением ролей.

</details>

**9. (Подвох) (Подвох) Почему не полагаться только на CRL/OCSP?**

<details><summary>Ответ</summary>

Клиенты применяют их непоследовательно; надёжнее короткие сроки.

</details>

**10. Что делает `-checkend`?**

<details><summary>Ответ</summary>

Возвращает код выхода: действует ли сертификат ещё указанное число секунд.

</details>

## Шпаргалка

```text
root офлайн → intermediate → leaf (SAN, EKU, короткий срок)
verify: подпись+цепочка+срок+имя
mTLS: -Verify 1   автоматизация: cert-manager/ACME
-checkend в мониторинге   отзыв: короткие сроки
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [OpenSSL: req, x509, verify, s_server, s_client](https://docs.openssl.org/3.5/man1/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6125: Service Identity in TLS](https://www.rfc-editor.org/rfc/rfc6125)
- [cert-manager documentation](https://cert-manager.io/docs/)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
