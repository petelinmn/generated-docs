---
title: "Квиз: 12 · Наблюдаемость"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Наблюдаемость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выбрать меткой метрики запросов?

- A) номер пользователя
- B) полный адрес
- C) шаблон маршрута
- D) номер запроса

<details>
<summary>Ответ</summary>


**C.** У остальных число значений не ограничено. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем номер запроса в каждой записи?

<details>
<summary>Ответ</summary>


Собрать все записи об одном запросе. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `slog.Warn` потерял номер, а `slog.WarnContext` — нет?

<details>
<summary>Ответ</summary>


Номер хранится в контексте. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что значит `le="0.1"} 2`?

<details>
<summary>Ответ</summary>


Два ответа уложились в 0,1 секунды. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Покупатель запросил несуществующий чай. Уровень `Error`?

<details>
<summary>Ответ</summary>


Нет: это обычная ситуация, вмешательства не требуется. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Отрезок запроса к базе оказался в отдельной трассе. Почему?

<details>
<summary>Ответ</summary>


В `Start` передан не тот контекст. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем опасен `import _ "net/http/pprof"`?

<details>
<summary>Ответ</summary>


Адреса появляются в `DefaultServeMux`, который может быть открыт всем. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Горутин всё больше. Куда смотреть?

<details>
<summary>Ответ</summary>


Профиль `goroutine`: много одинаковых стеков. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Цель — 300 мс, границы гистограммы 0.1 и 1. Чем это плохо?

<details>
<summary>Ответ</summary>


Перцентиль между ними — грубая оценка; нужна граница 0.3. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Профиль процессора пуст, а запросы медленные. Почему?

<details>
<summary>Ответ</summary>


Они ждут: базу, блокировку, сеть. Смотреть трассы и `block`. → [Экспертная теория](expert.ru.md)


</details>
