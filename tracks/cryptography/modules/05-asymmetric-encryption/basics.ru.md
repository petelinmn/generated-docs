---
title: "Асимметричная криптография: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Асимметричная криптография: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 03](../03-symmetric-encryption/basics.ru.md) шифровал одним общим ключом; остался вопрос, как стороны получают этот ключ. Асимметричная криптография решает его парой ключей. К концу модуля читатель умеет:

- объяснить роли открытого и закрытого ключей;
- шифровать RSA-OAEP и понимать ограничение на размер сообщения;
- строить гибридную схему: симметричный шифр для данных, асимметричный для ключа;
- сохранять ключи в PEM и понимать, почему нужна проверка подлинности открытого ключа.

## Модель: почтовый ящик с щелью

**Пара ключей** состоит из **открытого ключа** (public key), который можно раздавать, и **закрытого** (private key), который знает только владелец. Аналогия — почтовый ящик: опустить письмо через щель может любой, а достать — только владелец ключа. Открытый ключ вычисляется из закрытого, обратное практически невозможно (на этом держится [теория чисел](../../../theory-of-computation/modules/05-number-theory/overview.ru.md)). **RSA** — исторически первая такая схема. **OAEP** — режим дополнения, добавляющий случайность: одно сообщение каждый раз даёт другой шифротекст. Асимметричные операции медленные и ограничены по размеру, поэтому на практике применяют **гибридную схему** (hybrid encryption): данные шифруют случайным симметричным ключом, а его — открытым ключом получателя.

```mermaid
flowchart LR
  D["данные"] --> S["AES-GCM"]
  K["случайный ключ"] --> S
  K --> R["RSA-OAEP<br/>(открытый ключ получателя)"]
  S --> P["пакет: завёрнутый ключ + nonce + шифротекст"]
  R --> P
```

## Зачем это нужно

Симметричному шифрованию нужен общий ключ, и его надо как-то передать. С парой ключей получатель публикует открытый, а отправитель шифрует им, ничего секретного заранее не зная.

## Пара ключей

```python
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
numbers = private_key.public_key().public_numbers()
print(private_key.key_size, numbers.e, numbers.n.bit_length())
```

```text
2048 65537 2048
```

Открытый ключ вычисляется из закрытого, обратное практически невозможно. Для RSA разумные размеры по умолчанию — 2048 или 4096 бит.

## Шифрование с OAEP

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

a = private_key.public_key().encrypt(b"yes", oaep)
b = private_key.public_key().encrypt(b"yes", oaep)
print(a == b)
print(private_key.decrypt(a, oaep), private_key.decrypt(b, oaep))
```

```text
False
b'yes' b'yes'
```

OAEP добавляет случайность: по шифротексту нельзя угадать, что два сообщения одинаковы.

## Только короткие сообщения

Для RSA-2048 с SHA-256 предел — 190 байт.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

public_key = rsa.generate_private_key(public_exponent=65537, key_size=2048).public_key()
oaep = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None)

print(len(public_key.encrypt(bytes(190), oaep)))
try:
    public_key.encrypt(bytes(191), oaep)
except ValueError:
    print("too long")
```

```text
256
too long
```

## Хранение ключей

Закрытый ключ сохраняют зашифрованным паролем, открытый — как есть.

```python
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric import rsa

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
pem = key.private_bytes(serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8,
                        serialization.BestAvailableEncryption(b"passphrase"))
public = key.public_key().public_bytes(serialization.Encoding.PEM,
                                       serialization.PublicFormat.SubjectPublicKeyInfo)
print(pem.decode().splitlines()[0])
print(public.decode().splitlines()[0])
restored = serialization.load_pem_private_key(pem, password=b"passphrase")
print(restored.private_numbers() == key.private_numbers())
```

```text
-----BEGIN ENCRYPTED PRIVATE KEY-----
-----BEGIN PUBLIC KEY-----
True
```

## Ошибки новичка

- ❌ Шифровать файл напрямую RSA → ✅ гибридная схема.
- ❌ Класть закрытый ключ в репозиторий → ✅ хранилище секретов.
- ❌ Считать, что раз ключ открытый, его можно брать откуда угодно → ✅ проверять подлинность.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Генерация ключей RSA-2048 занимает доли секунды.

## Сценарий: отправить большой отчёт получателю с открытым ключом

Отправитель хочет передать 17 000 байт получателю, с которым нет общего секрета, зная только его открытый ключ RSA. RSA не принимает такие объёмы, поэтому данные шифруются случайным ключом AES-GCM, а сам этот ключ — RSA-OAEP (гибридная схема). Затем проверяется, что чужой закрытый ключ ничего не открывает, и показывается, чем грозит подмена открытого ключа.

`app.py`:

