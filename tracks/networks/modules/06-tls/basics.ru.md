---
title: "TLS: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 06-tls
part: 1
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# TLS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP](../05-http/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Модуль 05](../05-http/basics.ru.md) показал, что HTTP передаёт всё открытым текстом. TLS добавляет шифрование и проверку сервера поверх TCP. Криптографические основы (обмен ключами, сертификаты) разобраны в [треке криптографии](../../../cryptography/modules/09-tls/overview.ru.md); здесь TLS рассматривается как часть сетевого стека. К концу модуля читатель умеет:

- описать, что даёт TLS и где он находится в стеке;
- объяснить роль SNI и ALPN в рукопожатии;
- понимать возобновление сеанса и его цену;
- отличать HTTPS от «HTTP + TLS».

## Модель: конверт между телефонным звонком и письмом

**TLS** располагается между TCP и прикладным протоколом: приложение пишет в защищённый канал так же, как в обычный сокет, а TLS шифрует, проверяет целостность и удостоверяет сервер. **HTTPS** — это HTTP поверх TLS. Рукопожатие занимает один обмен в версии 1.3: клиент отправляет версии и шифры, ключ обмена, **SNI** (имя сервера, чтобы сервер выбрал нужный сертификат) и **ALPN** (список протоколов приложения: `h2`, `http/1.1`); сервер отвечает выбором и сертификатом; затем идёт зашифрованный обмен данными. Аналогия — разговор по защищённой линии: сначала называют, с кем соединяют, затем удостоверяются и договариваются о языке. Повторное подключение возможно по **билету сеанса** (session ticket): стороны используют сохранённый секрет вместо полной проверки.

```mermaid
sequenceDiagram
  participant C as Клиент
  participant S as Сервер
  C->>S: ClientHello (версии, шифры, SNI, ALPN, ключ)
  S->>C: ServerHello, сертификат, подпись, Finished (шифровано)
  C->>S: Finished
  Note over C,S: зашифрованные данные HTTP
```

## Зачем это нужно

Без TLS любой узел на пути (Wi-Fi, провайдер, прокси) читает и подменяет данные, в том числе пароли в [заголовке `Authorization`](../05-http/basics.ru.md). TLS решает три задачи: **конфиденциальность** (никто не прочитает), **целостность** (никто не изменит незаметно) и **аутентификация** (ты говоришь именно с тем сервером).

## Симметричное и асимметричное шифрование

- **Симметричное** (AES, ChaCha20): один общий ключ шифрует и расшифровывает. Очень быстро, но ключ нужно как-то согласовать.
- **Асимметричное** (RSA, ECDSA, эллиптические кривые): пара ключей — открытый и закрытый. Медленно, зато позволяет подписывать и договариваться о ключе по открытому каналу.

TLS использует оба: асимметричная часть договаривается об общем секрете и проверяет сервер, а все данные дальше шифрует быстрый симметричный алгоритм. Игрушечный обмен Диффи — Хеллмана на крошечных числах показывает идею: по сети идут только `A` и `B`, а секрет у обеих сторон получается одинаковым. Общий секрет затем становится ключом для кода аутентичности сообщения (HMAC), который выдаёт любую подмену:

```python
import hashlib
import hmac

# Toy Diffie-Hellman with tiny numbers: both sides get the same secret, the wire only shows A and B.
p, g = 23, 5
a, b = 6, 15                      # private values, never sent
A, B = pow(g, a, p), pow(g, b, p)  # public values, sent in the clear
print(A, B, pow(B, a, p), pow(A, b, p))

# The shared secret then keys a MAC: any change of the message is detected.
key = hashlib.sha256(str(pow(B, a, p)).encode()).digest()
tag = hmac.new(key, b"amount=10", "sha256").hexdigest()
print(hmac.compare_digest(tag, hmac.new(key, b"amount=10", "sha256").hexdigest()))
print(hmac.compare_digest(tag, hmac.new(key, b"amount=99", "sha256").hexdigest()))
```

```text
8 19 2 2
True
False
```

В настоящем TLS числа огромные (или используются эллиптические кривые), а ключи **эфемерные**: для каждого соединения создаются новые, поэтому утечка долговременного ключа сервера не раскрывает прошлые сеансы.

## Сертификат и цепочка доверия

Сертификат (стандарт X.509) содержит имя владельца (в современных сертификатах — список имён в поле `subjectAltName`), открытый ключ, срок действия и подпись издателя. Издатель — **центр сертификации** (CA). Доверие строится по цепочке:

