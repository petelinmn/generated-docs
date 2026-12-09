---
title: "TLS: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 06-tls
part: 2
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TLS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Все примеры этого файла используют вспомогательные функции из [базовой теории](basics.ru.md): `make_certs` создаёт демонстрационный CA и сертификаты сервера и клиента (нужна утилита `openssl`), `serve_once` принимает одно TLS-соединение на свободном порту loopback.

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

## Что проверяет клиент

При рукопожатии клиент проверяет сертификат по нескольким пунктам: подпись цепочки до доверенного корня, срок действия и **совпадение имени** со списком имён сертификата. Каждая проверка может провалиться независимо. Три соединения с одним и тем же сервером:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")


def try_connect(client_ctx, server_hostname):
    port, t = serve_once(server_ctx, lambda conn: None)
    try:
        with socket.create_connection(("127.0.0.1", port)) as raw:
            with client_ctx.wrap_socket(raw, server_hostname=server_hostname):
                return "ok"
    except ssl.SSLCertVerificationError as e:
        return e.verify_message
    finally:
        t.join()


trusting = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
print(try_connect(trusting, "localhost"))
print(try_connect(trusting, "bank.example"))                 # the certificate is for another name
print(try_connect(ssl.create_default_context(), "localhost"))  # system roots do not know our CA
```

```text
ok
Hostname mismatch, certificate is not valid for 'bank.example'.
unable to get local issuer certificate
```

Первое прошло: клиент доверяет нашему CA, имя `localhost` есть в сертификате. Второе провалилось из-за несовпадения имени, хотя цепочка верна. Третье — из-за неизвестного издателя: стандартное хранилище доверия не содержит демонстрационного CA.

## Версии, SNI и ALPN

В `ClientHello` клиент сообщает не только поддерживаемые версии и шифронаборы, но и расширения:

- **SNI** (Server Name Indication) — имя хоста, чтобы сервер на одном адресе выбрал нужный сертификат;
- **ALPN** (Application-Layer Protocol Negotiation) — список прикладных протоколов (`h2`, `http/1.1`), из которых сервер выбирает один;
- версии: клиент может ограничить максимум, и тогда соединение пойдёт по более старому протоколу.

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
sni = []
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.set_alpn_protocols(["http/1.1"])
server_ctx.sni_callback = lambda sock, name, ctx: sni.append(name)


def negotiate(max_version=None):
    client_ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
    client_ctx.set_alpn_protocols(["h2", "http/1.1"])
    if max_version:
        client_ctx.maximum_version = max_version
    port, t = serve_once(server_ctx, lambda conn: None)
    with socket.create_connection(("127.0.0.1", port)) as raw:
        with client_ctx.wrap_socket(raw, server_hostname="localhost") as tls:
            result = tls.version(), tls.selected_alpn_protocol()
    t.join()
    return result


print(negotiate())
print(negotiate(ssl.TLSVersion.TLSv1_2))
print(sni)
```

```text
('TLSv1.3', 'http/1.1')
('TLSv1.2', 'http/1.1')
['localhost', 'localhost']
```

Клиент предложил `h2` и `http/1.1`, сервер умеет только `http/1.1` и выбрал его. Ограничение клиента до TLS 1.2 дало `TLSv1.2`. Сервер в обоих соединениях увидел имя `localhost` из SNI.

## Что видно наблюдателю

Шифрование начинается только после обмена ключами, поэтому первое сообщение клиента, `ClientHello`, передаётся открыто. Сервер на сыром сокете увидел заголовок записи TLS:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
seen = []

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()


def snoop():
    conn, _ = listener.accept()
    seen.append(conn.recv(4096))            # raw bytes of the first TLS record, no TLS on this side
    conn.close()


t = threading.Thread(target=snoop)
t.start()
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
try:
    with socket.create_connection(listener.getsockname()) as raw:
        ctx.wrap_socket(raw, server_hostname="localhost")
except (ssl.SSLError, OSError):
    print("handshake did not complete")           # the snooping side never answers
