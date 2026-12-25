---
title: "Обмен ключами: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 07-key-exchange
part: 2
tags: [security, cryptography, key-exchange, diffie-hellman, x25519, forward-secrecy]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Обмен ключами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 05](../05-asymmetric-encryption/basics.ru.md) показал, как зашифровать данные открытым ключом, а [модуль 06](../06-digital-signatures/basics.ru.md) — как подписать. Обмен ключами решает задачу, с которой начинается любой защищённый канал: получить общий симметричный ключ по открытой сети. К концу модуля читатель умеет:

- объяснить идею обмена Диффи — Хеллмана на малых числах;
- выполнить обмен X25519 и вывести ключи через HKDF;
- объяснить атаку «человек посередине» и защиту от неё подписью;
- понимать, что такое прямая секретность.

## Модель: смешивание красок

**Обмен ключами** (key exchange) позволяет двум сторонам вычислить общий секрет, хотя всё, что они пересылают, видно подслушивающему. Классическая аналогия — краски: у обеих сторон есть общая жёлтая краска, каждая добавляет свою секретную; смесью обмениваются, затем каждая добавляет свою секретную краску к полученной смеси — итоговый цвет у обеих одинаков, а извлечь секретные краски из смесей нельзя. В числах роль смешивания играет возведение в степень по модулю ([теория чисел](../../../theory-of-computation/modules/05-number-theory/overview.ru.md)), а необратимость — **дискретный логарифм**. **X25519** делает то же на эллиптической кривой. Общий секрет пропускают через **HKDF** (функцию вывода ключей), получая независимые ключи. Но сам обмен не знает, с кем говорит: нужна **аутентификация** — подпись или сертификат.

```mermaid
sequenceDiagram
  participant C as Клиент
  participant S as Сервер
  S->>C: временный открытый ключ + подпись идентичности
  C->>C: проверить подпись
  C->>S: временный открытый ключ клиента
  Note over C,S: оба считают общий секрет и HKDF → ключи
  C->>S: AES-GCM(сообщение)
```

## Зачем это нужно

Двум программам нужен общий ключ шифрования, а между ними — сеть, которую кто-то может прослушивать. Передать ключ открыто нельзя, но можно сделать так, чтобы каждая сторона вычислила его сама.

## Идея на маленьких числах

Есть открытые `p` и `g`. Каждый выбирает секретное число и отправляет `g` в этой степени по модулю `p`.

```python
p, g = 23, 5                 # public
a, b = 6, 15                 # secrets of Alice and Bob
A, B = pow(g, a, p), pow(g, b, p)
print(A, B)
print(pow(B, a, p), pow(A, b, p))
```

```text
8 19
2 2
```

Обе стороны получили `2`. Подслушивающий видит `23, 5, 8, 19`; чтобы найти секрет, ему нужен дискретный логарифм, а для больших чисел это практически невозможно.

## X25519

Современный вариант того же на эллиптической кривой:

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
print(len(alice.public_key().public_bytes_raw()))
print(alice.exchange(bob.public_key()) == bob.exchange(alice.public_key()))
```

```text
32
True
```

## Из секрета — ключи

Результат обмена не используют как ключ напрямую: его пропускают через [HKDF](../04-password-storage/advanced.ru.md), заодно получая отдельный ключ на каждое направление.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

alice = x25519.X25519PrivateKey.generate()
bob = x25519.X25519PrivateKey.generate()
shared = alice.exchange(bob.public_key())

okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(shared)
client_to_server, server_to_client = okm[:32], okm[32:]
print(len(client_to_server), client_to_server != server_to_client)
```

```text
32 True
```

## Человек посередине

Если открытые значения ничем не подтверждены, атакующий проводит два отдельных обмена и пересылает сообщения, читая их.

