---
title: "Управление перегрузкой: основы"
lang: ru
track: networks
kind: module
doc: basics
slug: 10-congestion-control
part: 1
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Управление перегрузкой: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Отправитель не знает, какую скорость выдержит сеть на всём пути: роутеры между ним и получателем общие со многими другими. Если все шлют слишком много, очереди в роутерах переполняются, пакеты отбрасываются, TCP повторяет их, нагрузка растёт ещё сильнее. Чтобы этого не происходило, TCP сам подбирает скорость по косвенным признакам: подтверждения приходят или нет, как меняется задержка.

## Окна: что ограничивает отправителя

У TCP-отправителя есть два ограничения на число неподтверждённых байтов:

- **окно получателя** `rwnd` — сколько получатель готов принять (оно приходит в заголовках TCP, подробнее в [TCP и UDP](../03-tcp-and-udp/basics.ru.md));
- **окно перегрузки** `cwnd` — оценка отправителя, сколько выдержит сеть; оно существует только у отправителя и по сети не передаётся.

В полёте может быть не больше `min(cwnd, rwnd)` байтов. Данные отправляются по одному окну за время круговой задержки (RTT), поэтому скорость `≈ окно / RTT`.

## Произведение пропускной способности на задержку

Чтобы канал был заполнен, в нём должно «лететь» ровно столько данных, сколько вмещает путь: **BDP = пропускная способность × RTT**. Если окно меньше BDP, отправитель простаивает в ожидании подтверждений, и скорость определяется окном, а не каналом:

```python
def bdp_bytes(bits_per_second, rtt_seconds):
    """Bandwidth-delay product: how many bytes must be in flight to fill the path."""
    return bits_per_second / 8 * rtt_seconds


link, rtt = 100e6, 0.050                      # 100 Mbit/s, 50 ms round trip
print(f"BDP: {bdp_bytes(link, rtt):.0f} bytes")

# throughput is capped by window / RTT, whatever the link speed is
for window in (65535, 625000):
    print(f"window {window:>6} B -> {window * 8 / rtt / 1e6:6.1f} Mbit/s")
```

```text
BDP: 625000 bytes
window  65535 B ->   10.5 Mbit/s
window 625000 B ->  100.0 Mbit/s
```

Для канала 100 Мбит/с с RTT 50 мс нужно 625 000 байт в полёте. Классическое окно 65 535 байт (максимум без масштабирования окна, RFC 7323) даёт всего 10,5 Мбит/с — на любом канале.

## Медленный старт

Пока у отправителя нет сведений о сети, он начинает с небольшого окна (в современных системах начальное окно — 10 сегментов, RFC 6928) и **удваивает** его каждый RTT: каждое подтверждение увеличивает `cwnd` на сегмент. Название «медленный» историческое: по сравнению с отправкой всего окна сразу это осторожно, но рост экспоненциальный. Сколько круговых задержек нужно, чтобы передать данные разного размера при начальных окнах 10 и 3 сегмента (сегмент — 1460 байт):

```python
MSS = 1460                                    # typical payload of one segment in bytes


def rounds_to_send(total_bytes, initial_window):
    """Slow start: cwnd (in segments) doubles every round trip; no loss, no limits."""
    cwnd, sent, rounds = initial_window, 0, 0
    while sent < total_bytes:
        sent += cwnd * MSS
        cwnd *= 2
        rounds += 1
    return rounds


for size in (10_000, 100_000, 1_000_000):
    print(size, rounds_to_send(size, 10), rounds_to_send(size, 3))    # IW10 (RFC 6928) vs IW3
```

```text
10000 1 2
100000 3 5
1000000 7 8
```

Файл в 100 КБ уходит за 3 RTT при начальном окне 10 и за 5 — при 3. Отсюда важный вывод: короткие передачи (веб-страницы, API-ответы) почти целиком проходят в медленном старте, и их время определяется числом RTT, а не пропускной способностью.

## Предотвращение перегрузки и AIMD

Медленный старт идёт до **порога** `ssthresh`, затем окно растёт линейно, **на один сегмент за RTT** (предотвращение перегрузки). Когда отправитель замечает потерю, он считает, что сеть перегружена, и **вдвое уменьшает** окно. Это правило называется **AIMD** (additive increase, multiplicative decrease: аддитивное увеличение, мультипликативное уменьшение). Модель на уровне круговых задержек: канал вмещает 64 сегмента (путь плюс очередь), потери случаются при превышении:

```python
def reno(capacity, rounds, initial=10):
    """Per-round-trip model of TCP Reno on a path that holds `capacity` segments."""
    cwnd, ssthresh, history = initial, 10_000, []
    for _ in range(rounds):
        history.append(cwnd)
        if cwnd > capacity:                   # the queue overflowed: a loss was detected
            ssthresh = max(cwnd // 2, 2)      # multiplicative decrease
            cwnd = ssthresh
        elif cwnd < ssthresh:
            cwnd = min(cwnd * 2, ssthresh)    # slow start: exponential growth
        else:
            cwnd += 1                         # congestion avoidance: +1 segment per RTT
    return history


print(reno(capacity=64, rounds=40))
```

```text
[10, 20, 40, 80, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41]
```

Окно удваивается (10, 20, 40, 80), на 80 превышает ёмкость 64, при потере порог становится 40 и окно уменьшается до него, затем линейно растёт до 65 и снова падает до 32. Такой «пила» — характерный вид графика окна TCP Reno.

## Как отправитель узнаёт о потере

- **Тайм-аут** повторной передачи: подтверждение не пришло за расчётное время; самый тяжёлый сигнал, окно возвращается к минимуму.
- **Три повторных подтверждения** (duplicate ACK): получатель продолжает подтверждать последний полученный подряд сегмент, значит, один сегмент потерялся, а следующие дошли. Отправитель повторяет потерянный сегмент сразу (быстрая повторная передача, fast retransmit) и лишь уменьшает окно вдвое.
- Современные алгоритмы также используют рост RTT и метки ECN (см. [продвинутую теорию](advanced.ru.md)).

## Ошибки новичков

- ❌ Считать, что скорость определяется только пропускной способностью канала → ✅ она ограничена окном и RTT: `окно / RTT`.
- ❌ Ожидать, что короткий запрос разгонится до скорости канала → ✅ он завершится ещё в медленном старте.
- ❌ Путать `rwnd` и `cwnd` → ✅ первое объявляет получатель, второе вычисляет отправитель.
- ❌ Считать любую потерю признаком перегрузки → ✅ на беспроводных каналах потери бывают случайными, но классические алгоритмы всё равно сбрасывают окно.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md)

## Источники

- [RFC 5681: TCP Congestion Control](https://www.rfc-editor.org/rfc/rfc5681)
- [RFC 6928: Increasing TCP's Initial Window](https://www.rfc-editor.org/rfc/rfc6928)
- [RFC 7323: TCP Extensions for High Performance](https://www.rfc-editor.org/rfc/rfc7323)
- [Van Jacobson, Congestion Avoidance and Control (1988)](https://ee.lbl.gov/papers/congavoid.pdf)
