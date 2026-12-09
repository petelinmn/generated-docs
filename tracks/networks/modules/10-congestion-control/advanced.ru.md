---
title: "Управление перегрузкой: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 10-congestion-control
part: 3
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Управление перегрузкой: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Reno и NewReno

Классическая схема из [основ](basics.ru.md): медленный старт, затем AIMD. Reno при трёх повторных подтверждениях делает быструю повторную передачу и быстрое восстановление; NewReno (RFC 6582) умеет восстанавливаться, если в одном окне потеряно несколько сегментов. Главный недостаток для быстрых длинных путей: после потери окно растёт всего на сегмент за RTT, и на канале с большим BDP возвращение к прежней скорости занимает минуты.

## CUBIC

CUBIC (RFC 9438) — алгоритм по умолчанию в Linux. После потери окно уменьшается до 0,7 от прежнего значения `W_max`, а затем растёт по кубической функции времени от последней потери: быстро вначале, замедляясь около `W_max` (там сеть уже перегружалась), затем осторожно «прощупывая» выше. Рост зависит от времени, а не от числа RTT, поэтому для разных RTT он справедливее, чем у Reno:

```python
C, BETA = 0.4, 0.7                            # constants from RFC 9438


def cubic_window(t, w_max):
    """Window (in segments) t seconds after the last loss; w_max was the window at that loss."""
    k = ((w_max * (1 - BETA)) / C) ** (1 / 3)         # time needed to climb back to w_max
    return C * (t - k) ** 3 + w_max


w_max = 100
print(f"after loss: {w_max * BETA:.0f}")
for t in (0, 2, 4, 6, 8):
    print(f"t={t}s  window={cubic_window(t, w_max):6.1f}")
```

```text
after loss: 70
t=0s  window=  70.0
t=2s  window=  95.6
t=4s  window= 100.0
t=6s  window= 102.3
t=8s  window= 121.7
```

После потери окно 70, через 4 секунды оно возвращается к 100 (почти плоский участок около прежнего максимума), затем снова растёт, всё быстрее.

## Справедливость

AIMD обладает важным свойством: при общем канале потоки сходятся к равным долям. Аддитивный рост не меняет разность окон, а каждое уменьшение вдвое делит её пополам:

```python
def aimd_two_flows(capacity, w1, w2, rounds):
    for _ in range(rounds):
        if w1 + w2 > capacity:                # the link is overloaded: both flows see a loss
            w1, w2 = w1 / 2, w2 / 2
        else:
            w1, w2 = w1 + 1, w2 + 1           # both add one segment per RTT
    return round(w1, 1), round(w2, 1)


# flow 1 starts with 80 segments, flow 2 with 2: the gap halves at each loss
print(aimd_two_flows(100, 80, 2, 0))
print(aimd_two_flows(100, 80, 2, 100))
print(aimd_two_flows(100, 80, 2, 400))
```

```text
(80, 2)
(38.5, 33.6)
(50.0, 50.0)
```

Начав с 80 и 2 сегментов, потоки через 400 раундов выравниваются до 50 и 50. Но справедливость относится к потокам с одинаковым RTT: потоки с меньшим RTT растут быстрее и забирают больше. Кроме того, приложение может открыть несколько соединений и получить большую долю.

## Bufferbloat

Роутеры ставят буферы, чтобы сгладить всплески, но слишком большой буфер у «узкого места» ломает управление перегрузкой на основе потерь: потери появляются, только когда буфер полон, и до этого момента каждый пакет ждёт в очереди. Добавочная задержка равна размеру буфера, делённому на скорость канала:

```python
def queue_delay_ms(buffer_bytes, link_bits_per_second):
    """A full buffer adds buffer / rate of waiting time to every packet."""
    return buffer_bytes * 8 / link_bits_per_second * 1000


link = 10e6                                   # a 10 Mbit/s uplink
for buffer in (15_000, 125_000, 1_000_000):
    print(f"buffer {buffer:>8} B -> {queue_delay_ms(buffer, link):6.0f} ms")
```

```text
buffer    15000 B ->     12 ms
buffer   125000 B ->    100 ms
buffer  1000000 B ->    800 ms
```

Буфер в 1 МБ на канале 10 Мбит/с даёт 800 мс ожидания: загрузка большого файла делает неотзывчивыми звонки и игры. Это и есть **bufferbloat**. Лекарства: умные очереди (AQM), например CoDel и FQ-CoDel (RFC 8289, 8290), и ECN.

## ECN и AQM

**ECN** (Explicit Congestion Notification, RFC 3168): роутер, у которого очередь растёт, не отбрасывает пакет, а помечает его в заголовке IP; получатель сообщает отправителю в TCP, и тот уменьшает окно без потери данных. **AQM** (active queue management) — алгоритмы очередей, которые начинают отбрасывать или помечать пакеты заранее, при росте задержки в очереди, а не при полном буфере.

## BBR

BBR (Bottleneck Bandwidth and Round-trip propagation time) не ждёт потерь. Он оценивает два параметра пути: максимальную скорость доставки (`BtlBw`) и минимальный RTT (`RTprop`), и управляет скоростью отправки (pacing) так, чтобы держать в полёте около BDP, не заполняя очередь:

```python
# (delivered bytes, interval in seconds, RTT in seconds) measured over recent ACKs
samples = [
    (30_000, 0.010, 0.052),
    (62_000, 0.010, 0.051),       # the fastest delivery rate seen: the bottleneck bandwidth
    (45_000, 0.010, 0.088),       # the queue is filling: RTT grows, rate does not
    (61_000, 0.010, 0.120),
]

btl_bw = max(d / dt for d, dt, _ in samples)         # bytes per second
rt_prop = min(rtt for _, _, rtt in samples)           # propagation delay without queueing
bdp = btl_bw * rt_prop
print(f"BtlBw {btl_bw * 8 / 1e6:.0f} Mbit/s, RTprop {rt_prop * 1000:.0f} ms")
print(f"BDP {bdp:.0f} bytes; BBR keeps about 2*BDP = {2 * bdp:.0f} bytes in flight at most")
```

```text
BtlBw 50 Mbit/s, RTprop 51 ms
BDP 316200 bytes; BBR keeps about 2*BDP = 632400 bytes in flight at most
```

Максимум скорости доставки даёт пропускную способность узкого места, минимум RTT — задержку без очереди; их произведение — BDP. Рост RTT при неизменной скорости означает, что растёт очередь, а не канал. BBR хорошо работает на путях со случайными потерями и большим RTT, но его сосуществование с CUBIC на одном узком месте неоднозначно (версии v2 и v3 это исправляют).

## Модель Матиса

Для Reno-подобных алгоритмов установившаяся скорость приближённо равна `1,22 × MSS / (RTT × √p)`, где `p` — доля потерянных пакетов. Скорость не зависит от пропускной способности канала, а только от RTT и потерь:

```python
from math import sqrt


def mathis_mbps(mss, rtt, loss):
    """Mathis model: steady-state throughput of Reno-like TCP, about 1.22 * MSS / (RTT * sqrt(p))."""
    return 1.22 * mss * 8 / (rtt * sqrt(loss)) / 1e6


for loss in (0.01, 0.001, 0.0001):
    print(f"loss {loss:>7.2%}  RTT 20 ms: {mathis_mbps(1460, 0.020, loss):7.1f} Mbit/s"
          f"   RTT 100 ms: {mathis_mbps(1460, 0.100, loss):6.1f} Mbit/s")
```

```text
loss   1.00%  RTT 20 ms:     7.1 Mbit/s   RTT 100 ms:    1.4 Mbit/s
loss   0.10%  RTT 20 ms:    22.5 Mbit/s   RTT 100 ms:    4.5 Mbit/s
loss   0.01%  RTT 20 ms:    71.2 Mbit/s   RTT 100 ms:   14.2 Mbit/s
```

Даже 0,01% потерь при RTT 100 мс ограничивают поток значением около 14 Мбит/с. Поэтому потери и RTT важнее «ширины канала» для скорости одного TCP-потока.

## Лучшие практики

- Измеряйте RTT, потери и окно (`ss -ti` в Linux показывает `cwnd`, `rtt`, `retrans`), прежде чем менять алгоритм.
- Для серверов с клиентами по всему миру проверяйте и CUBIC, и BBR на своей нагрузке.
- Включайте FQ-CoDel или аналог на узких местах (домашний роутер, VPN-шлюз).
- Для коротких передач уменьшайте число RTT: keep-alive, HTTP/2 и HTTP/3, ближайшие точки присутствия (CDN).
- Не меняйте системные параметры TCP «по рецептам из интернета» без измерений.

## Частые ошибки

- ❌ Лечить медленную загрузку увеличением канала, когда ограничивает потеря и RTT → ✅ смотреть модель Матиса и статистику соединения.
- ❌ Увеличивать буферы роутера «чтобы не терять пакеты» → ✅ это приводит к bufferbloat.
- ❌ Открывать десятки параллельных соединений для ускорения → ✅ это нечестно к другим потокам и усиливает перегрузку.

## Сравнение с другими технологиями

- В QUIC ([HTTP/3](../07-http2-http3/overview.ru.md)) управление перегрузкой реализовано в пользовательском пространстве и может быть Reno, CUBIC или BBR; потери определяются по номерам пакетов.
- В [операционных системах](../../../operating-systems/overview.ru.md) алгоритм выбирается на уровне ядра (в Linux — подключаемые модули), а в [Linux](../../../linux/overview.ru.md) это настраивается через `sysctl`.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md)

## Источники

- [RFC 9438: CUBIC](https://www.rfc-editor.org/rfc/rfc9438)
- [RFC 6582: The NewReno Modification](https://www.rfc-editor.org/rfc/rfc6582)
- [RFC 3168: ECN](https://www.rfc-editor.org/rfc/rfc3168)
- [RFC 8289: CoDel](https://www.rfc-editor.org/rfc/rfc8289)
- [BBR: Congestion-Based Congestion Control (ACM Queue)](https://queue.acm.org/detail.cfm?id=3022184)
- [Mathis et al., The Macroscopic Behavior of the TCP Congestion Avoidance Algorithm](https://dl.acm.org/doi/10.1145/263932.264023)