```python
from cryptography.hazmat.primitives.asymmetric import x25519

alice, bob, mallory = (x25519.X25519PrivateKey.generate() for _ in range(3))

# Mallory replaces both public keys with her own
alice_secret = alice.exchange(mallory.public_key())
bob_secret = bob.exchange(mallory.public_key())

print(alice_secret == mallory.exchange(alice.public_key()))
print(bob_secret == mallory.exchange(bob.public_key()))
print(alice_secret == bob_secret)
```

```text
True
True
False
```

Алиса и Боб считают, что говорят друг с другом, а на деле каждый — с Мэллори.

## Ошибки новичка

- ❌ Использовать общий секрет как ключ AES → ✅ сначала KDF.
- ❌ Считать, что обмен ключами защищает от подмены → ✅ нужна аутентификация.
- ❌ Придумывать свои `p` и `g` → ✅ стандартные группы или X25519.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Обе стороны работают в одном процессе, сеть заменена вызовами функций.

## Сценарий: защищённый канал с проверкой сервера

Клиент и сервер договариваются о ключах обменом X25519, а подлинность сервера проверяется подписью Ed25519: сервер подписывает свой временный открытый ключ долговременным ключом, который клиент знает заранее. Из общего секрета HKDF выводит по ключу на каждое направление, затем идёт сообщение AES-GCM. Проверяются подмена ключа злоумышленником и независимость сеансов.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ed25519, x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def raw(pub):
    return pub.public_bytes_raw()

# Server has a long-term signing identity known to the client in advance
server_identity = ed25519.Ed25519PrivateKey.generate()
KNOWN_SERVER = server_identity.public_key()

def server_hello(identity):
    eph = x25519.X25519PrivateKey.generate()      # new for each session
    pub = raw(eph.public_key())
    return eph, pub, identity.sign(pub)           # signature binds identity to key

def derive(secret):
    okm = HKDF(hashes.SHA256(), length=64, salt=None, info=b"chat-v1").derive(secret)
    return okm[:32], okm[32:]

def client_connect(server_pub, signature):
    try:
        KNOWN_SERVER.verify(signature, server_pub)
    except InvalidSignature:
        return None
    eph = x25519.X25519PrivateKey.generate()
    secret = eph.exchange(x25519.X25519PublicKey.from_public_bytes(server_pub))
    return raw(eph.public_key()), derive(secret)

# honest session
s_eph, s_pub, s_sig = server_hello(server_identity)
c_pub, (c2s, s2c) = client_connect(s_pub, s_sig)
server_keys = derive(s_eph.exchange(x25519.X25519PublicKey.from_public_bytes(c_pub)))
print("both sides derive the same keys:", server_keys == (c2s, s2c))
print("directions differ:", c2s != s2c)

nonce = os.urandom(12)
box = AESGCM(c2s).encrypt(nonce, b"hello server", None)
print("server reads:", AESGCM(server_keys[0]).decrypt(nonce, box, None))

# man in the middle swaps the server's key for her own
mallory = x25519.X25519PrivateKey.generate()
m_pub = raw(mallory.public_key())
print("MITM key with the server's signature:", client_connect(m_pub, s_sig))
mallory_identity = ed25519.Ed25519PrivateKey.generate()
print("MITM key signed by her own identity:",
      client_connect(m_pub, mallory_identity.sign(m_pub)))

