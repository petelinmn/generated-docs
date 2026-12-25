---
title: "Хранение паролей: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Хранение паролей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хеш-функции](../02-hashes-and-mac/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 02](../02-hashes-and-mac/basics.ru.md) показал, что SHA-256 быстр и потому сам по себе плох для паролей. Здесь разбирается хранение паролей: соль, медленные функции и обновление параметров. К концу модуля читатель умеет:

- объяснить, почему пароль нельзя хранить ни открытым, ни зашифрованным, ни быстрым хешем;
- хранить пароль с солью через scrypt, PBKDF2 или Argon2id;
- проверять пароль за постоянное время;
- обновлять параметры стоимости при входе пользователя.

## Модель: замок, который долго открывается

Базы данных утекают, поэтому система должна хранить не пароль, а то, по чему его можно проверить, но нельзя восстановить. **Соль** (salt) — случайная строка, уникальная для каждого пароля и хранящаяся рядом с хешем; она делает одинаковые пароли непохожими и убивает готовые таблицы. **Функция вывода ключа** (key derivation function, KDF) для паролей намеренно медленная и (у scrypt и Argon2id) требует много памяти: одна проверка стоит владельцу доли секунды, а атакующему, который перебирает миллиарды догадок, — непомерно. Аналогия — замок, который открывается долго: для хозяина это секунда, для взломщика с миллионом ключей — годы. Пароль не шифруют: шифрование обратимо, а восстанавливать пароль не нужно, его нужно только проверять.

```mermaid
flowchart LR
  P["пароль"] --> K["scrypt / Argon2id"]
  S["соль"] --> K
  C["параметры стоимости"] --> K
  K --> R["запись: алгоритм$параметры$соль$хеш"]
```

## Зачем это нужно

Базы данных утекают. Если пароли лежат открыто, расшифровываются ключом с того же сервера или хешированы быстрой функцией, атакующий получит их почти сразу.

## Соль

Без соли одинаковые пароли дают одинаковые хеши, и один перебор вскрывает всех.

```python
import hashlib
import os

print(hashlib.sha256(b"qwerty").digest() == hashlib.sha256(b"qwerty").digest())
print(hashlib.sha256(os.urandom(16) + b"qwerty").digest() == hashlib.sha256(os.urandom(16) + b"qwerty").digest())
```

```text
True
False
```

Соль решает проблему повторов, но не скорости: поэтому нужна медленная функция.

## scrypt и PBKDF2 из стандартной библиотеки

```python
import hashlib
import hmac
import os

def hash_password(password):
    salt = os.urandom(16)
    digest = hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)
    return salt, digest

def check(password, salt, digest):
    candidate = hashlib.scrypt(password.encode(), salt=salt, n=2**17, r=8, p=1, maxmem=2**28, dklen=32)
    return hmac.compare_digest(candidate, digest)

salt, digest = hash_password("correct horse")
print(check("correct horse", salt, digest), check("wrong", salt, digest))
```

```text
True False
```

```python
import hashlib
import os

salt = os.urandom(16)
key = hashlib.pbkdf2_hmac("sha256", b"correct horse", salt, 600_000)
print(len(key))
```

```text
32
```

## Argon2id

Победитель конкурса Password Hashing Competition и первый выбор сегодня. В `cryptography` результат кодируется строкой, в которой уже есть алгоритм, параметры и соль:

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

record = Argon2id(salt=os.urandom(16), length=32, iterations=2,
                  lanes=1, memory_cost=19456).derive_phc_encoded(b"pw")
