---
title: "Цифровые подписи: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Цифровые подписи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 05](../05-asymmetric-encryption/basics.ru.md) шифровал данные открытым ключом. Подпись использует пару ключей наоборот: создаёт её владелец закрытого ключа, а проверить может любой. К концу модуля читатель умеет:

- подписывать данные и проверять подпись Ed25519;
- объяснить, что подпись гарантирует и чего не гарантирует;
- отличать подпись от MAC и выбирать между ними;
- защищаться от подмены и отката при проверке обновлений.

## Модель: личная печать

**Цифровая подпись** (digital signature) — значение, которое вычисляется из данных и закрытого ключа и проверяется открытым ключом. Аналогия — личная печать нотариуса: поставить её может только владелец, а узнать её может любой, у кого есть образец. Подпись связана с содержимым: изменение хоть одного бита делает её недействительной. Из этого следуют три свойства: **подлинность** (подписал владелец ключа), **целостность** (данные не менялись) и **неотказуемость** (владельцу трудно отрицать авторство, ведь другие подписать не могли). В отличие от HMAC из [модуля 02](../02-hashes-and-mac/basics.ru.md), проверяющему не нужен секрет, поэтому он не может и подделать подпись. **Ed25519** — современная схема с короткими ключами и подписью в 64 байта.

```mermaid
flowchart LR
  D["данные"] --> S["подпись<br/>(закрытый ключ)"] --> G["подпись 64 байта"]
  D --> V["проверка<br/>(открытый ключ)"]
  G --> V
  V --> R["верно / неверно"]
```

## Зачем это нужно

Вы скачали обновление. Хеш рядом с файлом не поможет: кто подменил файл, подменит и хеш. Подпись проверяется открытым ключом издателя, который у вас уже есть, и без закрытого ключа её не создать.

## Подпись и проверка

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
trusted = publisher.public_key()

def is_authentic(public_key, data, signature):
    try:
        public_key.verify(signature, data)
        return True
    except InvalidSignature:
        return False

data = b"installer bytes"
signature = publisher.sign(data)
forger = ed25519.Ed25519PrivateKey.generate()
print(is_authentic(trusted, data, signature))
print(is_authentic(trusted, data + b"!", signature))
print(is_authentic(trusted, data, forger.sign(data)))
```

```text
True
False
False
```

## Что подпись гарантирует и чего нет

| Гарантирует | Не гарантирует |
|---|---|
| подписал владелец закрытого ключа | что владелец тот, за кого себя выдаёт |
| данные не менялись | секретность данных |
| подписавшему труднее отрицать авторство | что сообщение свежее, а не повторено |

## Подпись или MAC

| | HMAC | Подпись |
|---|---|---|
| Ключи | один общий | пара |
| Кто может создать | любой, кто проверяет | только владелец закрытого ключа |
| Размер для SHA-256 / Ed25519 | 32 байта | 64 байта |
| Скорость | быстрее | медленнее |

## Ошибки новичка

- ❌ Брать открытый ключ из того же архива, что и подпись → ✅ доверенный ключ получают заранее.
- ❌ Проверять подпись после использования данных → ✅ сначала проверка.
- ❌ Ловить исключение и продолжать → ✅ отказ при любой ошибке проверки.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Ключ издателя создаётся в самом скрипте; в реальности закрытый ключ лежит у издателя, а клиент получает только открытый.

## Сценарий: подписанное обновление приложения

Издатель выпускает обновление вместе с манифестом (версия и SHA-256 файла) и подписывает манифест ключом Ed25519. Клиент хранит открытый ключ издателя заранее и принимает обновление, только если подпись верна, файл совпадает с манифестом и версия новее установленной. Проверяются подмена файла, правка манифеста, чужая подпись и откат на старый выпуск.

`app.py`:

```python
import hashlib
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

publisher = ed25519.Ed25519PrivateKey.generate()
TRUSTED = publisher.public_key()  # shipped inside the installed client

def publish(version, payload):
    manifest = json.dumps({"version": version,
                           "sha256": hashlib.sha256(payload).hexdigest()},
                          sort_keys=True).encode()
    return manifest, publisher.sign(manifest)

def accept(manifest, signature, payload, installed_version):
    try:
        TRUSTED.verify(signature, manifest)
    except InvalidSignature:
        return "reject: bad signature"
    meta = json.loads(manifest)
    if hashlib.sha256(payload).hexdigest() != meta["sha256"]:
        return "reject: payload does not match manifest"
    if meta["version"] <= installed_version:
        return "reject: not newer than installed"
    return f"accept {meta['version']}"

v2 = b"app v2 bytes"
v3 = b"app v3 bytes"
m2, s2 = publish(2, v2)
m3, s3 = publish(3, v3)

