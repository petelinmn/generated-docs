---
title: "TLS: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: draft
updated: 2026-12-24
---

# TLS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сертификаты](../08-pki-and-certificates/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 07](../07-key-exchange/basics.ru.md) дал обмен ключами, а [модуль 08](../08-pki-and-certificates/basics.ru.md) — сертификаты. TLS соединяет их в протокол, которым защищён почти весь интернет. К концу модуля читатель умеет:

- объяснить, что даёт TLS и из каких шагов состоит рукопожатие;
- настроить клиент и сервер модуля `ssl` с безопасными параметрами;
- понимать причины ошибок проверки и не отключать её;
- настроить взаимную аутентификацию (mTLS) и нижнюю границу версии.

## Модель: защищённый телефонный разговор

**TLS** (transport layer security) защищает соединение двух программ. Он даёт три гарантии: **конфиденциальность** (содержимое зашифровано), **целостность** (изменение обнаруживается) и **аутентификацию** сервера (а при желании и клиента). Аналогия — телефонный разговор, начало которого посвящено проверке: сначала стороны удостоверяются, кто есть кто, договариваются о тайном языке, и только потом обсуждают дело. В TLS это **рукопожатие** (handshake): клиент называет поддерживаемые версии и шифры и свой временный открытый ключ; сервер выбирает параметры, присылает свой ключ и **сертификат** с подписью; клиент проверяет цепочку и имя ([модуль 08](../08-pki-and-certificates/basics.ru.md)); обе стороны выводят ключи из общего секрета; дальше данные идут по каналу, зашифрованному симметричным шифром. Если сервер требует сертификат и от клиента, получается **взаимный TLS** (mTLS).

```mermaid
sequenceDiagram
  participant C as Клиент
  participant S as Сервер
  C->>S: версии, шифры, временный ключ
  S->>C: выбранные параметры, ключ, сертификат, подпись
  C->>C: проверить цепочку и имя
  C->>S: (mTLS) свой сертификат и подпись
  Note over C,S: ключи выведены, канал зашифрован
  C->>S: данные приложения
```

## Зачем это нужно

Без TLS любой участник пути — Wi-Fi, провайдер, прокси — читает и меняет трафик.

## Безопасные настройки по умолчанию

`ssl.create_default_context()` включает проверку сертификата и имени и запрещает старые версии.

```python
import ssl

context = ssl.create_default_context()
print(context.verify_mode.name, context.check_hostname)
print(context.minimum_version.name)
```

```text
CERT_REQUIRED True
TLSv1_2
```

## Соединение целиком

Пример создаёт свой CA и проводит рукопожатие в памяти (`ssl.MemoryBIO`), без сети. Функции `make_cert`, `load` и `handshake` повторяются в следующих примерах.

```python
import datetime as dt, ssl, tempfile
from pathlib import Path
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

PEM = serialization.Encoding.PEM
NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, usage=ExtendedKeyUsageOID.SERVER_AUTH):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "identity.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        context.load_cert_chain(path)

def handshake(client_context, server_context, host="shop.test"):
    """TLS handshake in memory: no sockets, no network."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_context.wrap_bio(c_in, c_out, server_hostname=host)
    server = server_context.wrap_bio(s_in, s_out, server_side=True)
    done = set()
    for _ in range(10):
        for side, out, peer_in in ((client, c_out, s_in), (server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(side)
            except ssl.SSLWantReadError:
                pass
            peer_in.write(out.read())
        if len(done) == 2:
            return client, server, lambda: s_in.write(c_out.read())
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
server_context = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
load(server_context, *make_cert("shop.test", ca, ca_key))

client_context = ssl.create_default_context(cadata=ca_pem)
client, server, deliver = handshake(client_context, server_context)
print(client.version(), client.cipher()[0].startswith("TLS_"))

client.write(b"secret order")
deliver()
print(server.read())
```

```text
TLSv1.3 True
b'secret order'
```

## Ошибки проверки

