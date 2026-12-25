---
title: "Прикладные протоколы: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Прикладные протоколы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [обмен ключами](../07-key-exchange/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Предыдущие модули дали примитивы: [шифрование](../03-symmetric-encryption/basics.ru.md), [подписи](../06-digital-signatures/basics.ru.md), [обмен ключами](../07-key-exchange/basics.ru.md), [TLS](../09-tls/basics.ru.md). Протокол — способ собрать их так, чтобы выполнялась конкретная цель. К концу модуля читатель умеет:

- объяснить, что такое сквозное шифрование и чем оно отличается от TLS;
- описать симметричный храповик и прямую секретность для сообщений;
- объяснить роль проверки открытых ключей (номера безопасности);
- разделить секрет на доли.

## Модель: письмо в запечатанном конверте

[TLS](../09-tls/basics.ru.md) защищает путь до сервера, но сервер читает всё, что получает. Когда доверять серверу нельзя, применяют **сквозное шифрование** (end-to-end encryption, E2EE): ключи создаются на устройствах собеседников, а сервер пересылает шифротекст, как почтальон — запечатанные конверты. Слабое место — подлинность открытых ключей: их раздаёт тот же сервер, поэтому нужна проверка отпечатков (**номер безопасности**). **Симметричный храповик** (symmetric ratchet) — цепочка, где ключ сообщения и ключ следующего шага получаются из текущего односторонней функцией, а старое состояние стирается: прошлое нельзя вычислить из настоящего. **Разделение секрета** (secret sharing) делит секрет на доли так, чтобы восстановить его могли только все (или заданное число) участников.

```mermaid
flowchart LR
  A["Алиса: шифрует"] --> S["Сервер: пересылает шифротекст"] --> B["Боб: расшифровывает"]
  A -. "проверка отпечатка<br/>вне сервера" .- B
```

## Зачем это нужно

[TLS](../09-tls/overview.ru.md) защищает путь до сервера, но сервер видит всё. Иногда доверять серверу или одному человеку нельзя.

## Сквозное шифрование

```mermaid
flowchart LR
    A["Alice: encrypts"] --> S["Server: forwards ciphertext"] --> B["Bob: decrypts"]
```

Ключи создаются на устройствах. Слабое место — подлинность открытых ключей: их раздаёт тот же сервер, поэтому участники должны иметь способ сверить отпечатки.

## Симметричный храповик

Из ключа цепочки получают ключ сообщения и следующий ключ цепочки. Обратно вычислить нельзя, поэтому кража текущего состояния не раскрывает прошлые сообщения.

```python
import hmac

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

alice = bob = bytes(32)                    # agreed during the key exchange
for number in range(3):
    alice, key_a = step(alice)             # the old chain key is overwritten
    bob, key_b = step(bob)
    print(number, key_a == key_b, key_a.hex()[:8])
```

```text
0 True 3d7afb66
1 True e43cd1fa
2 True 7718295d
```

## Разделение секрета: все из всех

Простейший вариант: случайные доли и их XOR. Нужны все доли; меньше — ничего не известно.

```python
import os

def split(secret, parts):
    shares = [os.urandom(len(secret)) for _ in range(parts - 1)]
    last = secret
    for share in shares:
        last = bytes(a ^ b for a, b in zip(last, share))
    return shares + [last]

def join(shares):
    result = bytes(len(shares[0]))
    for share in shares:
        result = bytes(a ^ b for a, b in zip(result, share))
    return result

shares = split(b"launch-code", 3)
print(join(shares), join(shares[:2]) == b"launch-code")
```

```text
b'launch-code' False
```

## Ошибки новичка

