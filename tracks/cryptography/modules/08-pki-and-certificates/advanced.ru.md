---
title: "PKI и сертификаты: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI и сертификаты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Запрос на сертификат

Владелец создаёт ключ у себя и отправляет CA запрос (CSR): открытый ключ и желаемые имена, подписанные закрытым ключом как доказательство владения. CA проверяет права на имя и сам решает, что попадёт в сертификат.

```python
from cryptography import x509
from cryptography.x509.oid import NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

key = ec.generate_private_key(ec.SECP256R1())      # never leaves the server
csr = (x509.CertificateSigningRequestBuilder()
       .subject_name(x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, "shop.test")]))
       .add_extension(x509.SubjectAlternativeName([x509.DNSName("shop.test")]), critical=False)
       .sign(key, hashes.SHA256()))

print(csr.is_signature_valid)
print(csr.public_bytes(serialization.Encoding.PEM).decode().splitlines()[0])
```

```text
True
-----BEGIN CERTIFICATE REQUEST-----
```

## ACME

ACME (RFC 8555) автоматизирует выпуск: клиент доказывает контроль над доменом, получает сертификат и продлевает его без участия человека.

| Проверка | Как доказывается контроль | Wildcard |
|---|---|---|
| HTTP-01 | файл по HTTP на порту 80 | нет |
| DNS-01 | TXT-запись в DNS | да |
| TLS-ALPN-01 | специальный ответ в TLS на порту 443 | нет |

Расширение ARI (RFC 9773) позволяет CA подсказать клиенту, когда продлевать.

## Сроки действия

Максимальный срок публичного TLS-сертификата по требованиям CA/Browser Forum:

| Выпущен начиная с | Максимум |
|---|---|
| 2026-03-15 | 200 дней |
| 2027-03-15 | 100 дней |
| 2029-03-15 | 47 дней |

Let's Encrypt переходит с 90 дней на 64 с 10 февраля 2027 года и на 45 с 16 февраля 2028 года (профиль по умолчанию). Продление «раз в 60 дней» по жёсткому расписанию станет недостаточным.

## Отзыв

Если ключ украден, сертификат отзывают до истечения срока. CA публикует список отозванных (CRL) или отвечает на запросы OCSP. Let's Encrypt в 2025 году отключил OCSP и публикует только CRL.

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key
from cryptography.x509.verification import PolicyBuilder, Store, VerificationError

def check(leaf, intermediates, roots, host, when=None):
    builder = PolicyBuilder().store(Store(roots))
    if when:
        builder = builder.time(when)
    try:
        chain = builder.build_server_verifier(x509.DNSName(host)).verify(leaf, intermediates)
        return len(chain)
    except VerificationError:
        return "rejected"

root, root_key = make_cert("Root CA", ca=True, days=3650)
inter, inter_key = make_cert("Intermediate CA", root, root_key, ca=True, days=365)
leaf, leaf_key = make_cert("shop.test", inter, inter_key)

revoked = (x509.RevokedCertificateBuilder()
           .serial_number(leaf.serial_number).revocation_date(NOW).build())
crl = (x509.CertificateRevocationListBuilder()
       .issuer_name(inter.subject)
       .last_update(NOW).next_update(NOW + dt.timedelta(days=1))
       .add_revoked_certificate(revoked)
       .sign(inter_key, hashes.SHA256()))

print(crl.is_signature_valid(inter.public_key()))
print(crl.get_revoked_certificate_by_serial_number(leaf.serial_number) is not None)
print(check(leaf, [inter], [root], "shop.test"))          # the verifier does not consult the CRL
```

```text
True
True
3
```

Последняя строка важна: проверка цепочки в `cryptography` не смотрит в CRL. Отзыв нужно проверять отдельно, и многие клиенты этого не делают, поэтому короткие сроки — главный способ ограничить ущерб.

## Certificate Transparency

Публичные CA записывают выпущенные сертификаты в открытые журналы с [деревом Меркла](../02-hashes-and-mac/overview.ru.md). Владелец домена может следить за журналами и заметить сертификат, который он не запрашивал.

## Лучшие практики

- Новый ключ при каждом выпуске.
- Отдельный частный CA для внутренних сервисов; его корень — офлайн.
- Мониторинг срока по фактически отдаваемому сертификату, а не по файлу на диске.

## Частые ошибки

- ❌ Сервис не перечитывает сертификат после продления → ✅ перезагрузка по событию.
- ❌ Один wildcard-ключ на все серверы → ✅ отдельные сертификаты.
- ❌ Закрепление (pinning) листового сертификата → ✅ он меняется часто; если закреплять, то ключ и с запасным.

## Сравнение с другими треками

SSH обычно обходится без CA: ключ запоминают при первом подключении. Kubernetes ведёт собственный CA для компонентов кластера.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Безопасность в облаке](../../../cloud/modules/14-security/overview.ru.md)

## Источники

- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
- [RFC 9773: ACME Renewal Information](https://www.rfc-editor.org/rfc/rfc9773)
- [CA/Browser Forum: Ballot SC-081](https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/)
- [Let's Encrypt: 90 to 45 days](https://letsencrypt.org/2025/12/02/from-90-to-45.html)
- [Let's Encrypt: OCSP end of life](https://letsencrypt.org/2025/08/06/ocsp-service-has-reached-end-of-life)
- [Let's Encrypt: Challenge types](https://letsencrypt.org/docs/challenge-types/)
- [RFC 9162: Certificate Transparency 2.0](https://www.rfc-editor.org/rfc/rfc9162)
