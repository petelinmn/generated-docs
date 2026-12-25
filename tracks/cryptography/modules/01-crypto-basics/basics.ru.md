---
title: "Основы криптографии: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Основы криптографии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** байты и строки в Python · **Время:** ~1 ч

## О чём этот модуль

Трек о криптографии начинается с основных понятий: что защищает данные и чем отличаются похожие по виду операции. Модуль предполагает знание байтов и строк в Python. К концу модуля читатель умеет:

- назвать четыре свойства защиты: конфиденциальность, целостность, подлинность, неотказуемость;
- различать кодирование, хеширование и шифрование;
- объяснить принцип Керкгоффса и пользоваться безопасным источником случайности;
- оценивать стойкость как размер пространства поиска.

## Модель: замок, печать и ключ

**Криптография** защищает данные, которые идут по чужим сетям и лежат на чужих дисках. Защита складывается из четырёх свойств: **конфиденциальность** (прочитать может только тот, кому разрешено), **целостность** (данные не изменили), **подлинность** (известно, кто отправил) и **неотказуемость** (отправитель не может отказаться). Аналогия — письмо: конверт со сложным замком скрывает содержимое (шифрование), восковая печать показывает, что письмо не вскрывали (целостность), а подпись на нём — кто писал. Три операции похожи на вид, но решают разные задачи: **кодирование** (Base64) меняет форму записи и обратимо кем угодно; **хеширование** (SHA-256) даёт «отпечаток» данных и необратимо; **шифрование** (AES) скрывает данные и обратимо только с ключом. По **принципу Керкгоффса** стойкость системы должна опираться только на секретность ключа, а не алгоритма: алгоритм считают известным атакующему.

```mermaid
flowchart LR
  D["данные"] --> E["кодирование<br/>Base64: форма"]
  D --> H["хеш<br/>SHA-256: отпечаток"]
  D --> C["шифрование<br/>AES + ключ: секрет"]
```

## Подготовка

Нужен Python 3.12 или новее и пакет `cryptography`: `pip install cryptography`. Пример запускается командой `python app.py`; проверялся с `cryptography` 51.

## Зачем это нужно

Данные идут по чужим сетям и лежат на чужих дисках. Нужно, чтобы их не прочитали и не изменили.

| Свойство | Вопрос | Чем достигается |
|---|---|---|
| конфиденциальность | кто может прочитать? | шифрование |
| целостность | не изменили ли? | MAC, подпись, AEAD |
| подлинность | кто отправил? | MAC, подпись, сертификаты |
| неотказуемость | можно ли отрицать отправку? | цифровая подпись |

## Три разные операции

```python
import base64
import hashlib

data = b"card=4111"
encoded = base64.b64encode(data)
print(encoded, base64.b64decode(encoded))
print(hashlib.sha256(data).hexdigest()[:32])
```

```text
b'Y2FyZD00MTEx' b'card=4111'
c4391dbf1a3e98b112af757abec5e24f
```

| Операция | Ключ | Обратима | Для чего |
|---|---|---|---|
| кодирование | нет | да, кем угодно | передать байты текстом |
| хеширование | нет | нет | отпечаток данных |
| шифрование | есть | да, с ключом | скрыть содержимое |

## Принцип Керкгоффса

Считай, что атакующий знает алгоритм и код. Секретным должен быть только ключ. Открытые алгоритмы вроде AES годами проверяются всем миром.

## Случайность

Модуль `random` предсказуем: зная состояние, можно повторить все значения.

```python
import random

random.seed(1234)
first = [random.randrange(100) for _ in range(5)]
random.seed(1234)
print(first == [random.randrange(100) for _ in range(5)])
```

```text
True
```

Для секретов есть `secrets`:

```python
import secrets
import string

token = secrets.token_urlsafe(32)
password = "".join(secrets.choice(string.ascii_letters + string.digits) for _ in range(16))
print(len(token), len(password), len(secrets.token_hex(16)))
```

```text
43 16 32
```

## Ошибки новичка

