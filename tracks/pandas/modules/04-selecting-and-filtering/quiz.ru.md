---
title: "Квиз: 04 · Выбор и фильтрация"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 04 · Выбор и фильтрация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вернёт `df[["price"]]`?

<details>
<summary>Ответ</summary>


`DataFrame`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Сколько строк даст `loc["p2":"p4"]` в примере?

- A) 2
- B) 3
- C) 4
- D) 0

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Чем соединяют условия?

<details>
<summary>Ответ</summary>


`&`, `|`, `~` со скобками. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как правильно обнулить `sold` у дорогих?

<details>
<summary>Ответ</summary>


`df.loc[df["price"] > 500, "sold"] = 0`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Изменит ли `df[mask]["a"] = 1` таблицу?

<details>
<summary>Ответ</summary>


Нет, будет предупреждение. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что значит `@limit` в `query`?

<details>
<summary>Ответ</summary>


Переменная Python. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `s = df["a"]; s.iloc[0] = 1`. Изменится ли `df`?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Как присвоится `Series` с другим порядком меток?

<details>
<summary>Ответ</summary>


По меткам. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `s[0]` при индексе `[2, 0, 1]`:

<details>
<summary>Ответ</summary>


Значение с меткой 0. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем `where` отличается от `mask`?

<details>
<summary>Ответ</summary>


Противоположными условиями замены. → [Экспертная теория](expert.ru.md)


</details>
