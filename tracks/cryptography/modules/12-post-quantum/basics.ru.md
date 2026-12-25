---
title: "Постквантовая криптография: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# Постквантовая криптография: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асимметричная криптография](../05-asymmetric-encryption/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Алгоритмы [асимметричного шифрования](../05-asymmetric-encryption/basics.ru.md), [подписи](../06-digital-signatures/basics.ru.md) и [обмена ключами](../07-key-exchange/basics.ru.md) опираются на задачи, которые легко решает квантовый компьютер достаточного размера. Постквантовая криптография заменяет их схемами, работающими на обычных процессорах. К концу модуля читатель умеет:

- объяснить, какие алгоритмы под угрозой, а какие нет;
- пользоваться ML-KEM (обмен ключами) и ML-DSA (подпись);
- строить гибридный обмен классического и постквантового;
- оценивать срочность миграции по сроку секретности данных.

## Модель: замок и новый вид отмычки

Квантовый компьютер — не быстрая версия обычного, а машина с другими возможностями. **Алгоритм Шора** ломает RSA, обмен Диффи — Хеллмана и эллиптические кривые за полиномиальное время; **алгоритм Гровера** ускоряет перебор квадратично, то есть «сокращает» ключ вдвое в битах: AES-256 остаётся запасом, AES-128 — ослабевает. Аналогия — замок, для которого изобрели новый вид отмычки: часть замков (асимметричные) открывается легко, остальные (симметричные, хеши) нужно лишь сделать с запасом. **Постквантовая криптография** (post-quantum cryptography, PQC) — схемы, которые на обычном оборудовании основаны на других задачах (решётки) и устойчивы к известным квантовым атакам. Стандарты NIST: **ML-KEM** (FIPS 203) — обмен ключами через инкапсуляцию, **ML-DSA** (FIPS 204) — подпись. Главный стимул спешить — атака «сохрани сейчас, расшифруй потом» (harvest now, decrypt later): трафик записывается сегодня.

```mermaid
flowchart LR
  A["X25519<br/>(классический)"] --> H["HKDF"]
  B["ML-KEM-768<br/>(постквантовый)"] --> H
  H --> K["ключ сеанса<br/>безопасен, пока цел<br/>любой из двух"]
```

## Зачем это нужно

Квантового компьютера, способного взломать RSA-2048, пока нет. Но перехваченный сегодня трафик можно сохранить и расшифровать, когда он появится, а замена алгоритмов в больших системах занимает годы.

## Что под угрозой

| Алгоритм | Квантовая атака | Итог |
|---|---|---|
| RSA, DH, ECDH, ECDSA, Ed25519 | Шор | ломаются |
| AES, ChaCha20 | Гровер | стойкость условно уменьшается вдвое в битах |
| SHA-2, SHA-3 | Гровер и поиск коллизий | достаточно длинный выход устойчив |

```python
for bits in (128, 256):
    print(f"AES-{bits}: about 2^{bits // 2} quantum steps")
```

```text
AES-128: about 2^64 quantum steps
AES-256: about 2^128 quantum steps
```

Это оценка сверху в пользу атакующего: алгоритм Гровера плохо распараллеливается. AES-256 даёт большой запас.

## ML-KEM: инкапсуляция ключа

Отправитель по открытому ключу получает общий секрет и шифротекст; получатель извлекает тот же секрет закрытым ключом.

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
public_key = receiver.public_key()

shared, ciphertext = public_key.encapsulate()
print(len(public_key.public_bytes_raw()), len(ciphertext), len(shared))
print(receiver.decapsulate(ciphertext) == shared)
```

```text
1184 1088 32
True
```

## ML-DSA: подпись

Интерфейс такой же, как у [обычной подписи](../06-digital-signatures/overview.ru.md).

```python
from cryptography.exceptions import InvalidSignature
from cryptography.hazmat.primitives.asymmetric import mldsa