- ❌ «Данные в Base64, значит скрыты» → ✅ это только формат записи.
- ❌ `random.randint` для кода подтверждения → ✅ `secrets.randbelow`.
- ❌ Секретный «свой алгоритм» → ✅ стандартный алгоритм и секретный ключ.

## Сценарий: кодирование, хеш, шифрование и случайность на одних данных

Строка `card=4111` проходит три операции: кодирование Base64, хеширование SHA-256 и шифрование AES-GCM (библиотека `cryptography`). Затем проверяется, что неверный ключ и изменённый байт обнаруживаются, а не принимаются молча. Модуль `random` сравнивается с `secrets`: у первого одно зерно даёт одну и ту же последовательность. В конце оценивается, как долго длится перебор пароля и ключа. Ключ и nonce в примере фиксированы только ради повторяемости вывода: в реальном коде их генерируют случайно и nonce не повторяют.

`app.py`:

```python
import base64
import hashlib
import random
import secrets

from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

data = b"card=4111"

# Three different operations on the same bytes
print("encoding :", base64.b64encode(data), "-> reversible by anyone")
print("hashing  :", hashlib.sha256(data).hexdigest()[:16], "-> one way, no key")
key = bytes(range(16))                    # a fixed key only to make the output repeatable; real keys are random
nonce = bytes(12)                         # a fixed nonce for the same reason: never reuse a nonce in real code
box = AESGCM(key)
sealed = box.encrypt(nonce, data, None)
print("encrypted:", sealed.hex(), "| length", len(data), "->", len(sealed))
print("decrypted:", box.decrypt(nonce, sealed, None))

# A wrong key or a modified byte is detected, not silently accepted
try:
    AESGCM(bytes(16)).decrypt(nonce, sealed, None)
except InvalidTag:
    print("wrong key: InvalidTag")
tampered = bytes([sealed[0] ^ 1]) + sealed[1:]
try:
    box.decrypt(nonce, tampered, None)
except InvalidTag:
    print("changed byte: InvalidTag")

# random is reproducible from its seed, secrets is not
random.seed(1234); first = [random.randrange(100) for _ in range(5)]
random.seed(1234); second = [random.randrange(100) for _ in range(5)]
print("random with the same seed repeats:", first == second)
print("secrets differ between calls:", secrets.token_hex(16) != secrets.token_hex(16), "| length:", len(secrets.token_hex(16)))

# Strength is the size of the search space
def years(bits, guesses_per_second=10**12):
    return 2**bits / guesses_per_second / 3600 / 24 / 365

print(f"8 lowercase letters (37.6 bits): {2**37.6 / 1e12:.1f} s at 10^12 guesses/s")
print(f"128-bit key: {years(128):.2e} years at 10^12 guesses/s")
```

```text
encoding : b'Y2FyZD00MTEx' -> reversible by anyone
hashing  : c4391dbf1a3e98b1 -> one way, no key
encrypted: 2ab7f537a4af97bdd20d684e1527eb9a7004baabd6cc25d60a | length 9 -> 25
decrypted: b'card=4111'
wrong key: InvalidTag
changed byte: InvalidTag
random with the same seed repeats: True
secrets differ between calls: True | length: 32
8 lowercase letters (37.6 bits): 0.2 s at 10^12 guesses/s
128-bit key: 1.08e+19 years at 10^12 guesses/s
```

### Разбор

