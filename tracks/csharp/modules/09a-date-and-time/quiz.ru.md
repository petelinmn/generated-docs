---
title: "Квиз: дата и время"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Квиз: дата и время

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Тип для дня рождения?

<details><summary>Ответ</summary>

`DateOnly`. У дня рождения нет времени и пояса. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип для времени платежа?

<details><summary>Ответ</summary>

`DateTimeOffset`. Платёж — это момент, смещение делает его однозначным. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `TimeSpan.FromHours(36).Days`?

<details><summary>Ответ</summary>

`1`. Это целые сутки в длительности, а не вся длительность. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой формат передавать между системами?

<details><summary>Ответ</summary>

`O` с `InvariantCulture`. Он не теряет точность и не зависит от настроек машины. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что такое двусмысленное время?

<details><summary>Ответ</summary>

Местное время, наступающее дважды при переводе часов назад. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как хранить будущий созвон по берлинскому времени?

<details><summary>Ответ</summary>

Локальные дата и время плюс `Europe/Berlin`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите проблему: `var took = DateTime.UtcNow - started;`

<details><summary>Ответ</summary>

Системные часы могут подвести; нужен `Stopwatch`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем внедрять `TimeProvider`?

<details><summary>Ответ</summary>

Чтобы управлять временем в тестах. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `new DateTimeOffset(2026,1,1,12,0,0,TimeSpan.Zero) == new DateTimeOffset(2026,1,1,15,0,0,TimeSpan.FromHours(3))`?

<details><summary>Ответ</summary>

`True`: сравниваются моменты. Смещение на равенство не влияет. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Равны ли 12:00 `Utc` и 12:00 `Local` типа `DateTime`?

<details><summary>Ответ</summary>

Да, `Kind` не учитывается. Сравниваются только тики. → [Экспертная теория](expert.ru.md)

</details>
