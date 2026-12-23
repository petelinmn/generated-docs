---
title: "Упражнения: Устойчивость"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Устойчивость

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Повтор с задержкой

**Задача:** Реализуйте вызов с повторами: до трёх попыток, задержки 0,1; 0,2; 0,4 секунды (имитируйте паузу накоплением времени, а не `sleep`).

**Ожидаемый результат:**

attempts=3 waited=0.3 result=ok

<details><summary>Подсказка</summary>

Считайте накопленное время ожидания и возвращайте результат первой удачной попытки.

</details>

<details><summary>Решение</summary>

```python
def call_with_backoff(fn, retries=3, base=0.1):
    waited = 0.0
    for attempt in range(1 + retries):
        try:
            return fn(attempt), attempt + 1, round(waited, 2)
        except ConnectionError:
            waited += base * 2 ** attempt
    raise ConnectionError("gave up")

def flaky(attempt):
    if attempt < 2:
        raise ConnectionError("down")   # the first two attempts fail
    return "ok"

result, attempts, waited = call_with_backoff(flaky)
print(f"attempts={attempts} waited={waited} result={result}")
```

```text
attempts=3 waited=0.3 result=ok
```

Первые две попытки неудачны (ждём 0,1 и 0,2), третья удаётся. Реальный код вместо накопления вызывает `time.sleep` с jitter.

</details>

## 2. 🟡 Порог по доле отказов

**Задача:** Измените circuit breaker так, чтобы он размыкался не после N отказов подряд, а когда доля отказов в последних 10 вызовах не меньше 50 % (и вызовов не меньше 10).

**Ожидаемый результат:**

state=open after 5 failures of 10

<details><summary>Подсказка</summary>

Храните окно из последних результатов (`collections.deque(maxlen=10)`).

</details>

<details><summary>Решение</summary>

```python
from collections import deque

class RateBreaker:
    def __init__(self, window=10, threshold=0.5):
        self.results = deque(maxlen=window)
        self.window, self.threshold, self.state = window, threshold, "closed"

    def record(self, ok):
        self.results.append(ok)
        if len(self.results) == self.window:
            failures = self.results.count(False)
            if failures / self.window >= self.threshold:
                self.state = "open"
        return self.state

b = RateBreaker()
for ok in [True, False] * 5:
    state = b.record(ok)
print(f"state={state} after {b.results.count(False)} failures of {b.window}")
```

```text
state=open after 5 failures of 10
```

Доля в окне устойчивее к единичным сбоям, чем счётчик подряд идущих отказов, особенно при большом трафике.

</details>

## 3. 🔴 Бюджет таймаутов

**Задача:** Запрос пользователя должен уложиться в 2 секунды. Он вызывает сервис A, тот B, а B — C. Назначьте таймауты каждому вызову и объясните.

<details><summary>Подсказка</summary>

Каждый следующий таймаут должен быть меньше предыдущего с запасом на собственную работу.

</details>

<details><summary>Решение</summary>

Пример: пользователь → шлюз 2,0 с; шлюз → A 1,8 с; A → B 1,2 с; B → C 0,6 с.

- Каждый уровень оставляет запас на собственную обработку и ответ, поэтому таймауты убывают к зависимости.
- Если C тормозит, B сдаётся через 0,6 с и успевает вернуть fallback или ошибку, A успевает отреагировать, а шлюз отвечает пользователю до его 2 секунд.
- Повторы допустимы на одном уровне (например, B → C одна повторная попытка в пределах бюджета), иначе бюджет перерасходуется.

</details>
