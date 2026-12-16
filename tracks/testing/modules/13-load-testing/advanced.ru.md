---
title: "Нагрузочное тестирование: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Нагрузочное тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Виды тестов

| Тип | Нагрузка | Вопрос |
|---|---|---|
| smoke | минимальная | скрипт и система работают? |
| load | ожидаемая | выполняются ли цели? |
| stress | выше ожидаемой | как деградирует? |
| spike | резкий всплеск | переживёт ли? |
| soak | долго, средняя | нет ли утечек? |
| breakpoint | растёт до отказа | где предел? |

## Открытая и закрытая модель

```python
# Little's law: requests in flight = arrival rate * time in the system
rate, latency = 200, 0.25  # requests per second, seconds
print("concurrency:", rate * latency)

# a closed model: N users, each waits for the answer and then thinks
users, think = 10, 0.1
for response in (0.01, 0.5, 2.0):
    print(f"response {response}s -> {users / (response + think):.0f} req/s")
```

```text
concurrency: 50.0
response 0.01s -> 91 req/s
response 0.5s -> 17 req/s
response 2.0s -> 5 req/s
```

В закрытой модели (виртуальные пользователи) при замедлении сервера нагрузка **сама падает** и скрывает проблему (coordinated omission). Для заданного RPS в k6 используют executor `constant-arrival-rate` или `ramping-arrival-rate`.

## Правила

- Нагружайте окружение, похожее на production, и предупреждайте владельцев.
- Данные должны быть разными, иначе всё закэшируется.
- Смотрите на ресурсы сервера вместе с метриками клиента.
- Не стреляйте по чужим системам.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