- ❌ Называть сквозным шифрование, где ключи у сервера → ✅ это шифрование в пути и на диске.
- ❌ Разрезать ключ на куски и раздать → ✅ часть ключа раскрывает часть секрета; нужны настоящие доли.
- ❌ Хранить все доли в одном месте → ✅ смысл теряется.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`). Запуск: `python app.py`. Обе стороны и сервер моделируются в одном процессе; класс `Side` — игрушечная модель, она не обрабатывает потерю и перестановку сообщений.

## Сценарий: сквозное шифрование переписки с храповиком

Алиса и Боб создают ключи на своих устройствах и договариваются об общем секрете обменом X25519. Из секрета получается цепочка ключей: для каждого сообщения берётся новый ключ, а предыдущее состояние цепочки стирается (симметричный храповик). Сервер только пересылает шифротекст. Проверяется, что даёт кража состояния устройства Боба, и как «номер безопасности» выявляет подмену открытого ключа сервером.

`app.py`:

```python
import hashlib
import hmac
from cryptography.exceptions import InvalidTag
from cryptography.hazmat.primitives.asymmetric import x25519
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

def raw(pub):
    return pub.public_bytes_raw()

def step(chain_key):
    message_key = hmac.digest(chain_key, b"\x01", "sha256")
    next_chain = hmac.digest(chain_key, b"\x02", "sha256")
    return next_chain, message_key

def safety_number(pub_a, pub_b):
    """Both people compute it and compare it out of band."""
    digest = hashlib.sha256(b"".join(sorted([raw(pub_a), raw(pub_b)]))).hexdigest()
    return " ".join(digest[i:i + 5] for i in range(0, 20, 5))

class Side:
    def __init__(self, chain):
        self.chain = chain
        self.n = 0

    def send(self, text):
        self.chain, key = step(self.chain)      # old chain key is gone
        self.n += 1
        nonce = self.n.to_bytes(12, "big")      # unique per key, key used once
        return self.n, AESGCM(key).encrypt(nonce, text.encode(), None)

    def receive(self, n, blob):
        assert n == self.n + 1, "this toy does not handle reordering"
        self.chain, key = step(self.chain)
        self.n = n
        return AESGCM(key).decrypt(n.to_bytes(12, "big"), blob, None).decode()

# keys are created on the devices; the server only relays public keys
alice_id = x25519.X25519PrivateKey.generate()
bob_id = x25519.X25519PrivateKey.generate()
shared = alice_id.exchange(bob_id.public_key())
assert shared == bob_id.exchange(alice_id.public_key())
chain0 = hmac.digest(shared, b"chain", "sha256")

alice, bob = Side(chain0), Side(chain0)
wire = [alice.send(t) for t in ("hi bob", "meet at 6", "bring the key")]
print("server sees only:", [len(b) for _, b in wire], "ciphertext bytes")
print("bob reads:", [bob.receive(n, b) for n, b in wire])

# attacker steals Bob's device state after message 3; chain keys only go forward
stolen = Side(bob.chain)
stolen.n = bob.n
n4, blob4 = alice.send("password is 1234")
print("future message with stolen state:", stolen.receive(n4, blob4))
try:
    AESGCM(step(stolen.chain)[1]).decrypt((1).to_bytes(12, "big"), wire[0][1], None)
except InvalidTag:
    print("past message with stolen state: InvalidTag")

# safety numbers expose a key substituted by the server
mallory = x25519.X25519PrivateKey.generate()
number = safety_number(alice_id.public_key(), bob_id.public_key())
print("safety number:", len(number.split()), "groups of 5 hex characters")
print("views match:", safety_number(alice_id.public_key(), bob_id.public_key())
      == safety_number(bob_id.public_key(), alice_id.public_key()))
print("alice with mallory's key instead of bob's:",
      safety_number(alice_id.public_key(), mallory.public_key())
      == safety_number(bob_id.public_key(), alice_id.public_key()))
