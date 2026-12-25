---
title: "Хеш-функции и MAC: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 02-hashes-and-mac
part: 1
tags: [security, cryptography, hashing, sha-256, hmac, merkle-tree]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Хеш-функции и MAC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы криптографии](../01-crypto-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 01](../01-crypto-basics/basics.ru.md) разделил кодирование, хеширование и шифрование и показал, что защита бывает разной. Здесь изучаются два инструмента целостности: хеш-функция и код аутентификации сообщения. К концу модуля читатель умеет:

- объяснить свойства хеш-функции: стойкость к прообразу, второму прообразу и коллизиям;
- считать хеш SHA-256 для данных и потоков;
- понимать, почему обычный хеш не защищает от подмены, и пользоваться HMAC;
- сравнивать подписи безопасно.

## Модель: отпечаток пальца и печать с секретным оттиском

**Хеш-функция** (hash function) превращает данные любой длины в короткий отпечаток фиксированного размера: SHA-256 — 256 бит. Аналогия — отпечаток пальца: он однозначно связан с человеком, но по нему человека не восстановить. Хорошая хеш-функция обладает тремя свойствами: нельзя по отпечатку найти данные (**стойкость к прообразу**), нельзя подобрать другие данные с тем же отпечатком (**ко второму прообразу**) и нельзя найти любую пару разных данных с одним отпечатком (**к коллизиям**). Ещё есть **лавинный эффект**: изменение одного бита меняет примерно половину битов отпечатка. Но хеш никого не удостоверяет: тот, кто меняет данные, пересчитает и хеш. Поэтому добавляют секретный ключ: **HMAC** (hash-based message authentication code) вычисляет отпечаток от пары «ключ + сообщение», и подделать тег без ключа нельзя. Аналогия — печать с оттиском, которым владеет только сервер.

```mermaid
flowchart LR
  M["сообщение"] --> H["SHA-256"] --> D["отпечаток<br/>(любой может пересчитать)"]
  M --> HM["HMAC-SHA256<br/>+ секретный ключ"] --> T["тег<br/>(только владелец ключа)"]
```

## Подготовка к сценарию

Нужен Python 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек (используются только `hashlib`, `hmac`, `json`). Ключ в примере записан в коде ради повторяемости: в реальных системах он хранится вне кода.

## Зачем это нужно

Нужно понять, изменился ли файл, сообщение или запись — не сравнивая всё содержимое.

## Свойства

| Свойство | Что нельзя найти |
|---|---|
| стойкость к прообразу | данные по отпечатку |
| стойкость ко второму прообразу | другие данные с тем же отпечатком, что у заданных |
| стойкость к коллизиям | любую пару разных данных с одним отпечатком |

## SHA-256

```python
import hashlib

a = hashlib.sha256(b"hello").digest()
b = hashlib.sha256(b"hellp").digest()
print(a.hex()[:16], len(a) * 8)
print(b.hex()[:16])
print(sum((x ^ y).bit_count() for x, y in zip(a, b)))
```

```text
2cf24dba5fb0a30e 256
fdd7585e08c4e2af
131
```

Один изменённый символ — и отличается около половины из 256 бит.

Большие данные подают частями:

```python
import hashlib
import io

h = hashlib.sha256()
for chunk in (b"hello ", b"world"):
    h.update(chunk)
print(h.hexdigest() == hashlib.sha256(b"hello world").hexdigest())

stream = io.BytesIO(b"hello world")            # a file opened in "rb" works the same way
print(hashlib.file_digest(stream, "sha256").hexdigest() == h.hexdigest())
```

```text
True
True
```

## HMAC

Если атакующий может заменить и данные, и отпечаток, хеш не поможет. HMAC зависит от секретного ключа:

```python
import hmac
import secrets

key = secrets.token_bytes(32)

def sign(message):
    return hmac.digest(key, message, "sha256")

def verify(message, tag):
    return hmac.compare_digest(sign(message), tag)

tag = sign(b"user=ann")
print(verify(b"user=ann", tag), verify(b"user=admin", tag))
```

```text
True False
```

MAC не скрывает сообщение: он только защищает его от подмены.

## Ошибки новичка

