---
title: "Обнаружение сбоев: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Обнаружение сбоев: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы распределённых систем](../01-fundamentals/basics.ru.md), [Коммуникация](../03-communication/basics.ru.md) · **Время:** ~2 ч

Чтобы заменить упавший узел, переизбрать лидера или перераспределить данные, система должна **заметить** отказ. Но [в сети без гарантий](../01-fundamentals/basics.ru.md) упавший узел неотличим от медленного. **Детектор сбоев** (failure detector) — компонент, который даёт **подозрения**: «возможно, узел N недоступен». Модуль показывает, как они работают и ошибаются, на симуляциях Python 3.14 (генератор случайных чисел с фиксированным зерном, поэтому числа воспроизводимы). Вывод скопирован из запусков.

## О чём этот модуль

Чтобы заменить упавший узел, выбрать нового лидера или перераспределить данные, система должна заметить отказ. Но в сети без гарантий упавший узел неотличим от медленного. Детектор отказов — компонент, который высказывает подозрение, а не знание. Модуль показывает свойства детекторов (полнота и точность), компромисс между скоростью и ложными тревогами и самый опасный сценарий ошибки: «подозреваемый» лидер оказался просто медленным, и теперь лидеров двое. Сквозной пример — ведущий узел записи в хранилище заказов и его замена. Опирается на [модуль 01](../01-fundamentals/basics.ru.md) (тайм-аут неоднозначен) и [модуль 03](../03-communication/basics.ru.md) (повтор и пауза); формулы φ-детектора — в существующем разделе ниже.

К концу модуля читатель умеет:

- сформулировать полноту и точность детектора и объяснить, почему обе нельзя получить полностью;
- выбрать тайм-аут как компромисс между скоростью и ложными срабатываниями;
- показать, как ложное подозрение приводит к двум лидерам;
- объяснить, как токен ограждения (fencing token) защищает хранилище.

## Свойства детектора

Детектор характеризуют двумя свойствами:

- **Полнота** (completeness): настоящий отказ **в конце концов** будет замечен.
- **Точность** (accuracy): живой узел не подозревается ошибочно.

Идеальный детектор в асинхронной сети невозможен: чем быстрее и чувствительнее детектор, тем чаще **ложные срабатывания** (false positives); чем осторожнее — тем **позже** замечает настоящий отказ. Это тот же компромисс таймаута, что в [модуле 01](../01-fundamentals/advanced.ru.md).

## Сердцебиение и таймаут

Простейший детектор: узел раз в период шлёт **сердцебиение** (heartbeat), монитор подозревает узел, если вести нет дольше таймаута. У фиксированного таймаута два недостатка: его нужно подбирать под сеть и он не подстраивается, когда задержки меняются.

## Адаптивный детектор: φ-accrual

**Накопительный детектор** (φ accrual) не выдаёт «жив/мёртв», а вычисляет число φ — насколько **маловероятно**, что молчание ещё нормально, судя по истории интервалов между сердцебиениями: `φ = −log₁₀ P(интервал ещё нормален)`. Приложение само выбирает порог (φ = 8 означает вероятность ошибки 10⁻⁸ в модели). В модели с нормальным распределением порог по φ — это адаптивный таймаут `μ + σ·z`: он растёт в шумной сети и сжимается в спокойной.

```python
import random
from statistics import NormalDist, mean, stdev

def heartbeat_gaps(n, jitter_ms, seed):
    """Intervals between heartbeat arrivals: 100 ms period, normal jitter, 1% of beats delayed by an extra 150 ms."""
    rng = random.Random(seed)
    return [max(1.0, 100 + rng.gauss(0, jitter_ms) + (150 if rng.random() < 0.01 else 0)) for _ in range(n)]

def fixed_threshold(_history, timeout_ms):
    return timeout_ms

def phi_threshold(history, phi):
    """Phi accrual: suspect when P(a gap this long is still normal) < 10**-phi. For a normal model that is a quantile."""
    mu, sigma = mean(history), max(stdev(history), 1.0)
    return NormalDist(mu, sigma).inv_cdf(1 - 10 ** -phi)

def evaluate(gaps, threshold_fn, param, window=100):
    """False alarms while the node is alive; and how long after the last heartbeat a real crash would be noticed."""
    false_alarms, history = 0, list(gaps[:window])
    for gap in gaps[window:]:
        if gap > threshold_fn(history, param):
            false_alarms += 1                                          # the node was alive, the detector gave up on it
        history = (history + [gap])[-window:]
    return false_alarms, threshold_fn(history, param)                  # the second number: time to detect a crash now
```

```python
# (heartbeat_gaps, fixed_threshold, phi_threshold, evaluate from above)
for name, jitter in (("calm network   (jitter 5 ms) ", 5), ("noisy network  (jitter 40 ms)", 40)):
    gaps = heartbeat_gaps(20_000, jitter, seed=11)
    print(name)
    for label, fn, param in (("fixed 250 ms ", fixed_threshold, 250), ("fixed 500 ms ", fixed_threshold, 500),
                             ("phi = 4      ", phi_threshold, 4), ("phi = 8      ", phi_threshold, 8)):
        fa, detect = evaluate(gaps, fn, param)
        print(f"   {label}: false alarms {fa:>4} of {len(gaps)}   crash noticed after about {detect:6.0f} ms")
```

