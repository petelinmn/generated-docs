---
title: "Симметричное шифрование: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Симметричное шифрование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы криптографии](../01-crypto-basics/basics.ru.md), `pip install cryptography` · **Время:** ~1 ч

## О чём этот модуль

[Модуль 01](../01-crypto-basics/basics.ru.md) показал, что шифрование скрывает данные, а [модуль 02](../02-hashes-and-mac/basics.ru.md) — что целостность требует ключа. Симметричное шифрование объединяет обе задачи: одним ключом данные и скрываются, и защищаются от подмены. К концу модуля читатель умеет:

- зашифровать и расшифровать данные AES-GCM, ChaCha20-Poly1305 и Fernet;
- объяснить, зачем нужны nonce и тег подлинности;
- привязывать шифротекст к контексту через связанные данные;
- избегать повтора nonce.

## Модель: сейф с одним ключом и пломбой

**Симметричное шифрование** использует один и тот же ключ для шифрования и расшифрования. Аналогия — сейф: кто имеет ключ, тот кладёт и достаёт, а без ключа содержимое бесполезно. Современные режимы называются **AEAD** (authenticated encryption with associated data — шифрование с проверкой подлинности и связанными данными): они не только скрывают текст, но и добавляют **тег подлинности** — пломбу, которая ломается при любом изменении. **Nonce** (number used once) — одноразовое число, которое подмешивается к каждому шифрованию, чтобы одинаковые тексты давали разные шифротексты; его не нужно скрывать, но нельзя повторять под одним ключом. **Связанные данные** (associated data) — открытые сведения (идентификатор пользователя, версия), которые входят в тег, но не шифруются.

```mermaid
flowchart LR
  K["ключ"] --> E["AES-GCM"]
  N["nonce (новый)"] --> E
  P["открытый текст"] --> E
  A["связанные данные"] --> E
  E --> C["шифротекст + тег"]
```

## Зачем это нужно

Файл, резервную копию или поле базы нужно хранить так, чтобы без ключа они были бесполезны.

## AES-GCM

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)
nonce = os.urandom(12)
sealed = box.encrypt(nonce, b"balance=100", None)

tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("InvalidTag")
print(box.decrypt(nonce, sealed, None))
```

```text
InvalidTag
b'balance=100'
```

Изменён один бит — расшифрование отвергает всё сообщение.

Для расшифровки нужны ключ, nonce и шифротекст. Nonce хранят рядом с шифротекстом, ключ — отдельно.

## ChaCha20-Poly1305

Тот же интерфейс, другой шифр; он быстр там, где нет аппаратной поддержки AES.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import ChaCha20Poly1305

box = ChaCha20Poly1305(ChaCha20Poly1305.generate_key())
nonce = os.urandom(12)
print(box.decrypt(nonce, box.encrypt(nonce, b"hi", None), None))
```

```text
b'hi'
```

## Fernet: всё уже выбрано

```python
from cryptography.fernet import Fernet, InvalidToken

f = Fernet(Fernet.generate_key())
token = f.encrypt(b"secret")
print(f.decrypt(token))
try:
    Fernet(Fernet.generate_key()).decrypt(token)
except InvalidToken:
    print("InvalidToken")
```

```text
b'secret'
InvalidToken
```

Nonce и формат библиотека берёт на себя.

## Ошибки новичка

- ❌ Использовать пароль как ключ → ✅ ключ из `generate_key`, а из пароля — только через функцию вывода ключа.
- ❌ Один nonce на все сообщения → ✅ новый на каждое.
- ❌ Ключ рядом с зашифрованными данными → ✅ хранить отдельно.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography`: `pip install cryptography`. Пример запускается командой `python app.py`.

## Сценарий: шифрование записей пользователей

Сервис хранит платёжные поля пользователей в зашифрованном виде. Каждая запись шифруется AES-GCM с новым nonce, а идентификатор пользователя передаётся как связанные данные (associated data): он не шифруется, но входит в проверку подлинности. Затем показано, что случится, если nonce повторить.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

key = AESGCM.generate_key(bit_length=256)
box = AESGCM(key)

def seal(user_id, text):
    nonce = os.urandom(12)
    # user id is authenticated but not encrypted
    return nonce + box.encrypt(nonce, text.encode(), user_id.encode())

def open_(user_id, blob):
    return box.decrypt(blob[:12], blob[12:], user_id.encode()).decode()

blob = seal("alice", "card=4111")
print("overhead:", len(blob) - len("card=4111"), "bytes")
print("alice reads:", open_("alice", blob))
try:
    open_("bob", blob)
except InvalidTag:
    print("bob with alice's blob: InvalidTag")

print("same text, two seals differ:", seal("alice", "x") != seal("alice", "x"))
print("1000 random nonces unique:", len({os.urandom(12) for _ in range(1000)}) == 1000)

# nonce reuse: same key and nonce for two messages
n = bytes(12)
p1, p2 = b"pay 100 to alice", b"pay 999 to mallo"
c1 = box.encrypt(n, p1, None)[:len(p1)]
c2 = box.encrypt(n, p2, None)[:len(p2)]
x_c = bytes(a ^ b for a, b in zip(c1, c2))
x_p = bytes(a ^ b for a, b in zip(p1, p2))
print("c1 xor c2 == p1 xor p2:", x_c == x_p)
# knowing p1 gives p2 without the key
guess = bytes(a ^ b for a, b in zip(x_c, p1))
print("p2 recovered without key:", guess)
```

