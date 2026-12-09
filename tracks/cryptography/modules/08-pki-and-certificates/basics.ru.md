---
title: "PKI и сертификаты: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI и сертификаты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [цифровые подписи](../06-digital-signatures/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

[Обмен ключами](../07-key-exchange/overview.ru.md) защищает от подслушивания, но не от подмены. Клиенту нужно убедиться, что открытый ключ принадлежит именно тому серверу, к которому он обращается.

## Что внутри сертификата

Все примеры ниже используют одну вспомогательную функцию `make_cert`: она создаёт ключ и сертификат.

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

root, root_key = make_cert("Root CA", ca=True, days=3650)
leaf, _ = make_cert("shop.test", root, root_key)

print(leaf.subject.rfc4514_string())
print(leaf.issuer.rfc4514_string())
print(leaf.extensions.get_extension_for_class(x509.SubjectAlternativeName).value.get_values_for_type(x509.DNSName))
print((leaf.not_valid_after_utc - leaf.not_valid_before_utc).days)
leaf.verify_directly_issued_by(root)
print("signature ok")
```

```text
CN=shop.test
CN=Root CA
['shop.test']
30
signature ok
```

## Цепочка доверия

Корневой CA хранят отключённым от сети и подписывают им несколько промежуточных. Промежуточные выпускают сертификаты серверов. Клиент заранее знает только корни.

```mermaid
flowchart LR
    R["Root CA"] --> I["Intermediate CA"] --> L["shop.test"]
```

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

print(check(leaf, [inter], [root], "shop.test"))
print(check(leaf, [], [root], "shop.test"))
print(check(leaf, [inter], [root], "evil.test"))
print(check(leaf, [inter], [root], "shop.test", when=NOW + dt.timedelta(days=60)))
```

```text
3
rejected
rejected
rejected
```

Проверка прошла только в первом случае. Далее по порядку: не передан промежуточный, чужое имя, истёкший срок.

## Ошибки новичка

- ❌ Сервер отдаёт только свой сертификат → ✅ всю цепочку без корня.
- ❌ `verify=False` в клиенте → ✅ добавить нужный CA в доверенные.
- ❌ Узнавать об истечении срока от пользователей → ✅ автообновление и мониторинг.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [cryptography: X.509 reference](https://cryptography.io/en/latest/x509/reference/)
- [cryptography: X.509 verification](https://cryptography.io/en/latest/x509/verification/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
