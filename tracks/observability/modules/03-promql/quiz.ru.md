---
title: "Квиз: PromQL"
lang: ru
track: observability
kind: module
doc: quiz
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Квиз: PromQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `rate(metric[5m])`?

- A) Возвращает последнее значение
- B) Считает среднюю скорость роста счётчика в секунду за 5 минут
- C) Суммирует значения
- D) Удаляет метку

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как выбрать ряды с `service="api"` и кодом, начинающимся с 5?

<details><summary>Ответ</summary>

`metric{service="api", code=~"5.."}`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `sum by (service) (...)`?

- A) Суммирует всё в одно число
- B) Суммирует ряды, сохраняя метку `service`
- C) Удаляет `service`
- D) Сортирует по `service`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему `rate(metric)` без окна — ошибка?

<details><summary>Ответ</summary>

Функции нужен диапазонный вектор, а селектор без окна даёт мгновенный.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как посчитать долю ошибок по сервисам?

- A) `rate(errors) + rate(all)`
- B) `sum by (service) (rate(errors[5m])) / sum by (service) (rate(all[5m]))`
- C) `avg(errors)`
- D) `count(errors)`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Как правильно получить 95-й процентиль по нескольким экземплярам?

<details><summary>Ответ</summary>

`histogram_quantile(0.95, sum by (le) (rate(..._bucket[5m])))`: суммируем корзины, а не усредняем готовые процентили.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `group_left`?

- A) Для сортировки
- B) Для соответствия «много к одному» при операции над векторами
- C) Для округления
- D) Для удаления меток

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `absent(nonexistent_metric)`?

<details><summary>Ответ</summary>

Ряд со значением 1 — рядов нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `offset 10m`?

<details><summary>Ответ</summary>

Смещает вычисление на 10 минут назад.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем `delta` отличается от `rate`?

<details><summary>Ответ</summary>

`delta` — изменение датчика за окно; `rate` — скорость роста счётчика с учётом сбросов.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что даст `temperature + http_requests_total`?

- A) Ошибку
- B) Пустой результат: нет общих меток
- C) Сумму всех значений
- D) Число

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `rate(x[1s])` при сборе раз в 2 секунды пуст?

<details><summary>Ответ</summary>

В окно попадает меньше двух значений.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Чем фильтр `> 20` отличается от `> bool 20`?

<details><summary>Ответ</summary>

Фильтр отбрасывает ряды, `bool` возвращает 0 или 1 для всех.
→ [Экспертная теория](expert.ru.md)

</details>