key = mldsa.MLDSA65PrivateKey.generate()
signature = key.sign(b"firmware 2.0")
print(len(key.public_key().public_bytes_raw()), len(signature))
key.public_key().verify(signature, b"firmware 2.0")
try:
    key.public_key().verify(signature, b"firmware 2.1")
except InvalidSignature:
    print("tampered")
```

```text
1952 3309
tampered
```

## Ошибки новичка

- ❌ «Квантовых компьютеров нет, можно не думать» → ✅ учитывать срок секретности данных.
- ❌ «Нужно заменить и AES» → ✅ срочнее всего асимметричная часть.
- ❌ Путать постквантовую криптографию с квантовой → ✅ первая работает на обычном оборудовании.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`): примеры запускались на версии 51.0.1, в которой есть модули `mlkem` и `mldsa`. Запуск: `python app.py`.

## Сценарий: гибридный обмен ключами и срок секретности данных

Клиент и сервер получают ключ сеанса из двух независимых обменов: X25519 (классический) и ML-KEM-768 (постквантовый). Ключи соединяются через HKDF, поэтому итог безопасен, пока цел хотя бы один из обменов. Затем сравниваются размеры данных и применяется простое правило оценки риска «сохрани сейчас — расшифруй потом»: срок секретности плюс срок миграции против времени появления квантового компьютера. Числа в оценке — допущения примера, а не прогноз.

`app.py`:

```python
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ed25519, mlkem, mldsa, x25519
from cryptography.hazmat.primitives.kdf.hkdf import HKDF

def combine(*secrets):
    """Hybrid: the result is safe if ANY of the inputs is unbroken."""
    return HKDF(hashes.SHA256(), length=32, salt=None,
                info=b"hybrid-v1").derive(b"".join(secrets))

# server side: both a classical and a post-quantum key
x_priv = x25519.X25519PrivateKey.generate()
k_priv = mlkem.MLKEM768PrivateKey.generate()

# client side: one exchange of each kind
x_client = x25519.X25519PrivateKey.generate()
classical = x_client.exchange(x_priv.public_key())
pq_secret, pq_ct = k_priv.public_key().encapsulate()
client_key = combine(classical, pq_secret)

# server finishes
server_key = combine(x_priv.exchange(x_client.public_key()), k_priv.decapsulate(pq_ct))
print("hybrid keys match:", client_key == server_key)

# an attacker who breaks X25519 still lacks the ML-KEM secret
print("key recoverable from the classical secret alone:", combine(classical, bytes(32)) == client_key)

# the price: bytes on the wire
print("key exchange bytes: X25519", len(x_client.public_key().public_bytes_raw()),
      "| ML-KEM public key", len(k_priv.public_key().public_bytes_raw()),
      "+ ciphertext", len(pq_ct))

ed = ed25519.Ed25519PrivateKey.generate().sign(b"m")
dsa = mldsa.MLDSA65PrivateKey.generate().sign(b"m")
print("signature bytes: Ed25519", len(ed), "| ML-DSA-65", len(dsa))

# how long must data stay secret? (Mosca's inequality)
def at_risk(shelf_life, migration, years_to_quantum):
    return shelf_life + migration > years_to_quantum

for name, shelf in (("session cookie", 0.01), ("medical record", 30)):
    print(name, "at risk if quantum arrives in 15 years, migration 5:",
          at_risk(shelf, 5, 15))
```

```text
hybrid keys match: True
key recoverable from the classical secret alone: False
key exchange bytes: X25519 32 | ML-KEM public key 1184 + ciphertext 1088
signature bytes: Ed25519 64 | ML-DSA-65 3309
session cookie at risk if quantum arrives in 15 years, migration 5: False
medical record at risk if quantum arrives in 15 years, migration 5: True
```

### Разбор

