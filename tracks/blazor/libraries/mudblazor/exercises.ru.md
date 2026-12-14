---
title: "Упражнения: MudBlazor"
lang: ru
track: blazor
kind: library
doc: exercises
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# Упражнения: MudBlazor

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Список покупок

**Задача:** поле, кнопка «Add» и список.

**Ожидаемый результат:** кнопка отключена для пустого текста; `" milk "` добавляется как `milk`.

<details><summary>Подсказка</summary>

`Disabled="string.IsNullOrWhiteSpace(text)"` и `Immediate="true"`.

</details>

<details><summary>Решение</summary>

```razor
<MudTextField @bind-Value="text" Label="Item" Immediate="true" />
<MudButton Class="add" Disabled="string.IsNullOrWhiteSpace(text)" OnClick="Add">Add</MudButton>

<MudList T="string">
    @foreach (var item in items)
    {
        <MudListItem T="string" Text="@item" />
    }
</MudList>

@code {
    private readonly List<string> items = [];
    private string text = "";

    private void Add()
    {
        items.Add(text.Trim());
        text = "";
    }
}
```

Файл: [`S01_ShoppingList.razor`](code/Solutions/S01_ShoppingList.razor).

</details>

## 2. 🟢 Тёмный режим

**Задача:** переключатель светлой и тёмной темы.

**Ожидаемый результат:** после переключения подпись показывает `dark`.

<details><summary>Подсказка</summary>

`@bind-IsDarkMode` у `MudThemeProvider`.

</details>

<details><summary>Решение</summary>

```razor
<MudThemeProvider @bind-IsDarkMode="dark" />
<MudSwitch T="bool" @bind-Value="dark" Label="Dark" />
<p id="mode">@(dark ? "dark" : "light")</p>

@code {
    private bool dark;
}
```

Файл: [`S02_DarkMode.razor`](code/Solutions/S02_DarkMode.razor).

</details>

## 3. 🟡 Не потерять черновик

**Задача:** при уходе со страницы с непустым черновиком спросить подтверждение диалогом.

**Ожидаемый результат:** переход ждёт ответа в диалоге.

<details><summary>Подсказка</summary>

`NavigationLock` и `ShowMessageBoxAsync`.

</details>

<details><summary>Решение</summary>

```razor
@inject IDialogService Dialogs

<NavigationLock OnBeforeInternalNavigation="ConfirmAsync" />
<MudTextField @bind-Value="text" Label="Draft" Immediate="true" />

@code {
    private string text = "";

    private async Task ConfirmAsync(LocationChangingContext context)
    {
        if (text.Length == 0)
        {
            return;
        }
        var leave = await Dialogs.ShowMessageBoxAsync(
            "Unsaved changes", "Leave the page?", yesText: "Leave", cancelText: "Stay");
        if (leave != true)
        {
            context.PreventNavigation();
        }
    }
}
```

Файл: [`S03_Unsaved.razor`](code/Solutions/S03_Unsaved.razor).

</details>
