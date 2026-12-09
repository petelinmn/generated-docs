---
title: "TLS: экспертная теория"
lang: ru
track: networks
kind: module
doc: expert
slug: 06-tls
part: 3
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TLS: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры подвохов используют вспомогательные функции из [базовой теории](basics.ru.md) (нужна утилита `openssl`):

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

## Под капотом: рукопожатие TLS 1.3

Рукопожатие TLS 1.3 (RFC 8446) укладывается в одну поездку туда и обратно. Клиент сразу присылает свою долю обмена ключами (`key_share`) в `ClientHello`: он угадывает группу, которую поддержит сервер (чаще всего x25519). Сервер отвечает своей долей в `ServerHello`; с этого момента обе стороны могут вычислить общий секрет, и **всё остальное рукопожатие уже зашифровано**, включая сертификат сервера.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant S as Сервер
    C->>S: ClientHello (key_share, supported_versions, SNI, ALPN)
    S-->>C: ServerHello (key_share)
    Note over C,S: дальше всё шифруется ключами рукопожатия
    S-->>C: EncryptedExtensions
    S-->>C: Certificate
    S-->>C: CertificateVerify (подпись)
    S-->>C: Finished
    C->>S: Finished
    Note over C,S: ключи трафика, данные приложения
```

- `CertificateVerify` — подпись всей переписки закрытым ключом сертификата: так сервер доказывает, что владеет ключом, а не просто переслал чужой сертификат.
- `Finished` — код аутентичности (MAC) всего рукопожатия: он гарантирует, что никто не подменил сообщения.
- Ключи выводятся из общего секрета функцией **HKDF**: отдельные ключи для рукопожатия и для каждого направления трафика.
- Данные защищены шифрами **AEAD** (шифрование вместе с проверкой целостности).

Если клиент угадал группу неверно, сервер просит повтор (`HelloRetryRequest`), и рукопожатие занимает 2-RTT.

## Справочник

### TLS 1.2 против TLS 1.3

| Свойство | TLS 1.2 | TLS 1.3 |
|---|---|---|
| Рукопожатие | 2-RTT | 1-RTT (0-RTT при возобновлении) |
| Сертификат сервера | передаётся открыто | зашифрован |
| Обмен ключами | RSA-транспорт или (EC)DHE | только (EC)DHE: прямая секретность обязательна |
| Шифры | AEAD и устаревшие (CBC, RC4) | только AEAD |
| Сжатие, пересогласование | есть | удалены |
| Набор шифров | сочетание обмена, подписи, шифра и хеша | только пара «AEAD + хеш» |

### Шифронаборы TLS 1.3

| Название | Шифр | Хеш |
|---|---|---|
| `TLS_AES_128_GCM_SHA256` | AES-128-GCM | SHA-256 |
| `TLS_AES_256_GCM_SHA384` | AES-256-GCM | SHA-384 |
| `TLS_CHACHA20_POLY1305_SHA256` | ChaCha20-Poly1305 | SHA-256 |
| `TLS_AES_128_CCM_SHA256` | AES-128-CCM | SHA-256 |
| `TLS_AES_128_CCM_8_SHA256` | AES-128-CCM с коротким тегом | SHA-256 |

В набор TLS 1.3 не входят обмен ключами и подпись: они выбираются отдельно через расширения (`supported_groups`, `signature_algorithms`).

### Поля сертификата X.509

| Поле | Назначение |
|---|---|
| `subject` | владелец (в современных сертификатах имя проверяют по `subjectAltName`, а не по `commonName`) |
| `issuer` | кто подписал сертификат |
| `notBefore`, `notAfter` | срок действия |
| открытый ключ | ключ владельца и алгоритм |
| `subjectAltName` | список DNS-имён и IP-адресов |
| `basicConstraints` | является ли сертификат CA |
| `keyUsage`, `extendedKeyUsage` | допустимое назначение (подпись, аутентификация сервера или клиента) |
| `authorityInfoAccess` | где взять сертификат издателя и ответ OCSP |
| SCT | отметки журналов Certificate Transparency |

### Расширения `ClientHello`

| Расширение | Назначение |
|---|---|
| `server_name` (SNI) | имя запрашиваемого хоста |
| `supported_versions` | версии TLS, которые умеет клиент |
| `supported_groups`, `key_share` | группы для обмена ключами и доля клиента |
| `signature_algorithms` | допустимые алгоритмы подписи |
| `application_layer_protocol_negotiation` | прикладные протоколы (ALPN) |
| `pre_shared_key`, `early_data` | возобновление сессии и 0-RTT |

### Отзыв сертификатов

Если закрытый ключ украден, сертификат нужно отозвать до истечения срока. Способы: **CRL** (список отозванных сертификатов, загружаемый целиком), **OCSP** (запрос статуса одного сертификата) и **OCSP stapling** (сервер сам прикладывает свежий подписанный ответ, и клиент не обращается к CA). Короткие сроки действия уменьшают ущерб от неотозванного ключа, поэтому отрасль идёт к ним.

## Подвохи

### Отключённая проверка: шифрование есть, а собеседник неизвестен

Распространённый «быстрый фикс» ошибки сертификата — отключить проверку. Соединение остаётся зашифрованным, но с кем именно — никто не проверил, и активный атакующий может подставить свой сертификат:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

port, t = serve_once(server_ctx, lambda conn: None)
bad = ssl.SSLContext(ssl.PROTOCOL_TLS_CLIENT)
bad.check_hostname = False
bad.verify_mode = ssl.CERT_NONE                 # "make the error go away": no verification at all
with socket.create_connection(("127.0.0.1", port)) as raw:
    with bad.wrap_socket(raw, server_hostname="anything.example") as tls:
        print("connected with encryption, but to whom?", tls.version())
t.join()
```