print("signature size:", len(s3), "bytes")
print("deterministic:", publisher.sign(m3) == s3)
print("genuine v3:", accept(m3, s3, v3, 2))
print("swapped payload:", accept(m3, s3, b"evil bytes", 2))

# attacker edits the manifest to point at an evil payload
evil = b"evil bytes"
m_evil = json.dumps({"version": 3, "sha256": hashlib.sha256(evil).hexdigest()},
                    sort_keys=True).encode()
print("edited manifest, old signature:", accept(m_evil, s3, evil, 2))

# forged signature from a different key
forger = ed25519.Ed25519PrivateKey.generate()
print("forged signature:", accept(m_evil, forger.sign(m_evil), evil, 2))

# rollback: an old but genuinely signed release
print("old signed v2 on a v3 client:", accept(m2, s2, v2, 3))
```

```text
signature size: 64 bytes
deterministic: True
genuine v3: accept 3
swapped payload: reject: payload does not match manifest
edited manifest, old signature: reject: bad signature
forged signature: reject: bad signature
old signed v2 on a v3 client: reject: not newer than installed
```

### Разбор

- Подпись Ed25519 занимает 64 байта и детерминирована: повторное подписание того же манифеста даёт тот же результат (`True`). Для подписи не нужен случайный nonce, как у некоторых других схем.
- Настоящий выпуск принят: `accept 3`.
- Подмена файла при исходном манифесте отвергается проверкой хеша: подпись защищает манифест, а манифест через SHA-256 связан с файлом ([модуль 02](../02-hashes-and-mac/basics.ru.md)).
- Правка манифеста со старой подписью и подпись другим ключом дают `bad signature`: без закрытого ключа издателя подделать подпись нельзя, даже зная открытый.
- Выпуск версии 2 подписан по-настоящему, но клиент версии 3 его отвергает: подпись не говорит о свежести, поэтому версию (или срок действия) включают в подписываемые данные и проверяют отдельно.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| проверить обновление, пакет, образ | подпись издателя, ключ заранее у клиента | хеш рядом с файлом |
| подписать вебхук между двумя своими сервисами | HMAC ([модуль 02](../02-hashes-and-mac/basics.ru.md)): быстрее, общий секрет | подпись: избыточно |
| проверять третьими лицами, кто что подписал | цифровая подпись | HMAC: проверяющий мог бы подделать |
| сертификаты и цепочки доверия | подписи центров сертификации ([модуль 08](../08-pki-and-certificates/overview.ru.md)) | самоподписанные без проверки |
| защита от старой версии | версия или срок внутри подписанных данных | подпись без метаданных |
| тайна содержимого | шифрование ([модуль 03](../03-symmetric-encryption/basics.ru.md)) | подпись: данные остаются открытыми |

Сравнение с аналогами: HMAC и подпись защищают целостность, но у HMAC проверяющий и подписывающий владеют одним секретом, а у подписи — нет; зато подпись медленнее и длиннее. Ed25519 проще и безопаснее в использовании, чем RSA-подпись, где нужны выбор дополнения и размера ключа ([модуль 05](../05-asymmetric-encryption/basics.ru.md)). В конвейерах поставки подписи артефактов проверяют перед запуском ([безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)); цепочки подписей лежат в основе [PKI](../08-pki-and-certificates/overview.ru.md) и [TLS](../09-tls/overview.ru.md).

## Попробуйте сами

1. Уберите из `accept` проверку версии. Что произойдёт с подписанным выпуском версии 2 на клиенте версии 3?
2. Измените один байт в подписи `s3`. Какой результат даст `accept`?
3. Пусть клиент берёт открытый ключ из того же скачанного пакета, что и подпись. Что может сделать злоумышленник?

<details>
<summary>Ответы</summary>

1. Будет `accept 2`: подпись настоящая, откат на уязвимую версию пройдёт. Подпись удостоверяет авторство, но не свежесть.
2. `reject: bad signature`: подпись проверяется на всём манифесте, любое изменение делает её недействительной.
3. Он положит в пакет собственный ключ, свой манифест и подпись, сделанную этим ключом, — проверка пройдёт. Доверенный открытый ключ должен прийти заранее по независимому каналу или через сертификат.

</details>

## Итоги

- Подпись создаёт владелец закрытого ключа, проверяет любой по открытому.
- Подпись даёт подлинность, целостность и неотказуемость, но не секретность и не свежесть.
- Свежесть обеспечивают версия, срок или nonce внутри подписанных данных.
- От HMAC подпись отличается тем, что проверяющему секрет не нужен; ценой скорости и размера.
- Открытый ключ должен быть доверенным заранее, а подпись проверяют до использования данных.

**Дальше:** как две стороны договариваются об общем ключе по открытому каналу — в [модуле 07](../07-key-exchange/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)

## Источники

- [cryptography: Ed25519 signing](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/ed25519/)
- [RFC 8032: EdDSA](https://www.rfc-editor.org/rfc/rfc8032)
