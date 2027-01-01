---
title: "Квиз: 08 · Наблюдаемость"
lang: ru
track: go-microservices
kind: module
doc: quiz
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Наблюдаемость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое спан?

- A) вся дорога запроса
- B) одна операция с началом и концом
- C) строка журнала
- D) сервер трасс

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как номер трассы попадает из заказов на склад?

- A) через базу
- B) в заголовке `traceparent`
- C) в теле запроса
- D) через сервер трасс

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Трассы двух сервисов не связаны. Назовите частую причину.

<details>
<summary>Ответ</summary>


Не вызван `otel.SetTextMapPropagator` или исходящий запрос создан без контекста входящего. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `log.Info` не покажет номер трассы?

<details>
<summary>Ответ</summary>


Он не получает контекст. Нужен `InfoContext`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Где открывать свой спан?

- A) в каждой функции
- B) вокруг базы, сети и долгой работы
- C) только в `main`
- D) нигде

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Какая метка опасна?

- A) `code`
- B) `route`
- C) `order_id`
- D) `method`

<details>
<summary>Ответ</summary>


**C.** Каждый заказ создаст новый ряд. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что такое RED?

<details>
<summary>Ответ</summary>


Частота запросов, ошибки, длительность — минимум метрик сервиса. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Пачка из 100 сообщений обработана разом. Как связать с исходными трассами?

- A) никак
- B) ссылками (links)
- C) выбрать первую родителем
- D) сделать 100 спанов `main`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Банк ответил «недостаточно денег». Красить ли спан красным?

<details>
<summary>Ответ</summary>


Нет: сервис сработал верно, это обычный ответ. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Как сохранить все трассы с ошибками, но не хранить остальные?

<details>
<summary>Ответ</summary>


Решать в конце (tail sampling) в Collector, когда трасса собрана. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 20 маршрутов × 5 кодов × 10 копий × 10 корзин. Сколько рядов?

- A) 45
- B) 1000
- C) 10 000
- D) 100 000

<details>
<summary>Ответ</summary>


**C.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как получить p99 для всех копий?

<details>
<summary>Ответ</summary>


Сложить корзины гистограмм всех копий и посчитать; усреднять готовые p99 нельзя. → [Экспертная теория](expert.ru.md)


</details>
