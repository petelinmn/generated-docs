---
title: "Квиз: обмен в реальном времени и RPC"
lang: ru
track: networks
kind: module
doc: quiz
slug: 09-realtime-and-rpc
part: 4
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Квиз: обмен в реальном времени и RPC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

Вспомогательный код для вопросов с кодом (из [основ](basics.ru.md) и [продвинутой теории](advanced.ru.md)):

```python
import base64
import hashlib
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


def encode_frame(opcode, payload, mask_key=None, fin=True):
    head = bytearray([(0x80 if fin else 0) | opcode])
    mask_bit = 0x80 if mask_key else 0
    n = len(payload)
    if n < 126:
        head.append(mask_bit | n)
    elif n < 65536:
        head.append(mask_bit | 126)
        head += struct.pack("!H", n)
    else:
        head.append(mask_bit | 127)
        head += struct.pack("!Q", n)
    if mask_key:
        head += mask_key
        payload = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
    return bytes(head) + payload


def decode_frame(data):
    """Return (fin, opcode, payload, rest)."""
    fin, opcode = bool(data[0] & 0x80), data[0] & 0x0F
    masked, n, pos = bool(data[1] & 0x80), data[1] & 0x7F, 2
    if n == 126:
        (n,) = struct.unpack("!H", data[2:4])
        pos = 4
    elif n == 127:
        (n,) = struct.unpack("!Q", data[2:10])
        pos = 10
    key = None
    if masked:
        key, pos = data[pos:pos + 4], pos + 4
    payload = data[pos:pos + n]
    if key:
        payload = bytes(b ^ key[i % 4] for i, b in enumerate(payload))
    return fin, opcode, payload, data[pos + n:]


```

```python
def parse_sse(text):
    """Yield events from a text/event-stream body; an event ends at a blank line."""
    event, data, last_id = "message", [], None
    for line in text.split("\n"):
        if line == "":
            if data:                                   # blank line dispatches the event
                yield {"event": event, "data": "\n".join(data), "id": last_id}
            event, data = "message", []
        elif line.startswith(":"):
            continue                                   # comment, often used as keep-alive
        else:
            field, _, value = line.partition(":")
            value = value[1:] if value.startswith(" ") else value
            if field == "data":
                data.append(value)
            elif field == "event":
                event = value
            elif field == "id":
                last_id = value                        # stays for later events
    # an event without a final blank line is NOT dispatched

```

```python
import struct


def varint(n):
    out = bytearray()
    while True:
        byte = n & 0x7F
        n >>= 7
        out.append(byte | (0x80 if n else 0))
        if not n:
            return bytes(out)
```

## 1. 🟢 Какой способ подходит, если клиенту нужно только получать уведомления от сервера?

- A) WebSocket, потому что он быстрее всех
- B) SSE: односторонний поток по обычному HTTP с автопереподключением
- C) UDP-сокет в браузере
- D) опрос раз в миллисекунду

<details><summary>Ответ</summary>

**B.** SSE проще WebSocket для сценария «только слушать»: переподключение и `Last-Event-ID` уже встроены. Опрос раз в миллисекунду расточителен.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Каким ответом сервер соглашается на WebSocket?

- A) `200 OK` с телом `websocket`
- B) `101 Switching Protocols` с заголовком `Sec-WebSocket-Accept`
- C) `301 Moved Permanently`
- D) `426 Upgrade Required`

<details><summary>Ответ</summary>

**B.** `Sec-WebSocket-Accept` вычисляется из ключа клиента, и после ответа 101 соединение переходит на кадры WebSocket.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что обязательно делает клиент WebSocket с кадрами, которые отправляет?

- A) шифрует их ключом сервера
- B) маскирует 4-байтовым ключом
- C) сжимает gzip
- D) разбивает на кадры по 125 байт

<details><summary>Ответ</summary>

**B.** Маскирование обязательно для клиента (сервер свои кадры не маскирует). Это не шифрование.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Когда SSE-событие считается доставленным?