print(record.startswith("$argon2id$v=19$m=19456,t=2,p=1$"), record.count("$"))
```

```text
True 5
```

`memory_cost` задаётся в КиБ.

## Ошибки новичка

- ❌ Хранить пароли шифрованными → ✅ их не нужно восстанавливать, только проверять.
- ❌ Одна соль на всех → ✅ новая на каждый пароль.
- ❌ Присылать пользователю его старый пароль → ✅ только ссылку сброса.

## Подготовка к сценарию

Нужен Python 3.12 или новее с OpenSSL, в котором есть `hashlib.scrypt`; библиотек устанавливать не нужно. Запуск: `python app.py`. Параметр `n=2**14` взят для скорости примера; о рекомендуемых значениях — в продвинутой теории.

## Сценарий: утечка базы пользователей

В базе три пользователя; у `ann` и `bob` один и тот же пароль. Сначала пароли хранятся как обычный SHA-256, затем — как соленый scrypt с параметрами в самой записи. Атакующий, укравший базу, перебирает словарь из пяти популярных паролей. Дополнительно измеряется цена медленной функции и показано обновление параметров при входе.

`app.py`:

```python
import hashlib
import hmac
import os
import time

COMMON = ["123456", "qwerty", "letmein", "password", "dragon"]
users = {"ann": "qwerty", "bob": "qwerty", "eve": "dragon"}

# 1. Unsalted fast hash: one table cracks everyone
leak = {u: hashlib.sha256(p.encode()).hexdigest() for u, p in users.items()}
table = {hashlib.sha256(p.encode()).hexdigest(): p for p in COMMON}
print("unsalted leak cracked with", len(COMMON), "hashes:",
      {u: table.get(h) for u, h in leak.items()})
print("ann and bob share a hash:", leak["ann"] == leak["bob"])

# 2. Salted scrypt with parameters stored in the record
def scrypt(password, salt, n):
    return hashlib.scrypt(password.encode(), salt=salt, n=n, r=8, p=1,
                          maxmem=2**28, dklen=32)

def register(password, n=2**14):
    salt = os.urandom(16)
    return f"scrypt${n}${salt.hex()}${scrypt(password, salt, n).hex()}"

def login(password, record):
    _, n, salt, digest = record.split("$")
    cand = scrypt(password, bytes.fromhex(salt), int(n))
    return hmac.compare_digest(cand, bytes.fromhex(digest))

def needs_rehash(record, n=2**15):
    return int(record.split("$")[1]) < n

db = {u: register(p) for u, p in users.items()}
print("ann and bob records differ:", db["ann"] != db["bob"])
print("login ok / wrong:", login("qwerty", db["ann"]), login("dragon", db["ann"]))
print("record format:", db["ann"].split("$")[0], db["ann"].split("$")[1], "...")

# attacker must redo the work for every salt
tries = len(users) * len(COMMON)
print("salted attack needs up to", tries, "slow hashes instead of", len(COMMON))

# 3. Cost: fast vs slow hash
t = time.perf_counter()
for _ in range(2000):
    hashlib.sha256(b"qwerty").digest()
fast = (time.perf_counter() - t) / 2000
t = time.perf_counter()
for _ in range(5):
    scrypt("qwerty", bytes(16), 2**14)
slow = (time.perf_counter() - t) / 5
print("scrypt at least 1000x slower than sha256:", slow / fast > 1000)

# 4. Upgrade cost on login
rec = db["ann"]
print("needs rehash at n=2**15:", needs_rehash(rec))
if login("qwerty", rec):
    rec = register("qwerty", 2**15)
