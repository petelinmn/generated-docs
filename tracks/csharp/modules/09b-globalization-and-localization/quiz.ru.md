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
status: verified
updated: 2026-12-30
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

**B.** Файл читает программа, поэтому нужна инвариантная культура. A и D берут культуру машины, и на другой машине число прочитается иначе; C добавляет знак валюты и округляет до формата культуры.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выбирает язык ресурсов?

<details><summary>Ответ</summary>

`CurrentUICulture`: по ней `ResourceManager` выбирает файл ресурсов. `CurrentCulture` отвечает только за форматы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `decimal.Parse("1234.5", de)`?

<details><summary>Ответ</summary>

`12345`: в `de-DE` точка разделяет группы разрядов. Исключения нет, поэтому ошибка остаётся незамеченной.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой файл прочтётся для `de-DE`, если есть только нейтральный и `ru`?

<details><summary>Ответ</summary>

Нейтральный: поиск идёт `de-DE` → `de` → нейтральные ресурсы; файл `ru` в эту цепочку не входит.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выведет `"id".ToUpper(CultureInfo.GetCultureInfo("tr-TR"))`?

<details><summary>Ответ</summary>

`İD`: в турецком языке заглавная от `i` — это `İ` с точкой. Поэтому ключи не переводят в верхний регистр по культуре пользователя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Ключи сравнивают `Ordinal`.
- [ ] B) .NET знает правила множественного числа.
- [ ] C) `ö` сортируется одинаково везде.
- [ ] D) `Normalize()` выравнивает составные символы.

<details><summary>Ответ</summary>

**A, D.** B неверно: в .NET нет встроенных правил множественного числа. C неверно: в шведском `ö` идёт после `z`, в немецком — рядом с `o`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите ошибку: `if (cmd.ToLower() == "quit")`.

<details><summary>Ответ</summary>

`ToLower()` зависит от культуры: в `tr-TR` заглавная `I` превращается в `ı`, и `"QUIT"` не совпадёт. Нужен `string.Equals(cmd, "quit", StringComparison.OrdinalIgnoreCase)`; он ещё и не создаёт новую строку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что меняет invariant-режим?

<details><summary>Ключевые пункты ответа</summary>

- ICU не используется;
- конкретные культуры не создаются: `GetCultureInfo("en-US")` бросает `CultureNotFoundException`;
- образ контейнера меньше.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `decimal.TryParse("12,5", CultureInfo.InvariantCulture, out var x)`?

<details><summary>Ответ</summary>

`True`, `x = 125`: по умолчанию разрешены разделители групп, а в инвариантной культуре это запятая. Чтобы такой ввод отклонялся, передают `NumberStyles.AllowDecimalPoint`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Переходит ли `CurrentCulture` в `Task.Run`?

<details><summary>Ответ</summary>

Да: культура хранится в контексте выполнения, который передаётся в задачу.
→ [Экспертная теория](expert.ru.md)

</details>
