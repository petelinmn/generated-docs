---
title: "Квиз: OpenTelemetry"
lang: ru
track: observability
kind: module
doc: quiz
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
status: draft
updated: 2026-12-16
---

# Квиз: OpenTelemetry

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем описывают источник данных?

- A) Baggage
- B) Resource
- C) View
- D) Exemplar

<details><summary>Ответ</summary>

**B.** `service.name` и прочее.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернул API без SDK?

- A) Обычный записывающий span
- B) `None`
- C) `NonRecordingSpan`
- D) Ошибку

<details><summary>Ответ</summary>

**C.** No-op.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько заказов со статусом `paid`?

- A) 1
- B) 2
- C) 4
- D) 3

<details><summary>Ответ</summary>

**D.** 1 + 2.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое OTLP?

- A) Протокол передачи телеметрии
- B) База данных
- C) Язык запросов
- D) Дашборд

<details><summary>Ответ</summary>

**A.** Основан на protobuf.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем библиотеке только API?

- A) Чтобы писать в файл
- B) Не навязывать SDK приложению
- C) Работать быстрее в 10 раз
- D) Так требует pip

<details><summary>Ответ</summary>

**B.** Выбор за приложением.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что меняет view в примере?

- A) Протокол
- B) Уровень логов
- C) Границы гистограммы
- D) Имя сервиса

<details><summary>Ответ</summary>

**C.** `[0.1, 0.5, 1.0]`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему у первой записи нет `trace_id`?

- A) Ошибка форматтера
- B) Выключены логи
- C) Слишком рано для SDK
- D) Она вне span

<details><summary>Ответ</summary>

**D.** Нет текущего контекста.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 В какую корзину попало 2.0 с?

- A) Выше последней границы
- B) До 0.1
- C) До 0.5
- D) До 1.0

<details><summary>Ответ</summary>

**A.** `[1, 2, 0, 1]`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что ожидает Prometheus?

- A) JSON
- B) Кумулятивные значения
- C) Дельты
- D) Только gauge

<details><summary>Ответ</summary>

**B.** Темпоральность.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Какой порт у OTLP/HTTP?

- A) 9090
- B) 3100
- C) 4318
- D) 4317

<details><summary>Ответ</summary>

**C.** 4317 — gRPC.
→ [Экспертная](expert.ru.md)

</details>
