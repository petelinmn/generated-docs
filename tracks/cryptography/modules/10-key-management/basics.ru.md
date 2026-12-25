---
title: "Управление ключами: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 10-key-management
part: 3
tags: [security, cryptography, key-management, kms, hsm, envelope-encryption, key-rotation]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Управление ключами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [симметричное шифрование](../03-symmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Предыдущие модули дали алгоритмы: [шифрование](../03-symmetric-encryption/basics.ru.md), [подписи](../06-digital-signatures/basics.ru.md), [TLS](../09-tls/basics.ru.md). Их стойкость определяется тем, где лежат ключи и кто может их прочитать. К концу модуля читатель умеет:

- описать жизненный цикл ключа и выбрать место хранения;
- менять ключ без остановки сервиса;
- применять конвейерное (конвертное) шифрование с главным ключом и ключами данных;
- хранить идентификатор ключа рядом с данными.

## Модель: связка ключей в сейфе

Ключи — самый ценный и самый уязвимый элемент: алгоритм открыт, секрет — только ключ. **Жизненный цикл ключа** — создание, хранение, использование, ротация, уничтожение. **Ротация** (rotation) — замена ключа новым по расписанию или после утечки; старые данные остаются читаемыми, пока их не перешифруют. Чтобы ротация не требовала перешифровать терабайты, применяют **конвертное шифрование** (envelope encryption): данные шифруются ключом данных (**DEK**), а он хранится рядом, зашифрованный главным ключом (**KEK**); KEK живёт в **KMS** (key management service) или **HSM** (hardware security module) и не покидает его: приложение просит «заверни» и «разверни». Аналогия — ключи от комнат в общем сейфе: каждую комнату открывает свой ключ, а сейф открывается главным.

```mermaid
flowchart LR
  P["запись"] -->|DEK| C["шифротекст"]
  D["DEK"] -->|KEK| W["завёрнутый DEK"]
  K["KMS / HSM<br/>(KEK не выходит)"] --> W
  C --- R["хранилище: шифротекст + завёрнутый DEK + номер KEK"]
  W --- R
```

## Зачем это нужно

Вопрос «где лежит ключ и кто может его прочитать» важнее выбора между AES-128 и AES-256.

## Жизненный цикл

```mermaid
flowchart LR
    G["Generate"] --> S["Store"] --> U["Use"] --> R["Rotate"] --> D["Destroy"]
```

Ключи создают только криптографическим генератором, а из паролей — только [медленной функцией](../04-password-storage/overview.ru.md).

## Где хранить

| Место | Оценка |
|---|---|
| в коде или репозитории | никогда |
| файл рядом с данными | почти не защищает |
| переменная окружения | допустимо, но видна процессу и часто попадает в диагностику |
| хранилище секретов | хорошо: доступ по идентичности, журнал |
| KMS или HSM | лучше всего: ключ не покидает хранилище |

## Ротация

Новые данные шифруют новым ключом, старые остаются читаемыми, пока их не перешифруют.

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

## Идентификатор ключа

Чтобы знать, чем расшифровывать, рядом с шифротекстом хранят номер ключа и защищают его как дополнительные данные AEAD.

```python
import os
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

KEYS = {1: AESGCM.generate_key(256), 2: AESGCM.generate_key(256)}
CURRENT = 2

def seal(data, key_id=CURRENT):
    header, nonce = bytes([key_id]), os.urandom(12)
    return header + nonce + AESGCM(KEYS[key_id]).encrypt(nonce, data, header)

def unseal(blob):
    header, nonce, body = blob[:1], blob[1:13], blob[13:]
    return AESGCM(KEYS[header[0]]).decrypt(nonce, body, header)

records = [seal(b"before rotation", key_id=1), seal(b"after rotation")]
print([unseal(r) for r in records])
```

```text
[b'before rotation', b'after rotation']
```

## Ошибки новичка

- ❌ Ключ в `appsettings.json` в git → ✅ хранилище секретов; утёкший ключ заменить, а не только удалить из истории.
- ❌ Один ключ на всё → ✅ отдельный на каждое назначение и среду.
- ❌ Нет резервной копии главного ключа → ✅ план восстановления, проверенный на практике.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Словарь `KMS` заменяет внешнее хранилище ключей; закрытая часть реального хранилища недоступна коду приложения.

## Сценарий: конвертное шифрование и ротация главного ключа

Сервис шифрует каждую запись своим ключом данных (data encryption key, DEK), а DEK хранит рядом, зашифрованным главным ключом (key encryption key, KEK) из «хранилища ключей» — в примере это словарь, в реальности KMS или HSM. Выполняется ротация KEK: перезаворачиваются только короткие DEK, сами данные не трогаются. После ротации старый KEK удаляется, а затем уничтожается ключ одной записи.

`app.py`:

```python
import os
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

# Key-encryption keys (KEK) live in a "KMS"; data never meets them
KMS = {1: AESGCM.generate_key(256)}
CURRENT = 1

def wrap(dek, kek_id):
    nonce = os.urandom(12)
    return kek_id, nonce + AESGCM(KMS[kek_id]).encrypt(nonce, dek, bytes([kek_id]))

def unwrap(kek_id, wrapped):
    return AESGCM(KMS[kek_id]).decrypt(wrapped[:12], wrapped[12:], bytes([kek_id]))

def store(text):
    """Envelope encryption: a fresh data key per record."""
    dek = AESGCM.generate_key(256)
    nonce = os.urandom(12)
    body = nonce + AESGCM(dek).encrypt(nonce, text.encode(), None)
    return {"kek_id": CURRENT, "wrapped": wrap(dek, CURRENT)[1], "body": body}

def load(rec):
    dek = unwrap(rec["kek_id"], rec["wrapped"])
    return AESGCM(dek).decrypt(rec["body"][:12], rec["body"][12:], None).decode()

db = [store(f"record {i}") for i in range(3)]
print("read:", [load(r) for r in db])
print("data keys differ:", len({r["wrapped"] for r in db}) == 3)

def rotate_kek(db):
    """New KEK: only the small wrapped keys are rewrapped, bodies untouched."""
    global CURRENT
    new_id = max(KMS) + 1
    KMS[new_id] = AESGCM.generate_key(256)
    for r in db:
        dek = unwrap(r["kek_id"], r["wrapped"])
        r["kek_id"], r["wrapped"] = wrap(dek, new_id)
    CURRENT = new_id

bodies_before = [r["body"] for r in db]
sizes = [len(r["wrapped"]) for r in db]
rotate_kek(db)
print("rewrapped bytes per record:", sizes[0])
print("bodies unchanged:", bodies_before == [r["body"] for r in db])
print("now under KEK:", {r["kek_id"] for r in db})
print("read after rotation:", [load(r) for r in db])

# retire the old KEK: nothing needs it any more
del KMS[1]
print("still readable without old KEK:", [load(r) for r in db] == [f"record {i}" for i in range(3)])

# crypto-shredding: destroy one record's wrapped key
victim = db[0]
victim["wrapped"] = bytes(len(victim["wrapped"]))
try:
    load(victim)
except InvalidTag:
    print("shredded record: InvalidTag")
print("others still readable:", [load(r) for r in db[1:]])
```

```text
read: ['record 0', 'record 1', 'record 2']
data keys differ: True
rewrapped bytes per record: 60
bodies unchanged: True
now under KEK: {2}
read after rotation: ['record 0', 'record 1', 'record 2']
still readable without old KEK: True
shredded record: InvalidTag
others still readable: ['record 1', 'record 2']
```

### Разбор

- Каждая запись читается, у всех записей разные DEK (`True`): компрометация одного ключа данных раскрывает одну запись.
- Ротация KEK перезавернула по 60 байт на запись (12 байт nonce, 32 байта DEK, 16 байт тега), а тела записей не изменились (`bodies unchanged: True`). Ротация не зависит от объёма данных: миллионы записей — это миллионы коротких ключей, а не терабайты шифротекста.
- После ротации все записи ссылаются на KEK номер 2 и читаются как прежде.
- Старый KEK удалён из хранилища, записи по-прежнему читаются (`True`): они ссылаются только на новый. Если бы запись не успели перезавернуть, она осталась бы без ключа (`KeyError`), поэтому удаляют после проверки.
- Уничтоженный завёрнутый ключ делает запись нечитаемой (`InvalidTag`), остальные работают. Это **криптографическое удаление** (crypto-shredding): стереть запись из всех копий и резервных копий не нужно, достаточно уничтожить её ключ.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| шифрование полей БД и файлов | конвертное шифрование, KEK в KMS | один ключ для всего |
| учётные данные приложения | хранилище секретов с доступом по идентичности | файл в репозитории |
| смена ключа без простоя | идентификатор ключа в данных, `MultiFernet` | ключ зашит в код |
| «право на забвение», удаление из резервных копий | криптографическое удаление: ключ записи уничтожить | искать запись по всем копиям |
| ключи для подписи сертификатов | HSM, офлайн-корень ([модуль 08](../08-pki-and-certificates/overview.ru.md)) | ключ на сервере приложения |
| шифрование «на лету» в канале | [TLS](../09-tls/overview.ru.md) | ключи в самом приложении |

Сравнение с аналогами: Секрет в переменной окружения проще всего, но виден процессу и диагностике; хранилище секретов (облачное или собственное) добавляет доступ по идентичности и журнал; KMS и HSM дают самое сильное свойство — ключ не покидает хранилища, а шифрование выполняется им по запросу. Конвертная схема уменьшает объём обращений к KMS и позволяет менять KEK без перешифровки данных. Конвейеры доставки ([безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)) и пароли ([модуль 04](../04-password-storage/overview.ru.md)) подчиняются тем же правилам: секрет не лежит в коде.

## Попробуйте сами

1. Создайте 10 000 записей и выполните `rotate_kek`. Сколько байт будет перезавёрнуто и изменятся ли тела?
2. Удалите ключ (`del KMS[1]`) до `rotate_kek`. Что произойдёт при чтении?
3. Используйте один DEK для всех записей. Что станет невозможным?

<details>
<summary>Ответы</summary>

1. Около 600 КБ ключей (60 байт на запись), а тела останутся прежними: ротация зависит от числа записей, не от объёма данных.
2. Чтение завершится `KeyError`: записи ссылаются на KEK номер 1, которого нет в хранилище, и данные потеряны. Старый ключ удаляют только после перезавёртывания всех записей и проверки.
3. Криптографическое удаление одной записи: уничтожение общего DEK сделает нечитаемыми все записи, а раскрытие одного DEK откроет их все.

</details>

## Итоги

- Безопасность определяется хранением ключей: в коде и репозитории их быть не должно.
- Ключ проходит жизненный цикл: создание, хранение, использование, ротация, уничтожение.
- Конвертное шифрование: данные шифрует DEK, DEK защищает KEK в KMS или HSM.
- Номер ключа хранят рядом с данными, чтобы ротация не ломала чтение.
- Уничтожение ключа записи делает её нечитаемой — криптографическое удаление.

**Дальше:** какие ошибки допускают чаще всего и как они выглядят в коде — в [модуле 11](../11-attacks-and-pitfalls/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [cryptography: Fernet and MultiFernet](https://cryptography.io/en/latest/fernet/)
- [OWASP: Key Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Key_Management_Cheat_Sheet.html)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
