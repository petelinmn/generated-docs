---
title: "Внутреннее устройство Redis: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, embstr]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Внутреннее устройство Redis: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../01-redis-basics/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 (`redis:8`), клиент — redis-py 8.2.0 и сырой сокет Python. В скриптах используйте адрес `127.0.0.1`, а не `localhost`.

## Зачем это нужно

Redis кажется простым, пока не встретишь неочевидное: команда `GET` вернула `$-1`, ключ пропал без `DEL`, строка из 45 символов хранится иначе, чем из 10. Всё это следствия нескольких решений: один выполняющий поток, простой текстовый протокол, ленивое и фоновое истечение, компактные кодировки.

## Путь команды

1. Клиент отправляет байты в TCP-сокет.
2. Цикл событий (мультиплексор `epoll`) замечает, что сокет готов к чтению.
3. Сервер разбирает RESP-запрос в список аргументов.
4. Команда **выполняется в основном потоке**, пока она не завершится.
5. Ответ кладётся в выходной буфер клиента и отправляется в сокет.

Из пункта 4 следует главное: пока выполняется одна команда, остальные ждут (подробнее — [модуль 01](../01-redis-basics/advanced.ru.md#однопоточная-модель)).

## Протокол RESP

RESP (REdis Serialization Protocol) — текстовый протокол с префиксами типов. Запрос — массив блоков; `\r\n` завершает каждую строку. Запрос `SET k hi`, затем `GET k`, отправленный в сырой сокет:

```python
import socket

def raw(payload, wait=0.3):
    with socket.create_connection(("127.0.0.1", 6379)) as s:
        s.settimeout(wait); s.sendall(payload); out = b""
        try:
            while chunk := s.recv(65536):
                out += chunk
        except socket.timeout:
            pass
    return out

print(raw(b"*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n*2\r\n$3\r\nGET\r\n$1\r\nk\r\n"))
print(raw(b"GET nokey\r\n"))
print(raw(b"FOO\r\n"))
```

```text
b'+OK\r\n$2\r\nhi\r\n'
b'$-1\r\n'
b"-ERR unknown command 'FOO'\r\n"
```

| Префикс | Тип | Пример из вывода |
|---|---|---|
| `+` | простая строка | `+OK` |
| `-` | ошибка | `-ERR unknown command 'FOO'` |
| `:` | целое | `:1` |
| `$` | блок байтов: длина, затем данные | `$2\r\nhi` |
| `*` | массив: число элементов | `*3` |

- `$-1` означает «нет значения» (null) в RESP2.
- Строка «`GET nokey`» без префиксов — **встроенная команда** (inline): сервер принимает и такой текст, поэтому к Redis можно подключиться через `telnet`.
- Блок несёт длину, поэтому значения бинарно-безопасны: в них могут быть любые байты, включая `\r\n`.

## Цикл событий

В `INFO server` видно, что мультиплексор — `epoll`, а `INFO stats` показывает счётчики цикла:

```text
multiplexing_api: epoll
hz: 10
io_threads_active: 0
eventloop_cycles: 18131
instantaneous_eventloop_cycles_per_sec: 9
```

`hz` — сколько раз в секунду выполняются фоновые задачи (истечение, обслуживание клиентов); по умолчанию `10`. Цикл «просыпается» и по событиям сокетов, поэтому в простое число циклов в секунду близко к `hz`.

## Кодировки строк

Строка бывает трёх видов (`OBJECT ENCODING`):

| Кодировка | Когда |
|---|---|
| `int` | значение — целое, помещающееся в 64 бита |
| `embstr` | короткая строка, хранится вместе с ключом одним блоком |
| `raw` | всё остальное |

```python
r.set("k", "12345");  print(r.object("encoding", "k"))   # int
r.set("k", "a" * 40); print(r.object("encoding", "k"))   # embstr
r.set("k", "a" * 44); print(r.object("encoding", "k"))   # raw
```

```text
int
embstr
raw
```

Граница `embstr` зависит от длины ключа: см. [advanced](advanced.ru.md#порог-embstr).

## Истечение ключей

Ключ с TTL удаляется двумя способами:

- **лениво** — при обращении к ключу сервер видит, что срок вышел, и удаляет его;
- **активно** — периодический цикл (`hz` раз в секунду) проверяет случайные ключи с TTL и удаляет истёкшие.

Замер: 200 000 ключей с `PX 1000`, `DBSIZE` каждые 0,5 с:

```text
0.5 с: 97 979 ключей
1.0 с: 18 778
1.5 с: 4        (остались 4 обычных ключа)
```

Все 200 000 были удалены активным циклом (`expired_keys_active` = 200000), хотя к ключам никто не обращался.

## Частые ошибки новичков

- ❌ Думать, что выполнение параллельно → ✅ команды идут по одной; долгая блокирует остальные.
- ❌ Считать `$-1` ошибкой → ✅ это обычный null (нет ключа).
- ❌ Ожидать, что истёкшие ключи исчезают ровно в момент TTL → ✅ они недоступны сразу, но память освобождается циклом.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). Модули: [01 · Основы](../01-redis-basics/overview.ru.md), [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- Другие треки: [Операционные системы](../../../operating-systems/overview.ru.md), [Сети](../../../networks/overview.ru.md).

## Источники

- [Redis serialization protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [`EXPIRE`](https://redis.io/docs/latest/commands/expire/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/), [`INFO`](https://redis.io/docs/latest/commands/info/)
