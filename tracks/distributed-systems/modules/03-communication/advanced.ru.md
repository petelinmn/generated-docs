---
title: "Коммуникация: продвинутая теория"
lang: ru
track: distributed-systems
kind: module
doc: advanced
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Коммуникация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Шторм повторов

Смоделируем сервер, обрабатывающий 100 запросов за такт; нагрузка — 80 запросов за такт, плюс краткий всплеск в 800 запросов. Клиент ждёт 5 тактов и сдаётся (после чего может повторить), но сервер **не знает**, что клиент сдался, и продолжает тратить мощность на устаревшие запросы.

```python
import random
from collections import deque, defaultdict

def simulate(policy, ticks=200, rate=80, capacity=100, burst_at=10, burst=800, timeout=5, seed=1):
    """A server handles `capacity` requests per tick from a FIFO queue. A client waits `timeout` ticks, then gives up
    (and maybe retries). The server cannot know the client gave up, so it still spends capacity on stale requests."""
    rng = random.Random(seed)
    shed = policy.endswith("+shed")                                 # the server skips requests that are already stale
    policy = policy.removesuffix("+shed")
    queue, retries, expiry, done = deque(), defaultdict(list), defaultdict(list), set()
    next_id = wasted = total_attempts = 0
    for t in range(ticks):
        n_new = rate + (burst if t == burst_at else 0)
        arrivals = [(next_id + i, 0) for i in range(n_new)] + retries.pop(t, [])
        next_id += n_new
        for rid, attempt in arrivals:
            queue.append((rid, t, attempt)); total_attempts += 1
            expiry[t + timeout + 1].append((rid, attempt))             # the client's own timer
        budget = capacity
        while budget and queue:                                     # the server works
            rid, enq, attempt = queue.popleft()
            if t - enq <= timeout and rid not in done:
                done.add(rid); budget -= 1
            else:
                wasted += 1                                         # nobody is waiting for this answer any more
                if not shed: budget -= 1                            # ...but without shedding it still costs a full slot
        for rid, attempt in expiry.pop(t, []):                      # clients whose patience just ran out
            if rid not in done:
                if policy == "immediate" and attempt < 5:
                    retries[t + 1].append((rid, attempt + 1))
                elif policy == "backoff" and attempt < 3:
                    retries[t + 1 + rng.randint(0, 2 ** (attempt + 2))].append((rid, attempt + 1))   # exponential backoff with full jitter
    return {"requests": next_id, "succeeded": len(done), "attempts": total_attempts, "wasted": wasted, "queue_left": len(queue)}
```

```python
# (simulate from above)
for policy in ("none", "immediate", "backoff", "backoff+shed"):
    r = simulate(policy)
    print(f"{policy:>9}: succeeded {r['succeeded']:>5} of {r['requests']}   attempts sent {r['attempts']:>6}   wasted server work {r['wasted']:>6}   queue left {r['queue_left']:>6}")
```

```text
     none: succeeded 15600 of 16800   attempts sent  16800   wasted server work   1200   queue left      0
immediate: succeeded  1400 of 16800   attempts sent  85400   wasted server work  18400   queue left  65600
  backoff: succeeded  1400 of 16800   attempts sent  57850   wasted server work  18400   queue left  38050
backoff+shed: succeeded 16800 of 16800   attempts sent  17140   wasted server work    340   queue left      0
```

- **Без повторов**: всплеск стоил 1200 неудач (запросы, ждавшие слишком долго), но система сама вернулась в норму: очередь пуста.
- **Немедленные повторы** (до 5): 85 400 попыток вместо 16 800, а **успешно — всего 1400** запросов. Повторы добавили нагрузку, очередь заполнилась запросами, на которые клиенты уже не ждут, и перегрузка стала **самоподдерживающейся**: даже после окончания всплеска сервер занят «мёртвой» работой. Такие сбои называют **метастабильными**.
- **Экспоненциальная задержка с дрожанием** (backoff + jitter) снизила число попыток (57 850), но сама по себе не спасла: сервер по-прежнему тратил мощность на устаревшие запросы (18 400 впустую).
- **Задержка + сброс устаревшего** (`backoff+shed`): сервер пропускает запросы, на которые клиент уже не ждёт, не тратя на них слот. Результат — **все 16 800 запросов выполнены** (часть — повтором), попыток лишь 17 140.

Вывод: повторы нужны, но без ограничения они убивают перегруженный сервис; помогают три меры вместе — ограниченные повторы с задержкой и дрожанием, сброс устаревших запросов на сервере и (ниже) автоматический выключатель.

## Экспоненциальная задержка с дрожанием

После n-го неудачного повтора клиент ждёт случайное время от 0 до `min(cap, base · 2ⁿ)` («полное дрожание»):

```python
import random

def backoff_delays(attempts, base=100, cap=5000, rng=None):
    """Exponential backoff with full jitter: sleep a random time in [0, min(cap, base * 2**n)] (milliseconds)."""
    rng = rng or random.Random(0)
    return [rng.randint(0, min(cap, base * 2 ** n)) for n in range(attempts)]
```

