---
title: "Асимметричная криптография: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 05-asymmetric-encryption
part: 2
tags: [security, cryptography, asymmetric-encryption, rsa, elliptic-curve, hpke, hybrid-encryption]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Асимметричная криптография: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

### RSA на маленьких числах

`n = p·q`; `e` — открытая экспонента; `d` — обратная к `e` по модулю `φ(n)`. Шифрование — `m^e mod n`, расшифрование — `c^d mod n`. Только для понимания, не для использования:

```python
p, q, e = 61, 53, 17
n, phi = p * q, (p - 1) * (q - 1)
d = pow(e, -1, phi)
c = pow(65, e, n)
print(n, d, c, pow(c, d, n))
```

```text
3233 2753 2790 65
```

Стойкость опирается на трудность разложения `n` на множители.

### Эллиптические кривые

Точки кривой над конечным полем можно складывать. Закрытый ключ — число `k`, открытый — точка `k·G`. Восстановить `k` по `k·G` — задача дискретного логарифма на кривой.

### Квантовая угроза

Алгоритм Шора на достаточно большом квантовом компьютере решает обе задачи. Замена — постквантовые схемы, например ML-KEM (FIPS 203); см. [постквантовую криптографию](../12-post-quantum/overview.ru.md).

## Справочник

| Алгоритм | Шифрование | Обмен ключом | Подпись |
|---|---|---|---|
| RSA | да (OAEP) | перенос ключа | да (PSS) |
| ECDH P-256, X25519 | нет | да | нет |
| ECDSA, Ed25519 | нет | нет | да |
| ML-KEM | нет | инкапсуляция ключа | нет |

| Стойкость | RSA, бит | Кривые, бит |
|---|---|---|
| 112 | 2048 | 224–255 |
| 128 | 3072 | 256–383 |
| 192 | 7680 | 384–511 |
| 256 | 15360 | 512 и больше |

| Операция в `cryptography` | Вызов |
|---|---|
| создать RSA | `rsa.generate_private_key(public_exponent=65537, key_size=...)` |
| создать X25519 | `x25519.X25519PrivateKey.generate()` |
| создать на кривой NIST | `ec.generate_private_key(ec.SECP256R1())` |
| сохранить | `private_bytes`, `public_bytes` |
| загрузить PEM | `load_pem_private_key`, `load_pem_public_key` |

Предел длины для OAEP: `размер ключа в байтах − 2·размер хеша − 2`.

## Подвохи

### «Учебный» RSA детерминирован и податлив

```python
n, e, d = 3233, 17, 2753
c = pow(65, e, n)
print(pow(65, e, n) == c)
forged = c * pow(2, e, n) % n
print(pow(forged, d, n))
```

```text
True
130
```

Не зная ключа, атакующий удвоил открытый текст. Поэтому RSA без набивки не используют.

### Параметры OAEP должны совпасть

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import padding, rsa

def oaep(label=None):
    return padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=label)

key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
c = key.public_key().encrypt(b"m", oaep(b"a"))
try:
    key.decrypt(c, oaep(b"b"))
except ValueError as error:
    print(error)
```

```text
Decryption failed
```

Сообщение намеренно не уточняет причину: подробности о набивке помогают атакующему.

### Хеш в OAEP уменьшает полезную длину

```python
for key_bits, hash_bytes in ((2048, 32), (2048, 64), (4096, 32)):
    print(key_bits, hash_bytes, key_bits // 8 - 2 * hash_bytes - 2)
```

```text
2048 32 190
2048 64 126
4096 32 446
```

### У ключа на кривой нет `encrypt`

```python
from cryptography.hazmat.primitives.asymmetric import ec

public_key = ec.generate_private_key(ec.SECP256R1()).public_key()
print(hasattr(public_key, "encrypt"))
```

```text
False
```

«Шифрование на ECC» — это всегда гибрид: ECDH, вывод ключа, AEAD.

## Компромиссы и альтернативы

- **RSA или кривые:** RSA совместим со старыми системами, кривые компактнее и быстрее при создании ключей и закрытых операциях.
- **X25519 или P-256:** первый проще реализовать безопасно, второй нужен там, где требуют кривые NIST.
- **Асимметрия или общий ключ:** если обе стороны уже безопасно делят секрет, симметричная схема проще и быстрее.

## Вопросы с собеседований

**1. Зачем гибридное шифрование?**

<details><summary>Ответ</summary>

Асимметричные операции медленны и ограничены по длине; данные шифруют симметрично, а асимметрично — только ключ.

</details>

**2. Можно ли расшифровать открытым ключом?**

<details><summary>Ответ</summary>

Нет. Подпись — отдельная операция, а не «шифрование закрытым ключом».

</details>

**3. Что даёт OAEP?**

<details><summary>Ответ</summary>

Случайность и защиту от манипуляций с шифротекстом.

</details>

**4. Почему кривые, а не RSA?**

<details><summary>Ответ</summary>

Та же стойкость при гораздо меньших ключах.

</details>

**5. Что мешает атаке «человек посередине»?**

<details><summary>Ответ</summary>

Только проверка подлинности открытого ключа: сертификат, отпечаток, закрепление.

</details>

**6. Что такое прямая секретность и даёт ли её шифрование на постоянный ключ получателя?**

<details><summary>Ответ</summary>

Это защита прошлых сообщений при будущей краже долговременного ключа. Не даёт: кто украл ключ получателя, расшифрует всё записанное.

</details>

**7. Почему RSA-2048 шифрует не больше 190 байт с SHA-256?**

<details><summary>Ответ</summary>

Из 256 байт OAEP занимает `2·32 + 2`.

</details>

**8. Что такое KEM?**

<details><summary>Ответ</summary>

Инкапсуляция ключа: по открытому ключу получаются общий секрет и его «обёртка», которую раскрывает владелец.

</details>

**9. Ломает ли квантовый компьютер AES так же, как RSA?**

<details><summary>Ответ</summary>

Нет. Алгоритм Гровера даёт лишь квадратичное ускорение перебора, и AES-256 остаётся стойким.

</details>

**10. Зачем разные ключи для подписи и шифрования?**

<details><summary>Ответ</summary>

У них разные сроки жизни и риски; общее использование открывает атаки и мешает резервному хранению ключа шифрования без ключа подписи.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| зашифровать получателю | HPKE с X25519 |
| совместимость | RSA-OAEP + AES-GCM |
| проверить ключ | отпечаток SHA-256 или сертификат |

## Связанные материалы

- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [Цифровые подписи](../06-digital-signatures/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 8017: PKCS #1](https://www.rfc-editor.org/rfc/rfc8017)
- [NIST SP 800-57 Part 1: Key Management](https://csrc.nist.gov/pubs/sp/800/57/pt1/r5/final)
- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [cryptography: RSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/rsa/)
