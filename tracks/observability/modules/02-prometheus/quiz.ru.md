---
title: "Квиз: Prometheus"
lang: ru
track: observability
kind: module
doc: quiz
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Квиз: Prometheus

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как Prometheus получает метрики?

- A) Принимает push от приложений
- B) Опрашивает цели по HTTP по расписанию
- C) Читает логи
- D) Подключается к базе данных

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая утилита проверяет конфигурацию?

<details><summary>Ответ</summary>

`promtool check config`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое экспортер?

- A) Хранилище метрик
- B) Процесс, превращающий данные системы в формат Prometheus
- C) Панель управления
- D) Правило алерта

<details><summary>Ответ</summary>

**B.** Например, `node_exporter`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какие метки Prometheus добавляет к каждой цели?

<details><summary>Ответ</summary>

`job` и `instance`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем `metric_relabel_configs` отличается от `relabel_configs`?

- A) Ничем
- B) Он работает после сбора и может отбросить метрики
- C) Он выбирает цели
- D) Он задаёт интервал сбора

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для чего записывающее правило?

<details><summary>Ответ</summary>

Заранее вычислить тяжёлый запрос и сохранить результат как новый ряд.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как посчитать процентиль по гистограмме?

- A) `avg()`
- B) `histogram_quantile(0.9, sum by (le) (rate(..._bucket[5m])))`
- C) `quantile()` по счётчику
- D) Нельзя

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для каких заданий подходит Pushgateway?

<details><summary>Ответ</summary>

Для коротких, завершающихся раньше опроса (резервные копии, миграции).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Каков срок хранения по умолчанию?

<details><summary>Ответ</summary>

15 дней (`--storage.tsdb.retention.time`).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как перечитать конфигурацию без перезапуска?

<details><summary>Ответ</summary>

`POST /-/reload` при `--web.enable-lifecycle` или SIGHUP.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что произойдёт при `reload` с ошибкой в конфигурации?

- A) Prometheus завершится
- B) Останется старая конфигурация, ошибка запишется в лог
- C) Применится часть настроек
- D) Данные удалятся

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему алерты по Pushgateway требуют метки времени?

<details><summary>Ответ</summary>

Шлюз хранит последнее значение, пока его не удалят, поэтому «давно не было успеха» видно только по метке времени.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Какое минимальное окно для `rate` при сборе раз в 2 секунды?

<details><summary>Ответ</summary>

Не меньше четырёх интервалов сбора (≈ 10 с); окно `[1s]` вернёт пусто.
→ [Экспертная теория](expert.ru.md)

</details>
