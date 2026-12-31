---
title: "11 · Наблюдаемость: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# 11 · Наблюдаемость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Устройство tracing

Макрос создаёт статическое описание места вызова (callsite). При первом срабатывании подписчик решает, интересно ли оно, и ответ запоминается: выключенный `debug!` стоит одну проверку. Возможность `release_max_level_info` убирает подробные уровни при сборке совсем.

Подписчик складывается из слоёв: `registry().with(fmt).with(otel).with(filter)`. Фильтр можно навесить на один слой: в журнал — `info`, в трассы — `debug`.

## Стоимость меток

Число рядов — произведение количества значений меток. 5 методов × 40 маршрутов × 10 статусов = 2000, а гистограмма умножит это на число корзин. Поэтому статус часто не добавляют в гистограмму. Номера пользователей в метки не попадают никогда.

## Выборка

| Способ | Где решают | Плюс и минус |
|---|---|---|
| в начале (head) | первый сервис | дёшево; редкие ошибки теряются |
| в конце (tail) | коллектор | сохраняет ошибки и медленные; нужна память |

`Sampler::ParentBased(TraceIdRatioBased(0.1))` берёт десятую часть и уважает решение вызывающего.

## Подвохи

- Журнал пишется синхронно в stdout: медленный читатель остановит потоки исполнителя. `tracing_appender::non_blocking` выносит запись в отдельный поток; его `WorkerGuard` должен жить до конца `main`.
- `on_response` срабатывает при готовности заголовков: ошибка посреди тела туда не попадёт, её ловит `on_failure` или `on_eos`.
- Паника не попадает в журнал сама: поставьте `panic::set_hook` с `tracing::error!`.
- Ошибка, записанная на каждом уровне стека, превращается в пять тревог. Пишут один раз, там, где её обрабатывают.
- `error = %e` печатает только верхнее сообщение; цепочка причин — `error = ?e` у `anyhow` или обход `source()`.
- `#[instrument]` по умолчанию пишет все аргументы, включая секреты.
- Пользовательский текст в журнале может содержать перевод строки: формат JSON его экранирует, текстовый — нет.

## Вопросы с собеседований

<details>
<summary>Чем журнал отличается от метрик?</summary>


Журнал хранит события, метрики — сводные числа постоянного размера.


</details>

<details>
<summary>Зачем идентификатор запроса?</summary>


Связать записи и позволить клиенту сослаться на свой запрос.


</details>

<details>
<summary>Почему адрес нельзя класть в метку?</summary>


Каждое новое значение создаёт новый ряд.


</details>

<details>
<summary>Как трасса переходит в другой сервис?</summary>


Через заголовок `traceparent`.


</details>

<details>
<summary>Почему среднее время ответа обманывает?</summary>


Прячет медленный хвост; смотрят процентили.


</details>

<details>
<summary>Счётчик или датчик для числа ошибок?</summary>


Счётчик: скорость вычисляют по росту.


</details>

<details>
<summary>Что такое выборка с решением в конце?</summary>


Коллектор ждёт всю трассу и сохраняет интересные.


</details>

<details>
<summary>Во что обходится выключенный `debug!`?</summary>


В одну проверку; при сборке его можно убрать совсем.


</details>

<details>
<summary>Почему последние спаны теряются?</summary>


Они отправляются пачками: нужен `shutdown` перед выходом.


</details>

<details>
<summary>На каком уровне писать 404?</summary>


`info` или ниже: это ошибка клиента.


</details>

## Чек-лист code review

- Записи содержат поля, а не склеенные строки.
- Секреты и личные данные исключены.
- Метки имеют ограниченный набор значений.
- Ошибка записана один раз и с причиной.
- Перед выходом данные отправлены.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Диагностика и производительность](../../../rust-async/modules/11-diagnostics/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.ru.md)

## Источники

- [tracing_appender::non_blocking](https://docs.rs/tracing-appender/0.2/tracing_appender/non_blocking/index.html)
- [OpenTelemetry: sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Prometheus: naming and labels](https://prometheus.io/docs/practices/naming/)
