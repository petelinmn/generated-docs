---
title: "Симметричное шифрование: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Симметричное шифрование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**AES** — сеть подстановок и перестановок: 10, 12 или 14 раундов для ключа 128, 192, 256 бит. Современные процессоры выполняют раунды аппаратными инструкциями.

**GCM** шифрует в режиме счётчика (`блок i = AES(key, nonce ‖ i)` XOR открытый текст) и считает тег умножениями в поле `GF(2¹²⁸)` (GHASH). Поэтому длина шифротекста равна длине сообщения, а повтор nonce раскрывает и поток, и материал для подделки тега.

### Лимиты (NIST SP 800-38D)

| Ограничение | Значение |
|---|---|
| рекомендуемая длина nonce | 96 бит |
| размер одного сообщения | не более `2³⁹ − 256` бит (около 64 ГиБ) |
| число сообщений на ключ при случайном nonce | не более `2³²` |

## Справочник

| Класс | Ключ, байт | Nonce, байт | Особенность |
|---|---|---|---|
| `AESGCM` | 16, 24, 32 | 12 рекомендуется | стандартный выбор |
| `ChaCha20Poly1305` | 32 | 12 | быстрый без AES-инструкций |
| `AESGCMSIV` | 16, 24, 32 | 12 | повтор nonce раскрывает только равенство сообщений |
| `AESSIV` | 32, 48, 64 | нет обязательного | детерминированный режим |
| `AESCCM` | 16, 24, 32 | 7–13 | встраиваемые протоколы |
| `Fernet` | 32 (base64) | внутри токена | AES-128-CBC + HMAC-SHA256, отметка времени |

| Метод `Fernet` | Назначение |
|---|---|
| `encrypt`, `decrypt(token, ttl=None)` | `ttl` отвергает старые токены |
| `extract_timestamp(token)` | время создания |
| `MultiFernet([new, old])` | шифрует первым ключом, расшифровывает любым |
| `MultiFernet.rotate(token)` | перешифровать первым ключом |

```python
from cryptography.fernet import Fernet, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt(b"data")
ring = MultiFernet([new, old])
rotated = ring.rotate(token)
print(ring.decrypt(token), new.decrypt(rotated))
```

```text
b'data' b'data'
```

## Подвохи

### Длина не скрывается

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(128))
for answer in (b"yes", b"no"):
    print(len(box.encrypt(os.urandom(12), answer, None)))
```

```text
19
18
```

По длине видно ответ; при необходимости дополняйте сообщения до фиксированного размера.

### Детерминированный токен выдаёт повторы, случайный nonce — нет

```python
from cryptography.fernet import Fernet
from cryptography.hazmat.primitives.ciphers.aead import AESSIV

f = Fernet(Fernet.generate_key())
print(f.encrypt(b"x") == f.encrypt(b"x"))
siv = AESSIV(AESSIV.generate_key(256))
print(siv.encrypt(b"x", None) == siv.encrypt(b"x", None))
```

```text
False
True
```

### Токен Fernet не скрывает время создания

```python
from cryptography.fernet import Fernet

f = Fernet(Fernet.generate_key())
token = f.encrypt_at_time(b"x", current_time=1_700_000_000)
print(f.extract_timestamp(token))
```

```text
1700000000
```

Отметка записана в токене открыто; `extract_timestamp` дополнительно проверяет подпись тем же ключом.

### Неверный размер ключа

```python
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

try:
    AESGCM(b"my password")
except ValueError:
    print("ValueError")
```

```text
ValueError
```

Пароль подходящей длины прошёл бы без ошибки, оставаясь слабым ключом.

## Компромиссы и альтернативы

- **AES-GCM или ChaCha20-Poly1305:** первый быстрее с аппаратной поддержкой, второй — без неё и проще реализуется без утечек по времени.
- **GCM-SIV:** терпимее к повтору nonce ценой двух проходов по данным.
- **Конвертное шифрование:** данные шифруются случайным ключом данных, а он — ключом из KMS.
- **Потоковые данные:** большие файлы делят на фрагменты с собственными nonce и номерами, чтобы нельзя было переставить или отрезать части.

## Вопросы с собеседований

**1. Должен ли nonce быть секретным?**

<details><summary>Ответ</summary>

Нет, но он должен не повторяться с тем же ключом.

</details>

**2. Что произойдёт при повторе nonce в GCM?**

<details><summary>Ответ</summary>

Раскрывается XOR сообщений и появляется возможность подделывать теги.

</details>

**3. Чем плох ECB?**

<details><summary>Ответ</summary>

Одинаковые блоки дают одинаковый шифротекст.

</details>

**4. Что такое AEAD?**

<details><summary>Ответ</summary>

Шифрование с проверкой подлинности и связанными данными.

</details>

**5. Зачем AAD?**

<details><summary>Ответ</summary>

Привязать шифротекст к контексту без шифрования этого контекста.

</details>

**6. Сколько случайных nonce безопасно использовать с одним ключом GCM?**

<details><summary>Ответ</summary>

Не более `2³²` сообщений.

</details>

**7. Скрывает ли шифрование длину сообщения?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Из чего состоит `Fernet`?**

<details><summary>Ответ</summary>

AES-128 в режиме CBC и HMAC-SHA256, с отметкой времени в токене.

</details>

**9. Как сменить ключ, не перешифровывая всё сразу?**

<details><summary>Ответ</summary>

Хранить идентификатор ключа в записи: новые записи шифровать новым, старые читать старым и перешифровывать постепенно.

</details>

**10. Можно ли искать по зашифрованному полю?**

<details><summary>Ответ</summary>

Со случайным шифрованием нет. Детерминированное позволяет искать на равенство, но раскрывает повторы; другой вариант — отдельный HMAC-индекс.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| по умолчанию | `AESGCM`, 256 бит, `os.urandom(12)` |
| минимум решений | `Fernet` |
| риск повтора nonce | `AESGCMSIV` |
| смена ключей | идентификатор ключа или `MultiFernet` |

## Связанные материалы

- [Безопасность SQL Server](../../../mssql/modules/13-security/overview.ru.md)
- [Безопасность Kafka](../../../kafka/modules/11-security/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [cryptography: Authenticated encryption](https://cryptography.io/en/latest/hazmat/primitives/aead/)
- [cryptography: Fernet](https://cryptography.io/en/latest/fernet/)
- [RFC 8439: ChaCha20 and Poly1305](https://www.rfc-editor.org/rfc/rfc8439)
- [RFC 8452: AES-GCM-SIV](https://www.rfc-editor.org/rfc/rfc8452)
