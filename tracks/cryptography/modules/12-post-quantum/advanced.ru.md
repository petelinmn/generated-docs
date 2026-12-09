---
title: "Постквантовая криптография: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Постквантовая криптография: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Размеры

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa, mlkem, x25519

kx = x25519.X25519PrivateKey.generate().public_key().public_bytes_raw()
pq = mlkem.MLKEM768PrivateKey.generate().public_key().public_bytes_raw()
print("key exchange:", len(kx), "->", len(pq))

classic = ed25519.Ed25519PrivateKey.generate().sign(b"m")
post = mldsa.MLDSA65PrivateKey.generate().sign(b"m")
print("signature:   ", len(classic), "->", len(post))
```

```text
key exchange: 32 -> 1184
signature:    64 -> 3309
```

Это влияет на рукопожатия, сертификаты, токены и встраиваемые устройства.

## Гибридные схемы

Секрет выводится из двух независимых обменов: чтобы его получить, надо сломать оба.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import mlkem, x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def combine(pq_secret, classic_secret):
    return HKDF(hashes.SHA256(), 32, None, b"hybrid-demo").derive(pq_secret + classic_secret)

server_pq = mlkem.MLKEM768PrivateKey.generate()
server_classic = x25519.X25519PrivateKey.generate()

client_classic = x25519.X25519PrivateKey.generate()
pq_secret, ciphertext = server_pq.public_key().encapsulate()
client_key = combine(pq_secret, client_classic.exchange(server_classic.public_key()))

server_key = combine(server_pq.decapsulate(ciphertext),
                     server_classic.exchange(client_classic.public_key()))
print(client_key == server_key)
```

```text
True
```

Это учебная сборка. Настоящие протоколы точно задают порядок и связывание значений; в [TLS](../09-tls/overview.ru.md) это группа X25519MLKEM768 (RFC 10024).

## Готовое гибридное шифрование

[HPKE](../05-asymmetric-encryption/advanced.ru.md) в `cryptography` 51 поддерживает гибридный KEM:

```python
from cryptography.hazmat.primitives import hpke
from cryptography.hazmat.primitives.asymmetric import mlkem, x25519

private_key = hpke.MLKEM768X25519PrivateKey(mlkem.MLKEM768PrivateKey.generate(),
                                            x25519.X25519PrivateKey.generate())
suite = hpke.Suite(hpke.KEM.MLKEM768_X25519, hpke.KDF.HKDF_SHA256, hpke.AEAD.AES_256_GCM)

ciphertext = suite.encrypt(b"x" * 100, private_key.public_key())
print(len(ciphertext), suite.decrypt(ciphertext, private_key) == b"x" * 100)
```

```text
1236 True
```

## Криптографическая гибкость

Алгоритм должен быть параметром формата, а список допустимых — настройкой проверяющего.

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa

SIGNERS = {"ed25519": ed25519.Ed25519PrivateKey.generate(), "mldsa65": mldsa.MLDSA65PrivateKey.generate()}

def sign(data, algorithm):
    return {"alg": algorithm, "sig": SIGNERS[algorithm].sign(data)}

def verify(data, envelope, allowed):
    if envelope["alg"] not in allowed:
        return False
    SIGNERS[envelope["alg"]].public_key().verify(envelope["sig"], data)
    return True

old, new = sign(b"doc", "ed25519"), sign(b"doc", "mldsa65")
print(verify(b"doc", old, {"ed25519", "mldsa65"}), verify(b"doc", new, {"ed25519", "mldsa65"}))
print(verify(b"doc", old, {"mldsa65"}))
```

```text
True True
False
```

## Сроки

NIST IR 8547 (октябрь 2026): уязвимые к квантовым атакам алгоритмы с открытым ключом считаются устаревающими (deprecated) после 2030 года и запрещены в стандартах NIST после 2035. Для федеральных систем США действуют и более ранние сроки: для самых чувствительных — постквантовый обмен ключами к 31 декабря 2030 года, подписи к 31 декабря 2031.

## План перехода

1. Составить опись: где используются RSA и кривые, кто их контролирует.
2. Расставить приоритеты: долгоживущие секреты и корни доверия первыми.
3. Обновить библиотеки и протоколы, включить гибридный обмен.
4. Проверить, что системы выдерживают большие ключи и подписи.
5. Затем переводить подписи и PKI.

## Лучшие практики

- Начинать с обмена ключами в TLS: это часто просто обновление библиотеки.
- Не зашивать размеры ключей и подписей в схемы базы и протоколы.
- Использовать только стандартизованные алгоритмы и проверенные реализации.

## Частые ошибки

- ❌ Заменить X25519 только на ML-KEM без гибрида → ✅ гибрид страхует от ошибок в новой схеме.
- ❌ Считать переход разовой заменой → ✅ алгоритмы будут меняться и дальше.
- ❌ Колонка `VARBINARY(256)` под подпись → ✅ 3309 байт туда не войдут.

## Сравнение с другими треками

В [system design](../../../system-design/modules/15-security-architecture/overview.ru.md) это задача на гибкость интерфейсов: версия формата и заменяемый провайдер криптографии.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [TLS на практике](../09-tls/overview.ru.md)

## Источники

- [NIST IR 8547: Transition to Post-Quantum Cryptography Standards](https://csrc.nist.gov/pubs/ir/8547/final)
- [RFC 10024: Hybrid Key Agreement for TLS 1.3](https://www.rfc-editor.org/rfc/rfc10024)
- [cryptography: HPKE](https://cryptography.io/en/latest/hazmat/primitives/hpke/)
