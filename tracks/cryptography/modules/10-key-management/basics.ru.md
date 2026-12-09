---
title: "Управление ключами: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Управление ключами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Вопрос «где лежит ключ и кто может его прочитать» важнее выбора между AES-128 и AES-256.

## Жизненный цикл

```mermaid
flowchart LR
    G["Generate"] --> S["Store"] --> U["Use"] --> R["Rotate"] --> D["Destroy"]
```

Ключи создают только криптографическим генератором, а из паролей — только [медленной функцией](../04-password-storage/overview.ru.md).

## Где хранить

| Место | Оценка |
|---|---|
| в коде или репозитории | никогда |
| файл рядом с данными | почти не защищает |
| переменная окружения | допустимо, но видна процессу и часто попадает в диагностику |
| хранилище секретов | хорошо: доступ по идентичности, журнал |
| KMS или HSM | лучше всего: ключ не покидает хранилище |

## Ротация

Новые данные шифруют новым ключом, старые остаются читаемыми, пока их не перешифруют.

```python
from cryptography.fernet import Fernet, InvalidToken, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt(b"card 4242")

ring = MultiFernet([new, old])        # encrypts with the first, decrypts with any
rotated = ring.rotate(token)
print(ring.decrypt(token), new.decrypt(rotated))
try:
    old.decrypt(rotated)
except InvalidToken:
    print("old key cannot read rotated data")
```

```text
b'card 4242' b'card 4242'
old key cannot read rotated data
```

## Идентификатор ключа

Чтобы знать, чем расшифровывать, рядом с шифротекстом хранят номер ключа и защищают его как дополнительные данные AEAD.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

KEYS = {1: AESGCM.generate_key(256), 2: AESGCM.generate_key(256)}
CURRENT = 2

def seal(data, key_id=CURRENT):
    header, nonce = bytes([key_id]), os.urandom(12)
    return header + nonce + AESGCM(KEYS[key_id]).encrypt(nonce, data, header)

def unseal(blob):
    header, nonce, body = blob[:1], blob[1:13], blob[13:]
    return AESGCM(KEYS[header[0]]).decrypt(nonce, body, header)

records = [seal(b"before rotation", key_id=1), seal(b"after rotation")]
print([unseal(r) for r in records])
```

```text
[b'before rotation', b'after rotation']
```

## Ошибки новичка

- ❌ Ключ в `appsettings.json` в git → ✅ хранилище секретов; утёкший ключ заменить, а не только удалить из истории.
- ❌ Один ключ на всё → ✅ отдельный на каждое назначение и среду.
- ❌ Нет резервной копии главного ключа → ✅ план восстановления, проверенный на практике.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [cryptography: Fernet and MultiFernet](https://cryptography.io/en/latest/fernet/)
- [OWASP: Key Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Key_Management_Cheat_Sheet.html)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
