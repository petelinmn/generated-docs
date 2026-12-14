---
title: "Квиз: композиция компонентов"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: композиция компонентов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как называется переменная шаблона `RenderFragment<T>` по умолчанию?

<details><summary>Ответ</summary>

`context`; меняется атрибутом `Context`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 По чему сопоставляется каскадный параметр?

- A) По имени свойства
- B) По типу (и `Name`, если задано)
- C) По порядку объявления

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что в поле `@ref` во время `OnInitialized` родителя?

<details><summary>Ответ</summary>

`null`: ребёнок ещё не отрисован. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что объявляет `@typeparam TItem`?

<details><summary>Ответ</summary>

Параметр типа компонента. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `IsFixed="true"`, поставщик меняет свойство объекта. Что увидит потребитель?

<details><summary>Ответ</summary>

Старое значение. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что будет при неверном ключе в `Parameters` у `DynamicComponent`?

- A) Ключ игнорируется
- B) Ошибка компиляции
- C) `InvalidOperationException` при отрисовке

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `StateHasChanged` в `Tabs.Add`?

<details><summary>Ответ</summary>

Заголовки уже отрисованы, когда ребёнок регистрируется. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что показывает `SectionOutlet`, когда `SectionContent` удалён?

<details><summary>Ответ</summary>

Ничего: содержимого по умолчанию нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Статический макет даёт `CascadingValue`, страница — Interactive Server. Что получит потребитель на странице?

<details><summary>Ответ</summary>

`null`: каскад не пересекает границу режима. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: корзина в шапке не обновляется после изменения значения в корневом каскаде. Что проверить?

<details><summary>Ключевые пункты ответа</summary>

- Зарегистрирован ли `CascadingValueSource<T>` и не `isFixed`.
- Вызывается ли `NotifyChangedAsync`.
- Один ли экземпляр у того, кто меняет, и у потребителя (время жизни в DI).

</details>
