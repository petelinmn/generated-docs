---
title: "Управление ключами"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 10-key-management
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Управление ключами

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стойкий алгоритм бесполезен, если ключ лежит в репозитории, никогда не меняется или потерян. Управление ключами — это их создание, хранение, выдача, ротация, отзыв и уничтожение. Здесь происходит большинство реальных провалов шифрования.

## Ключевые идеи

- У каждого ключа одно назначение, владелец и срок жизни.
- Ключи хранят отдельно от данных: KMS, HSM, хранилище секретов.
- Конвертное шифрование: данные — ключом данных, ключ данных — главным ключом.
- Ротацию проектируют заранее: у шифротекста есть идентификатор ключа.
- Уничтожение ключа уничтожает данные.
- Доступ к ключам минимален и записывается в журнал.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Любая система, шифрующая что-то дольше одного сеанса.
- ✅ Облачный KMS по умолчанию.
- ❌ Своё «хранилище ключей» в таблице той же базы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | жизненный цикл, хранение, ротация |
| [2. Продвинутая теория](advanced.ru.md) | конвертное шифрование, KMS и HSM, стирание ключом |
| [3. Экспертная теория](expert.ru.md) | состояния ключа, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 10-key-management level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 10-key-management level 6` |

## Связанные материалы

- Пререквизиты: [03 · Симметричное шифрование](../03-symmetric-encryption/overview.ru.md)
- Дальше: [11 · Атаки и типичные ошибки](../11-attacks-and-pitfalls/overview.ru.md)
- Хранилища секретов: [безопасность в облаке](../../../cloud/modules/14-security/overview.ru.md), [безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)
- [Идентификация · Жизненный цикл идентичности](../../../identity/modules/15-identity-lifecycle/overview.ru.md)
- [Безопасность инфраструктуры: управление секретами](../../../infrastructure-security/modules/04-secrets-management/overview.ru.md)
