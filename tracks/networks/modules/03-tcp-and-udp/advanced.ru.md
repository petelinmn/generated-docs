---
title: "TCP и UDP: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP и UDP: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подтверждения и скользящее окно

Отправитель не ждёт подтверждения каждого сегмента: он держит «в полёте» до **окна** байт. Получатель сообщает, сколько ещё готов принять (**окно получателя**, управление потоком). Подтверждения **кумулятивные**: `ack = N` значит «получил всё до N−1 включительно». Упрощённая модель «вернись на N шагов» (go-back-N) показывает, что происходит при потере:

```python
def go_back_n(n_packets, window, lost):
    """lost: set of packet numbers whose first transmission is lost. Returns the transmission log."""
    base, log, lost = 0, [], set(lost)
    while base < n_packets:
        sent = list(range(base, min(base + window, n_packets)))
        log.append(sent)
        acked = base
        for p in sent:
            if p in lost:
                lost.discard(p)
                break
            acked = p + 1
        base = acked
    return log

print(go_back_n(6, 3, {1}))
```

```text
[[0, 1, 2], [1, 2, 3], [4, 5]]
```

Пакет 1 потерян: окно сдвинулось только до него, пакеты 1 и 2 отправлены повторно. Настоящий TCP умнее: **выборочные подтверждения** (SACK) сообщают, какие сегменты уже получены, и повторяется только потерянное.

## Окно ограничивает скорость

За один RTT отправитель может передать не больше окна: `скорость ≤ окно / RTT`. При окне 65535 байт и RTT 50 мс потолок — около 10,5 Мбит/с, при мегабайтном окне — около 167,8 Мбит/с:

```python
for w in (65535, 1 << 20):
    print(w, round(w * 8 / 0.05 / 1e6, 1))
```

```text
65535 10.5
1048576 167.8
```

Поле окна в заголовке — 16 бит, поэтому для быстрых и длинных каналов используется опция **масштабирования окна** (window scale): оно умножает значение на степень двойки. Окно должно быть не меньше произведения пропускной способности на задержку (см. [Уровни и модели](../01-layers-and-model/advanced.ru.md)).

## Повторная передача и тайм-аут

Если подтверждение не пришло за **RTO** (retransmission timeout), сегмент отправляется заново. RTO считается по измеренным RTT: сглаженное значение `SRTT` и разброс `RTTVAR`, `RTO = SRTT + 4·RTTVAR` (RFC 6298; итог не меньше 1 секунды).

```python
srtt = rttvar = None
for r in (100, 120, 80, 300, 110):                # measured RTTs, ms
    if srtt is None:
        srtt, rttvar = float(r), r / 2
    else:
        rttvar = 0.75 * rttvar + 0.25 * abs(srtt - r)
        srtt = 0.875 * srtt + 0.125 * r
    print(r, round(srtt, 1), round(rttvar, 1), round(srtt + 4 * rttvar, 1))
```

```text
100 100.0 50.0 300.0
120 102.5 42.5 272.5
80 99.7 37.5 249.7
300 124.7 78.2 437.5
110 122.9 62.3 372.2
```

Скачок RTT до 300 мс увеличил разброс и расчётное значение RTO (до применения нижней границы). Кроме тайм-аута, сегмент повторяется быстрее — после трёх одинаковых дублирующих подтверждений (**быстрая повторная передача**, fast retransmit).

## Состояния соединения

У каждого конца соединения есть состояние: `LISTEN` (сервер ждёт), `SYN_SENT` / `SYN_RECEIVED` (рукопожатие), `ESTABLISHED` (обмен данными), затем при закрытии `FIN_WAIT`, `CLOSE_WAIT`, `LAST_ACK`, `TIME_WAIT`. Закрытие — четыре шага: каждая сторона закрывает свою половину отдельно (FIN и ACK в обе стороны).

Сторона, закрывшая соединение первой, остаётся в `TIME_WAIT` на удвоенное максимальное время жизни сегмента (в Linux — 60 секунд). Это защищает от задержавшихся пакетов старого соединения. Если сервер обслуживает много коротких соединений, накапливаются тысячи `TIME_WAIT`; смягчают это переиспользованием соединений (keep-alive) и пулом, а не «хаками» с настройками.

