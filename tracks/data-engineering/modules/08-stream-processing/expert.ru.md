---
title: "Потоковая обработка: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Потоковая обработка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Контрольные точки

Движок периодически сохраняет согласованный снимок состояния и позиций чтения. После сбоя восстанавливает снимок и перечитывает поток с позиций.

## Exactly-once

Внутри движка — за счёт контрольных точек. До приёмника — идемпотентная запись или транзакционная (двухфазная) фиксация.

## Состояние

Хранится в памяти или во встроенной базе (RocksDB) на диске; размер определяет время восстановления.

## Обратное давление

Медленный приёмник тормозит чтение; растёт отставание.

## Подвохи

- Изменение логики может сделать старую контрольную точку несовместимой.
- Переигрывание даёт другой результат при зависимости от времени обработки.
- Горячий ключ перегружает одну задачу.
- Часы устройств врут.
- Первый результат появляется только после движения водяного знака.

## Компромиссы

Задержка, полнота, стоимость состояния и сложность эксплуатации.

> ⚠️ Проверить: внутреннее устройство описано по документации.

## Code review

Плохо:

```python
totals[event["shop"]] += event["amount"]   # in memory, never expires
```

Замечания: теряется при перезапуске; дубли; нет окна.

Лучше: состояние в движке с окном, TTL и контрольными точками.

## Чек-лист code review

- По какому времени считаем?
- Что с опоздавшими и дублями?
- Ограничено ли состояние?
- Как восстановиться?

## Вопросы с собеседований

**1. Event time против processing time?**

<details><summary>Ответ</summary>

Когда произошло против когда обработано.

</details>

**2. Что такое водяной знак?**

<details><summary>Ответ</summary>

Оценка полноты по времени.

</details>

**3. Виды окон?**

<details><summary>Ответ</summary>

Tumbling, hopping, session.

</details>

**4. Что такое состояние?**

<details><summary>Ответ</summary>

Накопленные данные между событиями.

</details>

**5. Как восстанавливается поток?**

<details><summary>Ответ</summary>

Из контрольной точки с перечитыванием.

</details>

**6. Exactly-once до приёмника?**

<details><summary>Ответ</summary>

Идемпотентность или транзакция.

</details>

**7. Обратное давление?**

<details><summary>Ответ</summary>

Замедление источника.

</details>

**8. Как выбрать допустимое опоздание?**

<details><summary>Ответ</summary>

По распределению задержек и требованиям.

</details>

**9. Session window?**

<details><summary>Ответ</summary>

Окно по паузам.

</details>

**10. Почему растёт состояние?**

<details><summary>Ответ</summary>

Нет окна или TTL.

</details>

**11. Микропакет против потока?**

<details><summary>Ответ</summary>

Порции против обработки по событию.

</details>

## Шпаргалка

- Время события → окно → водяной знак → политика опозданий.

## Связанные материалы

- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Flink: Stateful stream processing](https://nightlies.apache.org/flink/flink-docs-stable/docs/concepts/stateful-stream-processing/)
- [The Dataflow Model](https://research.google/pubs/the-dataflow-model-a-practical-approach-to-balancing-correctness-latency-and-cost-in-massive-scale-unbounded-out-of-order-data-processing/)
