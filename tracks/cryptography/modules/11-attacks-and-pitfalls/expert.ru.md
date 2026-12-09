---
title: "Атаки и типичные ошибки: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 11-attacks-and-pitfalls
part: 3
tags: [security, cryptography, padding-oracle, side-channel, nonce-reuse, replay]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Атаки и типичные ошибки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Побочный канал** — любая наблюдаемая характеристика исполнения: время, обращения к кэшу, потребление энергии, излучение. Защищённые реализации не делают ветвлений и обращений к памяти, зависящих от секрета; на чистом Python этого гарантировать нельзя.

**Повтор k в ECDSA.** Две подписи с одним `k` дают два линейных уравнения с двумя неизвестными. Так был извлечён ключ подписи PlayStation 3. Ниже — алгебра атаки на настоящем порядке группы P-256:

```python
import hashlib
import secrets

n = 0xffffffff00000000ffffffffffffffffbce6faada7179e84f3b9cac2fc632551   # P-256 group order
d = secrets.randbelow(n - 1) + 1                                          # private key
k = secrets.randbelow(n - 1) + 1                                          # reused nonce
r = secrets.randbelow(n - 1) + 1                                          # same k gives the same r

h1, h2 = (int.from_bytes(hashlib.sha256(m).digest(), "big") for m in (b"first", b"second"))
s1 = pow(k, -1, n) * (h1 + r * d) % n
s2 = pow(k, -1, n) * (h2 + r * d) % n

found_k = (h1 - h2) * pow(s1 - s2, -1, n) % n
found_d = (s1 * found_k - h1) * pow(r, -1, n) % n
print(found_k == k, found_d == d)
```

```text
True True
```

## Справочник

| Атака | Предпосылка | Защита |
|---|---|---|
| повтор nonce | один ключ и nonce дважды | счётчик или случайный nonce, ротация, AES-GCM-SIV |
| padding oracle | CBC и различимые ошибки | AEAD |
| Блайхенбахера | RSA PKCS#1 v1.5 и различимые ошибки | OAEP, обмен через ECDH |
| расширение длины | `H(secret ‖ message)` | HMAC |
| тайминг | ранний выход при сравнении | сравнение за постоянное время |
| CRIME, BREACH | сжатие секрета с чужими данными | не сжимать вместе |
| понижение версии | поддержка слабых вариантов | отключить, TLS 1.3 |
| повтор | нет свежести | nonce, номер, срок |
| подмена алгоритма | алгоритм берётся из сообщения | список разрешённых |

## Подвохи

### Сообщения об ошибках выдают пользователей

```python
USERS = {"alice": "correct"}

def leaky_login(user, password):
    if user not in USERS:
        return "no such user"
    return "ok" if USERS[user] == password else "wrong password"

print([u for u in ("alice", "bob", "carol") if leaky_login(u, "x") == "wrong password"])
```

```text
['alice']
```

Отвечайте одинаково и по тексту, и по времени.

### Зерно делает «случайное» повторяемым

```python
import random

random.seed(2024)
first = [random.randrange(10**6) for _ in range(3)]
random.seed(2024)
print(first == [random.randrange(10**6) for _ in range(3)])
```

```text
True
```

### GCM при повторе nonce теряет и подлинность

Повтор nonce в GCM раскрывает не только XOR открытых текстов, но и материал, позволяющий подделывать теги. Режим AES-GCM-SIV спроектирован так, чтобы повтор раскрывал лишь равенство сообщений.

### Верный алгоритм, неверный режим

«У нас AES-256» ничего не говорит о защите: важны режим, nonce, проверка подлинности и хранение ключа.

## Компромиссы и альтернативы

- **Совместимость или безопасность:** каждый оставленный старый вариант — поверхность атаки.
- **Подробные ошибки или молчание:** диагностика нужна, но в журнале сервера, а не в ответе.
- **Скорость или постоянное время:** оптимизации с ранним выходом опасны на секретах.

## Вопросы с собеседований

**1. Что такое padding oracle?**

<details><summary>Ответ</summary>

Источник ответа «верна ли набивка», позволяющий расшифровать CBC без ключа.

</details>

**2. Почему повтор nonce в CTR катастрофичен?**

<details><summary>Ответ</summary>

XOR шифротекстов равен XOR открытых текстов.

</details>

**3. Защищает ли шифрование от изменения?**

<details><summary>Ответ</summary>

Только аутентифицированное.

</details>

**4. Что не так с `if token == expected`?**

<details><summary>Ответ</summary>

Время сравнения может зависеть от длины совпавшего начала.

</details>

**5. Что такое побочный канал?**

<details><summary>Ответ</summary>

Утечка через характеристики исполнения, а не через сам результат.

</details>

**6. Почему `random` не годится для токенов?**

<details><summary>Ответ</summary>

Mersenne Twister восстанавливается по выходам.

</details>

**7. Как работает атака на сжатие?**

<details><summary>Ответ</summary>

Угадывая часть секрета, атакующий наблюдает уменьшение размера.

</details>

**8. Что такое понижение версии?**

<details><summary>Ответ</summary>

Принуждение сторон к слабому варианту протокола.

</details>

**9. MAC до или после шифрования?**

<details><summary>Ответ</summary>

От шифротекста (encrypt-then-MAC), а лучше готовый AEAD.

</details>

**10. С чего начать ревью криптографии?**

<details><summary>Ответ</summary>

Модель угроз, ключи и их хранение, режимы и nonce, проверка подлинности, источники случайности, самодельные конструкции.

</details>

## Шпаргалка

| Вижу в коде | Замечание |
|---|---|
| `modes.ECB` | заменить на AEAD |
| постоянный IV | новый nonce |
| `random` рядом с `token` | `secrets` |
| `==` для MAC | `compare_digest` |
| CBC без MAC | AEAD |

## Связанные материалы

- [Безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md)
- [Управление ключами](../10-key-management/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 7457: Summarizing Known Attacks on TLS](https://www.rfc-editor.org/rfc/rfc7457)
- [RFC 8452: AES-GCM-SIV](https://www.rfc-editor.org/rfc/rfc8452)
- [NIST SP 800-38D: GCM](https://csrc.nist.gov/pubs/sp/800/38/d/final)
- [cryptography: AEAD](https://cryptography.io/en/latest/hazmat/primitives/aead/)
