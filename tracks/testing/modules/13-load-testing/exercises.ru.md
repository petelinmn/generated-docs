---
title: "Упражнения: нагрузочное тестирование"
lang: ru
track: testing
kind: module
doc: exercises
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
status: draft
updated: 2026-12-16
---

# Упражнения: нагрузочное тестирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Перцентиль

Посчитайте p99 для 99 запросов по 10 мс и одного 500 мс.

<details><summary>Подсказка</summary>

`statistics.quantiles`.

</details>

<details><summary>Решение</summary>

p50 = 10, p99 — между 10 и 500 (зависит от метода интерполяции): один выброс из ста находится на границе.

</details>

## 2. Порог

Добавьте порог на p99 < 150 мс и объясните результат на сервере с 2% по 200 мс.

<details><summary>Подсказка</summary>

Хвост 2% больше 1%.

</details>

<details><summary>Решение</summary>

```javascript
http_req_duration: ['p(95)<100', 'p(99)<150'],
```

Порог на p99 не пройдёт: медленных запросов 2%, значит p99 попадает в хвост около 200 мс.

</details>

## 3. RPS

Переведите сценарий на 100 запросов в секунду.

<details><summary>Подсказка</summary>

executor.

</details>

<details><summary>Решение</summary>

```javascript
export const options = {
  scenarios: {
    fixed: { executor: 'constant-arrival-rate', rate: 100, timeUnit: '1s', duration: '15s', preAllocatedVUs: 20 },
  },
};
```

</details>
