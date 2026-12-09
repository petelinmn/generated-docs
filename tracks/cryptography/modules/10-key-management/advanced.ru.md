---
title: "Управление ключами: продвинутая теория"
lang: ru
track: cryptography
kind: module
doc: advanced
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Управление ключами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конвертное шифрование

Каждый объект шифруется своим ключом данных (DEK), а DEK — главным ключом (KEK), который не покидает KMS. Рядом с объектом лежит обёрнутый DEK.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM
from cryptography.hazmat.primitives.keywrap import aes_key_unwrap, aes_key_wrap

kek = os.urandom(32)                       # lives in the KMS, never next to the data

def encrypt(data):
    dek, nonce = os.urandom(32), os.urandom(12)
    return aes_key_wrap(kek, dek), nonce, AESGCM(dek).encrypt(nonce, data, None)

def decrypt(wrapped, nonce, body, key=kek):
    return AESGCM(aes_key_unwrap(key, wrapped)).decrypt(nonce, body, None)

wrapped, nonce, body = encrypt(b"medical record")
print(len(wrapped), decrypt(wrapped, nonce, body))

new_kek = os.urandom(32)                   # rotation touches only the wrapped key
rewrapped = aes_key_wrap(new_kek, aes_key_unwrap(kek, wrapped))
print(decrypt(rewrapped, nonce, body, new_kek))
```

```text
40 b'medical record'
b'medical record'
```

Выгоды: большие данные не отправляются в KMS, ротация KEK не требует перешифрования данных, утечка одного DEK открывает один объект.

## KMS и HSM

**HSM** — устройство, внутри которого ключ создаётся и используется, но не извлекается. **KMS** — сервис над таким хранилищем: API «зашифруй», «подпиши», «разверни ключ», права доступа и журнал. Приложение аутентифицируется своей идентичностью (managed identity, IAM-роль), а не ещё одним секретом.

## Разделение ключей

Из главного секрета выводят независимые ключи по назначению и арендатору.

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def subkey(master, tenant, purpose):
    info = f"{purpose}/{tenant}".encode()
    return HKDF(hashes.SHA256(), 32, None, info).derive(master)

master = bytes(32)
keys = {subkey(master, t, p) for t in ("acme", "globex") for p in ("db", "files")}
print(len(keys))
```

```text
4
```

## Стирание ключом

Если данные каждого пользователя зашифрованы своим ключом, удаление ключа делает нечитаемыми все копии, включая резервные.

```python
from cryptography.fernet import Fernet

user_keys = {"alice": Fernet.generate_key(), "bob": Fernet.generate_key()}
backup = {user: Fernet(key).encrypt(f"data of {user}".encode()) for user, key in user_keys.items()}

del user_keys["alice"]                     # "erase" alice, including every backup copy
for user, token in backup.items():
    key = user_keys.get(user)
    print(user, Fernet(key).decrypt(token) if key else "unrecoverable")
```

```text
alice unrecoverable
bob b'data of bob'
```

## Компрометация

Порядок действий: прекратить шифрование и подпись этим ключом, выпустить новый, перешифровать данные, проверить журнал доступа, отозвать сертификаты и токены. Перешифрование не возвращает тайну уже украденным копиям.

## Лучшие практики

- Ротацию отрабатывать регулярно, а не впервые после инцидента.
- Разделять права: управлять ключом и пользоваться им — разные роли.
- Включить защиту от случайного удаления ключей (мягкое удаление, задержка).
- Искать секреты в репозитории автоматически.

## Частые ошибки

- ❌ DEK хранится открытым рядом с данными → ✅ только обёрнутым.
- ❌ Старую версию ключа удалили сразу после ротации → ✅ сначала убедиться, что ею ничего не зашифровано.
- ❌ Секрет в аргументах командной строки → ✅ виден в списке процессов.

## Сравнение с другими треками

Kubernetes `Secret` по умолчанию лишь кодирует значение в Base64; шифрование в etcd настраивают отдельно.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Безопасность в Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Azure Key Vault: overview](https://learn.microsoft.com/en-us/azure/key-vault/general/overview)
- [AWS KMS: cryptography essentials](https://docs.aws.amazon.com/kms/latest/developerguide/kms-cryptography.html)
- [cryptography: Key wrapping](https://cryptography.io/en/latest/hazmat/primitives/keywrap/)
- [Kubernetes: Encrypting data at rest](https://kubernetes.io/docs/tasks/administer-cluster/encrypt-data/)
