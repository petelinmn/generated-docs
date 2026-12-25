---
title: "Устойчивость: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Устойчивость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): таймаут, повтор, circuit breaker, bulkhead, fallback.

## Бюджеты: повторы на уровне системы

Повторы на каждом уровне цепочки перемножаются. Если три уровня сервисов делают по три попытки, до нижнего дойдёт до 27 вызовов на один пользовательский запрос. Приёмы против усиления:

- **бюджет повторов** (retry budget): повторы разрешены, пока они составляют не более, скажем, 10 % от общего потока; при превышении повторы отключаются;
- **повторять на одном уровне**: обычно ближе к клиенту, внутренние уровни не повторяют;
- **учитывать заголовки** вроде «не повторять» и признаки перегрузки (ответ «слишком много запросов», код 429).

## Ограничение нагрузки и сброс

Устойчивость включает защиту самого сервиса:

- **ограничение частоты** (rate limiting): принимать не больше N запросов в секунду от клиента ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md));
- **сброс нагрузки** (load shedding): при перегрузке быстро отклонять часть запросов (лучше сразу, чем медленно всем);
- **backpressure**: сообщать производителю замедлиться;
- **очереди с ограничением**: бесконечная очередь прячет перегрузку, а ограниченная возвращает отказ.

## Ограничение параллелизма

Простейший bulkhead — семафор, ограничивающий число одновременных вызовов зависимости (см. [примитивы синхронизации в C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md) как пример). Лимит выбирают по закону Литтла: число одновременных вызовов примерно равно частоте запросов, умноженной на время ответа.

## Fallback: уровни деградации

Деградацию планируют заранее: полный режим, ограниченный (без рекомендаций), аварийный (только чтение). Каждый уровень включается при отказе соответствующей зависимости, а пользователю по возможности показывается, что часть функций недоступна.

## Хеджированные запросы

Для снижения хвостовой задержки читающие запросы отправляют второй экземпляр, если первый не ответил за p95, и берут первый ответ. Это тоже повтор, поэтому допустимо только для идемпотентных запросов и ограничено бюджетом.

## Усиление повторов и бюджет в цифрах

Три попытки на каждом уровне цепочки выглядят безобидно, пока зависимость в самом низу работает. Модель считает вызовы при полном отказе и сравнивает с бюджетом, при котором повторов не больше 10 % от числа запросов.

```python
# Retries multiply through layers; a retry budget caps the extra load.
def calls_at_bottom(layers, attempts):
    if layers == 0:
        return 1
    return sum(calls_at_bottom(layers - 1, attempts) for _ in range(attempts))

for layers in (1, 2, 3):
    print(f"layers={layers}: one request -> {calls_at_bottom(layers, 3)} calls when all fail")

class RetryBudget:
    def __init__(self, ratio):
        self.ratio, self.requests, self.retries = ratio, 0, 0

    def request(self):
        self.requests += 1

    def try_retry(self):
        if self.retries + 1 > self.requests * self.ratio:
            return False
        self.retries += 1
        return True

budget, calls = RetryBudget(0.1), 0
for _ in range(1000):                       # the dependency is down
    budget.request()
    calls += 1
    for _ in range(2):
        if not budget.try_retry():
            break
        calls += 1
print(f"with a 10% budget: 1000 requests -> {calls} calls instead of 3000")
```

Вывод:

```text
layers=1: one request -> 3 calls when all fail
layers=2: one request -> 9 calls when all fail
layers=3: one request -> 27 calls when all fail
with a 10% budget: 1000 requests -> 1100 calls instead of 3000
```

Нагрузка растёт как произведение: 3 × 3 × 3 = 27 вызовов на один запрос пользователя, причём в момент, когда зависимости хуже всего. Бюджет ограничивает добавку долей от обычного трафика: 1100 вызовов вместо 3000 на одном уровне. Одиночные сбои при этом по-прежнему повторяются, потому что бюджет на них не расходуется целиком.

Настоящие реализации считают бюджет в скользящем окне и добавляют небольшой минимум повторов, чтобы сервис с редкими запросами не остался совсем без них.

## Когда использовать

| Ситуация | Подход |
|---|---|
| каскад повторов по уровням | бюджет повторов, повторять на одном уровне |
| перегрузка сервиса | ограничение частоты и сброс нагрузки |
| важна хвостовая задержка чтения | хеджированные запросы с бюджетом |
| частичный отказ | уровни деградации |
| не подходит: хеджирование записи | только идемпотентные чтения |

## Попробуйте сами

1. Сколько обращений к нижнему сервису даст цепочка из трёх уровней по три попытки?
2. Чем load shedding лучше «обработать всё медленно»?
3. Какой лимит параллелизма выбрать при 100 запросах в секунду и 50 мс времени ответа?

<details><summary>Ответы</summary>

1. До 27 (3 × 3 × 3) на один пользовательский запрос при полной недоступности нижнего сервиса.
2. Быстрый отказ части запросов освобождает ресурсы для остальных, а медленная обработка всех приводит к тому, что все превышают таймаут и теряются.
3. По закону Литтла: 100 × 0,05 = 5 одновременных вызовов в среднем; лимит ставят с запасом (например, 10–15), чтобы выдержать колебания.

</details>

## Типичные ошибки

- ❌ Повторы на каждом уровне.
- ❌ Бесконечные очереди.
- ❌ Хеджирование неидемпотентных операций.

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
