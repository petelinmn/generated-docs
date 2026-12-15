---
title: "Операции PKI: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Операции PKI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [криптография: PKI и сертификаты](../../../cryptography/modules/08-pki-and-certificates/overview.ru.md), [TLS](../../../cryptography/modules/09-tls/overview.ru.md) · **Время:** ~3 ч

Все команды запущены (OpenSSL 3.5.6, Git Bash, Windows); вывод скопирован из запуска (ключи и серийные номера случайны, поэтому не приводятся).

## Свой удостоверяющий центр

Корневой CA — самоподписанный сертификат с `CA:TRUE`; он подписывает сертификаты сервисов. Сервер получает сертификат на 30 дней с именами (SAN) и назначением (`serverAuth`):

```bash
# root CA
openssl genpkey -algorithm EC -pkeyopt ec_paramgen_curve:P-256 -out root.key 2>/dev/null
openssl req -x509 -new -key root.key -sha256 -days 3650 -subj "/CN=Learn Root CA" \
  -addext "basicConstraints=critical,CA:TRUE,pathlen:1" -addext "keyUsage=critical,keyCertSign,cRLSign" -out root.pem
# server cert, 30 days, SAN
openssl genpkey -algorithm EC -pkeyopt ec_paramgen_curve:P-256 -out srv.key 2>/dev/null
openssl req -new -key srv.key -subj "/CN=svc.internal" -out srv.csr
printf "subjectAltName=DNS:svc.internal,DNS:localhost\nextendedKeyUsage=serverAuth\nbasicConstraints=CA:FALSE\n" > srv.ext
openssl x509 -req -in srv.csr -CA root.pem -CAkey root.key -CAcreateserial -days 30 -sha256 -extfile srv.ext -out srv.pem 2>/dev/null
```

Клиентский сертификат для mTLS отличается назначением (`clientAuth`):

```bash
# client cert for mTLS
openssl genpkey -algorithm EC -pkeyopt ec_paramgen_curve:P-256 -out cli.key 2>/dev/null
openssl req -new -key cli.key -subj "/CN=billing-service" -out cli.csr
printf "extendedKeyUsage=clientAuth\nbasicConstraints=CA:FALSE\n" > cli.ext
openssl x509 -req -in cli.csr -CA root.pem -CAkey root.key -CAcreateserial -days 30 -sha256 -extfile cli.ext -out cli.pem 2>/dev/null
```

## Проверка

Проверка смотрит подпись цепочки, срок, имя и назначение:

```bash
openssl verify -CAfile root.pem srv.pem
openssl verify -CAfile root.pem -verify_hostname svc.internal srv.pem
openssl verify -CAfile root.pem -verify_hostname other.internal srv.pem
openssl verify -CAfile evil.pem srv.pem
openssl verify -CAfile root.pem -attime $(( $(date +%s) + 31*86400 )) srv.pem
```

```text
--- verify server cert
srv.pem: OK
--- verify with hostname
srv.pem: OK
error 62 at 0 depth lookup: hostname mismatch
error srv.pem: verification failed
--- wrong CA
error 20 at 0 depth lookup: unable to get local issuer certificate
error srv.pem: verification failed
--- 31 days later
error 10 at 0 depth lookup: certificate has expired
error srv.pem: verification failed
```

- сертификат подписан нашим CA — `OK`;
- имя `svc.internal` есть в SAN — `OK`, а `other.internal` — `hostname mismatch`;
- чужой CA — `unable to get local issuer certificate`;
- спустя 31 день — `certificate has expired`.

## Содержимое и срок

```bash
openssl x509 -in srv.pem -noout -subject -issuer
openssl x509 -in srv.pem -noout -ext subjectAltName,extendedKeyUsage
openssl x509 -in srv.pem -noout -checkend $((20*86400)) && echo "valid for next 20 days"
openssl x509 -in srv.pem -noout -checkend $((40*86400)) || echo "expires within 40 days"
```

```text
--- subject / issuer / validity days
subject=CN=svc.internal
issuer=CN=Learn Root CA
X509v3 Subject Alternative Name: 
    DNS:svc.internal, DNS:localhost
X509v3 Extended Key Usage: 
    TLS Web Server Authentication
Certificate will not expire
valid for next 20 days
Certificate will expire
expires within 40 days
```

`-checkend` возвращает код выхода: сертификат действует ещё 20 дней, но не 40 — такую проверку ставят в мониторинг.

## mTLS на loopback

Сервер требует клиентский сертификат (`-Verify 1`), порт свободный, сеть только loopback:

```bash
openssl s_server -accept 18443 -cert srv.pem -key srv.key -CAfile root.pem -Verify 1 -verify_return_error -www -quiet >s.log 2>&1 &
SP=$!
sleep 1.5
echo "with client cert:"
echo | openssl s_client -connect localhost:18443 -CAfile root.pem -cert cli.pem -key cli.key -verify_hostname svc.internal 2>&1 | grep -E "Verification|Protocol  |Verify return" | head -3
echo "without client cert:"
echo | openssl s_client -connect localhost:18443 -CAfile root.pem -verify_hostname svc.internal 2>&1 | grep -E "alert|error|Verification" | head -3
```

```text
--- mTLS over loopback
with client cert:
Verification: OK
Verify return code: 0 (ok)
    Protocol  : TLSv1.3
without client cert:
Verification: OK
…:error:0A00045C:SSL routines:ssl3_read_bytes:tlsv13 alert certificate required:SSL alert number 116
```

С клиентским сертификатом соединение устанавливается по TLS 1.3; без него сервер отвечает оповещением `certificate required`, и подключение отклонено.

> ⚠️ Проверить: cert-manager, ACME (Let's Encrypt), HSM и службы PKI облака не запускались: нет кластера и сети. Проверены только команды OpenSSL 3.5.6 (CA, выпуск, проверка, mTLS по loopback). Учебный корневой ключ лежит в файле без защиты: в реальности корневой CA хранят офлайн или в HSM. Параметры cert-manager (`Certificate`, `Issuer`, `renewBefore`) сверьте с его документацией.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [OpenSSL: req, x509, verify, s_server, s_client](https://docs.openssl.org/3.5/man1/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6125: Service Identity in TLS](https://www.rfc-editor.org/rfc/rfc6125)
- [cert-manager documentation](https://cert-manager.io/docs/)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
