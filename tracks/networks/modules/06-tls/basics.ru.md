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
updated: 2026-12-09
---

# TLS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP](../05-http/overview.ru.md) · **Время:** ~2 ч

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

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
- [OpenSSL: req](https://docs.openssl.org/3.0/man1/openssl-req/)