```mermaid
flowchart LR
    R["Корневой CA<br/>(в хранилище клиента)"] -->|подписывает| I["Промежуточный CA"]
    I -->|подписывает| L["Сертификат сервера<br/>example.test"]
```

Клиент идёт по цепочке вверх до корня, которому он доверяет заранее: список корней лежит в операционной системе или браузере. Корень хранится у клиента, а сервер присылает свой сертификат и промежуточные.

## Рабочее соединение TLS

Ниже — полный пример на стандартном модуле `ssl`. Вспомогательная функция создаёт демонстрационный CA и сертификат сервера для `localhost` командой `openssl` (нужна утилита `openssl`; сертификаты живут во временной папке), а `serve_once` принимает одно TLS-соединение на свободном порту loopback:

```python
import socket
import ssl
import subprocess
import tempfile
import threading
from pathlib import Path

def make_certs(workdir: Path):
    """Create a demo CA and a server certificate for localhost signed by it (needs the openssl CLI)."""
    def openssl(*args):
        subprocess.run(["openssl", *args], cwd=workdir, check=True, capture_output=True)

    ec = ["-newkey", "ec", "-pkeyopt", "ec_paramgen_curve:prime256v1", "-nodes"]
    openssl("req", "-x509", *ec, "-keyout", "ca.key", "-out", "ca.pem", "-subj", "/CN=Demo CA", "-days", "2",
            "-addext", "basicConstraints=critical,CA:TRUE", "-addext", "keyUsage=critical,keyCertSign")
    for name, subject, san in (("server", "localhost", "DNS:localhost,IP:127.0.0.1"), ("client", "alice", "DNS:alice")):
        openssl("req", *ec, "-keyout", f"{name}.key", "-out", f"{name}.csr", "-subj", f"/CN={subject}")
        (workdir / f"{name}.ext").write_text(f"subjectAltName={san}\n")
        openssl("x509", "-req", "-in", f"{name}.csr", "-CA", "ca.pem", "-CAkey", "ca.key", "-CAcreateserial",
                "-out", f"{name}.pem", "-days", "2", "-extfile", f"{name}.ext")

def serve_once(context, handler):
    """Accept one TLS connection on a free loopback port; returns (port, thread)."""
    listener = socket.socket()
    listener.bind(("127.0.0.1", 0))
    listener.listen()

    def run():
        raw, _ = listener.accept()
        try:
            with context.wrap_socket(raw, server_side=True) as conn:
                handler(conn)
        except (ssl.SSLError, OSError) as e:
            handler.error = type(e).__name__
        finally:
            listener.close()

    t = threading.Thread(target=run)
    t.start()
    return listener.getsockname()[1], t
```

Эхо-сервер и клиент, который доверяет только нашему CA:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)

server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

def echo(conn):
    conn.sendall(conn.recv(100).upper())

port, t = serve_once(server_ctx, echo)
client_ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))   # trust only our demo CA
with socket.create_connection(("127.0.0.1", port)) as raw:
    with client_ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        tls.sendall(b"hello tls")
        print(tls.recv(100))
        print(tls.version(), tls.cipher()[0].startswith("TLS_"))
        print(tls.getpeercert()["subject"])
t.join()
```

```text
b'HELLO TLS'
TLSv1.3 True
((('commonName', 'localhost'),),)
```

`create_default_context` по умолчанию включает проверку цепочки и имени. Клиент передаёт `server_hostname="localhost"`: это и имя для проверки сертификата, и [SNI](advanced.ru.md). Версия `TLSv1.3` согласована автоматически.

## Что такое HTTPS

HTTPS — это [HTTP](../05-http/overview.ru.md) внутри TLS: сначала TCP-соединение (порт 443), затем рукопожатие TLS, затем обычные запросы и ответы, но уже в зашифрованном виде. Для приложения почти ничего не меняется: адрес начинается с `https://`, а библиотека сама выполняет проверку сертификата.

## Ошибки новичков

- ❌ Отключать проверку сертификата, чтобы «убрать ошибку» → ✅ выяснить причину: неверное имя, неизвестный CA, истёкший срок.
- ❌ Считать, что «HTTPS — значит безопасный сайт» → ✅ TLS защищает канал, а не честность владельца сайта.
- ❌ Хранить закрытый ключ вместе с кодом в репозитории → ✅ ключи — в секретах, с ограниченным доступом.
- ❌ Забыть про срок действия → ✅ настроить автоматическое продление и мониторинг.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Функции создания сертификатов и рукопожатия в памяти показаны полностью; они же описаны в [модуле «TLS» трека криптографии](../../../cryptography/modules/09-tls/basics.ru.md).

