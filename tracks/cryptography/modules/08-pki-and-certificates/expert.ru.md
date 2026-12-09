---
title: "PKI и сертификаты: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# PKI и сертификаты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Сертификат X.509 кодируется в DER; PEM — это тот же DER в Base64 с заголовками. Состоит он из подписываемой части (`tbsCertificate`), алгоритма подписи и самой подписи. Построение пути идёт от листа к доверенному корню; на каждом шаге проверяются подпись, имя издателя, срок, `BasicConstraints`, `KeyUsage` и ограничения имён.

## Справочник

| Расширение | Назначение |
|---|---|
| Subject Alternative Name | имена: DNS, IP, URI, email |
| Basic Constraints | является ли CA и допустимая длина пути |
| Key Usage | для каких операций годится ключ |
| Extended Key Usage | `serverAuth`, `clientAuth`, `codeSigning` и другие |
| Subject / Authority Key Identifier | помогают построить путь |
| Name Constraints | какие имена CA вправе выпускать |
| CRL Distribution Points | где взять список отзыва |

| Файл | Что внутри |
|---|---|
| `.pem`, `.crt` | сертификат или цепочка в PEM |
| `.der`, `.cer` | обычно двоичный DER |
| `.key` | закрытый ключ |
| `.csr` | запрос на сертификат |
| `.pfx`, `.p12` | PKCS#12: ключ и сертификаты под паролем |

```bash
openssl x509 -in cert.pem -noout -subject -issuer -dates -ext subjectAltName
openssl verify -CAfile root.pem -untrusted intermediate.pem leaf.pem
```

## Подвохи

### `verify_directly_issued_by` — это не проверка цепочки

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

fake, _ = make_cert("bank.test", leaf, leaf_key)         # signed by an ordinary server certificate
fake.verify_directly_issued_by(leaf)
print("signature and names match")
print(check(fake, [leaf, inter], [root], "bank.test"))
```

```text
signature and names match
rejected
```

Метод проверяет только подпись и совпадение имён. То, что издатель не является CA, обнаруживает полноценный проверяющий.

### Имя только в CN не считается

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

root, root_key = make_cert("Root CA", ca=True)
key = ec.generate_private_key(ec.SECP256R1())
no_san = (x509.CertificateBuilder()
          .subject_name(x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, "shop.test")]))
          .issuer_name(root.subject).public_key(key.public_key())
          .serial_number(x509.random_serial_number())
          .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
          .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(root_key.public_key()),
                         critical=False)
          .sign(root_key, hashes.SHA256()))
print(check(no_san, [], [root], "shop.test"))
```

```text
rejected
```

Сертификат без SAN отвергается, хотя CN совпадает.

### Имя корня ничего не значит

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

good_root, _ = make_cert("Real Root", ca=True)
evil_root, evil_key = make_cert("Real Root", ca=True)    # same name, different key
leaf, _ = make_cert("shop.test", evil_root, evil_key)
print(check(leaf, [], [good_root], "shop.test"))
print(check(leaf, [], [good_root, evil_root], "shop.test"))
```

```text
rejected
2
```

Доверие определяется ключом в хранилище. Один добавленный чужой корень делает действительными все его сертификаты.

## Компромиссы и альтернативы

- **Короткие или длинные сроки:** короткие ограничивают ущерб от кражи, но требуют надёжной автоматизации.
- **Публичный или частный CA:** публичному доверяют все клиенты; частный даёт свои правила, но корень придётся распространять.
- **Без CA:** закрепление ключа при первом использовании (SSH) проще, но уязвимо в момент первого подключения.

## Вопросы с собеседований

**1. Что именно подписывает CA?**

<details><summary>Ответ</summary>

Содержимое сертификата: открытый ключ, имена, срок, расширения.

</details>

**2. Секретен ли сертификат?**

<details><summary>Ответ</summary>

Нет, секретен только закрытый ключ.

</details>

**3. Зачем промежуточные CA?**

<details><summary>Ответ</summary>

Корневой ключ остаётся офлайн, а промежуточный можно отозвать и заменить.

</details>

**4. Что проверяет клиент?**

<details><summary>Ответ</summary>

Подписи по цепочке до доверенного корня, сроки, имя в SAN, ограничения CA и назначения ключа.

</details>

**5. Защищает ли сертификат от фишинга?**

<details><summary>Ответ</summary>

Нет: он подтверждает контроль над именем, а не честность владельца.

</details>

**6. Чем самоподписанный отличается от выданного CA?**

<details><summary>Ответ</summary>

Издатель совпадает с владельцем; доверять ему можно, только добавив явно.

</details>

**7. Почему отзыв ненадёжен?**

<details><summary>Ответ</summary>

Не все клиенты проверяют статус, а недоступность сервиса часто игнорируют.

</details>

**8. Что такое CSR?**

<details><summary>Ответ</summary>

Подписанный запрос с открытым ключом и именами.

</details>

**9. Как заметить мошеннически выпущенный сертификат?**

<details><summary>Ответ</summary>

Мониторить журналы Certificate Transparency; ограничить допустимые CA записью CAA в DNS.

</details>

**10. Что произойдёт, если на машину добавить чужой корень?**

<details><summary>Ответ</summary>

Его владелец сможет выпускать «настоящие» сертификаты для любых сайтов и читать трафик посредником.

</details>

## Шпаргалка

| Нужно | Сделать |
|---|---|
| сертификат для сайта | ACME-клиент с автопродлением |
| wildcard | DNS-01 |
| посмотреть сертификат | `openssl x509 -noout -text` |
| внутренние сервисы | частный CA с короткими сроками |

## Связанные материалы

- [Безопасность Linux](../../../linux/modules/16-security/overview.ru.md)
- [TLS на практике](../09-tls/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [cryptography: X.509 verification](https://cryptography.io/en/latest/x509/verification/)
- [CA/Browser Forum: Baseline Requirements](https://github.com/cabforum/servercert/blob/main/docs/BR.md)
