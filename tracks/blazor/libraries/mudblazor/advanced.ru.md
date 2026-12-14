---
title: "MudBlazor — продвинутая теория"
lang: ru
track: blazor
kind: library
doc: advanced
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Формы и проверка

`MudForm` проверяет поля по атрибутам модели, если полю задано `For`:

**Код:** [`Ex02_Form.razor`](code/Examples/Ex02_Form.razor)

```razor
<MudForm @ref="form">
    <MudTextField @bind-Value="model.Email" For="@(() => model.Email)" Label="Email" />
    <MudNumericField @bind-Value="model.Age" For="@(() => model.Age)" Label="Age" />
</MudForm>
<MudButton OnClick="SubmitAsync">Send</MudButton>
<p id="status">@status</p>

@code {
    private sealed class Model
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Range(18, 120)]
        public int Age { get; set; }
    }

    private readonly Model model = new();
    private MudForm form = default!;
    private string status = "";

    private async Task SubmitAsync()
    {
        await form.ValidateAsync();
        status = form.IsValid ? "sent" : $"errors: {form.Errors.Length}";
    }
}
```

`ValidateAsync` выполняет проверку, после него `IsValid` и `Errors` отражают результат. Обычный `EditForm` с `DataAnnotationsValidator` тоже работает с компонентами MudBlazor.

## Таблица

**Код:** [`Ex03_Grid.razor`](code/Examples/Ex03_Grid.razor)

```razor
<MudDataGrid Items="Visible" SortMode="SortMode.Single">
    <ToolBarContent>
        <MudTextField @bind-Value="search" Placeholder="Search" Immediate="true" Class="search" />
    </ToolBarContent>
    <Columns>
        <PropertyColumn Property="p => p.Name" />
        <PropertyColumn Property="p => p.Price" Format="0.00" />
    </Columns>
    <PagerContent>
        <MudDataGridPager T="Product" />
    </PagerContent>
</MudDataGrid>

@code {
    public sealed record Product(string Name, decimal Price);

    private readonly List<Product> products =
        [.. Enumerable.Range(1, 30).Select(i => new Product($"Tea {i:00}", 2 + i % 7))];

    private string search = "";

    private IEnumerable<Product> Visible =>
        products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
}
```

`MudDataGrid` сортирует, делит на страницы и умеет фильтровать. В примере поиск сделан своим свойством `Visible`; для больших наборов есть `ServerData`, получающий номер страницы и сортировку.

## Диалоги и уведомления

**Код:** [`Ex04_ConfirmDialog.razor`](code/Examples/Ex04_ConfirmDialog.razor), [`Ex04_Delete.razor`](code/Examples/Ex04_Delete.razor)

```razor
<MudDialog>
    <DialogContent>@Text</DialogContent>
    <DialogActions>
        <MudButton Class="cancel" OnClick="() => Dialog.Cancel()">Cancel</MudButton>
        <MudButton Class="ok" Color="Color.Error" OnClick="() => Dialog.Close(DialogResult.Ok(true))">Delete</MudButton>
    </DialogActions>
</MudDialog>

@code {
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public string Text { get; set; } = "";
}
```

```razor
@inject IDialogService Dialogs
@inject ISnackbar Snackbar

<MudButton Class="delete" OnClick="DeleteAsync">Delete</MudButton>
<p id="result">@result</p>

@code {
    private string result = "";

    private async Task DeleteAsync()
    {
        var parameters = new DialogParameters<Ex04_ConfirmDialog>
        {
            { d => d.Text, "Delete the order?" }
        };
        var dialog = await Dialogs.ShowAsync<Ex04_ConfirmDialog>("Confirm", parameters);
        var answer = await dialog.Result;

        result = answer is { Canceled: false } ? "deleted" : "kept";
        Snackbar.Add(result, Severity.Info);
    }
}
```

Диалог — обычный компонент внутри `MudDialog`; экземпляр приходит каскадным параметром, а вызывающий ждёт `dialog.Result`.

## Лучшие практики

- Оборачивайте библиотечные компоненты своими, если настраиваете их одинаково во многих местах.
- Большие таблицы грузите с сервера.
- Обновляйте версию отдельно от прочих изменений и читайте список несовместимостей.

## Частые ошибки

- `For` не задан — атрибуты модели игнорируются.
- Проверка `IsValid` без `ValidateAsync` при отправке.
- Диалог открыт, а `MudDialogProvider` нет.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Формы Blazor](../../modules/07-forms-and-validation/overview.ru.md)

## Источники

- [MudForm](https://mudblazor.com/components/form)
- [MudDataGrid](https://mudblazor.com/components/datagrid)
- [MudDialog](https://mudblazor.com/components/dialog)