## Сценарий: один адрес — два сайта, выбор протокола и возобновление сеанса

Сервер с одним адресом обслуживает два сайта, `shop.test` и `blog.test`, у каждого свой сертификат. Клиент в первом сообщении сообщает имя (SNI), по которому сервер выбирает сертификат, и список протоколов приложения (ALPN: `h2`, `http/1.1`). Затем проверяется, что бывает, когда сервер не знает `h2`, и насколько дешевле возобновлённое соединение. Рукопожатие выполняется в памяти без сети.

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

def make_cert(name, issuer=None, issuer_key=None):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    ca, signer = issuer is None, issuer_key or key
    flags = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    b = (x509.CertificateBuilder()
         .subject_name(subject).issuer_name(subject if ca else issuer.subject)
         .public_key(key.public_key()).serial_number(x509.random_serial_number())
         .not_valid_before(NOW - dt.timedelta(minutes=5))
         .not_valid_after(NOW + dt.timedelta(days=30))
         .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
         .add_extension(flags, critical=True)
         .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
         .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                        critical=False))
    if not ca:
        b = (b.add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
             .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return b.sign(signer, hashes.SHA256()), key

def server_context(cert, key, alpn=("h2", "http/1.1")):
    ctx = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
    pem = key.private_bytes(PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption())
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder, "id.pem")
        path.write_bytes(pem + cert.public_bytes(PEM))
        ctx.load_cert_chain(path)
    ctx.set_alpn_protocols(list(alpn))
    return ctx

def handshake(client_ctx, server_ctx, host, session=None):
    """In-memory handshake; returns the connections and the bytes each side sent."""
    c_in, c_out, s_in, s_out = (ssl.MemoryBIO() for _ in range(4))
    client = client_ctx.wrap_bio(c_in, c_out, server_hostname=host, session=session)
    server = server_ctx.wrap_bio(s_in, s_out, server_side=True)
    sent = {"client": 0, "server": 0}
    done = set()
    for _ in range(10):
        for name, side, out, peer in (("client", client, c_out, s_in), ("server", server, s_out, c_in)):
            try:
                side.do_handshake()
                done.add(name)
            except ssl.SSLWantReadError:
                pass
            data = out.read()
            sent[name] += len(data)
            peer.write(data)
        if len(done) == 2:
            break
    try:                                   # let the client receive TLS 1.3 session tickets
        client.read(1)
    except ssl.SSLWantReadError:
        pass
    return client, server, sent

ca, ca_key = make_cert("Test Root")
ca_pem = ca.public_bytes(PEM).decode()
shop_cert, shop_key = make_cert("shop.test", ca, ca_key)
blog_cert, blog_key = make_cert("blog.test", ca, ca_key)

# one server address, two sites: the certificate is chosen by the name (SNI)
shop_ctx = server_context(shop_cert, shop_key)
blog_ctx = server_context(blog_cert, blog_key)
contexts = {"shop.test": shop_ctx, "blog.test": blog_ctx}

def pick(sslobj, name, _ctx):
    sslobj.context = contexts[name]

front = server_context(shop_cert, shop_key)
front.sni_callback = pick

client_ctx = ssl.create_default_context(cadata=ca_pem)
client_ctx.set_alpn_protocols(["h2", "http/1.1"])
for host in ("shop.test", "blog.test"):
    client, server, sent = handshake(client_ctx, front, host)
    cn = dict(x[0] for x in client.getpeercert()["subject"])["commonName"]
    print(f"{host}: certificate for {cn}, {client.version()}, protocol {client.selected_alpn_protocol()}")

# the server speaks only HTTP/1.1
old = server_context(shop_cert, shop_key, alpn=("http/1.1",))
client, _, _ = handshake(client_ctx, old, "shop.test")
print("server without h2 ->", client.selected_alpn_protocol())

# the first connection and a resumed one
client, server, full = handshake(client_ctx, shop_ctx, "shop.test")
session = client.session
client2, server2, resumed = handshake(client_ctx, shop_ctx, "shop.test", session=session)
print("first connection reused a session:", client.session_reused)
print("second connection reused it:", client2.session_reused)
print("handshake bytes, full vs resumed:",
      sum(full.values()) > sum(resumed.values()))
