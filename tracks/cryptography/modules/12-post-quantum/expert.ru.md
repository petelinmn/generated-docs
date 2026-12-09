---
title: "Постквантовая криптография: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Постквантовая криптография: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

ML-KEM и ML-DSA основаны на задачах на решётках — обучении с ошибками (learning with errors, LWE) над модулями. Дана матрица `A` и вектор `b = A·s + e`, где `e` — маленький шум; найти `s` трудно. Без шума это обычная система линейных уравнений.

Игрушечное шифрование одного бита на этой идее:

```python
import random

q, rng = 97, random.Random(1)             # toy parameters, fixed seed: not secure
s = [rng.randrange(q) for _ in range(4)]  # secret
A = [[rng.randrange(q) for _ in range(4)] for _ in range(8)]
b = [(sum(a * x for a, x in zip(row, s)) + rng.choice((-1, 0, 1))) % q for row in A]

def encrypt(bit):
    rows = [i for i in range(8) if rng.random() < 0.5]
    u = [sum(A[i][j] for i in rows) % q for j in range(4)]
    v = (sum(b[i] for i in rows) + bit * (q // 2)) % q
    return u, v

def decrypt(u, v):
    d = (v - sum(a * x for a, x in zip(u, s))) % q
    return int(q // 4 < d < 3 * q // 4)

bits = [0, 1, 1, 0, 1, 0, 0, 1]
print([decrypt(*encrypt(bit)) for bit in bits] == bits)
```

```text
True
```

SLH-DSA устроен иначе: его стойкость опирается только на свойства хеш-функций, поэтому подписи большие, а предположений минимум.

## Справочник

| Набор | Открытый ключ | Шифротекст или подпись | Категория NIST |
|---|---|---|---|
| ML-KEM-512 | 800 | 768 | 1 |
| ML-KEM-768 | 1184 | 1088 | 3 |
| ML-KEM-1024 | 1568 | 1568 | 5 |
| ML-DSA-44 | 1312 | 2420 | 2 |
| ML-DSA-65 | 1952 | 3309 | 3 |
| ML-DSA-87 | 2592 | 4627 | 5 |
| SLH-DSA-128s | 32 | 7856 | 1 |
| SLH-DSA-128f | 32 | 17088 | 1 |

Размеры в байтах. Общий секрет ML-KEM — 32 байта. `s` в SLH-DSA означает «маленькая подпись», `f` — «быстрая подпись».

| Стандарт | Алгоритм | Статус |
|---|---|---|
| FIPS 203 | ML-KEM (Kyber) | опубликован в 2024 |
| FIPS 204 | ML-DSA (Dilithium) | опубликован в 2024 |
| FIPS 205 | SLH-DSA (SPHINCS+) | опубликован в 2024 |
| — | FN-DSA (Falcon) | выбран, стандартизуется |
| — | HQC | выбран в марте 2025 как запасной KEM, стандартизуется |

## Подвохи

### Повреждённый шифротекст не даёт ошибки

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
shared, ciphertext = receiver.public_key().encapsulate()
damaged = bytearray(ciphertext)
damaged[0] ^= 1

other = receiver.decapsulate(bytes(damaged))     # no exception
print(len(other), other == shared)
```

```text
32 False
```

Это «неявный отказ»: получается другой секрет, и ошибка всплывает позже, когда не пройдёт проверка AEAD. Подтверждение ключа обязано быть в протоколе.

### Подписи ML-DSA различаются

```python
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
print(key.sign(b"m") == key.sign(b"m"))
```

```text
False
```

Подпись по умолчанию использует случайность, поэтому не годится как идентификатор.

### KEM не заменяет Диффи — Хеллмана один в один

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

key = mlkem.MLKEM768PrivateKey.generate()
print(hasattr(key, "exchange"), hasattr(key, "decapsulate"))
```

```text
False True
```

Роли несимметричны: один инкапсулирует, другой декапсулирует. Протоколы на статическом ECDH приходится перепроектировать.

### KEM не аутентифицирует

ML-KEM, как и обмен по Диффи — Хеллману, не говорит, чей открытый ключ получен. Постквантовый обмен с классическими подписями защищает записанный трафик, но не от будущего активного квантового посредника.

## Компромиссы и альтернативы

- **ML-DSA или SLH-DSA:** первый компактнее и быстрее, второй осторожнее по предположениям.
- **Гибрид или чистая постквантовая схема:** гибрид страхует, но сложнее.
- **Квантовое распределение ключей:** требует особого оборудования и каналов и не заменяет аутентификацию; это другая технология.

## Вопросы с собеседований

**1. Что ломает алгоритм Шора?**

<details><summary>Ответ</summary>

Факторизацию и дискретный логарифм: RSA, DH, ECC.

</details>

**2. Опасен ли Гровер для AES-256?**

<details><summary>Ответ</summary>

Практически нет.

</details>

**3. Что значит «записать сейчас, расшифровать потом»?**

<details><summary>Ответ</summary>

Перехват сегодня ради расшифровки будущим квантовым компьютером.

</details>

**4. Почему подписи менее срочны, чем обмен ключами?**

<details><summary>Ответ</summary>

Подделка подписи опасна, когда компьютер уже есть, а прошлые проверки этим не отменяются. Исключение — долгоживущие корни и прошивки.

</details>

**5. Что такое KEM?**

<details><summary>Ответ</summary>

Механизм, дающий общий секрет и шифротекст по открытому ключу.

</details>

**6. Зачем гибрид?**

<details><summary>Ответ</summary>

Стойкость сохраняется, если устоит любая из частей.

</details>

**7. Что такое криптографическая гибкость?**

<details><summary>Ответ</summary>

Возможность менять алгоритмы без переделки системы.

</details>

**8. На чём основана стойкость ML-KEM?**

<details><summary>Ответ</summary>

На задаче обучения с ошибками над модульными решётками.

</details>

**9. С чего начать переход?**

<details><summary>Ответ</summary>

С описи использования криптографии и приоритетов по сроку секретности.

</details>

**10. Доказано ли, что постквантовые алгоритмы не взломать?**

<details><summary>Ответ</summary>

Нет. Это предположения о трудности, как и у классических; поэтому нужны гибриды и гибкость.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| обмен ключами в TLS | X25519MLKEM768 |
| шифрование получателю | HPKE с MLKEM768_X25519 |
| подпись | ML-DSA-65 |
| консервативная подпись | SLH-DSA |
| симметричное шифрование | AES-256 |

## Связанные материалы

- [Теория вычислений](../../../theory-of-computation/overview.ru.md)
- [Управление ключами](../10-key-management/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [FIPS 205: SLH-DSA](https://csrc.nist.gov/pubs/fips/205/final)
- [NIST: Post-Quantum Cryptography project](https://csrc.nist.gov/projects/post-quantum-cryptography)
- [NIST IR 8547](https://csrc.nist.gov/pubs/ir/8547/final)