- Base64 дал `Y2FyZD00MTEx`, и любой может вернуть исходные байты: это кодирование, а не защита. SHA-256 вернул отпечаток без ключа, из которого данные не восстановить. AES-GCM с ключом дал шифртекст `2ab7…`: 9 байт открытого текста превратились в 25 — к данным добавлен 16-байтовый тег подлинности, который AES-GCM вычисляет и проверяет при расшифровании.
- Расшифрование с верным ключом вернуло `b'card=4111'`. С неверным ключом и после изменения одного байта AES-GCM бросает `InvalidTag`: этот режим защищает и конфиденциальность, и целостность. Шифрование без проверки целостности позволило бы атакующему тихо подменить данные.
- Два запуска `random` с одним зерном дали одинаковые последовательности (`True`), поэтому токены и ключи из `random` предсказуемы. `secrets` берёт случайность у операционной системы: два вызова различаются, а `token_hex(16)` даёт 32 символа (16 байт, по два символа на байт).
- Пароль из 8 строчных букв — 37,6 бита, при 10¹² попыток в секунду он перебирается примерно за 0,2 секунды. 128-битный ключ перебирать порядка 10¹⁹ лет. Стойкость измеряется размером пространства поиска; все числа здесь — оценки порядка, а не обещания.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| передать двоичные данные текстом (JSON, письмо) | кодирование (Base64) | шифрование: не нужно |
| проверить, что файл не изменился | хеш (SHA-256) | кодирование |
| хранить пароли | специальные медленные функции (Argon2, bcrypt) | обычный хеш или шифрование |
| скрыть данные и защитить от подмены | AEAD-шифрование (AES-GCM, ChaCha20-Poly1305) | шифрование без проверки целостности |
| сгенерировать токен, ключ, соль | `secrets`, `os.urandom` | модуль `random` |
| придумать собственный алгоритм | никогда, готовые проверенные библиотеки | «секретный» алгоритм |

Сравнение с аналогами: Криптография опирается на [теорию чисел](../../../theory-of-computation/modules/05-number-theory/overview.ru.md) (RSA, обмен ключами) и на оценку [вероятности коллизий](../../../theory-of-computation/modules/03-combinatorics-and-probability/overview.ru.md). В прикладном коде она встречается как [аутентификация и токены](../../../identity/overview.ru.md), [TLS](../../../networks/modules/06-tls/overview.ru.md) в сетях и защита данных в [безопасности приложений](../../../application-security/overview.ru.md). Библиотеки: `cryptography` и `hashlib` в [Python](../../../python/overview.ru.md), `System.Security.Cryptography` в [C#](../../../csharp/overview.ru.md), `crypto` в Go. Вместо изобретения своей схемы используют готовые протоколы и AEAD-режимы.

## Попробуйте сами

1. Измените один байт в `nonce` при расшифровании. Что произойдёт?
2. Сколько бит у пароля из 12 символов алфавита в 62 знака (буквы и цифры) и сколько лет перебора при 10¹² попыток в секунду?
3. Замените `secrets.token_hex(16)` на `str(random.random())` и повторите сравнение. Что изменится по сути?

<details>
<summary>Ответы</summary>

1. `InvalidTag`: nonce входит в проверку тега, поэтому с другим nonce расшифровать нельзя. Nonce не секретен, но должен совпадать при шифровании и расшифровании и никогда не повторяться с тем же ключом.
2. `12 · log₂ 62 ≈ 71,5` бита и примерно 100 лет при 10¹² попыток в секунду. Длина и размер алфавита растят пространство поиска показательно, но реальные пароли подбирают по словарям, а не перебором, поэтому настоящая стойкость ниже.
3. По вызову нельзя заметить разницу, но токен из `random` предсказуем: зная состояние генератора, можно повторить последовательность (как в опыте с зерном). Токены доступа и сессий должны приходить из источника для криптографии, `secrets` или `os.urandom`.

</details>

## Итоги

- Защита данных — конфиденциальность, целостность, подлинность и неотказуемость; разные инструменты решают разные задачи.
- Кодирование обратимо кем угодно, хеш необратим, шифрование обратимо только с ключом.
- AEAD-режимы (AES-GCM) шифруют и проверяют целостность: изменение байта обнаруживается.
- Алгоритм считается известным, секретным остаётся только ключ (принцип Керкгоффса); свои алгоритмы не изобретают.
- Случайность для ключей и токенов берут из `secrets` или `os.urandom`, а не из `random`.

**Дальше:** как работают хеш-функции и коды аутентификации сообщений — в [модуле 02](../02-hashes-and-mac/basics.ru.md).

## Связанные материалы

- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Python: random](https://docs.python.org/3/library/random.html)
- [Python: base64](https://docs.python.org/3/library/base64.html)