- ❌ «Захешировали — значит зашифровали» → ✅ хеш не расшифровывается, а MAC не скрывает.
- ❌ Брать MD5 или SHA-1 → ✅ SHA-256 или SHA-3.
- ❌ Сравнивать теги `==` → ✅ `hmac.compare_digest`.

## Подготовка к сценарию

Нужен Python 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек (используются только `hashlib`, `hmac`, `json`). Ключ в примере записан в коде ради повторяемости: в реальных системах он хранится вне кода.

## Сценарий: подпись запроса и почему обычный хеш не защищает

Сервер выдаёт клиенту пакет `{body, digest}` и принимает его обратно. Если `digest` — обычный SHA-256 от тела, злоумышленник подменяет тело и пересчитывает хеш: проверка проходит. Если подпись — HMAC-SHA256 с секретным ключом сервера, пересчитать её без ключа нельзя. Затем показано, что подпись нужно привязывать к контексту (метод, путь), и измерено, как быстро находится коллизия усечённого хеша.

`app.py`:

```python
import hashlib
import hmac
import json

SECRET = b"server-side-secret-key-32-bytes!!"

# 1. A bare hash does not authenticate: whoever changes the message simply recomputes it
def bare_package(body):
    return {"body": body, "digest": hashlib.sha256(body).hexdigest()}

package = bare_package(b'{"user":"ann","role":"user"}')
forged_body = b'{"user":"ann","role":"admin"}'
forged = {"body": forged_body, "digest": hashlib.sha256(forged_body).hexdigest()}
check = lambda p: hashlib.sha256(p["body"]).hexdigest() == p["digest"]
print("bare hash accepts the forgery:", check(forged))

# 2. HMAC needs the key: the attacker cannot produce a valid tag
def sign(body):
    return hmac.new(SECRET, body, "sha256").hexdigest()

def verify(body, tag):
    return hmac.compare_digest(sign(body), tag)

tag = sign(package["body"])
print("original verifies:", verify(package["body"], tag))
print("forged body, old tag:", verify(forged_body, tag))
print("forged body, recomputed bare hash as tag:", verify(forged_body, forged["digest"]))

# 3. A tag covers exactly what it was computed over: bind the context to prevent reuse
def sign_request(method, path, body):
    message = json.dumps([method, path, body], separators=(",", ":")).encode()
    return hmac.new(SECRET, message, "sha256").hexdigest()

t = sign_request("POST", "/transfer", "100")
print("same tag for another path:", t == sign_request("POST", "/refund", "100"))

# 4. A truncated hash collides quickly (birthday bound): why length matters
def find_collision(bits):
    seen = {}
    i = 0
    while True:
        h = int.from_bytes(hashlib.sha256(str(i).encode()).digest(), "big") >> (256 - bits)
        if h in seen:
            return seen[h], i, i + 1
        seen[h] = i
        i += 1

for bits in (16, 24, 32):
    a, b, tries = find_collision(bits)
    print(f"{bits}-bit hash: collision after {tries} tries (2^{bits // 2} = {2 ** (bits // 2)})")

# 5. Avalanche: one changed character flips about half of the 256 bits
x, y = hashlib.sha256(b"hello").digest(), hashlib.sha256(b"hellp").digest()
print("bits changed:", sum((p ^ q).bit_count() for p, q in zip(x, y)), "of 256")
```

```text
bare hash accepts the forgery: True
original verifies: True
forged body, old tag: False
forged body, recomputed bare hash as tag: False
same tag for another path: False
16-bit hash: collision after 252 tries (2^8 = 256)
24-bit hash: collision after 8865 tries (2^12 = 4096)
32-bit hash: collision after 95304 tries (2^16 = 65536)
bits changed: 131 of 256
```

### Разбор

