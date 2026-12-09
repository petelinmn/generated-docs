---
title: "Управление ключами: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Управление ключами: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Облачный KMS обычно не отдаёт KEK: приложение посылает обёрнутый DEK и получает открытый, после проверки прав. DEK кэшируют на короткое время, чтобы не упираться в задержки и квоты.

AES Key Wrap (RFC 3394) — детерминированный алгоритм для оборачивания ключей со встроенной проверкой целостности: результат на 8 байт длиннее ключа.

## Справочник

Состояния ключа по NIST SP 800-57:

| Состояние | Шифровать, подписывать | Расшифровывать, проверять |
|---|---|---|
| pre-activation | нет | нет |
| active | да | да |
| suspended | нет | зависит от причины приостановки |
| deactivated | нет | да, для старых данных |
| compromised | нет | только в контролируемых условиях |
| destroyed | нет | нет |

| Что ограничивает срок жизни ключа | Пример |
|---|---|
| объём зашифрованного | для GCM со случайными nonce — не больше 2³² сообщений на ключ |
| время использования | чем дольше, тем выше шанс утечки |
| число людей с доступом | уход сотрудника — повод для ротации |
| требования стандартов | аудит, отраслевые правила |

Требования к криптографическим модулям задаёт FIPS 140-3.

## Подвохи

### Порядок ключей в `MultiFernet`

```python
from cryptography.fernet import Fernet, InvalidToken, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
wrong = MultiFernet([old, new])            # new key added at the end
token = wrong.encrypt(b"x")
try:
    new.decrypt(token)
except InvalidToken:
    print("still encrypting with the old key")
```

```text
still encrypting with the old key
```

Шифрует всегда первый ключ списка.

### Ротация Fernet сохраняет время

```python
from cryptography.fernet import Fernet, MultiFernet

old, new = Fernet(Fernet.generate_key()), Fernet(Fernet.generate_key())
token = old.encrypt_at_time(b"x", current_time=1000)
rotated = MultiFernet([new, old]).rotate(token)
print(new.extract_timestamp(rotated))
```

```text
1000
```

Перешифрование не продлевает жизнь токена с `ttl`.

### Чужой KEK обнаруживается

```python
import os
from cryptography.hazmat.primitives.keywrap import InvalidUnwrap, aes_key_unwrap, aes_key_wrap

wrapped = aes_key_wrap(os.urandom(32), os.urandom(32))
try:
    aes_key_unwrap(os.urandom(32), wrapped)
except InvalidUnwrap:
    print("InvalidUnwrap")
```

```text
InvalidUnwrap
```

### Затереть секрет в Python трудно

```python
secret = bytearray(b"hunter2-key")
copy = bytes(secret)                       # an immutable copy appears easily
for i in range(len(secret)):
    secret[i] = 0
print(secret == bytearray(11), copy)
```

```text
True b'hunter2-key'
```

Копии в неизменяемых объектах, свопе и дампах остаются. Надёжнее не допускать ключ в процесс — использовать KMS.

## Компромиссы и альтернативы

- **KMS или локальные ключи:** KMS даёт контроль и журнал ценой задержки, стоимости и зависимости.
- **Ключ на объект или на таблицу:** мельче — меньше ущерб и возможно стирание, но сложнее учёт.
- **Ключи провайдера или свои (BYOK):** свои дают контроль и ответственность за их сохранность.

## Вопросы с собеседований

**1. Что такое конвертное шифрование?**

<details><summary>Ответ</summary>

Данные шифруются DEK, а DEK — KEK из KMS.

</details>

**2. Нужно ли перешифровывать все данные при ротации KEK?**

<details><summary>Ответ</summary>

Нет, достаточно перезавернуть DEK.

</details>

**3. Ключ попал в git и удалён следующим коммитом. Достаточно?**

<details><summary>Ответ</summary>

Нет: он в истории и клонах. Ключ нужно заменить.

</details>

**4. Чем HSM отличается от хранилища секретов?**

<details><summary>Ответ</summary>

Хранилище отдаёт секрет приложению, HSM выполняет операции, не отдавая ключ.

</details>

**5. Как приложению получить доступ к KMS без секрета?**

<details><summary>Ответ</summary>

Идентичностью платформы: managed identity, IAM-роль, workload identity.

</details>

**6. Что такое стирание ключом?**

<details><summary>Ответ</summary>

Удаление ключа вместо удаления всех копий данных.

</details>

**7. Зачем идентификатор ключа в шифротексте?**

<details><summary>Ответ</summary>

Чтобы расшифровать после ротации без перебора.

</details>

**8. Как часто менять ключи?**

<details><summary>Ответ</summary>

По объёму, сроку и событиям; конкретный период задают политика и стандарты, а процедура должна быть автоматизирована.

</details>

**9. Почему ключи шифрования и подписи разные?**

<details><summary>Ответ</summary>

Разные сроки, права и последствия компрометации.

</details>

**10. Что будет при потере KEK?**

<details><summary>Ответ</summary>

Все обёрнутые им DEK и данные станут недоступны.

</details>

## Шпаргалка

| Нужно | Сделать |
|---|---|
| шифровать много объектов | DEK на объект, KEK в KMS |
| ротация | идентификатор ключа и список версий |
| удалить пользователя из копий | ключ на пользователя |
| утечка | новый ключ, перешифрование, разбор журнала |

## Связанные материалы

- [Безопасность в облаке](../../../cloud/modules/14-security/overview.ru.md)
- [Разделение секрета](../13-protocols/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [NIST SP 800-57 Part 1 Rev. 5](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [RFC 3394: AES Key Wrap](https://www.rfc-editor.org/rfc/rfc3394)
- [FIPS 140-3](https://csrc.nist.gov/pubs/fips/140-3/final)
