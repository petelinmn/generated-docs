---
title: "Квиз: OpenTelemetry Collector"
lang: ru
track: observability
kind: module
doc: quiz
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
status: draft
updated: 2026-12-16
---

# Квиз: OpenTelemetry Collector

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что соединяет компоненты?

- A) `extensions`
- B) Порядок в файле
- C) `service.pipelines`
- D) `receivers`

<details><summary>Ответ</summary>

**C.** Объявления мало.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько span дошло до экспортёра?

- A) Два
- B) Ни одного
- C) Четыре
- D) Один

<details><summary>Ответ</summary>

**D.** `/health` отфильтрован.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что случилось с `user.email`?

- A) Удалён
- B) Зашифрован
- C) Остался
- D) Стал меткой

<details><summary>Ответ</summary>

**A.** Процессор `attributes`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Чем проверить конфигурацию?

- A) Никак
- B) `validate`
- C) `lint`
- D) `run --dry`

<details><summary>Ответ</summary>

**B.** Команда Collector.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какой процессор ставят первым?

- A) `filter`
- B) `resource`
- C) `memory_limiter`
- D) `attributes`

<details><summary>Ответ</summary>

**C.** Защита памяти.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что сообщил `validate` о `broken.yaml`?

- A) Нет экспортёра
- B) Неверный YAML
- C) Порт занят
- D) Процессор не объявлен

<details><summary>Ответ</summary>

**D.** Ссылка в конвейере.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что устарело в 0.167?

- A) Процессор `batch`
- B) OTLP
- C) `debug`
- D) Конвейеры

<details><summary>Ответ</summary>

**A.** Пакетирование — в очереди экспортёра.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт gateway?

- A) Хранение трасс
- B) Общие правила в одном месте
- C) Меньше задержку в приложении всегда
- D) Отмену SDK

<details><summary>Ответ</summary>

**B.** Централизация.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что при медленном бэкенде?

- A) Collector сжимает вдвое
- B) Ничего
- C) Очередь растёт и переполняется
- D) Приложение останавливается всегда

<details><summary>Ответ</summary>

**C.** Данные теряются.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем connector?

- A) Подключить базу
- B) Открыть порт
- C) Шифровать
- D) Связать конвейеры

<details><summary>Ответ</summary>

**D.** Например метрики из span.
→ [Экспертная](expert.ru.md)

</details>
