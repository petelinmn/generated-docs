---
title: "Квиз: Глобализация и локализация"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Квиз: Глобализация и локализация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как сохранить цену в файл?

- A) `price.ToString()`
- B) `price.ToString(CultureInfo.InvariantCulture)`
- C) `price.ToString("C")`
- D) `price.ToString(CultureInfo.CurrentCulture)`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выбирает язык ресурсов?

<details><summary>Ответ</summary>

`CurrentUICulture`.

</details>

## 3. 🟢 Что вернёт `decimal.Parse("1234.5", de)`?

<details><summary>Ответ</summary>

`12345`.

</details>

## 4. 🟢 Какой файл прочтётся для `de-DE`, если есть только нейтральный и `ru`?

<details><summary>Ответ</summary>

Нейтральный.

</details>

## 5. 🟡 Что выведет `"id".ToUpper(CultureInfo.GetCultureInfo("tr-TR"))`?

<details><summary>Ответ</summary>

`İD`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Ключи сравнивают `Ordinal`.
- [ ] B) .NET знает правила множественного числа.
- [ ] C) `ö` сортируется одинаково везде.
- [ ] D) `Normalize()` выравнивает составные символы.

<details><summary>Ответ</summary>

**A, D.**

</details>

## 7. 🟡 Найдите ошибку: `if (cmd.ToLower() == "quit")`.

<details><summary>Ответ</summary>

Зависимость от культуры; нужен `string.Equals(cmd, "quit", StringComparison.OrdinalIgnoreCase)`.

</details>

## 8. 🟡 Что меняет invariant-режим?

<details><summary>Ключевые пункты ответа</summary>

- ICU не используется;
- конкретные культуры не создаются;
- образ меньше.

</details>

## 9. 🔴 `decimal.TryParse("12,5", CultureInfo.InvariantCulture, out var x)`?

<details><summary>Ответ</summary>

`True`, `x = 125`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Переходит ли `CurrentCulture` в `Task.Run`?

<details><summary>Ответ</summary>

Да, вместе с контекстом выполнения.

</details>