- Подмена тела с пересчитанным обычным хешем принята (`True`): хеш защищает только от случайных искажений, потому что любой может вычислить его заново. Целостность при активном противнике требует ключа.
- HMAC: подпись оригинала проходит, а при подменённом теле со старой подписью проверка не проходит. Подпись, пересчитанная обычным хешем, тоже отвергается: без ключа правильный тег не получить. Сравнение выполняет `hmac.compare_digest` — за постоянное время, чтобы по времени ответа нельзя было подобрать тег по байту.
- Подпись, посчитанная только по телу (`100`), годилась бы для любого пути. Когда в сообщение входят метод и путь, тег для `/transfer` не подходит к `/refund`: `same tag for another path: False`. Формат сообщения должен быть однозначным (здесь JSON), иначе разные наборы полей склеиваются в одну строку.
- Усечённые хеши ломаются по парадоксу дней рождения: 16 бит — коллизия за 252 попытки (около `2⁸`), 24 бита — за 8865 (порядка `2¹²`), 32 бита — за 95304 (порядка `2¹⁶`). Для полного SHA-256 нужно порядка `2¹²⁸` попыток, поэтому коллизии практически недостижимы; урезать отпечаток до 32 бит нельзя.
- Изменение одной буквы (`hello` → `hellp`) перевернуло 131 из 256 бит (лавинный эффект): близкие входы дают несвязанные хеши.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| проверить, что скачанный файл не повреждён | SHA-256 и опубликованный отпечаток | MD5, SHA-1: найдены коллизии |
| подписать токен, куки, вебхук между сервисами с общим секретом | HMAC-SHA256 | обычный хеш: подделывается |
| подпись, проверяемая публично (без общего секрета) | цифровая подпись ([модуль 06](../06-digital-signatures/overview.ru.md)) | HMAC: ключ у обеих сторон |
| хранение паролей | медленные функции с солью ([модуль 04](../04-password-storage/overview.ru.md)) | SHA-256: слишком быстрый |
| адрес содержимого, дедупликация | SHA-256 как идентификатор | усечённый хеш: коллизии |
| сравнение тегов | `hmac.compare_digest` | `==`: утечка по времени |

Сравнение с аналогами: Хеш-функции применяются в структурах данных ([хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md) используют быстрые некриптографические хеши, а не SHA-256), в системах контроля версий ([Git](../../../git/overview.ru.md) адресует объекты хешем), в блокчейнах и подписи сертификатов. HMAC лежит в основе подписи вебхуков, токенов JWT с алгоритмом HS256 ([идентификация](../../../identity/overview.ru.md)) и выработки ключей. В отличие от цифровой подписи, у HMAC один общий секрет: проверяющий может и подделать подпись, поэтому HMAC не даёт неотказуемости. Эффект коллизий оценивается парадоксом дней рождения из [комбинаторики](../../../theory-of-computation/modules/03-combinatorics-and-probability/overview.ru.md).

## Попробуйте сами

1. Замените `hmac.compare_digest` на `==` в `verify`. Изменится ли результат опытов и в чём тогда проблема?
2. Запустите `find_collision(40)`. Примерно сколько попыток ожидается?
3. Уберите путь из `sign_request` (оставьте метод и тело). Что станет с отвергнутой подписью `/refund`?

<details>
<summary>Ответы</summary>

1. Результаты опытов не изменятся: оба оператора вернут те же `True` и `False`. Разница в безопасности: `==` может остановиться на первом несовпавшем байте, и по времени ответа атакующий подбирает тег по частям. `compare_digest` сравнивает за постоянное время.
2. Порядка `2²⁰`, то есть около миллиона попыток (по тенденции 252, 8865, 95304 при 16, 24, 32 битах). Коллизия находится за корень от размера пространства, а не за размер.
3. Подпись `/refund` станет равна подписи `/transfer`: `same tag for another path: True`. Запрос на один адрес можно воспроизвести на другом — подпись должна покрывать всё, что влияет на смысл запроса.

</details>

## Итоги

- Хеш-функция даёт отпечаток фиксированной длины; свойства — стойкость к прообразу, второму прообразу и коллизиям, лавинный эффект.
- Обычный хеш не удостоверяет данные: подменивший их пересчитает хеш.
- HMAC добавляет секретный ключ: без него тег подделать нельзя; он защищает целостность, но не скрывает сообщение.
- Теги сравнивают за постоянное время (`hmac.compare_digest`), подпись привязывают ко всему контексту запроса.
- MD5 и SHA-1 для безопасности не используют; отпечаток нельзя усекать до малого числа бит.

**Дальше:** как скрыть данные от посторонних — симметричное шифрование — в [модуле 03](../03-symmetric-encryption/basics.ru.md).

## Связанные материалы

- [Работа с файлами в Python](../../../python/modules/11-files-and-io/overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)

## Источники

- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
- [Python: hmac](https://docs.python.org/3/library/hmac.html)
