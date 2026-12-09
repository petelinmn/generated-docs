---
title: "Хеш-функции и MAC: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: verified
updated: 2026-12-09
---

# Хеш-функции и MAC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**SHA-2** построена по схеме Меркла — Дамгора: сообщение дополняется, режется на блоки, и каждый блок смешивается с внутренним состоянием. Выход SHA-256 — это всё состояние после последнего блока.

Отсюда **атака удлинения сообщения**: зная `SHA256(secret + message)` и длину секрета, можно вычислить хеш для `message + padding + extra`, не зная секрета. HMAC от неё защищён двойным хешированием с разными производными ключа: `H((K ⊕ opad) ‖ H((K ⊕ ipad) ‖ m))`.

**SHA-3** использует «губку» (Keccak): часть состояния никогда не выводится, поэтому удлинение невозможно.

HMAC можно собрать вручную и получить тот же результат:

```python
import hashlib
import hmac

key, message = b"key", b"message"
block = key.ljust(64, b"\x00")
inner = hashlib.sha256(bytes(b ^ 0x36 for b in block) + message).digest()
outer = hashlib.sha256(bytes(b ^ 0x5C for b in block) + inner).digest()
print(outer == hmac.digest(key, message, "sha256"))
```

```text
True
```

## Справочник

| Алгоритм | Выход, бит | Статус |
|---|---|---|
| MD5 | 128 | коллизии строятся мгновенно, не для защиты |
| SHA-1 | 160 | практические коллизии с 2017 года, не использовать |
| SHA-256, SHA-512 | 256, 512 | стандарт; удлинение возможно |
| SHA-384, SHA-512/256 | 384, 256 | усечённое состояние защищает от удлинения |
| SHA3-256, SHA3-512 | 256, 512 | другая конструкция, удлинения нет |
| SHAKE128, SHAKE256 | любой | функции с переменной длиной выхода |
| BLAKE2b, BLAKE2s | до 512, до 256 | быстрые, есть режим с ключом |

```python
import hashlib

print(sorted(a for a in hashlib.algorithms_guaranteed if a.startswith(("blake", "shake"))))
print(len(hashlib.shake_256(b"x").digest(10)))
print(len(hashlib.blake2b(b"x", key=b"secret", digest_size=16).digest()))
```

```text
['blake2b', 'blake2s', 'shake_128', 'shake_256']
10
16
```

| Средство `hmac` | Назначение |
|---|---|
| `hmac.new(key, msg, digestmod)` | объект с `update`; `digestmod` обязателен |
| `hmac.digest(key, msg, digest)` | быстрый одноразовый вызов |
| `hmac.compare_digest(a, b)` | сравнение, не зависящее по времени от позиции различия |

## Подвохи

### `update` склеивает части

```python
import hashlib

a = hashlib.sha256()
a.update(b"ab")
a.update(b"c")
b = hashlib.sha256()
b.update(b"a")
b.update(b"bc")
print(a.digest() == b.digest())
```

```text
True
```

Границы вызовов не входят в хеш.

### Строки нужно кодировать, и кодировка важна

```python
import hashlib

try:
    hashlib.sha256("text")
except TypeError:
    print("TypeError")
print(hashlib.sha256("é".encode("utf-8")).digest() == hashlib.sha256("é".encode("latin-1")).digest())
```

```text
TypeError
False
```

### Одинаково выглядящие строки

```python
import hashlib
import unicodedata

a, b = "é", "é"
print(hashlib.sha256(a.encode()).digest() == hashlib.sha256(b.encode()).digest())
print(unicodedata.normalize("NFC", a) == unicodedata.normalize("NFC", b))
```

```text
False
True
```

### Сравнение с `compare_digest` и не-ASCII строками

```python
import hmac

try:
    hmac.compare_digest("é", "é")
except TypeError:
    print("TypeError")
```

```text
TypeError
```

Строки допустимы только из ASCII; сравнивайте байты.

## Компромиссы и альтернативы

- **HMAC или подпись:** HMAC быстрее, но проверяющий может и подделать; подпись разделяет эти права.
- **HMAC или AEAD:** если сообщение нужно ещё и скрыть, бери AEAD, а не собирай «шифр + MAC».
- **SHA-256 или BLAKE2:** первый стандартнее, второй быстрее на устройствах без аппаратной поддержки SHA.

## Вопросы с собеседований

**1. Чем коллизия отличается от второго прообраза?**

<details><summary>Ответ</summary>

В коллизии атакующий выбирает обе строки, во втором прообразе одна задана.

</details>

**2. Сколько бит стойкости к коллизиям у SHA-256?**

<details><summary>Ответ</summary>

Около 128.

</details>

**3. Почему `SHA256(key + message)` плох как MAC?**

<details><summary>Ответ</summary>

Подвержен удлинению сообщения.

</details>

**4. Зачем постоянное время сравнения?**

<details><summary>Ответ</summary>

Обычное сравнение останавливается на первом различии, и по времени можно подбирать тег по байту.

</details>

**5. Скрывает ли HMAC содержимое?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Можно ли расшифровать SHA-256?**

<details><summary>Ответ</summary>

Нет, это не шифрование. Но значения из малого множества находят перебором.

</details>

**7. Почему SHA-256 не годится для паролей?**

<details><summary>Ответ</summary>

Слишком быстрый: перебор миллиардов вариантов в секунду.

</details>

**8. Зачем нужен идентификатор события в вебхуке?**

<details><summary>Ответ</summary>

Чтобы отбросить повтор внутри допустимого окна времени.

</details>

**9. Что даёт дерево Меркла?**

<details><summary>Ответ</summary>

Проверку одного блока по логарифмическому числу отпечатков.

</details>

**10. Почему MAC не даёт неотказуемости?**

<details><summary>Ответ</summary>

Ключ есть у обеих сторон, и любая могла создать сообщение.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| отпечаток | `hashlib.sha256` |
| файл | `hashlib.file_digest` |
| подпись общим ключом | `hmac.digest` |
| проверка | `hmac.compare_digest` |

## Связанные материалы

- [Хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)
- [Безопасность конвейера: подписи артефактов](../../../cicd/modules/14-pipeline-security/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [NIST: Hash Functions](https://csrc.nist.gov/projects/hash-functions)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104)