# forward secrecy: two sessions, two unrelated keys
_, p2, sig2 = server_hello(server_identity)
print("session keys differ between sessions:", p2 != s_pub)
```

```text
both sides derive the same keys: True
directions differ: True
server reads: b'hello server'
MITM key with the server's signature: None
MITM key signed by her own identity: None
session keys differ between sessions: True
```

### Разбор

- Обе стороны вывели одинаковые ключи (`True`), а ключи двух направлений различаются: компрометация одного не раскрывает другое. Секрет обмена не используют как ключ напрямую, его пропускают через HKDF.
- Сообщение клиента, зашифрованное ключом направления «клиент → сервер», сервер читает: `hello server`.
- Мэллори подменяет открытый ключ сервера своим. С настоящей подписью сервера клиент отказывает (`None`): подпись относится к другому ключу. С подписью её собственной идентичности — тоже `None`: этой идентичности клиент не знает. Подмена без аутентификации (как в обмене без подписи) прошла бы незамеченной.
- Временный ключ создаётся заново при каждом сеансе, поэтому открытые ключи сеансов различаются (`True`) и ключи шифрования не связаны между собой. Если долговременный ключ украдут позже, прошлые сеансы расшифровать не удастся — это **прямая секретность** (forward secrecy).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сеанс связи с новым ключом на каждое соединение | временный X25519 + HKDF | один ключ на всё |
| убедиться, что отвечает нужный сервер | подпись или сертификат ([модуль 08](../08-pki-and-certificates/overview.ru.md)) | обмен без аутентификации |
| защита прошлых сеансов при утечке ключа | прямая секретность (временные ключи) | шифрование ключа сеанса RSA ([модуль 05](../05-asymmetric-encryption/basics.ru.md)) |
| ключи для двух направлений | один секрет → HKDF → два ключа | один ключ для обоих |
| готовый протокол | [TLS](../09-tls/overview.ru.md), [SSH](../../../linux/modules/16-security/overview.ru.md) | свой протокол |
| долговременная защита от квантовых компьютеров | гибрид с постквантовым обменом ([модуль 12](../12-post-quantum/overview.ru.md)) | только X25519 |

Сравнение с аналогами: Классический Диффи — Хеллман над числами требует больших параметров (2048 бит и более), а X25519 даёт ту же стойкость при 32-байтных ключах и быстрее. Шифрование ключа RSA проще, но у него нет прямой секретности: украденный закрытый ключ раскрывает все записанные сеансы. Поэтому TLS 1.3 использует только временные обмены. Подробности реального протокола — в [модуле 09](../09-tls/overview.ru.md), а хранение долговременных ключей — в [управлении ключами](../10-key-management/overview.ru.md).

## Попробуйте сами

1. Уберите проверку подписи в `client_connect`. Что получит клиент при ключе Мэллори и что сможет прочитать Мэллори?
2. Измените `info` в HKDF на стороне сервера (`b"chat-v2"`). Что произойдёт с расшифрованием?
3. Используйте один и тот же временный ключ сервера для двух клиентов. Что это даёт противнику, получившему этот ключ позже?

<details>
<summary>Ответы</summary>

1. Клиент выведет ключи с Мэллори и отправит ей сообщения, которые она расшифрует: обмен без аутентификации не отличает собеседника от подмены. Подпись связывает ключ с известной идентичностью.
2. Ключи расходятся: сервер выведет другие 64 байта, и `AESGCM.decrypt` завершится `InvalidTag`. Контекст `info` входит в вывод ключей и должен совпадать на обеих сторонах.
3. Ключ раскрывает общие секреты обоих сеансов (и всех будущих с тем же ключом, если у противника записан трафик). Временные ключи нужны именно для того, чтобы утечка касалась одного сеанса.

</details>

## Итоги

- Обмен ключами создаёт общий секрет, хотя пересылаемое видно всем.
- Секрет не используют как ключ: через HKDF получают ключи, по одному на направление.
- Без аутентификации обмен уязвим для «человека посередине»; подпись или сертификат связывают ключ с идентичностью.
- Временные ключи дают прямую секретность: утечка долговременного ключа не раскрывает прошлые сеансы.
- Для практики берут готовые протоколы (TLS, SSH), а не собственные.

**Дальше:** как клиент узнаёт, что ключу сервера можно доверять, — сертификаты в [модуле 08](../08-pki-and-certificates/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Компьютерные сети](../../../networks/overview.ru.md)

## Источники

- [cryptography: X25519 key exchange](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/x25519/)
- [RFC 7748: Elliptic Curves for Security](https://www.rfc-editor.org/rfc/rfc7748)
