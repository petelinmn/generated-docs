---
title: "Упражнения: постквантовая криптография"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Упражнения: постквантовая криптография

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пора ли начинать

**Задача:** реализуй правило Моски: риск есть, если срок секретности плюс срок перехода больше времени до квантового компьютера.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Одно сравнение.

</details>

<details><summary>Решение</summary>

```python
def at_risk(data_lifetime_years, migration_years, years_until_quantum):
    return data_lifetime_years + migration_years > years_until_quantum

print(at_risk(25, 5, 15), at_risk(1, 3, 15))
```

```text
True False
```

Срок до квантового компьютера неизвестен: это оценка риска, а не прогноз.

</details>

## 2. 🟡 Опись и приоритеты

**Задача:** отбери уязвимые системы и отсортируй по приоритету.

**Ожидаемый результат:**

```text
['backup', 'jwt']
```

<details><summary>Подсказка</summary>

Множество уязвимых алгоритмов.

</details>

<details><summary>Решение</summary>

```python
VULNERABLE = {"RSA", "ECDSA", "ECDH", "Ed25519", "X25519", "DH"}

inventory = [("api-tls", "X25519MLKEM768"), ("backup", "RSA"), ("disk", "AES-256"), ("jwt", "ECDSA")]
priority = {"backup": 1, "jwt": 2}

todo = sorted((name for name, algorithm in inventory if algorithm in VULNERABLE), key=priority.get)
print(todo)
```

```text
['backup', 'jwt']
```

Настоящая опись включает библиотеки, протоколы, сертификаты и поставщиков.

</details>

## 3. 🔴 Двойная подпись

**Задача:** принимай документ, только если верны обе подписи.

**Ожидаемый результат:**

```text
True False
```

<details><summary>Подсказка</summary>

Любая ошибка проверки — отказ.

</details>

<details><summary>Решение</summary>

```python
from cryptography.hazmat.primitives.asymmetric import ed25519, mldsa
from cryptography.exceptions import InvalidSignature

classic, post = ed25519.Ed25519PrivateKey.generate(), mldsa.MLDSA65PrivateKey.generate()

def sign(data):
    return classic.sign(data), post.sign(data)

def verify(data, signatures):
    try:
        classic.public_key().verify(signatures[0], data)
        post.public_key().verify(signatures[1], data)
        return True
    except InvalidSignature:
        return False

good = sign(b"release")
print(verify(b"release", good), verify(b"release", (good[0], post.sign(b"other"))))
```

```text
True False
```

Это учебная схема. Стандартные составные подписи дополнительно связывают части, чтобы одну нельзя было отделить и использовать самостоятельно.

</details>