```text
connected with encryption, but to whom? TLSv1.3
```

Шифрование без аутентификации бесполезно против атаки «человек посередине». Вместо отключения добавь нужный CA в хранилище доверия клиента.

### В TLS 1.3 отказ клиенту приходит позже

Клиент в TLS 1.3 завершает свою часть рукопожатия раньше сервера. Если сервер требует клиентский сертификат и не получил его, `wrap_socket` у клиента успешно возвращается, а ошибка видна только при первом чтении:

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")
server_ctx.verify_mode = ssl.CERT_REQUIRED
server_ctx.load_verify_locations(workdir / "ca.pem")

port, t = serve_once(server_ctx, lambda conn: conn.sendall(b"welcome"))
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))      # note: no client certificate
with socket.create_connection(("127.0.0.1", port)) as raw:
    with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        print("client handshake finished:", tls.version())            # TLS 1.3: the client is done first...
        try:
            tls.recv(10)
        except ssl.SSLError:
            print("...but the server's rejection arrives on the first read")
t.join()
```

```text
client handshake finished: TLSv1.3
...but the server's rejection arrives on the first read
```

Поэтому «подключились успешно» не значит «приняты»: проверяй результат первой операции чтения или записи.

### Срок действия и имена

```python
workdir = Path(tempfile.mkdtemp())
make_certs(workdir)
server_ctx = ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER)
server_ctx.load_cert_chain(workdir / "server.pem", workdir / "server.key")

port, t = serve_once(server_ctx, lambda conn: None)
ctx = ssl.create_default_context(cafile=str(workdir / "ca.pem"))
with socket.create_connection(("127.0.0.1", port)) as raw:
    with ctx.wrap_socket(raw, server_hostname="localhost") as tls:
        cert = tls.getpeercert()