## Алгоритм Нейгла и отложенные подтверждения

**Алгоритм Нейгла** (Nagle) копит мелкие записи и шлёт их одним сегментом, пока не придёт подтверждение предыдущего. Получатель же может **откладывать подтверждения** (delayed ACK), надеясь прицепить их к ответным данным. Вместе они дают паузу порядка десятков миллисекунд для протоколов вида «маленький запрос — маленький ответ». Лечится опцией `TCP_NODELAY`:

```python
import socket

s = socket.socket()
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))
s.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))
```

```text
0
1
```

По умолчанию Нейгл включён (`0`). Для интерактивных протоколов (RPC, базы данных) его обычно отключают.

## UDP: границы и потери

UDP сохраняет границы датаграмм. Если буфер чтения меньше датаграммы, остаток **отбрасывается**:

```python
import socket

rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
addr = rx.getsockname()
tx.sendto(b"one", addr)
tx.sendto(b"two22", addr)
print(rx.recvfrom(100)[0])          # each datagram is delivered whole
print(rx.recvfrom(3)[0])            # buffer smaller than the datagram: the rest is discarded
rx.settimeout(0.2)
try:
    rx.recvfrom(100)
except socket.timeout:
    print("no more data")
```

```text
b'one'
b'two'
no more data
```

Датаграмма `two22` читалась в буфер из трёх байт: получили `two`, а `22` потеряны навсегда.

## Надёжность поверх UDP

Если нужна надёжность без TCP (чтобы не ждать рукопожатия или не стоять в очереди за одним потерянным пакетом), реализуют её сами. Простейшая схема — **stop-and-wait**: отправить сообщение, ждать подтверждения, при тайм-ауте отправить снова. Модель с «потерями» по заданной схеме:

```python
def stop_and_wait(messages, loss_pattern):
    """Send each message until its ACK arrives. loss_pattern[i] tells whether the i-th transmission is lost."""
    sent = 0
    delivered = []
    for msg in messages:
        while True:
            lost = loss_pattern[sent % len(loss_pattern)]
            sent += 1
            if not lost:
                delivered.append(msg)
                break                      # ACK received
            # lost: the timeout fires and we retransmit
    return delivered, sent

print(stop_and_wait(["a", "b", "c"], [False, True, True, False]))
```

```text
(['a', 'b', 'c'], 5)
```

Три сообщения доставлены за пять передач (две потери). Такой подход медленен (по одному сообщению за RTT); поэтому настоящие протоколы (например, QUIC) используют окна и выборочные подтверждения.

## Лучшие практики

- Для TCP вводи собственные границы сообщений: префикс длины или разделитель.
- Ставь тайм-ауты на `connect` и чтение: без них зависший узел блокирует программу навсегда.
- Переиспользуй соединения: рукопожатие стоит RTT, а новое соединение начинает с маленького окна.
- Для UDP ограничивай размер датаграммы: чтобы избежать фрагментации, держи его не больше MTU минус заголовки.

## Частые ошибки

- ❌ Читать `recv(n)` и считать, что пришло ровно n байт → ✅ проверять длину и дочитывать.
- ❌ Не задавать тайм-аут сокета → ✅ `settimeout` или тайм-аут на уровне библиотеки.
- ❌ Использовать UDP «для скорости» и тут же писать собственный TCP → ✅ сначала убедиться, что TCP действительно мешает.

## Сравнение с другими треками

- В [операционных системах](../../../operating-systems/overview.ru.md) сокет — файловый дескриптор, а буферы приёма и отправки живут в ядре.
- В [Python](../../../python/overview.ru.md) работа с сокетами через `socket`; более высокие уровни — `asyncio` и библиотеки.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md)

## Источники

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 6298: Computing TCP's Retransmission Timer](https://www.rfc-editor.org/rfc/rfc6298)
- [RFC 7323: TCP Extensions for High Performance (window scale)](https://www.rfc-editor.org/rfc/rfc7323)
- [RFC 2018: TCP Selective Acknowledgment Options](https://www.rfc-editor.org/rfc/rfc2018)
- [RFC 896: Congestion Control in IP/TCP (алгоритм Нейгла)](https://www.rfc-editor.org/rfc/rfc896)
