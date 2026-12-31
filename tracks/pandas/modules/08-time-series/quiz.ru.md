---
title: "Квиз: 08 · Временные ряды"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Временные ряды

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужна выручка по месяцам, даты в индексе. Что выбрать?

- A) `rolling(30).sum()`
- B) `resample("MS").sum()`
- C) `shift(30)`
- D) `cumsum()`

<details>
<summary>Ответ</summary>


**B.** A даст значение на каждый день. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как разобрать `03/04/2026` как третье апреля?

<details>
<summary>Ответ</summary>


`format="%d/%m/%Y"`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему первые шесть значений `rolling(7).mean()` пусты?

<details>
<summary>Ответ</summary>


В окне меньше семи строк. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем `shift(7)` для дневных данных?

<details>
<summary>Ответ</summary>


Сравнить с тем же днём прошлой недели. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Месяц после 31 января?

<details>
<summary>Ответ</summary>


С `DateOffset(months=1)` — 28 февраля. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В данных пропущены дни. Какое окно верное для «последних двух суток»?

<details>
<summary>Ответ</summary>


`rolling("2D")`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Время записано в UTC, но без пояса. Как получить рижское?

<details>
<summary>Ответ</summary>


`tz_localize("UTC")`, затем `tz_convert("Europe/Riga")`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем отличаются ноль и `NaN` за пропущенный день?

<details>
<summary>Ответ</summary>


«Продаж не было» и «данных нет». → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему `rolling(center=True)` нельзя брать признаком для прогноза?

<details>
<summary>Ответ</summary>


Окно содержит будущие значения. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Старый код делил даты-целые на 10⁹ и сломался на pandas 3. Почему?

<details>
<summary>Ответ</summary>


Точность теперь микросекунды, а не наносекунды. → [Экспертная теория](expert.ru.md)


</details>