t.join()
lifetime_days = (ssl.cert_time_to_seconds(cert["notAfter"]) - ssl.cert_time_to_seconds(cert["notBefore"])) / 86400
print(round(lifetime_days), cert["subjectAltName"])
print(cert["issuer"])
```

```text
2 (('DNS', 'localhost'), ('IP Address', '127.0.0.1'))
((('commonName', 'Demo CA'),),)
```

Срок демонстрационного сертификата — два дня. Имена берутся из `subjectAltName`; именно по нему сверяется `server_hostname`. Время проверки берётся с часов клиента, поэтому большой сдвиг часов делает валидный сертификат «ещё не действительным» или «просроченным».

### Прочее

- Версия в записи `ClientHello` (`0x0301`) — наследие совместимости; реальную версию несёт расширение `supported_versions`.
- Сервер TLS 1.3, согласившийся на старую версию из-за клиента, кладёт в `ServerHello.random` специальную метку; клиент TLS 1.3 по ней обнаруживает принудительное понижение версии (защита от downgrade).
- 0-RTT-данные можно повторно проиграть: разрешай их только для безопасных идемпотентных запросов.
- Прокси с «расшифровкой TLS» разрывает соединение и открывает новое со своим сертификатом: клиент должен доверять корню этого прокси.

## Компромиссы и альтернативы

- **TLS на балансировщике против сквозного TLS**: терминирование проще и позволяет инспектировать трафик, но внутренний участок остаётся открытым; сквозное шифрование или mTLS внутри сети закрывает его.
- **Публичный CA против собственного**: публичный CA доверен везде, собственный удобнее для внутренних сервисов, но корень нужно раздать клиентам.
- **Долгоживущие сертификаты против коротких с автоматикой**: короткие уменьшают риск, но требуют надёжной автоматизации.
- **mTLS против токенов в заголовке**: mTLS привязывает личность к соединению, токены (JWT и т. п.) проще маршрутизировать и передавать через прокси.
- **WireGuard и IPsec**: шифруют на уровне сети; TLS шифрует соединение конкретного приложения.

## Вопросы с собеседований

**1. Что обеспечивает TLS?**

<details><summary>Ответ</summary>

Конфиденциальность (шифрование), целостность (код аутентичности) и аутентификацию сервера (а при mTLS и клиента) по сертификату.

</details>

**2. Зачем сочетать симметричное и асимметричное шифрование?**

<details><summary>Ответ</summary>

Асимметричное медленное, но позволяет договориться о ключе по открытому каналу и подписывать. Симметричное быстрое, поэтому им шифруют сами данные, используя согласованный общий ключ.

</details>

**3. Как клиент проверяет сертификат сервера?**

<details><summary>Ответ</summary>

Строит цепочку до доверенного корня и проверяет подписи, срок действия, назначение ключа и совпадение запрошенного имени с `subjectAltName`; при желании проверяет отзыв.

</details>

**4. Что такое прямая секретность и как её обеспечивает TLS 1.3?**

<details><summary>Ответ</summary>

Свойство: компрометация долговременного ключа сервера не раскрывает записанные ранее сеансы. Обеспечивается эфемерным обменом ключами (EC)DHE: ключи сеанса создаются заново и не хранятся.

</details>

**5. Сколько RTT занимает рукопожатие TLS 1.3 и TLS 1.2?**

<details><summary>Ответ</summary>

1-RTT у TLS 1.3 (при удачном угадывании группы), 2-RTT у TLS 1.2. При возобновлении сессии TLS 1.3 допускает 0-RTT.

</details>

**6. Для чего нужен SNI и что он раскрывает?**

<details><summary>Ответ</summary>

Позволяет серверу на одном адресе выбрать нужный сертификат. Имя передаётся открыто, поэтому наблюдатель видит, к какому хосту идёт соединение; ECH шифрует его.

</details>

**7. Что такое ALPN?**

<details><summary>Ответ</summary>

Расширение, в котором клиент перечисляет прикладные протоколы (`h2`, `http/1.1`), а сервер выбирает один; так HTTP/2 согласуется без лишних поездок.

</details>

**8. (С подвохом) Клиент отключил проверку сертификата. Данные всё равно шифруются — в чём проблема?**

<details><summary>Ответ</summary>

Шифрование без аутентификации не защищает от атаки «человек посередине»: атакующий предъявит собственный сертификат, клиент примет его и будет шифровать данные для атакующего.

</details>

**9. (С подвохом) Сервер требует клиентский сертификат, а клиент его не прислал. Почему в TLS 1.3 «подключение успешно», а ошибка только позже?**

<details><summary>Ответ</summary>

Клиент в TLS 1.3 заканчивает свою часть рукопожатия, не дожидаясь проверки на сервере. Отказ сервера (alert) приходит уже после, и клиент видит его при первом чтении.

</details>

**10. Что такое mTLS и где применяется?**

<details><summary>Ответ</summary>

Взаимная аутентификация: сертификаты проверяются и у сервера, и у клиента. Применяется между сервисами (сервис-меши, внутренние API), для устройств и админских интерфейсов.

</details>

**11. Как отзывают сертификат и в чём проблема отзыва?**

<details><summary>Ответ</summary>

CRL, OCSP, OCSP stapling. Проверка отзыва добавляет задержку и зависимость от CA, поэтому клиенты применяют её по-разному; от риска защищают короткие сроки действия.

</details>

**12. Что такое Certificate Transparency?**

<details><summary>Ответ</summary>

Публичные журналы всех выпущенных сертификатов: владелец домена может обнаружить сертификат, выпущенный без его ведома. Подтверждение попадания в журнал (SCT) вставляется в сертификат.

</details>

**13. Почему 0-RTT опасен?**

<details><summary>Ответ</summary>

Ранние данные можно записать и повторно проиграть: сервер не отличит повтор от оригинала. Поэтому 0-RTT допустим только для идемпотентных запросов или с защитой от повторов на стороне сервера.

</details>

## Шпаргалка

- TLS = шифрование + целостность + аутентификация; HTTPS = HTTP поверх TLS.
- Рукопожатие TLS 1.3: ClientHello + key_share → ServerHello → всё остальное зашифровано → Finished.
- Сертификат: имя (SAN), открытый ключ, срок, подпись CA; доверие по цепочке до корня клиента.
- Проверка: цепочка, срок, имя. Отключать её нельзя.
- SNI открыт; ALPN выбирает `h2` или `http/1.1`; mTLS требует сертификат и от клиента.
- Максимальный срок публичных сертификатов уменьшается (200 дней с марта 2026): нужна автоматизация.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [HTTP](../05-http/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md): примитивы, на которых построен TLS

## Источники

- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
- [RFC 6960: OCSP](https://www.rfc-editor.org/rfc/rfc6960)
- [RFC 9162: Certificate Transparency Version 2.0](https://www.rfc-editor.org/rfc/rfc9162)
- [RFC 5869: HKDF](https://www.rfc-editor.org/rfc/rfc5869)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