```python
import os
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

OAEP = padding.OAEP(mgf=padding.MGF1(hashes.SHA256()),
                    algorithm=hashes.SHA256(), label=None)

def encrypt_for(public_key, data):
    """Hybrid: random AES key for the data, RSA-OAEP for that key."""
    data_key = AESGCM.generate_key(bit_length=256)
    nonce = os.urandom(12)
    body = AESGCM(data_key).encrypt(nonce, data, None)
    return public_key.encrypt(data_key, OAEP), nonce, body

def decrypt_with(private_key, package):
    wrapped, nonce, body = package
    data_key = private_key.decrypt(wrapped, OAEP)
    return AESGCM(data_key).decrypt(nonce, body, None)

alice = rsa.generate_private_key(public_exponent=65537, key_size=2048)
mallory = rsa.generate_private_key(public_exponent=65537, key_size=2048)

report = b"quarterly report " * 1000
wrapped, nonce, body = encrypt_for(alice.public_key(), report)
print("data bytes:", len(report), "wrapped key bytes:", len(wrapped))
print("alice decrypts:", decrypt_with(alice, (wrapped, nonce, body)) == report)

try:
    decrypt_with(mallory, (wrapped, nonce, body))
except ValueError:
    print("another private key: ValueError")

# RSA alone cannot take the whole file
try:
    alice.public_key().encrypt(report, OAEP)
except ValueError:
    print("RSA direct on 17000 bytes: ValueError")

# a substituted public key: the sender cannot tell
fake_package = encrypt_for(mallory.public_key(), b"wire 100 to bob")
print("mallory reads it:", decrypt_with(mallory, fake_package))
try:
    decrypt_with(alice, fake_package)
except ValueError:
    print("alice cannot read it: ValueError")
```

```text
data bytes: 17000 wrapped key bytes: 256
alice decrypts: True
another private key: ValueError
RSA direct on 17000 bytes: ValueError
mallory reads it: b'wire 100 to bob'
alice cannot read it: ValueError
```

### Разбор

- Данные — 17 000 байт, а завёрнутый ключ — 256 байт: размер RSA-блока равен длине модуля (2048 бит), а не данных. Получатель расшифровывает ключ закрытым ключом и затем данные — `True`.
- Чужой закрытый ключ (`mallory`) не расшифровывает ключ: `ValueError`.
- Прямое шифрование всего отчёта RSA отвергается (`ValueError`): для RSA-2048 с OAEP и SHA-256 предел — 190 байт. Поэтому шифруют данные быстрым симметричным шифром ([модуль 03](../03-symmetric-encryption/basics.ru.md)), а RSA применяют только для ключа.
- Если отправитель взял не тот открытый ключ, шифрование работает без ошибок: пакет читает `mallory` (`wire 100 to bob`), а Алиса получает `ValueError`. Шифрование не проверяет, чей это ключ; связь ключа с владельцем даёт [инфраструктура сертификатов](../08-pki-and-certificates/overview.ru.md).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| передать данные тому, с кем нет общего секрета | гибридная схема с открытым ключом | отправка симметричного ключа открыто |
| шифрование большого файла | симметричный шифр ([модуль 03](../03-symmetric-encryption/basics.ru.md)) | RSA напрямую: лимит ~190 байт |
| подписать документ | цифровая подпись ([модуль 06](../06-digital-signatures/overview.ru.md)) | шифрование «наоборот» |
| согласовать ключ сессии | обмен ключами ([модуль 07](../07-key-exchange/overview.ru.md)) | RSA-шифрование ключа без прямой секретности |
| убедиться, чей ключ | сертификат ([модуль 08](../08-pki-and-certificates/overview.ru.md)) | ключ «откуда угодно» |
| устойчивость к квантовым компьютерам | постквантовые схемы ([модуль 12](../12-post-quantum/overview.ru.md)) | RSA на длительное время |

Сравнение с аналогами: Симметричные схемы быстрее и без ограничения размера, но требуют общего ключа; асимметричные снимают проблему передачи ключа, но дороже и сами по себе не отвечают, чей это ключ. В современных протоколах ([TLS](../09-tls/overview.ru.md)) ключ сессии согласуется обменом ключей, а асимметричные ключи служат подписям и сертификатам. Хранение закрытых ключей — в [управлении ключами](../10-key-management/overview.ru.md); на практике SSH-ключи ([Linux](../../../linux/modules/16-security/overview.ru.md)) устроены по той же модели.

## Попробуйте сами

1. Увеличьте отчёт до 1 000 000 байт. Изменится ли размер завёрнутого ключа?
2. Создайте ключи Алисы с `key_size=4096`. Каков размер завёрнутого ключа?
3. Измените один байт в `body` перед расшифрованием. Какое исключение появится?

<details>
<summary>Ответы</summary>

1. Нет: завёрнутый ключ — это 32 байта ключа AES в блоке RSA, размер которого определяется модулем (256 байт), а не данными. Растёт только симметрическая часть.
2. 512 байт: блок RSA равен длине модуля, 4096 бит. Ключ медленнее генерируется и применяется, но запас прочности выше.
3. `cryptography.exceptions.InvalidTag`: проверку подлинности выполняет AES-GCM, а не RSA. Ключ при этом расшифровался нормально, отвергается именно тело.

</details>

## Итоги

- Открытый ключ раздают, закрытый хранят; из первого второй вычислить практически нельзя.
- RSA-OAEP шифрует только короткие сообщения (190 байт при 2048 битах и SHA-256).
- Для данных применяют гибридную схему: симметричный шифр для тела, RSA для ключа.
- Закрытый ключ хранят в PEM, защищённом паролем, и не кладут в репозиторий.
- Шифрование не проверяет, чей открытый ключ: нужна проверка подлинности через сертификаты.

**Дальше:** как доказать, что сообщение написал именно владелец ключа, — цифровые подписи в [модуле 06](../06-digital-signatures/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность Linux (SSH-ключи)](../../../linux/modules/16-security/overview.ru.md)

## Источники

- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
- [cryptography: Key serialization](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/serialization/)
- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
