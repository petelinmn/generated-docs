---
title: "Упражнения: основы криптографии"
lang: ru
track: cryptography
kind: module
doc: exercises
slug: 01-crypto-basics
part: 1
tags: [security, cryptography, threat-model, randomness, encoding]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Упражнения: основы криптографии

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Генератор паролей

**Задача:** сгенерируй пароль длиной 20, содержащий хотя бы одну букву и одну цифру.

**Ожидаемый результат:**

```text
length 20, has letter, has digit
```

<details><summary>Подсказка</summary>

Генерируй заново, пока условие не выполнено.

</details>

<details><summary>Решение</summary>

```python
import secrets
import string

def password(length=20):
    alphabet = string.ascii_letters + string.digits
    while True:
        result = "".join(secrets.choice(alphabet) for _ in range(length))
        if any(c.isalpha() for c in result) and any(c.isdigit() for c in result):
            return result

p = password()
print(len(p), any(c.isalpha() for c in p), any(c.isdigit() for c in p))
```

```text
20 True True
```

Повторная генерация сохраняет равномерность среди подходящих паролей.

</details>

## 2. 🟡 Взлом XOR с однобайтовым ключом

**Задача:** сообщение зашифровано XOR с одним байтом. Известно, что в нём есть `the`. Восстанови текст.

**Ожидаемый результат:**

```text
meet at the bridge
```

<details><summary>Подсказка</summary>

Ключей всего 256.

</details>

<details><summary>Решение</summary>

```python
ciphertext = bytes(b ^ 0x5A for b in b"meet at the bridge")

for key in range(256):
    plain = bytes(b ^ key for b in ciphertext)
    if b"the" in plain:
        print(plain.decode())
        break
```

```text
meet at the bridge
```

Пространство ключей из 256 вариантов перебирается мгновенно: стойкость требует огромного числа ключей.

</details>

## 3. 🔴 Оценка перебора

**Задача:** посчитай, сколько лет займёт перебор половины ключей при `10¹²` проверок в секунду для 56 и 128 бит.

**Ожидаемый результат:**

```text
56 bits: 0.0011 years
128 bits: 5.4e+18 years
```

<details><summary>Подсказка</summary>

В среднем нужно `2^(n−1)` попыток.

</details>

<details><summary>Решение</summary>

```python
for bits in (56, 128):
    years = 2 ** (bits - 1) / 10**12 / (365 * 24 * 3600)
    print(f"{bits} bits: {years:.2g} years")
```

```text
56 bits: 0.0011 years
128 bits: 5.4e+18 years
```

Каждый добавленный бит удваивает работу, поэтому разница между 56 и 128 битами астрономическая.

</details>