- Ключи сторон совпали (`True`): клиент получил секрет X25519 вычислением и секрет ML-KEM инкапсуляцией, сервер — обменом и декапсуляцией, и оба свели их через HKDF.
- Ключ нельзя восстановить из одного классического секрета (`False`): противнику, взломавшему X25519 на квантовом компьютере, всё ещё не хватает секрета ML-KEM. Обратное тоже верно: если в ML-KEM найдут слабость, останется защита X25519. Поэтому переход выполняют гибридом.
- Цена — размер. Открытый ключ ML-KEM-768 — 1184 байта, шифротекст — 1088 байт, против 32 байт у X25519. Подпись ML-DSA-65 — 3309 байт против 64 у Ed25519. Это увеличивает рукопожатие и может упираться в ограничения протоколов и устройств.
- Правило «срок секретности + срок миграции > время до квантового компьютера» отмечает риск для медицинской записи (30 лет: `True`), но не для cookie сессии (`False`): данные с долгим сроком защищают в первую очередь, потому что их можно записать сегодня.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| данные должны храниться секретными десятилетиями | гибрид X25519 + ML-KEM уже сейчас | только классический обмен |
| подпись долгоживущих артефактов (прошивки, корневые ключи) | ML-DSA или гибридная подпись | RSA/ECDSA без плана замены |
| шифрование данных | AES-256, ChaCha20-Poly1305 ([модуль 03](../03-symmetric-encryption/basics.ru.md)) | менять симметричный шифр не нужно |
| короткоживущие данные (сессии на минуты) | классический обмен допустим | срочная миграция |
| ограниченные каналы и устройства | учесть рост размеров | вставлять ML-KEM не проверив лимиты |
| готовая защита канала | [TLS](../09-tls/overview.ru.md) с гибридным обменом | собственный протокол |

Сравнение с аналогами: Симметричные шифры и хеши меняются мало: достаточно длинного ключа (256 бит) и выхода. Асимметричная часть меняется целиком, и именно она создаёт «долг» при долгой жизни данных. ML-KEM и ML-DSA основаны на задачах решёток (иные, чем факторизация), поэтому у них иные размеры и профили производительности; гибридный подход страхует и от квантовых атак, и от ошибок в молодых алгоритмах. Параллельно развивается перенос корней доверия ([PKI](../08-pki-and-certificates/overview.ru.md)) и управление ключами ([модуль 10](../10-key-management/overview.ru.md)).

## Попробуйте сами

1. Измените срок секретности `medical record` на 3 года. Изменится ли вывод?
2. Верните из `combine` результат только для `classical`. Что станет с защитой, если X25519 взломан?
3. Какой размер примет ключевой обмен, если взять ML-KEM-1024 вместо 768?

<details>
<summary>Ответы</summary>

1. `False`: 3 + 5 = 8 не больше 15 — по этим допущениям данные успеют стать неактуальными раньше появления квантового компьютера. Срок секретности и срок миграции определяют срочность, а не тип данных.
2. Защита сведётся к X25519: противник с квантовым компьютером восстановит ключ. Гибрид полезен именно тем, что секреты объединяются, а не заменяют друг друга.
3. Больше: у ML-KEM-1024 открытый ключ 1568 байт, шифротекст 1568 байт (проверено запуском).

</details>

## Итоги

- Квантовые компьютеры ломают RSA, Диффи — Хеллмана и эллиптические кривые (Шор); симметричные шифры и хеши ослабляются вдвое по битам (Гровер).
- Стандарты замены: ML-KEM для обмена ключами и ML-DSA для подписи.
- Срочнее всего защитить обмен ключами для долгоживущих данных: их можно записать сегодня.
- Гибридная схема объединяет классический и постквантовый секреты через HKDF.
- Цена перехода — размеры ключей и подписей, нагрузка на протоколы и устройства.

**Дальше:** как все эти примитивы собираются в протоколах — в [модуле 13](../13-protocols/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Обмен ключами](../07-key-exchange/overview.ru.md)

## Источники

- [FIPS 203: ML-KEM](https://csrc.nist.gov/pubs/fips/203/final)
- [FIPS 204: ML-DSA](https://csrc.nist.gov/pubs/fips/204/final)
- [cryptography: ML-KEM](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mlkem/)
- [cryptography: ML-DSA](https://cryptography.io/en/latest/hazmat/primitives/asymmetric/mldsa/)
