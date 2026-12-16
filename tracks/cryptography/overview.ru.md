---
title: "Криптография"
lang: ru
track: cryptography
kind: track
doc: overview
slug: cryptography
tags: [security, cryptography, encryption, hashing]
versions: "Python 3.15, cryptography 51"
default_level: 4
status: verified
updated: 2026-12-09
---

# Криптография

🌐 **Русский** · [English](overview.en.md)

## Коротко

Криптография защищает данные математикой: скрывает содержимое, обнаруживает подмену и подтверждает, кто отправил сообщение. Разработчик почти никогда не придумывает алгоритмы — он выбирает проверенные примитивы и правильно их соединяет, и ошибки возникают именно здесь. Трек идёт от хешей и симметричного шифрования к открытым ключам, сертификатам и постквантовым алгоритмам.

**Пререквизиты:** программирование на любом языке; примеры написаны на [Python](../python/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.15 |
| Библиотека | [cryptography](https://cryptography.io/en/latest/) 51, `pip install cryptography` |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |

> Примеры учебные. В настоящих системах используй готовые протоколы (TLS, проверенные библиотеки) и не пиши свои криптографические алгоритмы.

## Дорожная карта

Прогресс изучения ведётся в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы и модель угроз](modules/01-crypto-basics/overview.ru.md) — цели защиты, кодирование, хеширование и шифрование, принцип Керкгоффса, случайность
- [02 · Хеш-функции и коды аутентичности](modules/02-hashes-and-mac/overview.ru.md) — SHA-2, SHA-3, BLAKE2, коллизии, HMAC, сравнение за постоянное время
- [03 · Симметричное шифрование](modules/03-symmetric-encryption/overview.ru.md) — AES, режимы, AEAD, GCM, ChaCha20-Poly1305, nonce
- [04 · Хранение паролей и вывод ключей](modules/04-password-storage/overview.ru.md) — соль, PBKDF2, scrypt, Argon2, HKDF

### Часть 2. Продвинутые темы

- [05 · Асимметричная криптография](modules/05-asymmetric-encryption/overview.ru.md) — RSA, эллиптические кривые, гибридное шифрование
- [06 · Цифровые подписи](modules/06-digital-signatures/overview.ru.md) — RSA-PSS, ECDSA, Ed25519, подпись артефактов и токенов
- [07 · Обмен ключами](modules/07-key-exchange/overview.ru.md) — Диффи — Хеллман, ECDH, X25519, прямая секретность
- [08 · PKI и сертификаты](modules/08-pki-and-certificates/overview.ru.md) — X.509, центры сертификации, цепочка доверия, отзыв, ACME
- [09 · TLS на практике](modules/09-tls/overview.ru.md) — рукопожатие TLS 1.3, наборы шифров, mTLS, настройка и проверка

### Часть 3. Темы для опытных

- [10 · Управление ключами](modules/10-key-management/overview.ru.md) — жизненный цикл, конвертное шифрование, KMS и HSM, ротация
- [11 · Атаки и типичные ошибки](modules/11-attacks-and-pitfalls/overview.ru.md) — повтор nonce, padding oracle, побочные каналы, понижение версии
- [12 · Постквантовая криптография](modules/12-post-quantum/overview.ru.md) — алгоритм Шора, ML-KEM, ML-DSA, гибридные схемы
- [13 · Прикладные протоколы](modules/13-protocols/overview.ru.md) — сквозное шифрование, разделение секрета, доказательства с нулевым разглашением

## Связанные треки

- [Архитектура и system design](../system-design/overview.ru.md) — где криптография встраивается в архитектуру
- [Компьютерные сети](../networks/overview.ru.md) — TLS поверх сетевых протоколов
- [Теория вычислений](../theory-of-computation/overview.ru.md) — теория чисел и трудные задачи, на которых держится стойкость
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)

## Источники

- [pyca/cryptography: AEAD](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [NIST SP 800-57 Part 1 Rev. 5](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