```

```text
shop.test: certificate for shop.test, TLSv1.3, protocol h2
blog.test: certificate for blog.test, TLSv1.3, protocol h2
server without h2 -> http/1.1
first connection reused a session: False
second connection reused it: True
handshake bytes, full vs resumed: True
```

### Разбор

- Для каждого имени сервер предъявил свой сертификат (`certificate for shop.test`, `certificate for blog.test`): SNI передаётся до выбора сертификата в открытом виде, и по нему сервер выбирает, чей сертификат показать. Без SNI один адрес не мог бы обслуживать несколько сайтов с разными сертификатами.
- Обе стороны договорились о `TLSv1.3` и протоколе `h2`: ALPN — выбор протокола приложения в том же рукопожатии, без дополнительного обмена. Сервер, знающий только `http/1.1`, получил этот протокол (`server without h2 -> http/1.1`).
- Первое соединение полное (`reused a session: False`). Клиент сохранил билет сеанса, и второе соединение его возобновило (`True`): сертификат повторно не проверяется и не передаётся, ключи выводятся из сохранённого секрета, а байтов в рукопожатии меньше (`True`). Возобновление ускоряет повторные подключения; при этом данные, отправленные в первом пакете (0-RTT), уязвимы к повтору, поэтому для них разрешают только безопасные запросы.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| любой публичный HTTP-сервис | HTTPS (TLS 1.3, минимум 1.2) | открытый HTTP |
| много сайтов на одном адресе | SNI и сертификат на каждый сайт | один адрес — один сайт |
| выбор HTTP/2 без лишних обменов | ALPN | отдельный запрос «поддерживаешь h2?» |
| частые короткие подключения | возобновление сеанса, keep-alive | полное рукопожатие каждый раз |
| взаимная проверка сервисов | mTLS ([трек криптографии](../../../cryptography/modules/09-tls/overview.ru.md)) | пароли в заголовках |
| проверка цепочки и срока | [PKI](../../../cryptography/modules/08-pki-and-certificates/overview.ru.md), мониторинг срока | `verify=False` |

Сравнение с аналогами: TLS 1.3 сократил рукопожатие до одного обмена и убрал слабые шифры по сравнению с 1.2; QUIC ([модуль 07](../07-http2-http3/overview.ru.md)) встраивает TLS 1.3 в сам транспорт. SNI передаётся открыто, поэтому наблюдатель видит имя сайта, но не путь и тело (расширение ECH шифрует и его). Возобновление ускоряет, но 0-RTT уязвим к повторам. Криптографическая сторона (шифры, обмен ключами, сертификаты) разобрана в [модуле криптографии](../../../cryptography/modules/09-tls/overview.ru.md).

## Попробуйте сами

1. Попросите у `shop_ctx` (без SNI-выбора) сертификат для `blog.test`. Что произойдёт?
2. Ограничьте клиента `maximum_version = TLSv1_2`. Какая версия и какой ALPN согласуются?
3. Для чего серверу нужно знать имя до выбора сертификата и почему оно не шифруется?

<details>
<summary>Ответы</summary>

1. Клиент проверит имя и отвергнет сертификат `shop.test`: `Hostname mismatch, certificate is not valid for 'blog.test'`. Без SNI-выбора один адрес не обслуживает несколько имён.
2. `TLSv1.2` и `h2`: ALPN работает и в 1.2.
3. Имя нужно серверу уже для ответа на первое сообщение (выбор сертификата и параметров), а общего ключа ещё нет: зашифровать имя нечем. Расширение ECH шифрует SNI ключом, опубликованным заранее, но поддерживается не везде.

</details>

## Итоги

- TLS шифрует и аутентифицирует поток поверх TCP; HTTPS — это HTTP поверх TLS.
- SNI сообщает имя сайта для выбора сертификата; ALPN договаривается о протоколе приложения.
- Версия 1.3 сокращает рукопожатие до одного обмена.
- Возобновление сеанса экономит проверку и байты, но 0-RTT уязвим к повторам.
- Проверку сертификата и имени не отключают: ошибка означает, что соединению нельзя доверять.

**Дальше:** как HTTP/2 и HTTP/3 ускоряют обмен на этой защищённой основе — в [модуле 07](../07-http2-http3/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [OpenSSL: req](https://docs.openssl.org/3.0/man1/openssl-req/)