print("after upgrade:", needs_rehash(rec), login("qwerty", rec))
```

```text
unsalted leak cracked with 5 hashes: {'ann': 'qwerty', 'bob': 'qwerty', 'eve': 'dragon'}
ann and bob share a hash: True
ann and bob records differ: True
login ok / wrong: True False
record format: scrypt 16384 ...
salted attack needs up to 15 slow hashes instead of 5
scrypt at least 1000x slower than sha256: True
needs rehash at n=2**15: True
after upgrade: False True
```

### Разбор

- Без соли хеши `ann` и `bob` совпадают (`True`), по ним сразу видно, что пароль один. Таблица из 5 хешей вскрыла всех троих: `qwerty`, `qwerty`, `dragon`.
- С солью записи `ann` и `bob` различаются, хотя пароль один. Запись хранит алгоритм, параметр стоимости `n` и соль (`scrypt$16384$…`), поэтому проверять можно и после смены параметров.
- Атака теперь требует до 15 медленных хешей (3 пользователя × 5 слов) вместо 5 быстрых: таблицу на всех построить нельзя, работа повторяется для каждой соли.
- scrypt в тысячи раз медленнее SHA-256 (`True` для порога 1000): владельцу сервиса это стоит доли секунды на вход, а атакующему умножает цену каждой догадки.
- При входе запись со старым `n` обновляется: `needs rehash` → `True`, после перехода на `2**15` — `False`, пароль по-прежнему подходит. Обновить можно только в момент входа, пока открытый пароль известен.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| хранение паролей пользователей | Argon2id, scrypt | SHA-256, MD5: слишком быстрые |
| нужна совместимость со стандартами (FIPS) | PBKDF2-HMAC-SHA256 с большим числом итераций | один проход хеша |
| получить ключ шифрования из пароля | та же KDF, сохранить соль ([модуль 03](../03-symmetric-encryption/basics.ru.md)) | пароль как ключ |
| хранение токенов и ключей API | быстрый хеш (SHA-256): значение случайное и длинное | медленная KDF: нагрузка без пользы |
| вход без паролей | passkeys, OAuth ([идентификация](../../../identity/overview.ru.md)) | свои схемы паролей |
| проверка записи | `hmac.compare_digest` | `==`: утечка по времени |

Сравнение с аналогами: Argon2id — первый выбор для новых систем (устойчив и к перебору на GPU за счёт памяти), scrypt — зрелая альтернатива в стандартной библиотеке, PBKDF2 — самая совместимая, но слабее против GPU, bcrypt — давний вариант с ограничением длины пароля. Параметры подбирают по рекомендациям OWASP и измеряют на своём оборудовании. Дополнительно пароли защищают от подбора ограничением попыток и многофакторной аутентификацией ([безопасность приложений](../../../application-security/overview.ru.md)), а ключ шифрования, полученный из пароля, живёт по тем же правилам ([управление ключами](../10-key-management/overview.ru.md)).

## Попробуйте сами

1. Замените соль на постоянную `bytes(16)` в `register`. Что станет с записями `ann` и `bob`?
2. Поднимите `n` с `2**14` до `2**15`. Как изменятся время и память одной проверки?
3. Увеличьте словарь `COMMON` до 1000 слов. Сколько хешей потребуется для атаки при соли и без неё?

<details>
<summary>Ответы</summary>

1. Записи снова совпадут: `ann and bob records differ: False`. Постоянная соль возвращает проблему повторов и позволяет построить одну таблицу на всех.
2. Время и память вырастут примерно вдвое: память scrypt пропорциональна `128·n·r` байт (16 МиБ при `2**14`, 32 МиБ при `2**15`). Удвоение `n` — простой способ повысить стоимость.
3. Без соли — до 1000 хешей на всех пользователей; с солью — до 3000 (3 пользователя × 1000), и каждый хеш медленный. С ростом числа пользователей разница увеличивается.

</details>

## Итоги

- Пароль не хранят ни открытым, ни зашифрованным: хранят проверочную запись.
- Соль уникальна для каждого пароля; она убивает общие таблицы и совпадения хешей.
- KDF для паролей (Argon2id, scrypt, PBKDF2) намеренно медленные; обычный SHA-256 для этого не годится.
- В запись входят алгоритм, параметры и соль; проверка — за постоянное время.
- Параметры повышают при входе пользователя, пока пароль известен.

**Дальше:** как зашифровать данные для того, с кем нет общего секрета, — асимметричное шифрование в [модуле 05](../05-asymmetric-encryption/basics.ru.md).

## Связанные материалы

- [Безопасность в system design](../../../system-design/modules/15-security-architecture/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [Python: hashlib.scrypt](https://docs.python.org/3/library/hashlib.html#hashlib.scrypt)
- [cryptography: Key derivation functions](https://cryptography.io/en/latest/hazmat/primitives/key-derivation-functions/)
