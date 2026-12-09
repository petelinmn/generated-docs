---
title: "Хранение паролей: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 04-password-storage
part: 1
tags: [security, cryptography, password-hashing, argon2, scrypt, pbkdf2, hkdf]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Хранение паролей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Медленная функция увеличивает цену одной догадки. Итерации (PBKDF2) нагружают только вычисления, а такие операции дёшево распараллеливаются на GPU и ASIC. **Функции с затратами памяти** (scrypt, Argon2) требуют ещё и много памяти на каждую догадку, что резко ограничивает параллелизм.

Argon2 имеет три варианта: **Argon2d** обращается к памяти в зависимости от пароля (стоек к GPU, уязвим к побочным каналам), **Argon2i** — независимо, **Argon2id** совмещает оба подхода.

Память scrypt примерно равна `128 · r · N` байт:

```python
for n_log2, r in ((14, 8), (17, 8), (20, 8)):
    print(f"N=2^{n_log2}: {128 * r * 2**n_log2 // 2**20} MiB")
```

```text
N=2^14: 16 MiB
N=2^17: 128 MiB
N=2^20: 1024 MiB
```

## Справочник

### Рекомендации RFC 9106 для Argon2id

| Вариант | Проходы | Параллелизм | Память | Соль, тег |
|---|---|---|---|---|
| первый | 1 | 4 | 2 ГиБ | 128 бит, 256 бит |
| второй (мало памяти) | 3 | 4 | 64 МиБ | 128 бит, 256 бит |

Минимумы OWASP ниже и рассчитаны на серверы с большим числом входов.

### Функции вывода ключа

| Функция | Вход | Где |
|---|---|---|
| `Argon2id` | пароль | `cryptography.hazmat.primitives.kdf.argon2` |
| `hashlib.scrypt` | пароль | стандартная библиотека |
| `hashlib.pbkdf2_hmac` | пароль | стандартная библиотека |
| `HKDF`, `HKDFExpand` | случайный секрет | `cryptography...kdf.hkdf` |

| Метод `Argon2id` | Назначение |
|---|---|
| `derive` | получить сырые байты |
| `verify` | проверить сырые байты |
| `derive_phc_encoded` | строка с алгоритмом, параметрами и солью |
| `verify_phc_encoded` | проверить по такой строке (метод класса) |

Из пароля можно получить и ключ шифрования: медленная функция с сохранённой солью, а результат — ключ для [AEAD](../03-symmetric-encryption/overview.ru.md).

## Подвохи

### `hashlib.scrypt` по умолчанию ограничен по памяти

```python
import hashlib

try:
    hashlib.scrypt(b"pw", salt=b"0" * 16, n=2**17, r=8, p=1)
except ValueError:
    print("ValueError: memory limit")
```

```text
ValueError: memory limit
```

Рекомендуемым параметрам нужен `maxmem` больше значения по умолчанию.

### Длинный пароль и его хеш дают одно и то же в PBKDF2

```python
import hashlib

password = b"a" * 100
short = hashlib.sha256(password).digest()
print(hashlib.pbkdf2_hmac("sha256", password, b"salt", 1000)
      == hashlib.pbkdf2_hmac("sha256", short, b"salt", 1000))
```

```text
True
```

HMAC заменяет ключ длиннее блока (64 байта) его хешем. На практике это не ослабляет случайные пароли, но удивляет.

### Один пароль — разные байты

```python
import unicodedata

a, b = "café", "café"
print(a.encode() == b.encode())
print(unicodedata.normalize("NFC", a).encode() == unicodedata.normalize("NFC", b).encode())
```

```text
False
True
```

Нормализуйте перед хешированием, иначе вход с другого устройства не пройдёт.

### `verify_phc_encoded` ничего не возвращает

```python
import os
from cryptography.hazmat.primitives.kdf.argon2 import Argon2id

record = Argon2id(salt=os.urandom(16), length=32, iterations=1,
                  lanes=1, memory_cost=8192).derive_phc_encoded(b"pw")
print(Argon2id.verify_phc_encoded(b"pw", record))
```

```text
None
```

`if verify(...)` всегда ложно. Успех — отсутствие исключения.

## Компромиссы и альтернативы

- **Стоимость против доступности:** дорогие параметры защищают базу, но облегчают отказ в обслуживании потоком входов.
- **Argon2id или PBKDF2:** первый лучше против спецоборудования, второй нужен там, где требуется FIPS.
- **Свои пароли или без паролей:** вход через провайдера или passkeys убирает базу паролей совсем.

## Вопросы с собеседований

**1. Зачем соль, если она не секретна?**

<details><summary>Ответ</summary>

Чтобы одинаковые пароли давали разные хеши и нельзя было использовать заранее посчитанные таблицы.

</details>

**2. Почему не SHA-256?**

<details><summary>Ответ</summary>

Он быстрый, перебор дешёв.

</details>

**3. Что такое перец?**

<details><summary>Ответ</summary>

Общий секрет, хранящийся отдельно от базы.

</details>

**4. Как повысить стоимость хешей, не зная паролей?**

<details><summary>Ответ</summary>

Перехешировать при следующем входе; для неактивных — обернуть старый хеш новой функцией.

</details>

**5. Чем HKDF отличается от PBKDF2?**

<details><summary>Ответ</summary>

HKDF быстрый и рассчитан на случайный секрет; PBKDF2 намеренно медленный.

</details>

**6. Какое ограничение у bcrypt?**

<details><summary>Ответ</summary>

Пароль не длиннее 72 байт.

</details>

**7. Нужно ли менять пароли каждые три месяца?**

<details><summary>Ответ</summary>

Нет: NIST запрещает требовать периодическую смену без признаков компрометации.

</details>

**8. Чем Argon2id лучше Argon2d и Argon2i?**

<details><summary>Ответ</summary>

Сочетает стойкость к перебору на GPU и защиту от части побочных каналов.

</details>

**9. Защитит ли медленный хеш пароль `123456`?**

<details><summary>Ответ</summary>

Нет: он в первых строках любого словаря. Нужен список запрещённых.

</details>

**10. Почему сравнивать нужно за постоянное время?**

<details><summary>Ответ</summary>

Чтобы время ответа не подсказывало, сколько байт совпало.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| хранить пароль | `Argon2id.derive_phc_encoded` |
| без сторонних библиотек | `hashlib.scrypt` с `maxmem` |
| FIPS | PBKDF2, 600 000 итераций |
| ключи из секрета | `HKDF` с разными `info` |

## Связанные материалы

- [Безопасность приложений на JavaScript](../../../javascript/modules/20-security/overview.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 9106: Argon2](https://www.rfc-editor.org/rfc/rfc9106)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [cryptography: Key derivation functions](https://cryptography.io/en/latest/hazmat/primitives/key-derivation-functions/)
- [NIST SP 800-63B-4](https://pages.nist.gov/800-63-4/sp800-63b.html)
