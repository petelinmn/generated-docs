---
title: "Устойчивость: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Устойчивость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В монолите вызов функции либо работает, либо бросает исключение. Вызов через сеть может не дойти, дойти и не получить ответ, ответить через минуту или ответить ошибкой, и вызывающий не всегда отличит эти случаи ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)). Модуль разбирает приёмы, которые не дают сбою одной зависимости обрушить всю систему.

Из прошлых модулей нужны синхронные вызовы и их цена ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)), доступность цепочки ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)) и роль шлюза на входе ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)). К концу модуля читатель умеет:

- объяснить, зачем нужен таймаут, и выбрать разумный;
- настроить повторы так, чтобы они помогали, а не вредили;
- описать состояния circuit breaker и показать, как он защищает зависимость;
- изолировать зависимости bulkhead и придумать fallback.

## Таймаут: предел ожидания

Аналогия: очередь в кассу. Если кассир завис, а вы стоите без ограничения, вы потеряете день. Разумно решить заранее: «жду пять минут, потом ухожу». **Таймаут** — предел ожидания ответа: по его истечении вызов считается неудавшимся. Без таймаута зависший сервис удерживает потоки и соединения вызывающего, они исчерпываются, и отказывает уже вызывающий сервис, а потом и его вызывающие: каскад.

Правила выбора: таймаут меньше общего бюджета запроса (если пользователь ждёт две секунды, на цепочку из трёх вызовов нельзя отдавать по две секунды), больше обычного времени ответа (по высоким процентилям, например p99, иначе нормальные ответы будут обрываться) и задан на **каждый** сетевой вызов.

## Повтор: лечит случайные сбои

Многие сбои кратковременны: потерянный пакет, перезапуск экземпляра. **Повтор** (retry) — вторая попытка того же вызова.

```python
import random

def call_with_retries(p_fail, retries, rnd):
    for attempt in range(1 + retries):
        if rnd.random() >= p_fail:
            return True, attempt + 1
    return False, 1 + retries

rnd = random.Random(1)
for retries in (0, 1, 3):
    results = [call_with_retries(0.3, retries, rnd) for _ in range(10_000)]
    ok = sum(r[0] for r in results) / len(results)
    attempts = sum(r[1] for r in results) / len(results)
    print(f"retries={retries}: success {ok:.1%}, attempts per request {attempts:.2f}")

# When the dependency is completely down, retries only multiply the load.
rnd = random.Random(1)
total = sum(call_with_retries(1.0, 3, rnd)[1] for _ in range(1000))
print("dependency down, 1000 requests with 3 retries ->", total, "calls hit the dependency")
```

Вывод:

```text
retries=0: success 69.8%, attempts per request 1.00
retries=1: success 91.1%, attempts per request 1.30
retries=3: success 99.2%, attempts per request 1.42
dependency down, 1000 requests with 3 retries -> 4000 calls hit the dependency
```

### Разбор

- Без повторов при 30 % отказов успешно 69,8 % запросов. Один повтор поднимает успех до 91,1 %, три повтора — до 99,2 %. Теория это подтверждает: при независимых отказах вероятность неудачи падает как `0,3^(повторы+1)`.
- Цена: среднее число обращений растёт с 1,00 до 1,42: нагрузка на зависимость вырастает лишь на 42 %, потому что большинство запросов удаётся с первой попытки.
- Последняя строка показывает обратную сторону. Если зависимость **полностью недоступна**, каждый из 1000 запросов делает четыре обращения, и на упавший сервис приходится 4000 вызовов вместо 1000. Нагрузка вырастает вчетверо ровно тогда, когда сервису нужен покой. Это **шторм повторов** (retry storm).
- Вывод: повтор полезен при коротких сбоях и вреден при длительных. Чтобы не усиливать сбой, повторы ограничивают числом попыток, делают с растущей задержкой и дополняют circuit breaker.

## Экспоненциальная задержка и jitter

