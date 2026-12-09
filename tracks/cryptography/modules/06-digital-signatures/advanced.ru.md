---
title: "Цифровые подписи: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Цифровые подписи: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## RSA-PSS и ECDSA

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, ed25519, padding, rsa

message = b"payload"
pss = padding.PSS(mgf=padding.MGF1(hashes.SHA256()), salt_length=padding.PSS.DIGEST_LENGTH)

rsa_key = rsa.generate_private_key(public_exponent=65537, key_size=3072)
rsa_sig = rsa_key.sign(message, pss, hashes.SHA256())
rsa_key.public_key().verify(rsa_sig, message, pss, hashes.SHA256())

ec_key = ec.generate_private_key(ec.SECP256R1())
ec_sig = ec_key.sign(message, ec.ECDSA(hashes.SHA256()))
ec_key.public_key().verify(ec_sig, message, ec.ECDSA(hashes.SHA256()))

ed_sig = ed25519.Ed25519PrivateKey.generate().sign(message)
print(len(rsa_sig), 68 <= len(ec_sig) <= 72, len(ed_sig))
```

```text
384 True 64
```

Подпись ECDSA здесь закодирована в DER, поэтому её длина слегка меняется.

## Большие файлы

Файл можно хешировать по частям и подписать готовый дайджест:

```python
import io
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, utils

def digest(stream):
    h = hashes.Hash(hashes.SHA256())
    while chunk := stream.read(65536):
        h.update(chunk)
    return h.finalize()

key = ec.generate_private_key(ec.SECP256R1())
algorithm = ec.ECDSA(utils.Prehashed(hashes.SHA256()))
signature = key.sign(digest(io.BytesIO(b"x" * 1_000_000)), algorithm)
key.public_key().verify(signature, b"x" * 1_000_000, ec.ECDSA(hashes.SHA256()))
print("verified")
```

```text
verified
```

## Подпись релиза

Вместо подписи каждого файла подписывают манифест с их хешами:

```python
import hashlib
from cryptography.hazmat.primitives.asymmetric import ed25519

files = {"app.bin": b"binary", "readme.txt": b"docs"}
manifest = "".join(f"{hashlib.sha256(files[n]).hexdigest()}  {n}\n" for n in sorted(files)).encode()
key = ed25519.Ed25519PrivateKey.generate()
signature = key.sign(manifest)

key.public_key().verify(signature, manifest)
for line in manifest.decode().splitlines():
    expected, name = line.split("  ")
    print(name, hashlib.sha256(files[name]).hexdigest() == expected)
```

```text
app.bin True
readme.txt True
```

В CI/CD для этого есть Sigstore (`cosign`): он подписывает образы и артефакты, в том числе без долгоживущих ключей.

## Подписанные токены

JWT с подписью состоит из трёх частей в base64url: заголовок, полезная нагрузка, подпись.

```python
import base64
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

def b64(data):
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()

def unb64(text):
    return base64.urlsafe_b64decode(text + "=" * (-len(text) % 4))

def issue(key, claims):
    head = b64(json.dumps({"alg": "Ed25519"}).encode())
    body = b64(json.dumps(claims).encode())
    return f"{head}.{body}.{b64(key.sign(f'{head}.{body}'.encode()))}"

def verify(public_key, token, audience, now):
    head, body, signature = token.split(".")
    if json.loads(unb64(head))["alg"] != "Ed25519":
        raise ValueError("unexpected algorithm")
    public_key.verify(unb64(signature), f"{head}.{body}".encode())
    claims = json.loads(unb64(body))
    if claims["aud"] != audience or now >= claims["exp"]:
        raise ValueError("wrong audience or expired")
    return claims["sub"]

key = ed25519.Ed25519PrivateKey.generate()
token = issue(key, {"sub": "alice", "aud": "billing", "exp": 1000})
for audience, now in (("billing", 999), ("billing", 1000), ("admin", 999)):
    try:
        print(verify(key.public_key(), token, audience, now))
    except (ValueError, InvalidSignature) as error:
        print(error)
```

```text
alice
wrong audience or expired
wrong audience or expired
```

Это учебный код: в приложении берите проверенную библиотеку. Но проверки те же: ожидаемый алгоритм, подпись, получатель, срок.

## Лучшие практики

- Хранить ключ подписи в HSM или KMS: так он не покидает хранилище.
- Добавлять идентификатор ключа и заранее продумать замену.
- Включать в подписываемое назначение: тип документа, получателя, версию.

## Частые ошибки

- ❌ Доверять `alg` из токена → ✅ список разрешённых алгоритмов у проверяющего.
- ❌ Читать claims до проверки подписи → ✅ сначала подпись.
- ❌ Один ключ для тестовой и боевой среды → ✅ разные.

## Сравнение с другими треками

В [Git и CI/CD](../../../cicd/modules/14-pipeline-security/overview.ru.md) подписывают коммиты и артефакты; в [Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md) токены ServiceAccount — подписанные JWT.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [cryptography: RSA signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/#signing)
- [cryptography: Elliptic curves](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ec/)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [Sigstore: Cosign signing](https://docs.sigstore.dev/cosign/signing/overview/)
