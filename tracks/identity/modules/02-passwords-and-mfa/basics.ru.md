---
title: "Пароли и многофакторная аутентификация: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 02-passwords-and-mfa
part: 1
tags: [passwords, mfa, totp, hotp, webauthn, passkeys, account-recovery, nist-800-63b]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4, RFC 6238, WebAuthn Level 3"
status: draft
updated: 2026-12-15
---

# Пароли и многофакторная аутентификация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аутентификация и авторизация](../01-authn-vs-authz/basics.ru.md), HMAC · **Время:** ~1,5 ч

## Политика паролей

Руководство NIST SP 800-63B-4 (раздел 3.1.1.2) для проверяющей стороны требует:

| Правило | Что сказано |
|---|---|
| минимальная длина | 15 символов, если пароль — единственный фактор; 8, если он только часть многофакторной схемы |
| максимальная длина | допускать не менее 64 символов (рекомендация) |
| состав | не вводить других правил состава (обязательные цифры и символы) |
| смена | не требовать периодической смены; принудительно менять только при подозрении на компрометацию |
| блоклист | сравнивать пароль целиком со списком известных, ожидаемых и скомпрометированных паролей |
| символы | принимать печатные ASCII, пробел и Unicode (рекомендация) |
| попытки | ограничивать число неудачных попыток входа |

Хранение паролей (медленный солёный хеш) разобрано в [Криптографии](../../../cryptography/modules/04-password-storage/basics.ru.md): здесь речь о правилах приёма пароля.

## Проверка пароля по политике

Проверено запуском (Python 3.14):

```python
def check(password: str, mfa: bool) -> list[str]:
    problems = []
    minimum = 8 if mfa else 15
    if len(password) < minimum:
        problems.append(f"shorter than {minimum}")
    if password.lower() in BLOCKLIST:
        problems.append("on the blocklist")
    return problems
```

```text
'Tr0ub4dor&3'                  mfa=False -> ['shorter than 15']
'correct horse battery staple' mfa=False -> ok
'password'                     mfa=True  -> ['on the blocklist']
'sunny-day-72'                 mfa=True  -> ok
```

«Сложный» короткий пароль не проходит, длинная фраза без спецсимволов — проходит.

## Одноразовый код TOTP

TOTP (time-based one-time password, RFC 6238) — код из общего секрета и текущего времени. Сервер и приложение независимо считают HMAC от номера 30-секундного шага и берут из него 6 цифр:

```python
def hotp(key: bytes, counter: int, digits: int = 6, algo=hashlib.sha1) -> str:
    mac = hmac.new(key, struct.pack(">Q", counter), algo).digest()
    offset = mac[-1] & 0x0F                                  # dynamic truncation: low 4 bits of the last byte
    code = (struct.unpack(">I", mac[offset:offset + 4])[0] & 0x7FFFFFFF) % 10 ** digits
    return str(code).zfill(digits)


def totp(key: bytes, at: float, step: int = 30, digits: int = 6, algo=hashlib.sha1) -> str:
    return hotp(key, int(at // step), digits, algo)
```

Проверка по тестовым векторам RFC: секрет `12345678901234567890`, время 59 секунд, 8 цифр — `94287082` (совпало); счётчики HOTP 0 и 1 — `755224` и `287082` (совпало с RFC 4226).

Секрет показывают пользователю в виде base32 и QR-кода со ссылкой `otpauth://`:

```text
otpauth://totp/Example:ada?secret=GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ&issuer=Example&algorithm=SHA1&digits=6&period=30
```

## Проверка кода на сервере

Из-за расхождения часов принимают соседние шаги, а сравнивают за постоянное время:

```python
def verify(key, code, now, window=1, step=30):
    return any(hmac.compare_digest(totp(key, now + d * step), code) for d in range(-window, window + 1))
```

Проверено: код, выданный в момент `1000000`, принят в `1000000` и `1000030` (соседний шаг) и отвергнут в `1000090`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Криптография · HMAC](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md).

## Источники

- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [RFC 6238: TOTP](https://datatracker.ietf.org/doc/html/rfc6238)
- [RFC 4226: HOTP](https://datatracker.ietf.org/doc/html/rfc4226)