Повторять сразу же бессмысленно: зависимость ещё не успела восстановиться. **Экспоненциальная задержка** (exponential backoff) растит паузу перед каждой следующей попыткой: 0,1 с, 0,2 с, 0,4 с и так далее до предела. Но если много клиентов потерпели сбой в один момент, они и повторят в одни и те же моменты, создавая пики. Случайность — **jitter** — разбрасывает повторы по времени.

```python
import random

def backoff_delays(attempts, base=0.1, cap=5.0, jitter=True, seed=3):
    rnd = random.Random(seed)
    out = []
    for n in range(attempts):
        ceiling = min(cap, base * 2 ** n)
        out.append(round(rnd.uniform(0, ceiling) if jitter else ceiling, 2))
    return out

print("exponential:        ", backoff_delays(7, jitter=False))
print("with full jitter:   ", backoff_delays(7, jitter=True))

# Why jitter: 1000 clients that failed at the same moment retry at the same moments
def busiest_second(jitter, clients=1000, seed=4):
    rnd = random.Random(seed)
    hits = {}
    for _ in range(clients):
        delay = rnd.uniform(0, 1.0) if jitter else 1.0   # first retry after ~1 s
        hits[int(delay * 10)] = hits.get(int(delay * 10), 0) + 1
    return max(hits.values())
print("peak retries in one 100 ms slot, no jitter:", busiest_second(False))
print("peak retries in one 100 ms slot, jitter:   ", busiest_second(True))
```

Вывод:

```text
exponential:         [0.1, 0.2, 0.4, 0.8, 1.6, 3.2, 5.0]
with full jitter:    [0.02, 0.11, 0.15, 0.48, 1.0, 0.21, 0.07]
peak retries in one 100 ms slot, no jitter: 1000
peak retries in one 100 ms slot, jitter:    120
```

### Разбор

- Строка `exponential`: паузы удваиваются и упираются в предел 5 секунд (последний элемент).
- Строка `with full jitter`: каждая пауза случайна от нуля до текущего предела, поэтому разные клиенты ждут по-разному.
- Пик повторов: без jitter все 1000 клиентов приходят в один и тот же 100-миллисекундный интервал (1000), с jitter самый загруженный интервал получает около 120. Нагрузка на восстанавливающуюся зависимость сглажена почти в восемь раз.

## Circuit breaker: перестать бить по упавшему

**Circuit breaker** (автоматический выключатель) — компонент, который после серии отказов перестаёт вызывать зависимость и сразу возвращает ошибку. Работает как предохранитель в электрощите. Три состояния:

```mermaid
stateDiagram-v2
    [*] --> Закрыт
    Закрыт --> Открыт: N отказов подряд
    Открыт --> Полуоткрыт: прошла пауза
    Полуоткрыт --> Закрыт: пробный вызов удался
    Полуоткрыт --> Открыт: пробный вызов не удался
```

- **закрыт**: вызовы идут как обычно, отказы считаются;
- **открыт**: вызовы не идут, сразу «быстрый отказ»; зависимость отдыхает;
- **полуоткрыт**: после паузы пропускается пробный вызов: успех закрывает выключатель, неудача снова открывает.

```python
class CircuitBreaker:
    """closed -> open after N failures; open -> half-open after a pause; half-open -> closed on success."""
    def __init__(self, threshold=3, pause=10):
        self.threshold, self.pause = threshold, pause
        self.state, self.failures, self.opened_at, self.now = "closed", 0, 0, 0

    def call(self, fn):
        if self.state == "open":
            if self.now - self.opened_at < self.pause:
                raise RuntimeError("circuit open: failing fast")
            self.state = "half-open"
        try:
            result = fn()
        except ConnectionError:
            self.failures += 1
            if self.state == "half-open" or self.failures >= self.threshold:
                self.state, self.opened_at = "open", self.now
            raise
        self.failures, self.state = 0, "closed"
        return result

healthy = False
dependency_calls = 0
def dependency():
    global dependency_calls
    dependency_calls += 1
    if not healthy: raise ConnectionError("down")
    return "ok"

cb = CircuitBreaker()
log = []
for t in range(0, 26):
    cb.now = t
    if t == 20: healthy = True
    try:
        cb.call(dependency); outcome = "ok"
    except ConnectionError: outcome = "fail"
    except RuntimeError: outcome = "fast-fail"
    log.append((t, cb.state, outcome))
for t, state, outcome in log:
    if t in (0, 1, 2, 3, 12, 13, 21, 22, 23):
        print(f"t={t:>2} state={state:<9} {outcome}")
print("calls that reached the dependency:", dependency_calls, "of", len(log))
```

