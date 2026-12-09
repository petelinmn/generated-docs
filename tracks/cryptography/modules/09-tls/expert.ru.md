---
title: "TLS: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 09-tls
part: 2
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# TLS: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Спецификация TLS 1.3 — RFC 9846 (июль 2026), заменивший RFC 8446. Из секрета обмена цепочкой HKDF выводятся отдельные ключи рукопожатия и приложения для каждого направления. Записи шифруются AEAD с nonce из порядкового номера.

**Возобновление сеанса** использует ключ (PSK) из прошлого соединения. **0-RTT** позволяет отправить данные уже в первом сообщении, но они не имеют прямой секретности и могут быть повторены атакующим — их допускают только для идемпотентных запросов.

**Защита от понижения:** сервер, поддерживающий 1.3, но выбравший старую версию, ставит в конце своего случайного значения метку `DOWNGRD`, и клиент 1.3 обрывает соединение.

## Справочник

| Убрано в TLS 1.3 | Почему |
|---|---|
| обмен ключом шифрованием RSA | нет прямой секретности |
| режимы без AEAD (CBC) | атаки на набивку и MAC |
| сжатие | утечка через размер |
| повторное согласование | сложность и атаки |

| `SSLContext` | Назначение |
|---|---|
| `load_cert_chain` | свой сертификат и ключ |
| `load_verify_locations` | доверенные CA |
| `verify_mode`, `check_hostname` | что проверять |
| `minimum_version`, `maximum_version` | диапазон версий |
| `set_ciphers` | наборы только для TLS 1.2 и ниже |
| `set_alpn_protocols` | прикладные протоколы |
| `set_groups` (Python 3.15) | группы обмена ключами |

Начиная с Python 3.13 контекст по умолчанию включает строгие флаги проверки `VERIFY_X509_STRICT` и `VERIFY_X509_PARTIAL_CHAIN`: самодельные сертификаты без нужных расширений перестают приниматься.

## Подвохи

### Постквантовый обмен уже включён

С OpenSSL 3.5 и новее два современных участника по умолчанию выбирают гибрид (`SSLSocket.group` появился в Python 3.15):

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

client, _, _ = handshake(ssl.create_default_context(cadata=ca_pem), server_context)
print(client.group())
```

```text
X25519MLKEM768
```

Сообщения рукопожатия стали больше, и некоторые старые промежуточные устройства на этом ломаются.

### Порядок отключения проверки

```python
import ssl

context = ssl.create_default_context()
try:
    context.verify_mode = ssl.CERT_NONE
except ValueError as error:
    print(error)
```

```text
Cannot set verify_mode to CERT_NONE when check_hostname is enabled.
```

Ошибка защищает от случайного отключения: сначала пришлось бы явно выключить проверку имени.

### Серверный контекст не проверяет клиента

```python
import ssl

server = ssl.create_default_context(ssl.Purpose.CLIENT_AUTH)
print(server.verify_mode.name, server.check_hostname)
```

```text
CERT_NONE False
```

Это нормально для обычного сервера, но для mTLS нужно явно включить `CERT_REQUIRED`.

### `set_ciphers` не управляет TLS 1.3

```python
import ssl

context = ssl.create_default_context()
context.set_ciphers("ECDHE+AESGCM")
names = [c["name"] for c in context.get_ciphers()]
print([n for n in names if n.startswith("TLS_")] != [])
```

```text
True
```

Наборы TLS 1.3 остаются включёнными.

## Компромиссы и альтернативы

- **mTLS или токены:** mTLS привязан к соединению и требует выпуска сертификатов; токен проще передать через посредников.
- **0-RTT:** меньше задержка ценой защиты от повтора.
- **Инспекция трафика:** корпоративный прокси с собственным корнем ломает сквозную защиту ради контроля.
- **Альтернативы:** QUIC использует рукопожатие TLS 1.3 внутри себя; SSH и WireGuard — другие протоколы для других задач.

## Вопросы с собеседований

**1. Какие свойства даёт TLS?**

<details><summary>Ответ</summary>

Аутентификацию сервера (и опционально клиента), секретность, целостность.

</details>

**2. Чем рукопожатие 1.3 лучше 1.2?**

<details><summary>Ответ</summary>

Один обмен вместо двух, обязательная прямая секретность при обычном рукопожатии, больше шифруется, убраны слабые варианты.

</details>

**3. Виден ли провайдеру адрес сайта при HTTPS?**

<details><summary>Ответ</summary>

Да: IP-адрес и, как правило, SNI и DNS-запрос. Путь и содержимое — нет.

</details>

**4. Что опасного в 0-RTT?**

<details><summary>Ответ</summary>

Повтор: атакующий может отправить запрос ещё раз.

</details>

**5. Почему нельзя отключать проверку «внутри сети»?**

<details><summary>Ответ</summary>

Тогда любой, кто оказался в сети, выдаёт себя за сервер.

</details>

**6. Что такое mTLS?**

<details><summary>Ответ</summary>

Обе стороны предъявляют сертификаты.

</details>

**7. Защищает ли TLS данные в базе?**

<details><summary>Ответ</summary>

Нет, только в пути.

</details>

**8. Что произойдёт, если украли ключ сервера?**

<details><summary>Ответ</summary>

Атакующий сможет выдавать себя за сервер, пока сертификат принимается; записанные ранее сеансы с эфемерным обменом он не расшифрует.

</details>

**9. Зачем ALPN?**

<details><summary>Ответ</summary>

Выбрать протокол, например HTTP/2, без лишнего обмена.

</details>

**10. Браузер показывает ошибку только у части пользователей. С чего начать?**

<details><summary>Ответ</summary>

Проверить, отдаются ли промежуточные сертификаты, все ли серверы за балансировщиком обновлены и верны ли часы у клиентов.

</details>

## Шпаргалка

| Нужно | Сделать |
|---|---|
| клиент | `ssl.create_default_context()` |
| свой CA | `load_verify_locations` |
| mTLS | `CERT_REQUIRED` + `load_cert_chain` у клиента |
| диагностика | `openssl s_client -connect host:443 -servername host` |

## Связанные материалы

- [Безопасность Linux](../../../linux/modules/16-security/overview.ru.md)
- [Постквантовая криптография](../12-post-quantum/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 9846: TLS 1.3](https://www.rfc-editor.org/rfc/rfc9846)
- [RFC 10024: Hybrid Key Agreement for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [OpenSSL 3.5: SSL_CTX_set1_groups](https://docs.openssl.org/3.5/man3/SSL_CTX_set1_curves/)
- [Python: ssl](https://docs.python.org/3/library/ssl.html)
