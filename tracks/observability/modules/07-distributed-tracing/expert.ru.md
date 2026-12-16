---
title: "Распределённая трассировка: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Распределённая трассировка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Где разрывается контекст

Очереди, фоновые задачи, потоки, собственные протоколы: контекст нужно положить в сообщение при отправке (`inject`) и достать при обработке (`extract`). Для пакетной обработки нескольких сообщений используют **links** вместо одного родителя.

## Хранилища

Grafana Tempo хранит трассы в объектном хранилище; Jaeger и Zipkin — другие распространённые системы.

> ⚠️ Проверить: Tempo и Jaeger в этом модуле не запускались.

## Связь с метриками и логами

`trace_id` в записи лога и **exemplars** у гистограмм позволяют перейти от всплеска на графике к конкретному запросу.

## Справочник

| Поле span | Смысл |
|---|---|
| name | операция с низкой кардинальностью (`GET /orders/{id}`) |
| kind | `SERVER`, `CLIENT`, `PRODUCER`, `CONSUMER`, `INTERNAL` |
| status | `UNSET`, `OK`, `ERROR` |
| attributes | ключ-значение |
| events | отметки времени внутри span |
| links | связи с другими трассами |

## Подвохи

### Подвох 1. Имя span с идентификатором

`GET /orders/123` создаёт тысячи разных имён; используйте шаблон маршрута.

### Подвох 2. Разрыв на очереди

Без `inject`/`extract` появляются две несвязанные трассы.

### Подвох 3. Сэмплирование каждый сервис по-своему

Трассы получаются дырявыми.

## Чек-лист code review

- [ ] Контекст передаётся через все границы
- [ ] Имена span без переменных частей
- [ ] Ошибки помечены статусом
- [ ] Нет секретов в атрибутах
- [ ] Стратегия сэмплирования одна
- [ ] Логи содержат `trace_id`

## Вопросы с собеседований

**1. Что такое span?**

<details><summary>Ответ</summary>

Одна операция с началом, концом и атрибутами.

</details>

**2. Что такое trace?**

<details><summary>Ответ</summary>

Дерево span одного запроса.

</details>

**3. Что в `traceparent`?**

<details><summary>Ответ</summary>

Версия, trace id, id родителя, флаги.

</details>

**4. Head против tail sampling?**

<details><summary>Ответ</summary>

Решение в начале или после завершения.

</details>

**5. Зачем `ParentBased`?**

<details><summary>Ответ</summary>

Чтобы не было дыр в трассе.

</details>

**6. Как передать контекст через очередь?**

<details><summary>Ответ</summary>

В заголовках сообщения.

</details>

**7. Подвох: означает ли `UNSET` ошибку?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что такое exemplar?**

<details><summary>Ответ</summary>

Ссылка из метрики на трассу.

</details>

**9. Чем трассы отличаются от логов?**

<details><summary>Ответ</summary>

Показывают связь и длительность операций.

</details>

**10. Что такое baggage?**

<details><summary>Ответ</summary>

Пары ключ-значение, передаваемые вместе с контекстом.

</details>

## Шпаргалка

```text
trace = tree of spans with one trace_id
traceparent: 00-<trace id>-<parent span id>-<flags>
inject on send, extract on receive
head sampling: cheap; tail sampling: keeps errors
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