```text
overhead: 28 bytes
alice reads: card=4111
bob with alice's blob: InvalidTag
same text, two seals differ: True
1000 random nonces unique: True
c1 xor c2 == p1 xor p2: True
p2 recovered without key: b'pay 999 to mallo'
```

### Разбор

- Накладные расходы — 28 байт: 12 байт nonce и 16 байт тега подлинности. Они не зависят от длины текста.
- Алиса читает свою запись. Тот же шифротекст, поданный с идентификатором `bob`, отвергается (`InvalidTag`): запись нельзя перенести в чужую строку базы, потому что связанные данные не совпали.
- Две записи одного текста различаются (`True`): каждый раз берётся случайный nonce. 1000 случайных 12-байтных значений не повторились — при случайном выборе вероятность совпадения мала, но при очень большом числе сообщений под одним ключом её учитывают (об этом — продвинутая теория).
- При повторе пары «ключ + nonce» результат `c1 xor c2 == p1 xor p2` равен `True`: поток ключа одинаков, и в сумме он сокращается. Зная один открытый текст (`pay 100 to alice`), противник получил второй без ключа: `pay 999 to mallo`. Поэтому nonce нельзя фиксировать в коде; здесь `bytes(12)` использован только чтобы показать ошибку.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| шифрование полей базы, файлов, резервных копий | AES-GCM, ChaCha20-Poly1305 | собственные схемы |
| простая защита токена без выбора параметров | Fernet | сырой AES без проверки подлинности |
| нет аппаратной поддержки AES (слабые устройства) | ChaCha20-Poly1305 | AES без аппаратного ускорения |
| ключом служит пароль человека | вывод ключа из пароля ([модуль 04](../04-password-storage/overview.ru.md)) | пароль как ключ напрямую |
| двум сторонам нет общего ключа | асимметричная схема ([модуль 05](../05-asymmetric-encryption/overview.ru.md)) | пересылка ключа открыто |
| нужно только защитить целостность | HMAC ([модуль 02](../02-hashes-and-mac/basics.ru.md)) | шифрование без нужды |

Сравнение с аналогами: В протоколах связи симметричное шифрование защищает сам поток данных, а ключ согласуется асимметричными методами ([TLS](../09-tls/overview.ru.md)). В базах данных и облаке ключ хранится отдельно от данных ([управление ключами](../10-key-management/overview.ru.md)). Fernet удобнее, но жёстко фиксирует формат и алгоритмы; AES-GCM даёт контроль над nonce и связанными данными; ChaCha20-Poly1305 быстрее на устройствах без AES-ускорения. Режимы без проверки подлинности (например, CBC без MAC) допускают подмену и в новых системах не применяются.

## Попробуйте сами

1. Уберите `user_id` из связанных данных (передайте `None` и в `seal`, и в `open_`). Сможет ли `bob` открыть запись Алисы?
2. Замените `AESGCM` на `ChaCha20Poly1305`. Изменятся ли накладные расходы?
3. Измените один бит в `blob[20]` и расшифруйте. Что получится?

<details>
<summary>Ответы</summary>

1. Да: связанные данные пусты, привязки к пользователю нет, расшифрование пройдёт. Связанные данные как раз и защищают от переноса записи в чужой контекст.
2. Нет: у ChaCha20-Poly1305 тот же 12-байтный nonce и 16-байтный тег, всего 28 байт. Интерфейс `encrypt`/`decrypt` у обоих классов совпадает.
3. Будет `InvalidTag`: любое изменение шифротекста или тега ломает проверку, и расшифрование отвергает всё сообщение, не возвращая частичного текста.

</details>

## Итоги

- Один ключ шифрует и расшифровывает; современные режимы (AEAD) заодно проверяют подлинность по тегу.
- Nonce — новый для каждого сообщения, хранится рядом с шифротекстом; повтор под одним ключом раскрывает данные.
- Связанные данные привязывают шифротекст к контексту, не шифруя его.
- Для типовых задач берут AES-GCM или ChaCha20-Poly1305; Fernet — когда выбирать параметры не нужно.
- Пароль не используется как ключ; ключ хранится отдельно от данных.

**Дальше:** как безопасно хранить пароли и получать ключ из пароля — в [модуле 04](../04-password-storage/basics.ru.md).

## Связанные материалы

- [Пакеты Python и uv](../../../python/modules/04-modules-and-packages/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
