---
title: "Квиз: Основы наблюдаемости"
lang: ru
track: observability
kind: module
doc: quiz
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Квиз: Основы наблюдаемости

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие три основных сигнала наблюдаемости?

- A) CPU, память, диск
- B) Метрики, логи, трассировки
- C) Алерты, дашборды, отчёты
- D) Запросы, ответы, ошибки

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тип метрики только растёт?

<details><summary>Ответ</summary>

Счётчик (`counter`), его имя обычно оканчивается на `_total`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает Prometheus с эндпоинтом `/metrics`?

- A) Принимает от него push
- B) Периодически опрашивает его (pull)
- C) Шифрует
- D) Удаляет метрики

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем логи писать в JSON?

<details><summary>Ответ</summary>

Чтобы поля можно было фильтровать и связывать (например, по `trace_id`).
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что означает RED?

- A) Resource, Error, Delay
- B) Rate, Errors, Duration
- C) Read, Execute, Delete
- D) Request, Exception, Disk

<details><summary>Ответ</summary>

**B.** Метод для сервисов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для чего метод USE?

<details><summary>Ответ</summary>

Для ресурсов: занятость (Utilization), насыщение (Saturation), ошибки (Errors).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему метка `user_id` в метрике опасна?

- A) Нельзя использовать цифры
- B) Каждое значение создаёт отдельный ряд — кардинальность взрывается
- C) Prometheus не поддерживает метки
- D) Метка скрывает значение

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какое преимущество у pull-модели?

<details><summary>Ответ</summary>

Недоступность цели видна по `up == 0`; эндпоинт легко проверить руками.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что проверяет `promtool check metrics`?

<details><summary>Ответ</summary>

Формат и соглашения об именах и описаниях метрик.
→ [Базовая теория](basics.ru.md)

</details>

## 10. 🟡 Перечислите четыре золотых сигнала.

<details><summary>Ответ</summary>

Latency, traffic, errors, saturation.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `up == 1`. Что это гарантирует?

- A) Что сервис здоров
- B) Что последний сбор метрик удался
- C) Что нет ошибок
- D) Что задержка в норме

<details><summary>Ответ</summary>

**B.** Здоровье сервиса показывают RED-метрики.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему значение счётчика читают через `rate`?

<details><summary>Ответ</summary>

Счётчик сбрасывается при перезапуске; `rate` даёт скорость и учитывает сброс.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 От чего растёт память Prometheus?

<details><summary>Ответ</summary>

От числа активных временных рядов (кардинальности), а не от числа запросов к приложению.
→ [Экспертная теория](expert.ru.md)

</details>