```text
calm network   (jitter 5 ms)
   fixed 250 ms : false alarms  102 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms  211 of 20000   crash noticed after about    160 ms
   phi = 8      : false alarms  193 of 20000   crash noticed after about    190 ms
noisy network  (jitter 40 ms)
   fixed 250 ms : false alarms  103 of 20000   crash noticed after about    250 ms
   fixed 500 ms : false alarms    0 of 20000   crash noticed after about    500 ms
   phi = 4      : false alarms   91 of 20000   crash noticed after about    272 ms
   phi = 8      : false alarms    5 of 20000   crash noticed after about    357 ms
```

Модель: сердцебиение каждые 100 мс, нормальное дрожание, а 1% сердцебиений задержан ещё на 150 мс.

- **Шумная сеть** (дрожание 40 мс): φ = 8 даёт всего 5 ложных тревог из 20 000 и замечает отказ примерно за 357 мс, тогда как фиксированные 250 мс дают 103 ложные тревоги, а безопасные 500 мс — замечают отказ только через 500 мс.
- **Спокойная сеть** (дрожание 5 мс): порог φ = 8 снижается до ~190 мс и отказ замечается быстрее, чем при 250 или 500 мс. Но у детектора здесь **193 ложные тревоги**: 1% задержек по 150 мс — это не нормальное распределение, и модель недооценивает «хвост» (см. [expert](expert.ru.md)).

Урок: адаптивный порог лучше подстраивается под сеть, но его допущения о распределении могут не выполняться.

## Что запомнить

- Детектор сбоев выдаёт подозрения, а не знание.
- Полнота — отказ замечен; точность — нет ложных тревог; обе сразу не получить.
- Фиксированный таймаут — компромисс «скорость против ложных тревог».
- φ-accrual адаптирует порог к наблюдаемым задержкам; допущение о распределении важно.

## Аналогия: дежурный, который не получил отчёт

Дежурный ждёт отчёта от сменного инженера раз в сто минут. Если отчёта нет, возможны две причины: инженер потерял сознание или просто застрял в лифте. Ждать долго — рискуешь оставить систему без присмотра при настоящей аварии; ждать мало — отправишь замену, и инженер, выйдя из лифта, продолжит работу вместе с ней. Чтобы такой «двойной» работы не навредили, у каждой смены есть номер, а склад принимает команды только от самой свежей смены.

```mermaid
sequenceDiagram
    participant A as Leader A
    participant M as Monitor
    participant B as Replica B
    participant S as Storage
    A->>M: heartbeat
    Note over A: pause (GC or crash)
    M->>M: no heartbeat > timeout: suspect A
    M->>B: promote with token 2
    B->>S: write (token 2)
    Note over A: wakes up, still thinks it is leader
    A->>S: write (token 1)
    S-->>A: rejected: 1 < 2
```

## Сценарий: медленный лидер и токен ограждения

Лидер `A` шлёт пульс (heartbeat) каждые 100 мс. В момент 1000 мс он замирает (сборка мусора, перегрузка диска или настоящий отказ). Монитор подозревает `A`, если пульса нет дольше тайм-аута, и назначает лидером `B` с новым токеном (номер «эпохи» лидерства). `Storage` принимает записи и при включённом ограждении отвергает запись с токеном меньше уже виденного. Четыре прогона: настоящий отказ, медленный узел без ограждения, с ограждением и с более длинным тайм-аутом. Скрипт `detect.py` использует только стандартную библиотеку (Python 3.13):

```python
class Storage:
    """A storage that can reject writes with an outdated fencing token."""
    def __init__(self, fencing):
        self.fencing, self.max_token, self.log = fencing, 0, []
    def write(self, who, token, value):
        if self.fencing and token < self.max_token:
            self.log.append(f"  REJECTED {who} (token {token} < {self.max_token})")
            return False
        self.max_token = max(self.max_token, token)
        self.log.append(f"  accepted {who} (token {token}): {value}")
        return True

def simulate(pause_ms, timeout_ms, fencing):
    """Leader A sends a heartbeat every 100 ms; at t=1000 it freezes for pause_ms (a GC pause or a crash).
    A monitor suspects A when no heartbeat arrives for timeout_ms and promotes B with a new token."""
    storage = Storage(fencing)
    token_a, token_b = 1, None
    storage.write("A", token_a, "write #1")
    last_beat, b_promoted_at = 1000, None
    for t in range(1000, 4000, 100):
        a_alive = not (1000 < t < 1000 + pause_ms)           # A is frozen in (1000, 1000 + pause)
        if a_alive:
            last_beat = t
        if b_promoted_at is None and t - last_beat > timeout_ms:
            token_b, b_promoted_at = 2, t                    # the monitor suspects A and promotes B
            storage.write("B", token_b, "write #2")
    if pause_ms < 3000 and b_promoted_at:                    # A wakes up and does not know it was replaced
        storage.write("A", token_a, "write #3 (stale leader)")
    return b_promoted_at, storage.log

for title, pause, timeout, fencing in [
    ("real crash, timeout 300 ms (A never returns)", 99999, 300, False),
    ("slow node (pause 800 ms), timeout 300 ms, no fencing", 800, 300, False),
    ("slow node (pause 800 ms), timeout 300 ms, with fencing", 800, 300, True),
    ("slow node (pause 800 ms), timeout 1000 ms, no fencing", 800, 1000, False),
]:
    promoted, log = simulate(pause, timeout, fencing)
    print(f"{title}\n  B promoted at t={promoted}")
    print("\n".join(log))
```