```python
# (backoff_delays from above)
print("ceiling per attempt:", [min(5000, 100 * 2 ** n) for n in range(8)])
print("one client's delays:", backoff_delays(8))
# many clients failing at the same moment: how spread out is their next attempt?
same = [100] * 1000                                          # no jitter: everyone sleeps exactly 100 ms
spread = [random.Random(i).randint(0, 100) for i in range(1000)]
print("no jitter : distinct retry times among 1000 clients =", len(set(same)))
print("full jitter: distinct retry times among 1000 clients =", len(set(spread)))
```

```text
ceiling per attempt: [100, 200, 400, 800, 1600, 3200, 5000, 5000]
one client's delays: [49, 194, 215, 41, 530, 2094, 3980, 3317]
no jitter : distinct retry times among 1000 clients = 1
full jitter: distinct retry times among 1000 clients = 101
```

Верхняя граница удваивается и упирается в потолок 5000 мс; случайность разводит клиентов во времени. Если 1000 клиентов упали одновременно и все спят ровно 100 мс, они вернутся **одновременно** (1 различное время) и снова перегрузят сервер; с дрожанием их повторы распределены по 101 различному моменту.

## Автоматический выключатель

**Circuit breaker** прекращает вызывать заведомо неработающий сервис: после нескольких подряд ошибок выключатель **размыкается** (open), и вызовы сразу отклоняются, не нагружая зависший сервис и не занимая потоки клиента. Через некоторое время он пропускает **пробный** вызов (half-open): успех замыкает цепь, ошибка размыкает снова.

```python
class CircuitBreaker:
    """closed -> (too many failures) -> open -> (after `reset_after` calls rejected) -> half-open -> (probe ok) -> closed."""
    def __init__(self, threshold=3, reset_after=4):
        self.state, self.failures, self.rejected = "closed", 0, 0
        self.threshold, self.reset_after = threshold, reset_after

    def call(self, fn):
        if self.state == "open":
            self.rejected += 1
            if self.rejected < self.reset_after:
                return "rejected (fast fail)"
            self.state = "half-open"                               # let one probe through
        try:
            result = fn()
        except Exception:
            self.failures += 1
            if self.state == "half-open" or self.failures >= self.threshold:
                self.state, self.rejected = "open", 0
            return "failed"
        self.state, self.failures = "closed", 0
        return result
```

```python
# (CircuitBreaker from above)
healthy = {"up": False}
def backend():
    if not healthy["up"]:
        raise RuntimeError("down")
    return "ok"

cb, log = CircuitBreaker(), []
for i in range(12):
    if i == 9:
        healthy["up"] = True                                        # the backend recovers
    log.append((i, cb.call(backend), cb.state))
for row in log:
    print(row)
```

```text
(0, 'failed', 'closed')
(1, 'failed', 'closed')
(2, 'failed', 'open')
(3, 'rejected (fast fail)', 'open')
(4, 'rejected (fast fail)', 'open')
(5, 'rejected (fast fail)', 'open')
(6, 'failed', 'open')
(7, 'rejected (fast fail)', 'open')
(8, 'rejected (fast fail)', 'open')
(9, 'rejected (fast fail)', 'open')
(10, 'ok', 'closed')
(11, 'ok', 'closed')
```

Три первых вызова — `failed` (замкнутое состояние), на третьем выключатель размыкается; вызовы 3–5 — быстрый отказ без обращения к сервису; 6-й — пробный, он неудачен, и выключатель снова разомкнут. После восстановления сервиса (вызов 9) пробный вызов 10 успешен и цепь замкнута.

## Дедлайны

Вместо таймаута на каждом звене цепочки используют **дедлайн** (абсолютное время, до которого ответ ещё нужен); его передают дальше (в gRPC — как часть вызова, ⚠️ по документации), и каждый следующий сервис знает, сколько осталось, и не начинает работу, которая не успеет. Это та же идея, что «сброс устаревшего» в симуляции.

## Чек-лист

- Повторять только идемпотентные операции и ограничивать число повторов и общий бюджет (например, ≤ 10% дополнительной нагрузки).
- Экспоненциальная задержка с дрожанием, потолок задержки.
- Сервер отбрасывает запросы, срок которых истёк, и ограничивает очередь.
- Выключатель на вызовах к нестабильным зависимостям.
- Передавайте дедлайн по цепочке вызовов.
- Нагрузочное тестирование с всплесками: проверяйте, вернётся ли система в норму сама.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- Marc Brooker. Timeouts, retries, and backoff with jitter (Amazon Builders' Library)
- Google SRE Book. Addressing Cascading Failures
- Nygard. Release It!, circuit breaker pattern (Pragmatic Bookshelf)
- Birrell, Nelson. Implementing Remote Procedure Calls, ACM TOCS 1984
- Bronson et al. Metastable Failures in Distributed Systems, HotOS 2021
- gRPC documentation: Deadlines
- Python: random
