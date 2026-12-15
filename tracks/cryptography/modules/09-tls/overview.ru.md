---
title: "TLS на практике"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 09-tls
part: 2
levels: [1, 2, 3, 4]
tags: [security, cryptography, tls, mtls, https]
versions: "Python 3.15, OpenSSL 3.5, cryptography 51"
status: verified
updated: 2026-12-09
---

# TLS на практике

🌐 **Русский** · [English](overview.en.md)

## Коротко

TLS — протокол, который защищает соединение: проверяет, что сервер настоящий (по [сертификату](../08-pki-and-certificates/overview.ru.md)), договаривается о ключах ([эфемерный обмен](../07-key-exchange/overview.ru.md)) и шифрует данные ([AEAD](../03-symmetric-encryption/overview.ru.md)). На нём работает HTTPS и большинство защищённых соединений между сервисами.

## Ключевые идеи

- TLS даёт подлинность сервера, секретность и целостность.
- Используйте TLS 1.3 и 1.2; 1.0 и 1.1 объявлены устаревшими (RFC 8996).
- Настройки библиотеки по умолчанию обычно лучше ручных.
- Проверка сертификата и имени — не опция.
- mTLS аутентифицирует и клиента.
- TLS защищает канал, а не данные после его конца.

## Минимальный пример

```python
import ssl

context = ssl.create_default_context()
print(context.verify_mode.name, context.check_hostname)
print(context.minimum_version.name)
```

```text
CERT_REQUIRED True
TLSv1_2
```

## Когда применять, а когда нет

- ✅ Любое соединение по сети, в том числе внутреннее.
- ✅ mTLS между сервисами.
- ❌ Как защита данных в хранилище или в очереди: там нужно своё шифрование.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что даёт TLS, клиент в Python, ошибки проверки |
| [2. Продвинутая теория](advanced.ru.md) | рукопожатие 1.3, mTLS, ALPN, настройка и диагностика |
| [3. Экспертная теория](expert.ru.md) | 0-RTT, понижение версии, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 09-tls level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 09-tls level 6` |

## Связанные материалы

- Пререквизиты: [08 · PKI и сертификаты](../08-pki-and-certificates/overview.ru.md)
- Дальше: [10 · Управление ключами](../10-key-management/overview.ru.md)
- Сети и сервисы: [компьютерные сети](../../../networks/overview.ru.md), [TLS в сетевом треке](../../../networks/modules/06-tls/overview.ru.md), [безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [Безопасность инфраструктуры: операции PKI (mTLS)](../../../infrastructure-security/modules/13-pki-operations/overview.ru.md)