```text
real crash, timeout 300 ms (A never returns)
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
slow node (pause 800 ms), timeout 300 ms, no fencing
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
  accepted A (token 1): write #3 (stale leader)
slow node (pause 800 ms), timeout 300 ms, with fencing
  B promoted at t=1400
  accepted A (token 1): write #1
  accepted B (token 2): write #2
  REJECTED A (token 1 < 2)
slow node (pause 800 ms), timeout 1000 ms, no fencing
  B promoted at t=None
  accepted A (token 1): write #1
```

### Разбор

- Прогон 1 — настоящий отказ: `B` назначен на 1400 мс (замирание с 1000 мс плюс тайм-аут 300 мс, с шагом проверки 100 мс), записи `A` и `B` идут по порядку. Именно этой скорости хочет достичь короткий тайм-аут: чем он короче, тем быстрее заменяют упавший узел.
- Прогон 2 — тот же тайм-аут, но `A` лишь на 800 мс замирает. Монитор ошибся: `B` назначен на 1400 мс, а в конце проснувшийся `A` без проверок записывает `write #3 (stale leader)`. Два узла считали себя лидерами, и устаревший затёр новые данные: это расщепление мозга (split-brain). Монитор не виноват: он не мог отличить паузу от отказа.
- Прогон 3 — те же условия, но хранилище проверяет токен: запись `A` с токеном 1 отвергнута, потому что уже виден токен 2 (`REJECTED A (token 1 < 2)`). Ошибка подозрения осталась, но вред от неё снят: правильность обеспечивает проверка на стороне ресурса, а не точность детектора. Токен должен выдавать надёжный координатор ([консенсус](../08-consensus-and-raft/basics.ru.md)), иначе два монитора выдадут один номер.
- Прогон 4 — тайм-аут 1000 мс: замена не произошла (`B promoted at t=None`), `A` вернулся и продолжил. Ложной тревоги нет, но и при настоящем отказе замена пришла бы лишь через секунду с лишним (см. «Попробуйте сами»). Длинный тайм-аут покупает точность ценой скорости.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| короткий тайм-аут | быстрое переключение, потеря допустима | ложные тревоги дороги |
| длинный тайм-аут | редкие ложные тревоги | простой дорог |
| φ-детектор (адаптивный) | меняющаяся задержка сети | распределение задержек далеко от нормального |
| токены ограждения | любой лидер с побочными эффектами | ресурс не умеет проверять токен |
| аренда лидерства по времени (lease) | простая схема | сильно расходящиеся часы |

Сравнение: токен ограждения — аналог оптимистичной блокировки в базе данных (версия строки): устаревший писатель не может перезаписать более новое. Аренда лидерства по времени без токена — аналог блокировки без проверки: замороженный процесс просыпается и считает, что замок всё ещё его.

## Попробуйте сами

1. Запустите `simulate(800, 600, False)`. Когда назначится `B` и случится ли запись устаревшего лидера?
2. Запустите `simulate(99999, 1000, False)`. Сколько длится простой при настоящем отказе?
3. Включите ограждение для настоящего отказа: `simulate(99999, 300, True)`. Что изменится?

<details>
<summary>Ответы</summary>

1. `B` назначится на 1700 мс; `A` проснётся на 1800 и запишет устаревшее значение — даже при вдвое большем тайм-ауте пауза в 800 мс приводит к расщеплению. Тайм-аут не отменяет необходимость токена.
2. Замена на 2100 мс, то есть 1100 мс простоя после замирания на 1000 мс: безопасность куплена ценой доступности.
3. Ничего: журнал тот же, потому что `A` не возвращается. Ограждение ничего не стоит в обычном режиме и спасает только при ложном подозрении.

</details>

## Итоги

- Детектор отказов даёт подозрение, а не знание.
- Полнота и точность конфликтуют: быстрый детектор чаще ошибается, осторожный медленнее замечает.
- Ложное подозрение без защиты даёт двух лидеров и расщепление мозга.
- Токен ограждения делает ложное подозрение безвредным; его выдаёт надёжный координатор.

**Дальше:** когда отказ замечен, данные нужно хранить так, чтобы потеря узла их не уничтожила. Это тема модуля [«Основы репликации»](../05-replication-basics/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
