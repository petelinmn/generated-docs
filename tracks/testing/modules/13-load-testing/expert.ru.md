---
title: "Нагрузочное тестирование: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Нагрузочное тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как k6 создаёт нагрузку

Один процесс на Go выполняет JavaScript-сценарий во множестве виртуальных пользователей (VU); это не Node.js, модули npm напрямую не работают. Пороги (`thresholds`) вычисляются по метрикам, при провале k6 завершается с ненулевым кодом — CI это видит.

## Узкое место генератора

Если CPU генератора занят, растёт измеренная задержка, хотя сервер ни при чём. Следите за нагрузкой самой машины, где запускается k6, и за очередями: у тестового сервера выше задан `request_queue_size`, потому что очередь подключений по умолчанию мала.

## Справочник

| Метрика k6 | Значение |
|---|---|
| `http_req_duration` | время запроса |
| `http_req_failed` | доля неуспешных |
| `http_reqs` | всего и в секунду |
| `iterations`, `vus` | проходы сценария и пользователи |

| Инструмент | Язык сценариев |
|---|---|
| k6 | JavaScript |
| Locust | Python |
| JMeter | GUI / XML |
| Gatling | Scala, Java, JS |
| NBomber | C#, F# |

## Подвохи

### Подвох 1. Усреднение перцентилей

p95 по двум серверам нельзя усреднить; объединяйте исходные данные или гистограммы.

### Подвох 2. Прогрев

Первые секунды с JIT и пустыми кэшами искажают результат; отсекайте разгон.

### Подвох 3. Локальный тест как прогноз

Ноутбук с одним контейнером не говорит о production; сравнивайте изменения на одном стенде.

## Чек-лист code review

- [ ] Цели заданы как пороги
- [ ] Смотрят p95/p99 и ошибки
- [ ] Модель нагрузки соответствует реальности
- [ ] Данные разнообразны
- [ ] Наблюдаются ресурсы сервера
- [ ] Согласовано время и окружение

## Вопросы с собеседований

**1. Что такое p95?**

<details><summary>Ответ</summary>

Значение, меньше которого 95% измерений.

</details>

**2. Почему не среднее?**

<details><summary>Ответ</summary>

Скрывает хвост.

</details>

**3. Чем load отличается от stress?**

<details><summary>Ответ</summary>

Ожидаемая нагрузка против превышающей.

</details>

**4. Что такое soak-тест?**

<details><summary>Ответ</summary>

Долгий прогон для поиска утечек.

</details>

**5. Подвох: что такое coordinated omission?**

<details><summary>Ответ</summary>

Генератор ждёт медленный ответ и не посылает запросы, занижая задержку.

</details>

**6. Закон Литтла?**

<details><summary>Ответ</summary>

Число в системе = поток × время.

</details>

**7. Как задать критерий в k6?**

<details><summary>Ответ</summary>

`thresholds`.

</details>

**8. Что делать при росте p99 и нормальном CPU?**

<details><summary>Ответ</summary>

Искать очереди, блокировки, пулы соединений.

</details>

**9. Нужен ли тест в CI?**

<details><summary>Ответ</summary>

Короткий smoke с порогами — да; большие по расписанию.

</details>

**10. Что такое throughput?**

<details><summary>Ответ</summary>

Обработанных запросов в единицу времени.

</details>

## Шпаргалка

```text
look at p95/p99, error rate, throughput
types: smoke, load, stress, spike, soak, breakpoint
closed model hides slowness -> arrival-rate executors
thresholds -> non-zero exit code in CI
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
