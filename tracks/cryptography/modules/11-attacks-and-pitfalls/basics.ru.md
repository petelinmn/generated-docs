---
title: "Атаки и типичные ошибки: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Атаки и типичные ошибки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Предыдущие модули показали, как использовать примитивы правильно. Здесь разбираются типичные ошибки: код с AES-256 может проходить тесты и всё же отдавать открытый текст. К концу модуля читатель умеет:

- узнавать повтор nonce, режим ECB и шифрование без проверки подлинности;
- отличать криптографически стойкий генератор от обычного;
- сравнивать секреты за постоянное время;
- выбирать готовые высокоуровневые решения вместо собственных.

## Модель: цепь рвётся по слабейшему звену

Криптография ломается редко в алгоритме и часто в его применении. Атакующему не нужно взламывать AES, если ключ предсказуем, nonce повторяется, режим выдаёт структуру или сравнение секрета подсказывает ответ. Аналогия — цепь: прочность определяется слабейшим звеном. Основные классы ошибок: **повтор nonce** (поток ключа одинаков, XOR двух шифротекстов равен XOR открытых текстов); **режим ECB** (одинаковые блоки дают одинаковые блоки шифротекста); **шифрование без аутентификации** (шифротекст можно менять так, чтобы менялся открытый текст); **слабая случайность** (`random` вместо `secrets`, токены из времени); **утечки по времени** (сравнение с досрочным выходом); **свои схемы** (XOR с паролем).

```mermaid
flowchart TD
  A["криптосистема"] --> B["алгоритм<br/>(AES, SHA-256 — стойкие)"]
  A --> C["применение"]
  C --> D["nonce, режим"]
  C --> E["случайность"]
  C --> F["сравнение и тайминг"]
  C --> G["хранение ключей"]
```

## Зачем это нужно

Код с AES-256 может выглядеть правильно, проходить тесты и при этом отдавать открытый текст.

## Повтор nonce

В режимах CTR и GCM шифротекст — это открытый текст XOR поток ключа. Одинаковые ключ и nonce дают одинаковый поток.

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)

def encrypt(data):
    encryptor = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor()
    return encryptor.update(data)

def xor(a, b):
    return bytes(x ^ y for x, y in zip(a, b))

c1 = encrypt(b"attack at dawn!!")
c2 = encrypt(b"retreat at noon!")
# knowing one plaintext reveals the other without the key
print(xor(xor(c1, c2), b"attack at dawn!!"))
```

```text
b'retreat at noon!'
```

## ECB показывает структуру

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

encryptor = Cipher(algorithms.AES(bytes(32)), modes.ECB()).encryptor()
data = b"SALARY=100000 $$" * 3 + b"SALARY=999999 $$"
out = encryptor.update(data)
blocks = [out[i:i + 16] for i in range(0, len(out), 16)]
print(len(blocks), len(set(blocks)))
```

```text
4 2
```

Одинаковые блоки открытого текста дают одинаковые блоки шифротекста.

## Подмена без ключа

```python
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

key, nonce = bytes(32), bytes(16)
ct = Cipher(algorithms.AES(key), modes.CTR(nonce)).encryptor().update(b"pay=0100")
forged = bytearray(ct)
forged[4] ^= ord("0") ^ ord("9")          # no key needed
print(Cipher(algorithms.AES(key), modes.CTR(nonce)).decryptor().update(bytes(forged)))
```

```text
b'pay=9100'
```

[AEAD](../03-symmetric-encryption/overview.ru.md) отверг бы такой шифротекст.

## Слабая случайность

Модуль `random` предсказуем по зерну и по выходам; для секретов — `secrets` и `os.urandom`.

```python
import random
import secrets

def weak_token(seed):
    return random.Random(seed).randbytes(8).hex()

print(weak_token(1700000000) == weak_token(1700000000))     # the "time of login" is guessable
print(len(secrets.token_hex(16)))
```

```text
True
32
```

## Ошибки новичка

- ❌ Постоянный IV «для простоты» → ✅ новый nonce на каждое сообщение.
- ❌ `random` для токенов и ключей → ✅ `secrets`.
- ❌ Свой «шифр» из XOR с паролем → ✅ AEAD из библиотеки.

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`hashlib`, `hmac`, `secrets`). Запуск: `python app.py`. Вместо измерения времени пример считает число сравнённых символов: так вывод повторяем.

## Сценарий: два слабых места сервиса сброса пароля

Сервис сброса пароля выдаёт токен, а при переходе по ссылке сравнивает его с сохранённым. Токен из версии 1 считается как SHA-256 от имени пользователя и времени. Атакующий знает имя и то, что запрос отправлен в пределах часа. Отдельно показано, как сравнение строк с досрочным выходом позволяет подобрать секрет по символу.

`app.py`:

```python
import hashlib
import hmac
import secrets

# 1. Password-reset token derived from guessable inputs
def weak_token(user, issued_at):
    return hashlib.sha256(f"{user}:{issued_at}".encode()).hexdigest()[:16]

issued_at = 1_700_000_123          # the server's clock, unknown to the attacker
victim_token = weak_token("ann", issued_at)

# attacker knows the user and that the request was sent within one hour
tries = 0
for guess in range(1_700_000_000 - 1800, 1_700_000_000 + 1800 + 1):
    tries += 1
    if weak_token("ann", guess) == victim_token:
        break
print("weak token found after", tries, "tries of", 3601)

# fixed: a random token, only its hash is stored
token = secrets.token_urlsafe(32)
stored = hashlib.sha256(token.encode()).hexdigest()
print("random token length:", len(token), "chars, 256 bits of randomness")
print("verify ok:", hmac.compare_digest(hashlib.sha256(token.encode()).hexdigest(), stored))

# 2. Early-exit comparison leaks how many leading characters are right
SECRET = secrets.token_hex(4)      # 8 hex chars, 16**8 = 4.3 billion values

def naive_equal(a, b):
    """Returns (result, number of characters compared)."""
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

attempts = 0
known = ""
for position in range(8):
    best = None
    for c in "0123456789abcdef":
        attempts += 1
        guess = known + c + "0" * (7 - position)
        ok, steps = naive_equal(SECRET, guess)
        if ok or steps > position + 1:
            best = c
            break
    known += best if best else "f"   # the last candidate needs no check
print("recovered:", known == SECRET, "within 128 attempts:", attempts <= 128)
print("brute force would need up to", 16**8, "attempts")
```

```text
weak token found after 1924 tries of 3601
random token length: 43 chars, 256 bits of randomness
verify ok: True
recovered: True within 128 attempts: True
brute force would need up to 4294967296 attempts
```

### Разбор

- Токен выглядит случайным (16 шестнадцатеричных символов), но зависит только от имени и секунды выдачи. Перебор окна в час занял 1924 попытки из 3601: «длина» токена не имеет значения, если входы угадываются. Размер пространства поиска определяется неопределённостью входов, а не выхода хеша.
- Исправленный вариант — `secrets.token_urlsafe(32)`: 43 символа, 256 бит случайности из генератора операционной системы. В базе хранят хеш токена, поэтому утечка базы не даёт готовых ссылок; быстрый SHA-256 здесь допустим, потому что токен длинный и случайный, в отличие от пароля ([модуль 04](../04-password-storage/basics.ru.md)).
- Сравнение с досрочным выходом сообщает, сколько первых символов верны: число сравнённых символов (`steps`) больше, когда угадан очередной символ. Секрет из 8 шестнадцатеричных символов восстановлен не более чем за 128 попыток вместо 4 294 967 296 при переборе. В реальных системах «число шагов» заменяет время ответа, поэтому сравнение секретов выполняют `hmac.compare_digest` ([модуль 02](../02-hashes-and-mac/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| токены сброса, сессии, ключи API | `secrets.token_urlsafe`, `os.urandom` | `random`, время, счётчик |
| сравнение секрета и токена | `hmac.compare_digest` | `==` |
| шифрование данных | AEAD ([модуль 03](../03-symmetric-encryption/basics.ru.md)) | ECB, CTR без MAC |
| повторяющиеся сообщения под одним ключом | случайный nonce на каждое | постоянный nonce |
| хранение паролей | медленные KDF ([модуль 04](../04-password-storage/basics.ru.md)) | быстрый хеш |
| проверка кода на слабые места | [безопасность приложений](../../../application-security/overview.ru.md) | ручной просмотр без списка |

Сравнение с аналогами: Ошибки применения делятся на три группы: ошибки выбора (устаревшие примитивы, ECB), ошибки параметров (повтор nonce, малая энтропия) и ошибки окружения (утечки по времени, ключи в коде, [управление ключами](../10-key-management/basics.ru.md)). Универсальное правило защиты — брать высокоуровневые API (Fernet, AEAD), готовые протоколы ([TLS](../09-tls/overview.ru.md)) и проверенные библиотеки, а не собирать примитивы самостоятельно. Подробнее об уязвимостях приложений — в треке [безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Расширьте окно перебора слабого токена до суток (±86 400 с). Сколько попыток в худшем случае?
2. Замените `naive_equal` на функцию, возвращающую только `hmac.compare_digest(a.encode(), b.encode())` (без числа шагов). Сколько попыток нужно атакующему?
3. Возьмите токен `weak_token` длиной 64 символа (весь хеш). Станет ли он безопаснее?

<details>
<summary>Ответы</summary>

1. 172 801 попытка (2 · 86 400 + 1): вычисление хеша мгновенно, и день перебирается за доли секунды. Окно времени не защищает.
2. Только ответ «да/нет», то есть до `16**8` = 4 294 967 296 попыток: информация о префиксе исчезает, остаётся грубый перебор.
3. Нет: пространство поиска задаётся входами (имя и время), а не длиной выхода. Полный SHA-256 всё равно вычисляется за одну попытку для каждого значения времени.

</details>

## Итоги

- Криптография чаще ломается в применении, чем в алгоритме.
- Nonce не повторяют, ECB не применяют, шифрование без проверки подлинности не используют.
- Секреты и токены берут из `secrets` и `os.urandom`, а не из `random` и времени.
- Секреты сравнивают за постоянное время.
- Предпочитают готовые высокоуровневые решения собственным схемам.

**Дальше:** что произойдёт с этими схемами, когда появятся квантовые компьютеры, — в [модуле 12](../12-post-quantum/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)

## Источники

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [OWASP: Cryptographic Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html)
