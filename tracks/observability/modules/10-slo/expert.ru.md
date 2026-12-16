---
title: "SLI, SLO и бюджет ошибок: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 10-slo
part: 2
tags: [observability, sli, slo, error-budget, burn-rate]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# SLI, SLO и бюджет ошибок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Несколько порогов

SRE Workbook предлагает, например: страница при burn rate 14.4 за 1 час (и 5 минут) и при 6 за 6 часов (и 30 минут); тикет при 1 за 3 дня (и 6 часов).

## Политика бюджета

Пока бюджет есть — выпускаем изменения; исчерпан — приоритет у надёжности. Без согласованной политики SLO — просто график.

## Задержка как SLI

Лучше считать долю запросов быстрее порога (из корзины гистограммы), чем усреднять перцентили: доли складываются между экземплярами и окнами.

## SLA

SLA — договор с последствиями; SLO внутри строже, чтобы оставался запас.

## Справочник

| Цель за 30 дней | Простой целиком |
|---|---|
| 99% | 7 ч 12 мин |
| 99.9% | 43.2 мин |
| 99.99% | 4.3 мин |

| Формула | Смысл |
|---|---|
| бюджет = 1 − SLO | допустимая доля неудач |
| burn rate = доля ошибок / бюджет | скорость расхода |
| время до исчерпания = окно / burn rate | сколько осталось при полном бюджете |

## Подвохи

### Подвох 1. SLO 100%

Бюджета нет: любой релиз и любая ошибка — нарушение.

### Подвох 2. SLI на стороне сервера при недоступном входе

Запросы, не дошедшие до сервиса, не считаются.

### Подвох 3. Алерт только по длинному окну

Продолжает гореть долго после того, как всё починили.

## Чек-лист code review

- [ ] SLI отражает опыт пользователя
- [ ] Цель согласована и не 100%
- [ ] Окно определено
- [ ] Алерты по burn rate с двумя окнами
- [ ] Есть политика бюджета
- [ ] Правила покрыты тестами

## Вопросы с собеседований

**1. SLI, SLO, SLA?**

<details><summary>Ответ</summary>

Измерение, цель, договор.

</details>

**2. Что такое бюджет ошибок?**

<details><summary>Ответ</summary>

Допустимый объём неудач.

</details>

**3. Что такое burn rate?**

<details><summary>Ответ</summary>

Во сколько раз быстрее нормы расходуется бюджет.

</details>

**4. Зачем два окна?**

<details><summary>Ответ</summary>

Значимость и актуальность.

</details>

**5. Подвох: чем выше SLO, тем лучше?**

<details><summary>Ответ</summary>

Нет: дороже и тормозит изменения.

</details>

**6. Сколько простоя даёт 99.9% за 30 дней?**

<details><summary>Ответ</summary>

Около 43 минут.

</details>

**7. Какой SLI взять для задержки?**

<details><summary>Ответ</summary>

Долю быстрых запросов.

</details>

**8. Что делать при исчерпании?**

<details><summary>Ответ</summary>

По политике: заморозить рискованные изменения.

</details>

**9. Почему не алертить на каждую ошибку?**

<details><summary>Ответ</summary>

Это шум.

</details>

**10. Кто задаёт цель?**

<details><summary>Ответ</summary>

Команда вместе с продуктом, по ожиданиям пользователей.

</details>

## Шпаргалка

```text
SLI = good / total; SLO = target over a window; budget = 1 - SLO
burn = error ratio / budget
page: 14.4 over 1h and 5m; 6 over 6h and 30m
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Google SRE Book: Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Google SRE Workbook: Implementing SLOs](https://sre.google/workbook/implementing-slos/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: Recording rules](https://prometheus.io/docs/prometheus/latest/configuration/recording_rules/)