```

```text
server sees only: [22, 25, 29] ciphertext bytes
bob reads: ['hi bob', 'meet at 6', 'bring the key']
future message with stolen state: password is 1234
past message with stolen state: InvalidTag
safety number: 4 groups of 5 hex characters
views match: True
alice with mallory's key instead of bob's: False
```

### Разбор

- Сервер видит три шифротекста длиной 22, 25 и 29 байт: содержимое ему недоступно, остаётся только размер. Боб расшифровывает все три в порядке отправки.
- Ключ каждого сообщения получается из ключа цепочки односторонней функцией (HMAC), после чего ключ цепочки заменяется следующим. При краже состояния устройства после третьего сообщения прошлые сообщения не расшифровываются (`InvalidTag`): вычислить предыдущий ключ из текущего нельзя. Это **прямая секретность** для сообщений.
- Будущее сообщение с украденным состоянием читается (`password is 1234`): одной симметричной цепочки недостаточно, чтобы «залечить» компрометацию. Полноценные мессенджеры добавляют второй храповик — периодический новый обмен Диффи — Хеллмана (двойной храповик, double ratchet), и защита восстанавливается после ближайшего обмена.
- Номера безопасности, посчитанные у Алисы и Боба, совпадают (`True`); если сервер подменил ключ Боба своим, у Алисы получится другой номер (`False`). Люди сверяют его вне сервера — лично или по другому каналу: так проверяется подлинность открытых ключей, которую сам обмен не гарантирует ([модуль 07](../07-key-exchange/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| переписка, в которой сервер не должен читать сообщения | сквозное шифрование с храповиком | только TLS до сервера |
| защита канала между клиентом и вашим сервером | [TLS](../09-tls/overview.ru.md) | свой протокол |
| секрет, который никто не должен иметь в одиночку | разделение секрета (доли у разных людей) | ключ у одного администратора |
| доказать, что ключ принадлежит человеку | сверка номеров безопасности, [сертификаты](../08-pki-and-certificates/overview.ru.md) | доверие серверу |
| прошлые сообщения должны остаться тайными при утечке | храповик, временные ключи | один ключ на весь разговор |
| восстановление после утечки | двойной храповик с новыми обменами | один симметричный храповик |

Сравнение с аналогами: TLS защищает передачу и проверяет сервер, E2EE защищает от самого сервера; они дополняют друг друга. Храповик даёт прямую секретность для сообщений, а двойной храповик добавляет восстановление после компрометации. Разделение секрета XOR требует всех долей; схема Шамира допускает порог «k из n», но здесь разобран только простейший вариант. Управление долговременными ключами — в [управлении ключами](../10-key-management/overview.ru.md), а ошибки применения — в [модуле 11](../11-attacks-and-pitfalls/overview.ru.md).

## Попробуйте сами

1. Отправьте Бобу сообщение 2 раньше сообщения 1. Что произойдёт?
2. Замените в `step` обе метки на `b"\x01"`. Чем это опасно?
3. Разделите секрет на 3 доли и объедините любые две. Что получится?

<details>
<summary>Ответы</summary>

1. Сработает `AssertionError`: игрушечная модель ждёт строгого порядка. Реальные протоколы хранят пропущенные ключи, чтобы читать сообщения, пришедшие не по порядку.
2. Ключ сообщения совпадёт со следующим ключом цепочки, и тот, кто узнает ключ одного сообщения, сможет вычислить все последующие. Разные метки разделяют «ключ для шифрования» и «ключ для продолжения».
3. Получится случайный набор байтов: XOR двух долей из трёх не равен секрету (см. раздел «Разделение секрета»). Доли по отдельности не несут информации о секрете.

</details>

## Итоги

- Сквозное шифрование защищает не только канал, но и от сервера.
- Подлинность открытых ключей проверяют вне сервера: номер безопасности или сертификат.
- Симметричный храповик даёт прямую секретность для сообщений; для восстановления после утечки нужен новый обмен ключами.
- Разделение секрета позволяет не доверять ключ одному человеку.
- Готовые, проверенные протоколы предпочтительнее собственных.

**Дальше:** это последний модуль трека; продолжить можно [проверкой ошибок применения](../11-attacks-and-pitfalls/basics.ru.md) и [безопасностью приложений](../../../application-security/overview.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-функции и MAC](../02-hashes-and-mac/overview.ru.md)

## Источники

- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
