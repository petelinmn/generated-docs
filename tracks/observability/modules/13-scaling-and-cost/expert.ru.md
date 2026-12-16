---
title: "Масштаб и стоимость: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167, prometheus_client 0.27"
status: draft
updated: 2026-12-16
---

# Масштаб и стоимость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Долгое хранение и масштаб

- Локальное хранилище Prometheus не распределено: один сервер, свой диск, `--storage.tsdb.retention.time` (по умолчанию 15 дней).
- `remote_write` отправляет сэмплы в Mimir, Thanos Receive и другие системы с объектным хранилищем.
- Thanos Sidecar выгружает блоки и даёт общий запрос по нескольким Prometheus.
- Шардирование сборки: разные серверы собирают разные цели (`hashmod`).

> ⚠️ Проверить: Thanos, Mimir и `remote_write` здесь не запускались.

## Downsampling и уровни хранения

Старые данные агрегируют до крупного шага и кладут в дешёвое хранилище; для разбора инцидентов важны свежие подробные.

## Справочник

| Что ограничить | Настройка |
|---|---|
| число сэмплов за сбор | `sample_limit` |
| число меток | `label_limit` |
| срок хранения | `--storage.tsdb.retention.time` |
| размер | `--storage.tsdb.retention.size` |
| лишние ряды | `metric_relabel_configs` c `drop` |

## Подвохи

### Подвох 1. Идентификаторы в метках

Память Prometheus растёт, запросы замедляются, сервер падает.

### Подвох 2. Гистограмма с множеством корзин и меток

Каждая корзина — отдельный ряд: перемножается всё.

### Подвох 3. Всё хранить одинаково долго

Платите за подробные данные, которые никто не читает.

## Чек-лист code review

- [ ] Метки с ограниченными значениями
- [ ] Есть лимиты на сбор
- [ ] Срок хранения обоснован
- [ ] Дорогие метрики известны
- [ ] Сэмплирование трасс настроено
- [ ] Расходы видны владельцам

## Вопросы с собеседований

**1. Что такое кардинальность?**

<details><summary>Ответ</summary>

Число различных рядов.

</details>

**2. Чем опасна высокая?**

<details><summary>Ответ</summary>

Память, скорость запросов, стоимость.

</details>

**3. Какие метки нельзя?**

<details><summary>Ответ</summary>

С неограниченными значениями.

</details>

**4. Как оценить объём?**

<details><summary>Ответ</summary>

Ряды / интервал × время × байты на сэмпл.

</details>

**5. Подвох: увеличит ли метка с одним значением число рядов?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Что такое remote write?**

<details><summary>Ответ</summary>

Отправка сэмплов во внешнее хранилище.

</details>

**7. Зачем Thanos или Mimir?**

<details><summary>Ответ</summary>

Долгое хранение и общий запрос.

</details>

**8. Что такое downsampling?**

<details><summary>Ответ</summary>

Укрупнение старых данных.

</details>

**9. Как сокращать логи?**

<details><summary>Ответ</summary>

Уровни, выборка, срок хранения.

</details>

**10. Где искать тяжёлые метрики?**

<details><summary>Ответ</summary>

TSDB Status.

</details>

## Шпаргалка

```text
series = product of label values that actually occur
samples/s = series / interval
bounded labels; sample_limit; drop unused series
long term: remote_write -> Mimir/Thanos
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
- [Thanos](https://thanos.io/tip/thanos/getting-started.md/)
- [Grafana Mimir](https://grafana.com/docs/mimir/latest/)