t.join()
record = seen[0]
print("record type", record[0], "version", hex(int.from_bytes(record[1:3], "big")), "handshake type", record[5])
print(b"localhost" in record)             # the server name travels in clear text (SNI)
```

```text
handshake did not complete
record type 22 version 0x301 handshake type 1
True
```

Тип записи `22` — рукопожатие, тип сообщения `1` — `ClientHello`; версия записи `0x0301` исторически осталась для совместимости (настоящая версия передаётся в расширении). Имя сервера из SNI читается открыто — это одна из причин появления расширения ECH, которое шифрует `ClientHello`. Прикладные данные (содержимое HTTP) в сети видны только в зашифрованном виде, а адреса, размеры и время сообщений остаются видимыми.

## Взаимный TLS (mTLS)

Обычно аутентифицируется только сервер. При mTLS сервер потребует сертификат и от клиента, выпущенный доверенным CA. Так сервисы доказывают друг другу личность без паролей:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
subjects = []
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.verify_mode = ssl.CERT_REQUIRED                  # mutual TLS: the client must present a certificate
server_ctx.load_verify_locations(workdir / "ca.pem")


def who(conn):
    subjects.append(dict(x[0] for x in conn.getpeercert()["subject"])["commonName"])
    conn.sendall(b"welcome")


def connect(with_cert):
    ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
    if with_cert:
        ctx.load_cert_chain(workdir / "client.pem", workdir / "client.key")
    port, t = serve_once(server_ctx, who)
    try:
        with socket.create_connection(("127.0.0.1", port)) as raw:
            with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
                return tls.recv(10)
    except (ssl.SSLError, OSError):
        return "rejected"
    finally:
        t.join()


print(connect(with_cert=True))
print(connect(with_cert=False))
print(subjects)
```

```text
b'welcome'
rejected
['alice']
```

Первое соединение прошло, сервер узнал из сертификата, что клиент — `alice`. Клиент без сертификата отвергнут, и обработчик на сервере для него даже не вызывался.

## Возобновление сессий

Полное рукопожатие стоит времени и вычислений. Клиент, уже говоривший с сервером, может **возобновить сессию** по билету (session ticket): TLS 1.3 при этом тратит меньше. В режиме **0-RTT** клиент отправляет данные вместе с первым сообщением, но такие данные можно повторно проиграть (replay), поэтому допускать их стоит только для идемпотентных запросов (см. [HTTP](../05-http/basics.ru.md)).

## Принуждение к HTTPS: HSTS

Заголовок `Strict-Transport-Security: max-age=…` говорит браузеру обращаться к сайту только по HTTPS, даже если пользователь набрал `http://`: так закрывается окно для подмены на первом незащищённом запросе.

## Жизненный цикл сертификата

Сертификаты истекают: публичные выпускают на ограниченный срок, и он уменьшается. По решению CA/Browser Forum предельный срок публичных сертификатов равен 200 дням для выданных с 15 марта 2026 года, затем 100 дням с 15 марта 2027 и 47 дням с 15 марта 2029. Поэтому обновление автоматизируют протоколом **ACME** (так работает Let's Encrypt): сервис сам подтверждает владение доменом, получает сертификат и подменяет его до окончания срока. Для внутренних сервисов используют собственный CA.

## Лучшие практики

- Включай только TLS 1.2 и 1.3; отключи SSL и TLS 1.0/1.1.
- Не отключай проверку сертификата и имени — настрой доверенный CA вместо этого.
- Автоматизируй выпуск и продление, мониторь срок действия.
- Храни закрытые ключи в защищённом хранилище, ограничь доступ.
- Для связи между сервисами рассмотри mTLS.
- Включай HSTS на публичных сайтах после проверки, что всё работает по HTTPS.

## Частые ошибки

- ❌ Сертификат выдан на `example.test`, а обращаются к `www.example.test` → ✅ список имён (`subjectAltName`) должен покрывать все используемые имена.
- ❌ Сервер не присылает промежуточный сертификат → ✅ отдавай полную цепочку, кроме корня.
- ❌ Проверка проходит у разработчика, но не в контейнере → ✅ в образе нет нужных корневых сертификатов или CA компании.
- ❌ Расхождение часов: сертификат «ещё не действителен» или «уже истёк» → ✅ синхронизируй время.

## Сравнение с другими треками

- В [Kubernetes](../../../kubernetes/overview.ru.md) TLS-сертификаты хранятся в секретах и выпускаются автоматически, а mTLS между подами обеспечивают сервис-меши.
- В [Linux](../../../linux/overview.ru.md) корневые сертификаты лежат в системном хранилище, а проверку соединений удобно делать командой `openssl s_client`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [HTTP](../05-http/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 6066: TLS Extensions (SNI)](https://www.rfc-editor.org/rfc/rfc6066)
- [RFC 7301: ALPN](https://www.rfc-editor.org/rfc/rfc7301)
- [RFC 6797: HTTP Strict Transport Security](https://www.rfc-editor.org/rfc/rfc6797)
- [RFC 8555: ACME](https://www.rfc-editor.org/rfc/rfc8555)
- [CA/Browser Forum: Ballot SC081v3](https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/)