- A) как только отправлена строка `data:`
- B) когда после его полей пришла пустая строка
- C) когда пришёл `id`
- D) когда закрыто соединение

<details><summary>Ответ</summary>

**B.** Пустая строка завершает событие; событие без неё не диспетчеризуется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выведет код?

```python
print(list(parse_sse("data: a\n\ndata: b\ndata: c\n\ndata: d")))
```

<details><summary>Ответ</summary>

```text
[{'event': 'message', 'data': 'a', 'id': None}, {'event': 'message', 'data': 'b\nc', 'id': None}]
```

Две строки `data` одного события склеиваются через перевод строки. Событие `d` не завершено пустой строкой, поэтому его нет в результате.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает получатель, когда в середине фрагментированного сообщения приходит ping?

- A) закрывает соединение
- B) сбрасывает накопленные фрагменты
- C) отвечает pong с теми же данными и продолжает собирать сообщение
- D) игнорирует ping

<details><summary>Ответ</summary>

**C.** Управляющие кадры могут вклиниваться между фрагментами и не прерывают сообщение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что выведет код?

```python
frame = encode_frame(BINARY, bytes(200), mask_key=b"abcd")
print(len(frame) - 200)
```

<details><summary>Ответ</summary>

```text
8
```

200 байт не помещаются в 7-битную длину, поэтому добавляются 2 байта длины (всего 2 + 2 = 4 байта заголовка), а маскированный кадр добавляет ещё 4 байта ключа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем в RPC нужен идентификатор запроса?

- A) для шифрования
- B) чтобы связывать ответ с запросом, когда ответы приходят в произвольном порядке
- C) чтобы сервер знал IP клиента
- D) идентификатор нужен только для отладки

<details><summary>Ответ</summary>

**B.** Именно так одно соединение несёт множество одновременных вызовов без блокировки быстрых медленными.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет код?

```python
print(varint(127).hex(), varint(128).hex())
```

<details><summary>Ответ</summary>

```text
7f 8001
```

127 помещается в 7 бит (`7f`), а 128 требует двух байт: младшие 7 бит `00` с признаком продолжения (`80`) и затем `01`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Найди ошибку в рассуждении

«Вызов `transfer(100)` завершился таймаутом, значит, сервер его не выполнил, и можно безопасно повторить».

<details><summary>Ответ</summary>

Таймаут говорит лишь о том, что клиент не дождался ответа. Сервер мог выполнить операцию, а ответ потерялся. Повтор выполнит перевод дважды. Нужна идемпотентность: ключ идемпотентности, по которому сервер распознает повтор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что неверно?

- [ ] A) в текстовом кадре WebSocket допустим только валидный UTF-8
- [ ] B) `int32` со значением `-1` в Protocol Buffers занимает 10 байт
- [ ] C) маска WebSocket защищает данные от подслушивания
- [ ] D) код закрытия `1006` не передаётся по сети

<details><summary>Ответ</summary>

**C.** Ключ маски передаётся в самом кадре, так что это не шифрование; маска защищает прозрачные прокси от «подсунутых» запросов. Для конфиденциальности нужен `wss://` (TLS). Остальные утверждения верны.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос

Чат на WebSocket работает на трёх серверах за балансировщиком. Пользователи жалуются, что часть сообщений не доходит до участников комнаты, а после деплоя все разом переподключаются и сервис падает. Что предложишь?

<details><summary>Ключевые пункты ответа</summary>

- Общая шина (Redis pub/sub, брокер): сообщение, пришедшее на один сервер, попадает ко всем.
- Балансировщик с поддержкой долгоживущих соединений и плавным «выводом» серверов (connection draining).
- Переподключение клиентов с нарастающей паузой и случайным разбросом, чтобы не создавать лавину.
- Порядковые номера сообщений и повторная синхронизация после переподключения.
- Heartbeat, лимиты размера сообщения и очереди отправки на клиента.

</details>