Вывод:

```text
t= 0 state=closed    fail
t= 1 state=closed    fail
t= 2 state=open      fail
t= 3 state=open      fast-fail
t=12 state=open      fail
t=13 state=open      fast-fail
t=21 state=open      fast-fail
t=22 state=closed    ok
t=23 state=closed    ok
calls that reached the dependency: 8 of 26
```

### Разбор

- На `t=0` и `t=1` вызовы терпят неудачу, выключатель закрыт и считает отказы. Третья неудача (`t=2`) открывает его.
- На `t=3` вызов не доходит до зависимости: `fast-fail`. Ответ мгновенный, потоки не заняты, зависимости не нагружена.
- На `t=12` прошла пауза: выключатель полуоткрыт и делает пробный вызов, он снова неудачен (зависимость ещё не восстановлена), и выключатель открывается снова на новую паузу.
- Зависимость восстановилась на `t=20`, но до конца паузы вызовы всё ещё отклоняются (`t=21`: `fast-fail`).
- На `t=22` пробный вызов удался, выключатель закрылся, дальше всё работает (`ok`).
- Итог: до зависимости дошли только 8 вызовов из 26 (`calls that reached the dependency`), остальные были отклонены мгновенно.

## Bulkhead: переборки

Корабль делят переборками, чтобы пробоина затопила один отсек, а не всё судно. **Bulkhead** — изоляция ресурсов: у каждой зависимости свой пул потоков или соединений. Тогда медленный сервис занимает только свои потоки.

```python
# Bulkhead: a slow dependency must not use up the threads that fast calls need.
def run(pool_for_slow, total_threads=10, slow_calls=30, fast_calls=30):
    """Each slow call holds a thread for the whole period; fast calls need a free thread."""
    slow_capacity = pool_for_slow if pool_for_slow is not None else total_threads
    slow_running = min(slow_calls, slow_capacity)           # slow calls grab threads first
    free_for_fast = total_threads - slow_running
    return min(fast_calls, free_for_fast), fast_calls

for name, limit in (("shared pool, no bulkhead", None), ("bulkhead: slow gets 4 threads", 4)):
    served, total = run(limit)
    print(f"{name:30}: fast calls served {served}/{total}")
```

Вывод:

```text
shared pool, no bulkhead      : fast calls served 0/30
bulkhead: slow gets 4 threads : fast calls served 6/30
```

### Разбор

- Общий пул из 10 потоков: 30 вызовов к медленной зависимости захватывают все 10, быстрым вызовам не достаётся ни одного (`0/30`). Сервис фактически упал, хотя быстрые зависимости здоровы.
- С bulkhead медленная зависимость получает не более 4 потоков, остальные 6 доступны быстрым вызовам (`6/30` обслужены одновременно, остальные ждут своей очереди, но система жива).
- Платой служит неэффективное использование: часть потоков простаивает, когда у одной зависимости пик. Размеры пулов подбирают по нагрузке.

## Fallback: запасной ответ

Когда вызов не удался, лучше дать запасной ответ, чем ошибку: рекомендации из кэша, общий список вместо персонального, «цена по умолчанию», упрощённый режим. Fallback должен быть осознанным: возвращать устаревшую цену при оформлении платежа нельзя, а показать неперсональные рекомендации — можно.

## Паттерны вместе

Типичный порядок вокруг одного вызова, снаружи внутрь: fallback → circuit breaker → повтор → таймаут. Таймаут ограничивает каждую попытку, повторы выполняются внутри breaker, а когда breaker открыт, повторов нет (быстрый отказ), и fallback возвращает запасной ответ. Bulkhead ограничивает число одновременных вызовов к зависимости.