```python
import datetime as dt, ssl, tempfile
from pathlib import Path
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

PEM = serialization.Encoding.PEM
NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, usage=ExtendedKeyUsageOID.SERVER_AUTH):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5)).not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "identity.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        context.load_cert_chain(path)

def handshake(client_context, server_context, host="shop.test"):
    """TLS handshake in memory: no sockets, no network."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_context.wrap_bio(c_in, c_out, server_hostname=host)
    server = server_context.wrap_bio(s_in, s_out, server_side=True)
    done = set()
    for _ in range(10):
        for side, out, peer_in in ((client, c_out, s_in), (server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(side)
            except ssl.SSLWantReadError:
                pass
            peer_in.write(out.read())
        if len(done) == 2:
            return client, server, lambda: s_in.write(c_out.read())
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
server_context = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
load(server_context, *make_cert("shop.test", ca, ca_key))

def attempt(context, host):
    try:
        handshake(context, server_context, host)
        print("ok")
    except ssl.SSLCertVerificationError as error:
        print(error.verify_message)

attempt(ssl.create_default_context(cadata=ca_pem), "shop.test")
attempt(ssl.create_default_context(), "shop.test")               # unknown CA
attempt(ssl.create_default_context(cadata=ca_pem), "other.test")
```

```text
ok
unable to get local issuer certificate
Hostname mismatch, certificate is not valid for 'other.test'.
```

Каждая из этих ошибок означает, что соединению нельзя доверять. Исправляют причину: добавляют CA, чинят имя или цепочку.

## Ошибки новичка

- ❌ `verify=False` или `CERT_NONE` → ✅ `load_verify_locations` с нужным CA.
- ❌ Забыть `server_hostname` → ✅ передавать имя, к которому обращаетесь.
- ❌ Считать «замочек» признаком честного сайта → ✅ он говорит только о канале и имени.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Функции `make_cert`, `load`, `handshake` показаны полностью: они создают сертификаты, загружают их в контекст и проводят рукопожатие в памяти.

## Сценарий: взаимная аутентификация сервисов (mTLS)

Сервис `shop.test` принимает соединения только от сервисов, у которых есть сертификат внутреннего центра `Mesh Root`. Сервер сам предъявляет сертификат и требует сертификат от клиента. Рукопожатие выполняется в памяти без сети (`ssl.MemoryBIO`). Проверяются успешное соединение, клиент без сертификата и клиент, ограниченный версией TLS 1.2, при серверах с разными настройками.

`app.py`:

```python
import datetime as dt
import ssl
import tempfile
from pathlib import Path
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import ec

PEM = serialization.Encoding.PEM
NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, usage=ExtendedKeyUsageOID.SERVER_AUTH):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(subject if ca else issuer.subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=30))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(flags, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()),
                              critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(
                   signer.public_key()), critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]),
                                  critical=False)
                   .add_extension(x509.ExtendedKeyUsage([usage]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def load(context, cert, key):
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8,
                            serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "identity.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        context.load_cert_chain(path)

def handshake(client_context, server_context, host="shop.test"):
    """TLS handshake in memory: no sockets, no network."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_context.wrap_bio(c_in, c_out, server_hostname=host)
    server = server_context.wrap_bio(s_in, s_out, server_side=True)
    done = set()
    for _ in range(10):
        for side, out, peer_in in ((client, c_out, s_in), (server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(side)
            except ssl.SSLWantReadError:
                pass
            peer_in.write(out.read())
        if len(done) == 2:
            return client, server
    raise RuntimeError("handshake did not finish")

ca, ca_key = make_cert("Mesh Root")
ca_pem = ca.public_bytes(PEM).decode()

# server: presents its certificate AND demands one from the client
server_ctx = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH, cadata=ca_pem)
server_ctx.verify_mode = ssl.CERT_REQUIRED
load(server_ctx, *make_cert("shop.test", ca, ca_key))

def client_ctx(identity=True, max_version=None):
    ctx = ssl.create_default_context(cadata=ca_pem)
    if identity:
        load(ctx, *make_cert("orders-client", ca, ca_key,
                             ExtendedKeyUsageOID.CLIENT_AUTH))
    if max_version:
        ctx.maximum_version = max_version
    return ctx

client, server = handshake(client_ctx(), server_ctx)
print("version:", client.version())
who = dict(x[0] for x in server.getpeercert()["subject"])
print("server sees client:", who["commonName"])

try:
    handshake(client_ctx(identity=False), server_ctx)
except ssl.SSLError as e:
    print("no client certificate:", type(e).__name__)

# server that refuses anything older than TLS 1.3
strict = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH, cadata=ca_pem)
strict.verify_mode = ssl.CERT_REQUIRED
strict.minimum_version = ssl.TLSVersion.TLSv1_3
load(strict, *make_cert("shop.test", ca, ca_key))
try:
    handshake(client_ctx(max_version=ssl.TLSVersion.TLSv1_2), strict)
except ssl.SSLError as e:
    print("TLS 1.2 client vs strict server:", type(e).__name__)
c12, _ = handshake(client_ctx(max_version=ssl.TLSVersion.TLSv1_2), server_ctx)
print("TLS 1.2 client vs default server:", c12.version())
```

