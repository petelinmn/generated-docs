---
title: "PKI и сертификаты"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 08-pki-and-certificates
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI и сертификаты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сертификат связывает открытый ключ с именем и подписан центром сертификации (CA). Доверяя небольшому набору корневых CA, программа может проверить ключ сервера, которого никогда не видела. Эта система — инфраструктура открытых ключей (PKI).

## Ключевые идеи

- Сертификат — это открытый ключ, имена, срок действия, ограничения и подпись издателя.
- Доверие строится цепочкой: лист → промежуточный CA → корень.
- Имя проверяется по расширению SAN.
- Сроки действия публичных сертификатов сокращаются, поэтому выпуск автоматизируют (ACME).
- Отзыв работает хуже, чем выпуск.
- Закрытый ключ не покидает владельца: CA получает только запрос (CSR).
- Кто управляет списком доверенных корней, тот управляет доверием.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ TLS для сайтов и API: публичный CA и автоматический выпуск.
- ✅ Взаимная аутентификация сервисов: частный CA.
- ❌ Отключать проверку сертификата, чтобы «заработало».
- ❌ Свой разбор и проверка цепочек вместо библиотеки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сертификат, цепочка доверия, проверка |
| [2. Продвинутая теория](advanced.ru.md) | CSR, ACME, сроки, отзыв, прозрачность |
| [3. Экспертная теория](expert.ru.md) | расширения X.509, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 08-pki-and-certificates level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 08-pki-and-certificates level 6` |

## Связанные материалы

- Пререквизиты: [06 · Цифровые подписи](../06-digital-signatures/overview.ru.md)
- Дальше: [09 · TLS на практике](../09-tls/overview.ru.md)
- Сертификаты в инфраструктуре: [безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md), [безопасность Linux](../../../linux/modules/16-security/overview.ru.md)
- [Идентификация · Аутентификация API и сервисов](../../../identity/modules/10-service-authentication/overview.ru.md)
- [Безопасность инфраструктуры: операции PKI](../../../infrastructure-security/modules/13-pki-operations/overview.ru.md)
