---
title: "Цифровые подписи: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 06-digital-signatures
part: 2
tags: [security, cryptography, digital-signature, ed25519, ecdsa, rsa, jwt]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Цифровые подписи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Все схемы сначала сжимают сообщение хешем, поэтому подписать можно данные любой длины.

- **RSA-PSS:** дайджест со случайной солью кодируется и возводится в степень `d`.
- **ECDSA:** для каждой подписи нужно одноразовое секретное число `k`. Если оно повторится или предсказуемо, из подписей вычисляется закрытый ключ.
- **Ed25519:** одноразовое число выводится из закрытого ключа и сообщения, поэтому плохой генератор случайных чисел при подписи не опасен.

Стойкость подписи опирается и на хеш: если найдены коллизии (как у SHA-1), одна подпись подходит к двум документам.

## Справочник

| Алгоритм | Стандарт | Подпись | Детерминирована |
|---|---|---|---|
| Ed25519 | RFC 8032, FIPS 186-5 | 64 байта | да |
| ECDSA P-256 | FIPS 186-5 | 64 байта (`r‖s`) или ~70–72 в DER | нет; да по RFC 6979 |
| RSA-PSS 3072 | RFC 8017, FIPS 186-5 | 384 байта | нет (с солью) |
| RSA PKCS#1 v1.5 | RFC 8017 | размер модуля | да |
| ML-DSA-65 | FIPS 204 (постквантовая) | 3309 байт | зависит от варианта |
| DSA | — | — | только проверка старых подписей по FIPS 186-5 |

| JOSE `alg` | Что |
|---|---|
| `HS256` | HMAC, не подпись |
| `RS256` | RSA PKCS#1 v1.5 |
| `PS256` | RSA-PSS |
| `ES256` | ECDSA P-256, подпись ровно 64 байта |
| `Ed25519` | EdDSA на Ed25519 (RFC 9864 объявил прежнее имя `EdDSA` устаревшим) |
| `none` | без защиты — отвергать |

Для RSA в JWS ключ должен быть не короче 2048 бит.

## Подвохи

### ECDSA каждый раз даёт новую подпись

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

key = ec.generate_private_key(ec.SECP256R1())
random_a = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
random_b = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
fixed = ec.ECDSA(hashes.SHA256(), deterministic_signing=True)
print(random_a == random_b)
print(key.sign(b"m", fixed) == key.sign(b"m", fixed))
```

```text
False
True
```

Подпись нельзя использовать как идентификатор или ключ идемпотентности.

### DER и формат JWT — разные байты

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec, utils

key = ec.generate_private_key(ec.SECP256R1())
der = key.sign(b"m", ec.ECDSA(hashes.SHA256()))
r, s = utils.decode_dss_signature(der)
raw = r.to_bytes(32, "big") + s.to_bytes(32, "big")
print(der[0] == 0x30, len(raw), utils.encode_dss_signature(r, s) == der)
```

```text
True 64 True
```

Частая причина несовместимости между библиотеками.

### Один и тот же JSON — разные байты

```python
import json
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import ed25519

key = ed25519.Ed25519PrivateKey.generate()
original = b'{"amount": 10, "to": "bob"}'
signature = key.sign(original)
reencoded = json.dumps(json.loads(original), separators=(",", ":")).encode()
try:
    key.public_key().verify(signature, reencoded)
except InvalidSignature:
    print("invalid after re-encoding")
```

```text
invalid after re-encoding
```

Проверяйте полученные байты и только потом разбирайте их.

### Склейка полей без разделителя

```python
def naive(user, role):
    return (user + role).encode()

print(naive("alice", "admin") == naive("alicea", "dmin"))
```

```text
True
```

Одна подпись подойдёт обоим вариантам. Используйте однозначное кодирование.

## Компромиссы и альтернативы

- **Ed25519 или RSA:** первый компактнее и проще, второй шире поддерживается старыми системами.
- **Долгоживущий ключ или keyless:** Sigstore выдаёт короткоживущий сертификат по OIDC-личности и пишет событие в открытый журнал — нечего красть и хранить.
- **Подпись или HMAC:** без отдельных проверяющих HMAC проще.

## Вопросы с собеседований

**1. Подпись — это шифрование закрытым ключом?**

<details><summary>Ответ</summary>

Нет. Это отдельная операция со своей набивкой; у Ed25519 и ECDSA шифрования вообще нет.

</details>

**2. Чем подпись отличается от MAC?**

<details><summary>Ответ</summary>

Проверка не требует секрета, поэтому проверяющий не может создать подпись.

</details>

**3. Что случится при повторе `k` в ECDSA?**

<details><summary>Ответ</summary>

Закрытый ключ вычисляется из двух подписей.

</details>

**4. Что такое атака `alg: none`?**

<details><summary>Ответ</summary>

Токен объявляет себя неподписанным, а библиотека, доверяющая заголовку, принимает его.

</details>

**5. Что такое подмена алгоритма RS256 → HS256?**

<details><summary>Ответ</summary>

Атакующий подписывает токен HMAC, используя открытый ключ RSA как секрет; уязвим проверяющий, выбирающий алгоритм по заголовку.

</details>

**6. Защищает ли подпись от повтора?**

<details><summary>Ответ</summary>

Нет: нужны срок действия, номер или nonce и их проверка.

</details>

**7. Почему подписывают хеш, а не весь файл?**

<details><summary>Ответ</summary>

Алгоритмы работают с короткими входами, а стойкий хеш однозначно представляет файл.

</details>

**8. Что делать при краже ключа подписи?**

<details><summary>Ответ</summary>

Отозвать ключ, распространить новый, переподписать артефакты, проверить, что было подписано украденным.

</details>

**9. Доказывает ли верная подпись, что код безопасен?**

<details><summary>Ответ</summary>

Нет, только кто его выпустил и что он не менялся.

</details>

**10. Зачем метки времени у подписи?**

<details><summary>Ответ</summary>

Чтобы доказать, что подпись сделана, пока ключ и сертификат действовали.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| новый проект | Ed25519 |
| совместимость | RSA-PSS или ECDSA P-256 |
| артефакты в CI | `cosign` |
| токены | проверенная библиотека + список алгоритмов |

## Связанные материалы

- [Безопасность в JavaScript](../../../javascript/modules/20-security/overview.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [FIPS 186-5: Digital Signature Standard](https://csrc.nist.gov/pubs/fips/186-5/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [RFC 6979: Deterministic ECDSA](https://www.rfc-editor.org/rfc/rfc6979)
- [RFC 7518: JSON Web Algorithms](https://www.rfc-editor.org/rfc/rfc7518)
- [RFC 9864: Fully-Specified Algorithms for JOSE and COSE](https://www.rfc-editor.org/rfc/rfc9864)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