```text
version: TLSv1.3
server sees client: orders-client
no client certificate: SSLError
TLS 1.2 client vs strict server: SSLError
TLS 1.2 client vs default server: TLSv1.2
```

### Разбор

- Договорена версия `TLSv1.3`. Сервер видит имя клиента из его сертификата, `orders-client`, — это и есть взаимная аутентификация: обе стороны доказали, кто они, и канал не нужно защищать паролями.
- Клиент без сертификата отвергается (`SSLError`): `CERT_REQUIRED` на стороне сервера заставляет его запросить сертификат и проверить цепочку от `Mesh Root`.
- Сервер с `minimum_version = TLSv1_3` отказывает клиенту, способному только на TLS 1.2 (`SSLError`). Сервер с настройками по умолчанию принимает такого клиента и работает на `TLSv1.2`: версию определяет самое слабое из требований обеих сторон, поэтому нижнюю границу задают явно.
- Рукопожатие здесь состоит из тех же шагов, что и в сети: [обмен ключами](../07-key-exchange/basics.ru.md) для сеансового ключа, подпись, подтверждающая владение ключом сертификата, и [цепочка сертификатов](../08-pki-and-certificates/basics.ru.md). После него данные идут по каналу, зашифрованному [AEAD-шифром](../03-symmetric-encryption/basics.ru.md).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| веб-сайт, API для пользователей | TLS с публичным сертификатом | открытый HTTP |
| связь между сервисами внутри компании | mTLS с внутренним CA | общий пароль или сеть «доверенная» |
| подключение к базе, брокеру, кэшу | TLS с проверкой сертификата | `verify=False` |
| старые клиенты | оставить TLS 1.2, отключить более старые | SSL 3, TLS 1.0 и 1.1 |
| защита данных «на диске», а не в канале | [шифрование](../03-symmetric-encryption/overview.ru.md) | TLS: он защищает только передачу |
| ключи и сертификаты на сервере | [управление ключами](../10-key-management/overview.ru.md) | закрытый ключ в репозитории |

Сравнение с аналогами: TLS защищает передачу на транспортном уровне и прозрачен для приложения; альтернатива — шифровать сообщения на уровне приложения (`end-to-end`), когда даже промежуточный сервер их не видит. Для обмена по SSH используется схожая схема со своей моделью доверия (`known_hosts`). Версия 1.3 быстрее (меньше обменов) и убирает слабые шифры по сравнению с 1.2; TLS поверх UDP — QUIC. Как работают сети и порты под TLS — в треке [сетей](../../../networks/overview.ru.md).

## Попробуйте сами

1. Уберите `server_ctx.verify_mode = ssl.CERT_REQUIRED`. Что произойдёт с клиентом без сертификата?
2. Передайте `host="other.test"` в `handshake` для обычного клиента. Какая ошибка появится?
3. Установите в `strict` значение `minimum_version = ssl.TLSVersion.TLSv1_2`. Что получит клиент, ограниченный TLS 1.2?

<details>
<summary>Ответы</summary>

1. Он подключится: контекст сервера `Purpose.CLIENT_AUTH` по умолчанию не требует сертификата клиента. Без `CERT_REQUIRED` сервер не отличит разрешённый сервис от любого другого.
2. `ssl.SSLCertVerificationError` с сообщением `Hostname mismatch`: сертификат выдан на `shop.test`, а клиент ждёт `other.test`. Имя сверяется всегда, пока `check_hostname` включён.
3. Сервер примет его, а согласованной версией станет `TLSv1.2`: нижняя граница больше не запрещает эту версию, а клиент выше не умеет.

</details>

## Итоги

- TLS даёт конфиденциальность, целостность и аутентификацию сервера (и клиента при mTLS).
- Рукопожатие объединяет обмен ключами, сертификаты и подписи; дальше работает симметричный шифр.
- `ssl.create_default_context()` включает проверку цепочки и имени и запрещает старые версии; отключать проверку нельзя.
- Ошибки проверки (неизвестный CA, чужое имя, срок) означают, что соединению нельзя доверять.
- Версию и требование клиентского сертификата задают явно.

**Дальше:** как хранить ключи и сертификаты, которыми держится вся эта система, — в [модуле 10](../10-key-management/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [RFC 8996: Deprecating TLS 1.0 and TLS 1.1](https://www.rfc-editor.org/rfc/rfc8996)
