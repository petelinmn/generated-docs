---
title: "Упражнения: привязка данных и события"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Упражнения: привязка данных и события

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами, они же лежат в [code/solutions/](code/Solutions/), тесты к ним — в [code/tests/](code/Tests/).

## 1. 🟢 Конвертер температур

**Задача:** два числовых поля — Цельсий и Фаренгейт; изменение одного пересчитывает другое.

**Ожидаемый результат:** `100` °C даёт `212` °F, `-40` °F даёт `-40` °C.

<details><summary>Подсказка</summary>

`@bind:get` и `@bind:set` на каждом поле.

</details>

<details><summary>Решение</summary>

```razor
<input id="c" type="number" @bind:get="celsius" @bind:set="FromCelsius" />
<input id="f" type="number" @bind:get="fahrenheit" @bind:set="FromFahrenheit" />

@code {
    private double celsius;
    private double fahrenheit = 32;

    private void FromCelsius(double value) =>
        (celsius, fahrenheit) = (value, Math.Round(value * 9 / 5 + 32, 1));

    private void FromFahrenheit(double value) =>
        (fahrenheit, celsius) = (value, Math.Round((value - 32) * 5 / 9, 1));
}
```

Файл: [`S01_Temperature.razor`](code/Solutions/S01_Temperature.razor).

</details>

## 2. 🟡 Поле поиска

**Задача:** сообщать родителю запрос на каждый ввод, только если после обрезки пробелов в нём не меньше `MinLength` символов.

**Ожидаемый результат:** ввод `ab`, затем `" abc "` — родитель получает только `abc`.

<details><summary>Подсказка</summary>

`@bind:event="oninput"`, `@bind:after`, `EventCallback<string>`.

</details>

<details><summary>Решение</summary>

```razor
<input @bind="query" @bind:event="oninput" @bind:after="Report" />

@code {
    [Parameter] public int MinLength { get; set; } = 3;
    [Parameter] public EventCallback<string> OnSearch { get; set; }

    private string query = "";

    private Task Report()
    {
        var trimmed = query.Trim();
        return trimmed.Length >= MinLength ? OnSearch.InvokeAsync(trimmed) : Task.CompletedTask;
    }
}
```

Файл: [`S02_SearchBox.razor`](code/Solutions/S02_SearchBox.razor).

</details>

## 3. 🟡 Количество товара

**Задача:** числовое поле, работающее с `@bind-Value` и ограничивающее значение диапазоном `Min`..`Max`.

**Ожидаемый результат:** ввод `500` при `Max=10` передаёт родителю `10`.

<details><summary>Подсказка</summary>

`@bind:get="Value"`, а в `set` — `Math.Clamp` и `ValueChanged`.

</details>

<details><summary>Решение</summary>

```razor
<input type="number" @bind:get="Value" @bind:set="Set" />

@code {
    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }
    [Parameter] public int Min { get; set; }
    [Parameter] public int Max { get; set; } = 99;

    private Task Set(int next) => ValueChanged.InvokeAsync(Math.Clamp(next, Min, Max));
}
```

Файл: [`S03_Quantity.razor`](code/Solutions/S03_Quantity.razor).

</details>

## 4. 🔴 Кнопка без двойного нажатия

**Задача:** кнопка выполняет `Func<Task>`; пока действие идёт, она отключена и повторный вызов невозможен, даже если клик всё же дошёл. После ошибки кнопка снова доступна.

**Ожидаемый результат:** два клика подряд — один вызов.

<details><summary>Подсказка</summary>

Флаг, ранний выход и `try/finally`.

</details>

<details><summary>Решение</summary>

```razor
<button disabled="@busy" @onclick="Run">@(busy ? "Working..." : Text)</button>

@code {
    [Parameter] public string Text { get; set; } = "Go";
    [Parameter, EditorRequired] public Func<Task> Action { get; set; } = default!;

    private bool busy;

    private async Task Run()
    {
        // The DOM is updated after a delay, so a second click can arrive before the button is disabled.
        if (busy)
        {
            return;
        }

        busy = true;
        try
        {
            await Action();
        }
        finally
        {
            busy = false;
        }
    }
}
```

Файл: [`S04_BusyButton.razor`](code/Solutions/S04_BusyButton.razor).

</details>