## Когда использовать

| Ситуация | Паттерн |
|---|---|
| любой сетевой вызов | таймаут |
| кратковременные случайные сбои | повтор с экспоненциальной задержкой и jitter |
| зависимость падает на минуты | circuit breaker |
| одна зависимость тормозит и тянет остальных | bulkhead |
| ответ можно заменить запасным | fallback |
| не подходит: повтор неидемпотентной операции без ключа | не повторять или ввести ключ идемпотентности ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) |

Сравнение:

| Паттерн | От чего защищает | Цена |
|---|---|---|
| таймаут | зависание, исчерпание потоков | ложные отказы при слишком коротком |
| повтор | случайные сбои | рост нагрузки, дубликаты |
| circuit breaker | усиление сбоя, ожидание впустую | ложное размыкание, паузы |
| bulkhead | перенос сбоя на соседей | простаивающие ресурсы |
| fallback | ошибка пользователю | устаревшие или упрощённые данные |

Подробнее о надёжности — в [system design](../../../system-design/modules/09-reliability-patterns/overview.ru.md); библиотеки с этими паттернами есть в каждой экосистеме, например Polly для .NET ([трек C#](../../../csharp/libraries/polly/overview.ru.md)).

## Попробуйте сами

1. В модели повторов поставьте 50 % отказов и 2 повтора. Какой будет доля успеха?
2. В модели breaker поставьте порог 5 вместо 3. Сколько вызовов дойдёт до зависимости?
3. Почему повторять оплату картой без ключа идемпотентности опасно?

<details><summary>Ответы</summary>

1. Около 87,5 %: неудача возможна, только если все три попытки не удались, это `0,5^3 = 12,5 %`. Запуск модели даёт 87,4 %.
2. Тоже 8 из 26: порог 5 открывается позже (пять неудач), но пробный вызов после паузы и последующие успешные вызовы выравнивают итог. При паузе 5 вместо 10 их будет 10: чаще пробуем, больше нагрузки на зависимость.
3. Если ответ потерялся, а оплата уже прошла, повтор спишет деньги дважды. Ключ идемпотентности позволяет серверу распознать повтор и вернуть результат первой попытки.

</details>

## Типичные ошибки новичков

- ❌ Вызов без таймаута: однажды зависнет всё.
- ❌ Повторы сразу и без предела: шторм повторов.
- ❌ Повтор неидемпотентной операции: дубликаты.
- ❌ Один общий пул потоков на все зависимости.
- ❌ Fallback, скрывающий ошибку, когда нужна честная ошибка (платежи).
- ❌ Таймаут вызываемого больше таймаута вызывающего: вызывающий сдаётся раньше, а работа продолжается впустую.

## Итоги

- Таймаут обязателен для каждого сетевого вызова.
- Повторы лечат короткие сбои, но при длительном отказе умножают нагрузку: нужны предел, задержка с jitter и ограничение.
- Circuit breaker быстро отказывает после серии неудач и пробует восстановиться через паузу.
- Bulkhead изолирует ресурсы зависимостей; fallback возвращает осознанный запасной ответ.
- Повторять можно только идемпотентное.

**Дальше:** как согласованно менять данные в нескольких сервисах, когда любой шаг может не удаться, — в модуле 07 · Саги и согласованность; как увидеть эти сбои в системе — в модуле 09 · Наблюдаемость.

## Связанные материалы

- [Предыдущий модуль: шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)
- Следующий модуль: 07 · Саги и согласованность
- [Надёжность в system design](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Обнаружение сбоев](../../../distributed-systems/modules/04-failure-detection/overview.ru.md)
- [Коммуникация: таймауты и повторы](../../../distributed-systems/modules/03-communication/overview.ru.md)

## Источники

- [Microsoft. Circuit Breaker pattern](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
- [Microsoft. Retry pattern](https://learn.microsoft.com/azure/architecture/patterns/retry)
- [Microsoft. Bulkhead pattern](https://learn.microsoft.com/azure/architecture/patterns/bulkhead)
- [AWS Builders Library. Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
