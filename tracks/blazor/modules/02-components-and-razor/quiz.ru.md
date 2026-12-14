---
title: "Квиз: компоненты и Razor"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Квиз: компоненты и Razor

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как вывести в разметке символ `@`?

- A) `\@`
- B) `@@`
- C) `&at;`
- D) `@("@")` и никак иначе

<details><summary>Ответ</summary>

**B.** Удвоение экранирует. `@("@")` тоже сработает, но это не единственный способ. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что окажется в HTML?

```razor
<li class="@(inStock ? "available" : null)">Pen</li>
```

При `inStock = false`.

<details><summary>Ответ</summary>

```html
<li>Pen</li>
```

Атрибут со значением `null` не выводится. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Куда попадает разметка между тегами компонента?

- A) В свойство `Content`
- B) В параметр `ChildContent` типа `RenderFragment`
- C) Отбрасывается всегда
- D) В `@ref`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `[EditorRequired]`?

- A) Исключение при отрисовке
- B) Предупреждение компилятора `RZ2012`
- C) Значение по умолчанию
- D) Делает свойство `required`

<details><summary>Ответ</summary>

**B.** Это подсказка на этапе сборки, не проверка в runtime. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что получится?

```razor
<input class="form-control" @attributes="Extra" data-owner="Ex03" />
```

`Extra` = `class="mine"`, `data-owner="caller"`.

<details><summary>Ответ</summary>

`class="mine"` и `data-owner="Ex03"`: атрибут после `@attributes` выигрывает, до него — переопределяется. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выбери все верные утверждения о CSS isolation

- [ ] A) Стили из `X.razor.css` действуют только на разметку `X`
- [ ] B) `::deep` достаёт до разметки дочерних компонентов
- [ ] C) Работает через Shadow DOM
- [ ] D) Элементам добавляется уникальный атрибут

<details><summary>Ответ</summary>

**A, B, D.** Shadow DOM не используется. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Когда допустим `MarkupString`?

<details><summary>Ответ</summary>

Когда разметку сформировало само приложение или она очищена санитайзером. Пользовательский ввод — никогда напрямую. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что покажет кнопка после клика по ней и перерисовки родителя?

```razor
<Child Start="10" Note="@renders.ToString()" />
```

`Child` меняет свой параметр `Start++` и показывает `@Start`.

<details><summary>Ответ</summary>

`10`: меняется `Note`, поэтому присваиваются все параметры, включая `Start`. Без `Note` осталось бы `11`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найди ошибку

```razor
@for (var i = 1; i <= 5; i++)
{
    <button @onclick="() => value = i">@i</button>
}
```

<details><summary>Ответ</summary>

Все лямбды замыкаются на одну переменную `i`, после цикла она равна `6`. Нужна копия `var star = i;`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Есть список редактируемых строк, при удалении средней введённый текст «переезжает» на соседнюю. Почему и как исправить?

<details><summary>Ключевые пункты ответа</summary>

- Элементы сопоставляются по позиции (или `@key` — индекс).
- Нужен `@key` с устойчивым идентификатором записи.
- Тогда состояние компонента и узел DOM следуют за записью.

</details>
