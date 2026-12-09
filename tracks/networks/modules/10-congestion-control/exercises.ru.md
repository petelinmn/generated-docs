---
title: "Упражнения: управление перегрузкой"
lang: ru
track: networks
kind: module
doc: exercises
slug: 10-congestion-control
part: 4
tags: [networking, congestion-control, tcp, slow-start, aimd, cubic, bbr, bufferbloat, bdp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: управление перегрузкой

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Окно и скорость

**Задача:** напиши `required_window(bits_per_second, rtt)` (сколько байтов должно быть в полёте) и `max_throughput_mbps(window_bytes, rtt)`. Для канала 1 Гбит/с и RTT 80 мс найди нужное окно, скорость при окне 65 535 байт и при том же окне с масштабированием 2^7.

**Ожидаемый результат:**

```text
10000000.0
6.6
839
```

<details><summary>Подсказка</summary>

BDP = `бит/с / 8 × RTT`; скорость = `окно × 8 / RTT`, затем переведи в Мбит/с.

</details>

<details><summary>Решение</summary>

```python
def required_window(bits_per_second, rtt):
    """Bytes in flight needed to keep the path full."""
    return bits_per_second / 8 * rtt


def max_throughput_mbps(window_bytes, rtt):
    return window_bytes * 8 / rtt / 1e6


print(required_window(1e9, 0.080))                       # 1 Gbit/s, 80 ms (transcontinental)
print(round(max_throughput_mbps(65535, 0.080), 1))        # the classic 64 KB window
print(round(max_throughput_mbps(65535 << 7, 0.080)))      # window scale 7 (RFC 7323): x128
```

```text
10000000.0
6.6
839
```

</details>

## 2. 🟡 Раунды передачи

**Задача:** напиши `transfer_rounds(total, initial=10, ssthresh=64, rwnd=None)`: сколько RTT нужно, чтобы отправить `total` байт: медленный старт до `ssthresh`, затем +1 сегмент за RTT; окно ограничено `rwnd` (в сегментах), если оно задано. Сегмент — 1460 байт.

**Ожидаемый результат:**

```text
13
73
173
```

(для 1 МБ, 10 МБ и 10 МБ с `rwnd=40`)

<details><summary>Подсказка</summary>

В каждом раунде отправляется `min(cwnd, rwnd)` сегментов; затем `cwnd` растёт по правилам фазы.

</details>

<details><summary>Решение</summary>

```python
MSS = 1460


def transfer_rounds(total, initial=10, ssthresh=64, rwnd=None):
    """Round trips to send `total` bytes: slow start up to ssthresh, then +1 segment per RTT."""
    cwnd, sent, rounds = initial, 0, 0
    while sent < total:
        window = cwnd if rwnd is None else min(cwnd, rwnd)   # the receiver may limit us
        sent += window * MSS
        rounds += 1
        cwnd = min(cwnd * 2, ssthresh) if cwnd < ssthresh else cwnd + 1
    return rounds


print(transfer_rounds(1_000_000))
print(transfer_rounds(10_000_000))
print(transfer_rounds(10_000_000, rwnd=40))
```

```text
13
73
173
```

</details>

## 3. 🔴 Правило буфера

**Задача:** смоделируй «пилу» одного потока Reno на узком месте: ёмкость пути `bdp + buffer` сегментов, окно меняется между `ёмкость/2` и `ёмкость`. Посчитай среднюю загрузку канала `min(окно, bdp) / bdp` при `bdp = 100` и буфере 0, 50 и 100 сегментов.

**Ожидаемый результат:**

```text
buffer =   0 segments: 75%
buffer =  50 segments: 96%
buffer = 100 segments: 100%
```

<details><summary>Подсказка</summary>

Усредни `min(w, bdp)` по всем целым `w` от `ёмкость // 2` до `ёмкость`.

</details>

<details><summary>Решение</summary>

```python
def utilization(bdp, buffer):
    """Average link utilization of one Reno flow in steady state.
    The window saws between capacity/2 and capacity, capacity = bdp + buffer (in segments)."""
    capacity = bdp + buffer
    low, high = capacity // 2, capacity
    windows = range(low, high + 1)
    return sum(min(w, bdp) for w in windows) / len(windows) / bdp


bdp = 100
for buffer in (0, 50, 100):
    print(f"buffer = {buffer:>3} segments: {utilization(bdp, buffer):.0%}")
```

```text
buffer =   0 segments: 75%
buffer =  50 segments: 96%
buffer = 100 segments: 100%
```

При буфере, равном BDP, окно никогда не падает ниже BDP, и канал всегда заполнен.

</details>
