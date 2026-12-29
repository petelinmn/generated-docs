---
title: "Квиз: Шаблоны"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что меняет структуру кнопки?

- A) `Style` with setters
- B) `ControlTemplate`
- C) `DataTemplate`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Куда в шаблоне подставляется `Content`?

<details><summary>Ответ</summary>

В `ContentPresenter`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Задали `Background` кнопке со своим шаблоном без `TemplateBinding`. Что будет?

<details><summary>Ответ</summary>

Ничего не изменится. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как список поймёт, как показать `Order`, без `ItemTemplate`?

<details><summary>Ответ</summary>

Неявный `DataTemplate` с `DataType`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что покажет объект без шаблона?

<details><summary>Ответ</summary>

`ToString()`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Текст в `TextBox` со своим шаблоном не виден. Что забыто?

<details><summary>Ответ</summary>

`PART_ContentHost`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Для чего `DataTemplateSelector`?

<details><summary>Ответ</summary>

Выбор шаблона по значению при создании. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какое состояние у отключённой кнопки?

<details><summary>Ответ</summary>

`Disabled` из `CommonStates`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Значение меняется во время работы, вид должен следовать. Что выбрать?

- A) `DataTemplateSelector`
- B) `DataTrigger`

<details><summary>Ответ</summary>

**B.** → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что вернёт `Template.FindName` в конструкторе окна?

<details><summary>Ответ</summary>

Как правило `null`: шаблон ещё не применён. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Нужна двусторонняя связь изнутри шаблона. Как?

<details><summary>Ключевые пункты ответа</summary>

- `Binding` с `RelativeSource TemplatedParent`;
- `Mode=TwoWay`.

</details>
